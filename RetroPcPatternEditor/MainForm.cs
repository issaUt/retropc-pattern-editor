using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Reflection;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace RetroPcPatternEditor;

public partial class MainForm : Form
{
    private static readonly Color[] BaseRgb8 =
    [
        Color.FromArgb(0, 0, 0),
        Color.FromArgb(0, 0, 255),
        Color.FromArgb(255, 0, 0),
        Color.FromArgb(255, 0, 255),
        Color.FromArgb(0, 255, 0),
        Color.FromArgb(0, 255, 255),
        Color.FromArgb(255, 255, 0),
        Color.FromArgb(255, 255, 255)
    ];

    private static readonly Color[] FixedRgb16 =
    [
        Color.FromArgb(0, 0, 0),
        Color.FromArgb(0, 0, 127),
        Color.FromArgb(127, 0, 0),
        Color.FromArgb(127, 0, 127),
        Color.FromArgb(0, 127, 0),
        Color.FromArgb(0, 127, 127),
        Color.FromArgb(127, 127, 0),
        Color.FromArgb(127, 127, 127),
        Color.FromArgb(152, 152, 152),
        Color.FromArgb(0, 0, 255),
        Color.FromArgb(255, 0, 0),
        Color.FromArgb(255, 0, 255),
        Color.FromArgb(0, 255, 0),
        Color.FromArgb(0, 255, 255),
        Color.FromArgb(255, 255, 0),
        Color.FromArgb(255, 255, 255)
    ];

    private readonly List<PatternSizePreset> _sizePresets =
    [
        new("8x8", 8, 8),
        new("16x8", 16, 8),
        new("8x16", 8, 16),
        new("16x16", 16, 16),
        new("32x16", 32, 16),
        new("24x16", 24, 16),
        new("16x24", 16, 24)
    ];

    private readonly List<MachineItem> _machines =
    [
        new("MZ-2500", "mz2500", ["8", "16", "4096-16"], MachineExportStyle.MzPlanar),
        new("X1", "x1", ["8"], MachineExportStyle.X1RowRgbTiles)
    ];

    private readonly List<ColorModeItem> _colorModes =
    [
        new("8 colors", "8"),
        new("16 colors", "16"),
        new("16 colors (4096 palette)", "4096-16")
    ];

    private readonly List<EditLayerItem> _editLayers =
    [
        new("Color", "color"),
        new("Mask", "mask")
    ];

    private readonly List<PatternItem> _patterns = [];
    private readonly List<PaletteEntry4096> _palette4096 = [];
    private readonly List<Color> _activePalette = [];
    private readonly string _appSettingsPath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "RetroPcPatternEditor",
        "app-settings.json");
    private EditorTool _currentTool = EditorTool.Pen;
    private int _currentColorIndex = 1;
    private bool _isPointerDown;
    private bool _temporaryRightButtonErase;
    private bool _paletteEditorUpdating;
    private bool _updatingPatternName;
    private bool _appSettingsUpdating;
    private int _previewZoom = 8;
    private string? _currentJsonPath;
    private string? _lastColorModeKey;
    private bool _maskEnabled = true;
    private Point? _lineStartPoint;
    private Point? _lineCurrentPoint;
    private bool _lineStartErase;
    private DelimiterStyle _delimiterStyle = DelimiterStyle.CurlyBraces;

    public MainForm()
    {
        InitializeComponent();
        InitializeEditor();
        LoadAppSettings();
    }

    private PatternItem CurrentPattern => _patterns[Math.Max(0, lstPatterns.SelectedIndex)];
    private ColorModeItem CurrentColorMode => (ColorModeItem)cmbColorMode.SelectedItem!;
    private MachineItem CurrentMachine => (MachineItem)cmbMachine.SelectedItem!;
    private EditLayerItem CurrentEditLayer => (EditLayerItem)cmbEditLayer.SelectedItem!;
    private bool IsMaskEditMode => _maskEnabled && CurrentEditLayer.Key == "mask";
    private bool IsX1Machine => CurrentMachine.ExportStyle == MachineExportStyle.X1RowRgbTiles;

    private void InitializeEditor()
    {
        _appSettingsUpdating = true;
        try
        {
            cmbMachine.DataSource = _machines;
            cmbPatternSize.DataSource = _sizePresets;
            cmbEditLayer.DataSource = _editLayers;
            chkUseMask.Checked = true;
            cmbPreviewZoom.Items.AddRange(["1x", "2x", "4x", "8x", "12x", "16x"]);
            cmbPreviewZoom.SelectedItem = "8x";

            for (var i = 0; i < 16; i++)
            {
                cmbPaletteSlot.Items.Add($"Color {i}");
            }

            InitializePalette4096();
            RefreshColorModesForCurrentMachine();
            RefreshExportAvailability();
            RefreshDelimiterMenuChecks();

            txtNotes.Text =
                "Current editor scope:\r\n" +
                "- Pattern set based editing\r\n" +
                "- 8x8 / 16x16 / 24x16 presets\r\n" +
                "- 8-color / 16-color / 16-color (4096 palette) modes\r\n" +
                "- Optional color / mask editing\r\n" +
                "- Pen / eraser editing\r\n" +
                "- Clear / rotate / mirror\r\n" +
                "- Image import and fit-to-grid\r\n" +
                "- JSON save/load\r\n" +
                "- Text export\r\n\r\n" +
                "Text export format:\r\n" +
                "- Color plane order: B -> R -> G -> I (8-color uses B -> R -> G)\r\n" +
                "- Mask export: separate 1-plane array named *_MASK\r\n" +
                "- Mask bit 1 = transparent/off, bit 0 = visible/on\r\n" +
                "- 1 byte = horizontal 8 dots\r\n" +
                "- Leftmost pixel = bit0 (LSB)\r\n" +
                "- Rows are stored from top to bottom\r\n\r\n" +
                "Next candidates:\r\n" +
                "- Line / fill / picker\r\n" +
                "- Undo / Redo\r\n" +
                "- Additional export styles";

            AddPattern("PATTERN_001", _sizePresets[0]);
            cmbPaletteSlot.SelectedIndex = 0;
            RefreshPalette();
            RefreshExportText();
            _lastColorModeKey = CurrentColorMode.Key;
            SelectTool(EditorTool.Pen);
            RefreshMaskAvailabilityUi(updateStatus: false);
            UpdateStatus("Ready.");
        }
        finally
        {
            _appSettingsUpdating = false;
        }
    }

    private void InitializePalette4096()
    {
        _palette4096.Clear();
        foreach (var color in FixedRgb16)
        {
            _palette4096.Add(new PaletteEntry4096(
                (int)Math.Round(color.R / 17.0),
                (int)Math.Round(color.G / 17.0),
                (int)Math.Round(color.B / 17.0)));
        }
    }

    private void AddPattern(string name, PatternSizePreset sizePreset)
    {
        var item = new PatternItem(name, sizePreset.Width, sizePreset.Height);
        _patterns.Add(item);
        RefreshPatternList(selectIndex: _patterns.Count - 1);
    }

    private void RefreshPatternList(int? selectIndex = null)
    {
        lstPatterns.BeginUpdate();
        lstPatterns.Items.Clear();
        foreach (var pattern in _patterns)
        {
            lstPatterns.Items.Add($"{pattern.Name} ({pattern.Width}x{pattern.Height})");
        }

        lstPatterns.EndUpdate();

        if (_patterns.Count == 0)
        {
            return;
        }

        lstPatterns.SelectedIndex = selectIndex ?? Math.Clamp(lstPatterns.SelectedIndex, 0, _patterns.Count - 1);
    }

    private void RefreshPatternNameEditor()
    {
        _updatingPatternName = true;
        try
        {
            txtPatternName.Text = _patterns.Count > 0 && lstPatterns.SelectedIndex >= 0
                ? CurrentPattern.Name
                : string.Empty;
        }
        finally
        {
            _updatingPatternName = false;
        }
    }

    private void RefreshPalette()
    {
        _activePalette.Clear();
        _activePalette.AddRange(GetPalette(CurrentColorMode.Key));

        if (_currentColorIndex >= _activePalette.Count)
        {
            _currentColorIndex = _activePalette.Count - 1;
        }

        flpPalette.SuspendLayout();
        flpPalette.Controls.Clear();
        for (var i = 0; i < _activePalette.Count; i++)
        {
            var swatchIndex = i;
            var swatch = new Panel
            {
                Width = 19,
                Height = 40,
                BackColor = SystemColors.Control,
                Margin = new Padding(3),
                BorderStyle = BorderStyle.None,
                Cursor = Cursors.Hand,
                Tag = swatchIndex
            };
            swatch.Paint += (_, e) =>
            {
                var markerHeight = 8;
                var colorBounds = new Rectangle(0, markerHeight, swatch.Width - 1, swatch.Height - markerHeight - 1);
                using var fillBrush = new SolidBrush(_activePalette[swatchIndex]);
                e.Graphics.FillRectangle(fillBrush, colorBounds);

                if (swatchIndex == _currentColorIndex)
                {
                    var centerX = swatch.Width / 2;
                    Point[] triangle =
                    [
                        new(centerX - 5, 1),
                        new(centerX + 5, 1),
                        new(centerX, markerHeight - 1)
                    ];
                    using var markerBrush = new SolidBrush(Color.Black);
                    e.Graphics.FillPolygon(markerBrush, triangle);
                }
            };
            swatch.Click += (_, _) =>
            {
                _currentColorIndex = swatchIndex;
                cmbPaletteSlot.SelectedIndex = swatchIndex;
                RefreshPalette();
                RefreshViews();
                SaveAppSettings();
            };
            flpPalette.Controls.Add(swatch);
        }

        flpPalette.ResumeLayout();
        RefreshCurrentSelectionLabel();
        grpPaletteStrip.Enabled = CurrentEditLayer.Key == "color";
        RefreshPaletteEditorControls();
        RefreshViews();
    }

    private void RefreshCurrentSelectionLabel()
    {
        lblCurrentColor.Text = IsMaskEditMode
            ? "Current: Mask"
            : $"Current: Color {_currentColorIndex}";
    }

    private void RefreshEditLayerUi()
    {
        var maskMode = IsMaskEditMode;
        if (maskMode && _currentTool == EditorTool.Picker)
        {
            _currentTool = EditorTool.Line;
        }

        btnPen.Enabled = !maskMode;
        btnEraser.Enabled = !maskMode;
        btnPicker.Enabled = !maskMode;
        grpPaletteStrip.Enabled = !maskMode;
        RefreshCurrentSelectionLabel();
        btnPen.FlatStyle = _currentTool == EditorTool.Pen ? FlatStyle.Popup : FlatStyle.Standard;
        btnEraser.FlatStyle = _currentTool == EditorTool.Eraser ? FlatStyle.Popup : FlatStyle.Standard;
        btnLine.FlatStyle = _currentTool == EditorTool.Line ? FlatStyle.Popup : FlatStyle.Standard;
        btnFill.FlatStyle = _currentTool == EditorTool.Fill ? FlatStyle.Popup : FlatStyle.Standard;
        btnPicker.FlatStyle = _currentTool == EditorTool.Picker ? FlatStyle.Popup : FlatStyle.Standard;
    }

    private void RefreshMaskAvailabilityUi(bool updateStatus = true)
    {
        _maskEnabled = chkUseMask.Checked;
        if (!_maskEnabled && CurrentEditLayer.Key == "mask")
        {
            cmbEditLayer.SelectedItem = _editLayers[0];
        }

        cmbEditLayer.Enabled = _maskEnabled;
        RefreshEditLayerUi();
        RefreshViews();
        if (updateStatus)
        {
            UpdateStatus(_maskEnabled
                ? "Mask support enabled."
                : "Mask support disabled. Text export omits mask data.");
        }
    }

    private IEnumerable<Color> GetPalette(string key)
    {
        return key switch
        {
            "8" => BaseRgb8,
            "16" => FixedRgb16,
            "4096-16" => _palette4096.Select(entry => entry.ToColor()),
            _ => FixedRgb16
        };
    }

    private void RefreshPaletteEditorControls()
    {
        var enable = CurrentColorMode.Key == "4096-16" && CurrentEditLayer.Key == "color";
        grpPaletteEditor.Enabled = enable;
        _paletteEditorUpdating = true;
        try
        {
            if (CurrentColorMode.Key != "4096-16")
            {
                cmbPaletteSlot.SelectedIndex = -1;
                nudPalR.Value = 0;
                nudPalG.Value = 0;
                nudPalB.Value = 0;
                pnlSelectedColor.BackColor = SystemColors.Control;
                return;
            }

            if (cmbPaletteSlot.SelectedIndex < 0)
            {
                cmbPaletteSlot.SelectedIndex = Math.Clamp(_currentColorIndex, 0, 15);
            }

            var slot = Math.Clamp(cmbPaletteSlot.SelectedIndex, 0, 15);
            var entry = _palette4096[slot];
            nudPalR.Value = entry.R4;
            nudPalG.Value = entry.G4;
            nudPalB.Value = entry.B4;
            pnlSelectedColor.BackColor = entry.ToColor();
        }
        finally
        {
            _paletteEditorUpdating = false;
        }
    }

    private void RefreshViews()
    {
        canvasPanel.Invalidate();
        previewPanel.Invalidate();
    }

    private void RefreshVisualsOnly()
    {
        canvasPanel.Invalidate();
        previewPanel.Invalidate();
    }

    private void RefreshExportText()
    {
        txtExport.Text = BuildTextExport();
    }

    private string BuildTextExport(bool includeAllPatterns = false, bool splitInto8x8Tiles = false)
    {
        var effectiveTileSplit = splitInto8x8Tiles || IsX1Machine;
        var planeLabels = IsX1Machine ? ["R", "G", "B"] : GetPlaneLabels(CurrentColorMode.Key);
        var (openDelimiter, closeDelimiter) = GetDelimiters();
        var sb = new StringBuilder();
        sb.AppendLine($"// Machine: {CurrentMachine.Key}");
        sb.AppendLine($"// ColorMode: {CurrentColorMode.Key}");
        if (IsX1Machine)
        {
            sb.AppendLine("// Export format: row-by-row B, R, G bytes");
            sb.AppendLine("// X1 export is emitted as sequential 8x8 PCG tiles");
        }
        else
        {
            sb.AppendLine($"// Export format: {string.Join(", ", planeLabels)} planes");
            sb.AppendLine($"// Mask enabled: {(_maskEnabled ? "yes" : "no")}");
            if (_maskEnabled)
            {
                sb.AppendLine("// Mask format: bit1 = transparent/off, bit0 = visible/on");
            }
        }
        sb.AppendLine("// 1 byte = horizontal 8 dots");
        sb.AppendLine("// bit0 = leftmost pixel, bit7 = rightmost pixel");
        sb.AppendLine("// rows are stored from top to bottom");
        if (effectiveTileSplit)
        {
            sb.AppendLine("// Tile split: exported as sequential 8x8 tiles");
        }

        if (CurrentColorMode.Key == "4096-16")
        {
            sb.AppendLine("// Palette4096:");
            for (var i = 0; i < _palette4096.Count; i++)
            {
                var entry = _palette4096[i];
                sb.AppendLine($"// {i,2}: ({entry.R4,2},{entry.G4,2},{entry.B4,2})");
            }
        }

        sb.AppendLine();

        IEnumerable<PatternItem> exportPatterns = [];
        if (_patterns.Count > 0)
        {
            exportPatterns = includeAllPatterns ? _patterns : [CurrentPattern];
        }

        foreach (var pattern in exportPatterns)
        {
            var exportUnits = effectiveTileSplit
                ? SplitPatternInto8x8Tiles(pattern)
                : new List<(string Name, PatternItem Pattern)> { (SanitizePatternName(pattern.Name), pattern) };

            foreach (var (exportName, exportPattern) in exportUnits)
            {
                var colorBytes = IsX1Machine
                    ? ExportPatternBytesX1(exportPattern)
                    : ExportPatternBytes(exportPattern, CurrentColorMode.Key);
                sb.AppendLine($"{exportName}[{colorBytes.Count}] = {openDelimiter}");

                const int valuesPerLine = 16;
                for (var i = 0; i < colorBytes.Count; i += valuesPerLine)
                {
                    var line = colorBytes
                        .Skip(i)
                        .Take(valuesPerLine)
                        .Select(b => $"${b:X2}");
                    var trailing = i + valuesPerLine >= colorBytes.Count ? string.Empty : ",";
                    sb.AppendLine($"    {string.Join(",", line)}{trailing}");
                }

                sb.AppendLine($"{closeDelimiter};");
                sb.AppendLine();

                if (_maskEnabled && !IsX1Machine)
                {
                    var maskBytes = ExportMaskBytes(exportPattern);
                    sb.AppendLine($"{exportName}_MASK[{maskBytes.Count}] = {openDelimiter}");
                    for (var i = 0; i < maskBytes.Count; i += valuesPerLine)
                    {
                        var line = maskBytes
                            .Skip(i)
                            .Take(valuesPerLine)
                            .Select(b => $"${b:X2}");
                        var trailing = i + valuesPerLine >= maskBytes.Count ? string.Empty : ",";
                        sb.AppendLine($"    {string.Join(",", line)}{trailing}");
                    }

                    sb.AppendLine($"{closeDelimiter};");
                    sb.AppendLine();
                }
            }
        }

        return sb.ToString().TrimEnd();
    }

    private static string[] GetPlaneLabels(string colorModeKey) =>
        colorModeKey == "8"
            ? ["B", "R", "G"]
            : ["B", "R", "G", "I"];

    private static int GetPlaneCount(string colorModeKey) => GetPlaneLabels(colorModeKey).Length;

    private static int GetColorMask(string colorModeKey) => colorModeKey == "8" ? 0x07 : 0x0F;

    private static List<byte> ExportPatternBytes(PatternItem pattern, string colorModeKey)
    {
        var bytesPerRow = (pattern.Width + 7) / 8;
        var planeCount = GetPlaneCount(colorModeKey);
        var colorMask = GetColorMask(colorModeKey);
        var bytes = new List<byte>(pattern.Height * bytesPerRow * planeCount);

        for (var plane = 0; plane < planeCount; plane++)
        {
            for (var y = 0; y < pattern.Height; y++)
            {
                for (var block = 0; block < bytesPerRow; block++)
                {
                    byte value = 0;
                    for (var bit = 0; bit < 8; bit++)
                    {
                        var x = (block * 8) + bit;
                        if (x >= pattern.Width)
                        {
                            continue;
                        }

                        var pixel = pattern.GetPixel(x, y) & colorMask;
                        if (((pixel >> plane) & 0x01) != 0)
                        {
                            value |= (byte)(1 << bit);
                        }
                    }

                    bytes.Add(value);
                }
            }
        }

        return bytes;
    }

    private static List<byte> ExportPatternBytesX1(PatternItem pattern)
    {
        var bytesPerRow = (pattern.Width + 7) / 8;
        var bytes = new List<byte>(pattern.Height * bytesPerRow * 3);

        for (var y = 0; y < pattern.Height; y++)
        {
            for (var block = 0; block < bytesPerRow; block++)
            {
                byte r = 0;
                byte g = 0;
                byte b = 0;

                for (var bit = 0; bit < 8; bit++)
                {
                    var x = (block * 8) + bit;
                    if (x >= pattern.Width)
                    {
                        continue;
                    }

                    var pixel = pattern.GetPixel(x, y) & 0x07;
                    if ((pixel & 0x02) != 0)
                    {
                        r |= (byte)(1 << bit);
                    }

                    if ((pixel & 0x04) != 0)
                    {
                        g |= (byte)(1 << bit);
                    }

                    if ((pixel & 0x01) != 0)
                    {
                        b |= (byte)(1 << bit);
                    }
                }

                bytes.Add(b);
                bytes.Add(r);
                bytes.Add(g);
            }
        }

        return bytes;
    }

    private static List<byte> ExportMaskBytes(PatternItem pattern)
    {
        var bytesPerRow = (pattern.Width + 7) / 8;
        var bytes = new List<byte>(pattern.Height * bytesPerRow);

        for (var y = 0; y < pattern.Height; y++)
        {
            for (var block = 0; block < bytesPerRow; block++)
            {
                byte value = 0;
                for (var bit = 0; bit < 8; bit++)
                {
                    var x = (block * 8) + bit;
                    if (x >= pattern.Width)
                    {
                        continue;
                    }

                    if (!pattern.GetMask(x, y))
                    {
                        value |= (byte)(1 << bit);
                    }
                }

                bytes.Add(value);
            }
        }

        return bytes;
    }

    private static void ImportPatternBytesX1(PatternItem pattern, IReadOnlyList<byte> bytes)
    {
        var bytesPerRow = (pattern.Width + 7) / 8;
        var expectedCount = pattern.Height * bytesPerRow * 3;
        if (bytes.Count != expectedCount)
        {
            throw new InvalidOperationException(
                $"Byte count mismatch. Current X1 pattern requires {expectedCount} bytes, but the pasted text contains {bytes.Count} bytes.");
        }

        pattern.ClearColors();
        var offset = 0;
        for (var y = 0; y < pattern.Height; y++)
        {
            for (var block = 0; block < bytesPerRow; block++)
            {
                var b = bytes[offset++];
                var r = bytes[offset++];
                var g = bytes[offset++];

                for (var bit = 0; bit < 8; bit++)
                {
                    var x = (block * 8) + bit;
                    if (x >= pattern.Width)
                    {
                        continue;
                    }

                    var value = 0;
                    if (((b >> bit) & 0x01) != 0)
                    {
                        value |= 0x01;
                    }

                    if (((r >> bit) & 0x01) != 0)
                    {
                        value |= 0x02;
                    }

                    if (((g >> bit) & 0x01) != 0)
                    {
                        value |= 0x04;
                    }

                    pattern.SetPixel(x, y, value);
                }
            }
        }
    }

    private void ImportX1BlocksIntoPattern(PatternItem targetPattern, IReadOnlyList<ArrayBlock> colorBlocks)
    {
        if (targetPattern.Width % 8 != 0 || targetPattern.Height % 8 != 0)
        {
            throw new InvalidOperationException(
                $"Pattern {targetPattern.Name} ({targetPattern.Width}x{targetPattern.Height}) cannot accept X1 PCG tile import because its size is not divisible by 8.");
        }

        var tilesAcross = targetPattern.Width / 8;
        var tilesDown = targetPattern.Height / 8;
        var expectedTiles = tilesAcross * tilesDown;
        if (colorBlocks.Count != expectedTiles)
        {
            throw new InvalidOperationException(
                $"Current pattern requires {expectedTiles} X1 PCG tile block(s), but the pasted text contains {colorBlocks.Count} block(s).");
        }

        targetPattern.ClearColors();
        targetPattern.FillMask();

        for (var tileIndex = 0; tileIndex < colorBlocks.Count; tileIndex++)
        {
            var tile = new PatternItem($"TILE_{tileIndex:00}", 8, 8);
            ImportPatternBytesX1(tile, colorBlocks[tileIndex].Bytes);

            var tileX = tileIndex % tilesAcross;
            var tileY = tileIndex / tilesAcross;
            for (var y = 0; y < 8; y++)
            {
                for (var x = 0; x < 8; x++)
                {
                    targetPattern.SetPixel(tileX * 8 + x, tileY * 8 + y, tile.GetPixel(x, y));
                }
            }
        }
    }

    private List<(string Name, PatternItem Pattern)> SplitPatternInto8x8Tiles(PatternItem pattern)
    {
        if (pattern.Width % 8 != 0 || pattern.Height % 8 != 0)
        {
            throw new InvalidOperationException(
                $"Pattern {pattern.Name} ({pattern.Width}x{pattern.Height}) cannot be split into 8x8 tiles.");
        }

        var tilesAcross = pattern.Width / 8;
        var tilesDown = pattern.Height / 8;
        var tiles = new List<(string Name, PatternItem Pattern)>(tilesAcross * tilesDown);
        var baseName = SanitizePatternName(pattern.Name);
        var tileIndex = 0;

        for (var tileY = 0; tileY < tilesDown; tileY++)
        {
            for (var tileX = 0; tileX < tilesAcross; tileX++)
            {
                var tile = new PatternItem($"{baseName}_{tileIndex:00}", 8, 8);
                for (var y = 0; y < 8; y++)
                {
                    for (var x = 0; x < 8; x++)
                    {
                        var sourceX = (tileX * 8) + x;
                        var sourceY = (tileY * 8) + y;
                        tile.SetPixel(x, y, pattern.GetPixel(sourceX, sourceY));
                        tile.SetMask(x, y, pattern.GetMask(sourceX, sourceY));
                    }
                }

                tiles.Add((SanitizePatternName(tile.Name), tile));
                tileIndex++;
            }
        }

        return tiles;
    }

    private void ApplyTextToCurrentPattern()
    {
        if (_patterns.Count == 0)
        {
            return;
        }

        try
        {
            var pattern = CurrentPattern;
            var blocks = ParseArrayBlocks(Regex.Replace(txtExport.Text, @"//.*$", string.Empty, RegexOptions.Multiline));
            if (IsX1Machine)
            {
                var colorBlocks = blocks.Where(static x => !x.IsMask).ToList();
                if (colorBlocks.Count == 0)
                {
                    throw new FormatException("No importable X1 color array blocks were found.");
                }

                ImportX1BlocksIntoPattern(pattern, colorBlocks);
                RefreshVisualsOnly();
                UpdateStatus($"Applied X1 PCG data to {pattern.Name}.");
                return;
            }

            if (blocks.Count > 0)
            {
                var colorBlock = blocks.FirstOrDefault(static x => !x.IsMask);
                var maskBlock = blocks.FirstOrDefault(static x => x.IsMask);

                if (colorBlock is not null)
                {
                    ImportPatternBytes(pattern, colorBlock.Bytes, CurrentColorMode.Key);
                }

                if (maskBlock is not null && _maskEnabled)
                {
                    ImportMaskBytes(pattern, maskBlock.Bytes);
                }

                if (colorBlock is null && (maskBlock is null || !_maskEnabled))
                {
                    throw new FormatException(_maskEnabled
                        ? "No importable array blocks were found."
                        : "No importable color array blocks were found.");
                }

                RefreshVisualsOnly();
                UpdateStatus(maskBlock is not null && colorBlock is not null && _maskEnabled
                    ? $"Applied color and mask data to {pattern.Name}."
                    : maskBlock is not null && _maskEnabled
                        ? $"Applied mask data to {pattern.Name}."
                        : $"Applied color data to {pattern.Name}.");
            }
            else
            {
                var bytes = ParseExportBytes(txtExport.Text, IsMaskEditMode);
                if (IsMaskEditMode)
                {
                    ImportMaskBytes(pattern, bytes);
                }
                else
                {
                    ImportPatternBytes(pattern, bytes, CurrentColorMode.Key);
                }

                RefreshVisualsOnly();
                UpdateStatus($"Applied {CurrentEditLayer.Label.ToLowerInvariant()} data to {pattern.Name}.");
            }
        }
        catch (Exception ex) when (ex is InvalidOperationException or FormatException)
        {
            MessageBox.Show(this, ex.Message, "Apply Text", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void ApplyTextToAllPatterns(string text)
    {
        var normalized = Regex.Replace(text, @"//.*$", string.Empty, RegexOptions.Multiline);
        var blocks = ParseArrayBlocks(normalized);
        if (blocks.Count == 0)
        {
            throw new FormatException("No importable array blocks were found.");
        }

        if (IsX1Machine)
        {
            var colorBlocksForX1 = blocks.Where(static x => !x.IsMask).ToList();
            if (colorBlocksForX1.Count == 0)
            {
                throw new FormatException("No X1 PCG color arrays were found.");
            }

            var firstImportedIndexX1 = -1;
            foreach (var colorBlock in colorBlocksForX1)
            {
                var importedPattern = new PatternItem(GetPatternBaseName(colorBlock.Name), 8, 8);
                ImportPatternBytesX1(importedPattern, colorBlock.Bytes);
                importedPattern.FillMask();

                var existingIndex = _patterns.FindIndex(x => string.Equals(x.Name, importedPattern.Name, StringComparison.OrdinalIgnoreCase));
                if (existingIndex >= 0)
                {
                    _patterns[existingIndex] = importedPattern;
                    if (firstImportedIndexX1 < 0)
                    {
                        firstImportedIndexX1 = existingIndex;
                    }
                }
                else
                {
                    _patterns.Add(importedPattern);
                    if (firstImportedIndexX1 < 0)
                    {
                        firstImportedIndexX1 = _patterns.Count - 1;
                    }
                }
            }

            if (firstImportedIndexX1 >= 0)
            {
                RefreshPatternList(firstImportedIndexX1);
                SyncPatternSizeSelection();
                RefreshPatternNameEditor();
                RefreshViews();
            }

            UpdateStatus($"Imported {colorBlocksForX1.Count} X1 tile pattern(s) from text.");
            return;
        }

        var colorBlocks = blocks.Where(static x => !x.IsMask).ToList();
        if (colorBlocks.Count == 0)
        {
            throw new FormatException("No color pattern arrays were found.");
        }

        var maskBlocks = blocks
            .Where(static x => x.IsMask)
            .ToDictionary(
                static x => GetPatternBaseName(x.Name),
                static x => x,
                StringComparer.OrdinalIgnoreCase);

        var currentPreset = (PatternSizePreset)cmbPatternSize.SelectedItem!;
        var firstImportedIndex = -1;

        foreach (var colorBlock in colorBlocks)
        {
            var baseName = GetPatternBaseName(colorBlock.Name);
            ArrayBlock? maskBlock = null;
            if (_maskEnabled)
            {
                maskBlocks.TryGetValue(baseName, out maskBlock);
            }

            var sizePreset = ResolvePatternSizeForImport(colorBlock.Bytes.Count, _maskEnabled ? maskBlock?.Bytes.Count : null, currentPreset);
            var importedPattern = new PatternItem(baseName, sizePreset.Width, sizePreset.Height);
            ImportPatternBytes(importedPattern, colorBlock.Bytes, CurrentColorMode.Key);
            if (_maskEnabled && maskBlock is not null)
            {
                ImportMaskBytes(importedPattern, maskBlock.Bytes);
            }

            var existingIndex = _patterns.FindIndex(x => string.Equals(x.Name, baseName, StringComparison.OrdinalIgnoreCase));
            if (existingIndex >= 0)
            {
                _patterns[existingIndex] = importedPattern;
                if (firstImportedIndex < 0)
                {
                    firstImportedIndex = existingIndex;
                }
            }
            else
            {
                _patterns.Add(importedPattern);
                if (firstImportedIndex < 0)
                {
                    firstImportedIndex = _patterns.Count - 1;
                }
            }
        }

        if (firstImportedIndex >= 0)
        {
            RefreshPatternList(firstImportedIndex);
            SyncPatternSizeSelection();
            RefreshPatternNameEditor();
            RefreshViews();
        }

        UpdateStatus($"Imported {colorBlocks.Count} pattern(s) from text.");
    }

    private static List<byte> ParseExportBytes(string text, bool maskMode)
    {
        var normalized = Regex.Replace(text, @"//.*$", string.Empty, RegexOptions.Multiline);
        var blocks = ParseArrayBlocks(normalized);
        if (blocks.Count > 0)
        {
            var selected = maskMode
                ? blocks.FirstOrDefault(static x => x.IsMask) ?? blocks[0]
                : blocks.FirstOrDefault(static x => !x.IsMask) ?? blocks[0];
            return selected.Bytes;
        }

        normalized = ExtractBraceContent(normalized);
        return ParseByteTokens(normalized);
    }

    private static string ExtractBraceContent(string text)
    {
        var braceStart = text.IndexOf('{');
        var bracketStart = text.IndexOf('[');
        var useBrace = braceStart >= 0 && (bracketStart < 0 || braceStart < bracketStart);
        var start = useBrace ? braceStart : bracketStart;
        if (start >= 0)
        {
            var endChar = useBrace ? '}' : ']';
            var end = text.IndexOf(endChar, start + 1);
            if (end > start)
            {
                return text[(start + 1)..end];
            }

            return text[(start + 1)..];
        }

        return text;
    }

    private (string Open, string Close) GetDelimiters() =>
        _delimiterStyle == DelimiterStyle.SquareBrackets ? ("[", "]") : ("{", "}");

    private static List<ArrayBlock> ParseArrayBlocks(string text)
    {
        var blocks = new List<ArrayBlock>();
        var regex = new Regex(@"(?<name>[A-Za-z_][A-Za-z0-9_]*)\s*\[\s*(?<count>\d+)\s*\]\s*=\s*(?<open>[\{\[])(?<body>.*?)(?<close>[\}\]])", RegexOptions.Singleline);
        foreach (Match match in regex.Matches(text))
        {
            var open = match.Groups["open"].Value;
            var close = match.Groups["close"].Value;
            if ((open == "{" && close != "}") || (open == "[" && close != "]"))
            {
                continue;
            }

            var name = match.Groups["name"].Value;
            var expected = int.Parse(match.Groups["count"].Value);
            var bytes = ParseByteTokens(match.Groups["body"].Value);
            if (bytes.Count != expected)
            {
                throw new InvalidOperationException(
                    $"Array {name} declares {expected} bytes, but contains {bytes.Count} byte values.");
            }

            blocks.Add(new ArrayBlock(name, bytes, name.EndsWith("_MASK", StringComparison.OrdinalIgnoreCase)));
        }

        return blocks;
    }

    private static string GetPatternBaseName(string name) =>
        name.EndsWith("_MASK", StringComparison.OrdinalIgnoreCase)
            ? name[..^5]
            : name;

    private static List<byte> ParseByteTokens(string text)
    {
        var bytes = new List<byte>();
        foreach (Match match in Regex.Matches(text, @"(?<![A-Za-z0-9_])(?:\$[0-9A-Fa-f]{2}|0x[0-9A-Fa-f]{2}|\d{1,3})(?![A-Za-z0-9_])"))
        {
            var token = match.Value;
            byte value = token[0] switch
            {
                '$' => Convert.ToByte(token[1..], 16),
                '0' when token.StartsWith("0x", StringComparison.OrdinalIgnoreCase) => Convert.ToByte(token[2..], 16),
                _ => byte.Parse(token)
            };
            bytes.Add(value);
        }

        if (bytes.Count == 0)
        {
            throw new FormatException("No byte values were found. Paste data like { $00, $01, ... } or [ $00, $01, ... ].");
        }

        return bytes;
    }

    private static void ImportPatternBytes(PatternItem pattern, IReadOnlyList<byte> bytes, string colorModeKey)
    {
        var bytesPerRow = (pattern.Width + 7) / 8;
        var planeCount = GetPlaneCount(colorModeKey);
        var colorMask = GetColorMask(colorModeKey);
        var expectedCount = bytesPerRow * pattern.Height * planeCount;
        if (bytes.Count != expectedCount)
        {
            throw new InvalidOperationException(
                $"Byte count mismatch. Current pattern requires {expectedCount} bytes, but the pasted text contains {bytes.Count} bytes.");
        }

        pattern.ClearColors();

        var offset = 0;
        for (var plane = 0; plane < planeCount; plane++)
        {
            for (var y = 0; y < pattern.Height; y++)
            {
                for (var block = 0; block < bytesPerRow; block++)
                {
                    var value = bytes[offset++];
                    for (var bit = 0; bit < 8; bit++)
                    {
                        var x = (block * 8) + bit;
                        if (x >= pattern.Width)
                        {
                            continue;
                        }

                        if (((value >> bit) & 0x01) == 0)
                        {
                            continue;
                        }

                        var next = pattern.GetPixel(x, y) | (1 << plane);
                        pattern.SetPixel(x, y, next & colorMask);
                    }
                }
            }
        }
    }

    private static void ImportMaskBytes(PatternItem pattern, IReadOnlyList<byte> bytes)
    {
        var bytesPerRow = (pattern.Width + 7) / 8;
        var expectedCount = bytesPerRow * pattern.Height;
        if (bytes.Count != expectedCount)
        {
            throw new InvalidOperationException(
                $"Byte count mismatch. Current pattern mask requires {expectedCount} bytes, but the pasted text contains {bytes.Count} bytes.");
        }

        pattern.ClearMask();

        var offset = 0;
        for (var y = 0; y < pattern.Height; y++)
        {
            for (var block = 0; block < bytesPerRow; block++)
            {
                var value = bytes[offset++];
                for (var bit = 0; bit < 8; bit++)
                {
                    var x = (block * 8) + bit;
                    if (x >= pattern.Width)
                    {
                        continue;
                    }

                    pattern.SetMask(x, y, ((value >> bit) & 0x01) == 0);
                }
            }
        }
    }

    private void NormalizePatternsForColorMode(string colorModeKey)
    {
        var colorMask = GetColorMask(colorModeKey);
        foreach (var pattern in _patterns)
        {
            for (var y = 0; y < pattern.Height; y++)
            {
                for (var x = 0; x < pattern.Width; x++)
                {
                    pattern.SetPixel(x, y, pattern.GetPixel(x, y) & colorMask);
                }
            }
        }
    }

    private bool HasAnyColoredPixels()
    {
        foreach (var pattern in _patterns)
        {
            for (var y = 0; y < pattern.Height; y++)
            {
                for (var x = 0; x < pattern.Width; x++)
                {
                    if (pattern.GetPixel(x, y) != 0)
                    {
                        return true;
                    }
                }
            }
        }

        return false;
    }

    private static string SanitizePatternName(string name)
    {
        var builder = new StringBuilder();
        foreach (var ch in name.ToUpperInvariant())
        {
            builder.Append(char.IsLetterOrDigit(ch) ? ch : '_');
        }

        var sanitized = builder.ToString().Trim('_');
        if (string.IsNullOrWhiteSpace(sanitized))
        {
            sanitized = "PATTERN";
        }

        if (char.IsDigit(sanitized[0]))
        {
            sanitized = $"PATTERN_{sanitized}";
        }

        return sanitized;
    }

    private PatternSizePreset ResolvePatternSizeForImport(int colorByteCount, int? maskByteCount, PatternSizePreset fallbackPreset)
    {
        var planeCount = GetPlaneCount(CurrentColorMode.Key);
        var candidates = _sizePresets
            .Where(x => GetExpectedColorByteCount(x, planeCount) == colorByteCount)
            .Where(x => maskByteCount is null || GetExpectedMaskByteCount(x) == maskByteCount.Value)
            .ToList();

        if (candidates.Count == 0)
        {
            throw new InvalidOperationException(
                $"Could not determine pattern size from {colorByteCount} color bytes" +
                $"{(maskByteCount is null ? string.Empty : $" and {maskByteCount.Value} mask bytes")}.");
        }

        if (candidates.Any(x => x.Width == fallbackPreset.Width && x.Height == fallbackPreset.Height))
        {
            return candidates.First(x => x.Width == fallbackPreset.Width && x.Height == fallbackPreset.Height);
        }

        return candidates[0];
    }

    private static int GetExpectedColorByteCount(PatternSizePreset preset, int planeCount) =>
        planeCount * preset.Height * ((preset.Width + 7) / 8);

    private static int GetExpectedMaskByteCount(PatternSizePreset preset) =>
        preset.Height * ((preset.Width + 7) / 8);

    private string BuildNextPatternName(string sourceName)
    {
        var trimmed = sourceName.Trim();
        var match = Regex.Match(trimmed, @"^(.*?)(\d+)$");
        if (match.Success)
        {
            var prefix = match.Groups[1].Value;
            var digits = match.Groups[2].Value;
            var nextValue = int.Parse(digits) + 1;
            var candidate = $"{prefix}{nextValue.ToString($"D{digits.Length}")}";
            return EnsureUniquePatternName(candidate);
        }

        return EnsureUniquePatternName($"{trimmed}_002");
    }

    private string EnsureUniquePatternName(string baseName)
    {
        var candidate = baseName;
        var suffix = 2;
        while (_patterns.Any(x => string.Equals(x.Name, candidate, StringComparison.OrdinalIgnoreCase)))
        {
            candidate = $"{baseName}_{suffix:000}";
            suffix++;
        }

        return candidate;
    }

    private void CommitPatternNameEdit()
    {
        if (_updatingPatternName || _patterns.Count == 0 || lstPatterns.SelectedIndex < 0)
        {
            return;
        }

        var editedName = txtPatternName.Text.Trim();
        if (string.IsNullOrWhiteSpace(editedName))
        {
            RefreshPatternNameEditor();
            return;
        }

        if (string.Equals(CurrentPattern.Name, editedName, StringComparison.Ordinal))
        {
            return;
        }

        if (_patterns.Any(x => !ReferenceEquals(x, CurrentPattern) &&
                               string.Equals(x.Name, editedName, StringComparison.OrdinalIgnoreCase)))
        {
            MessageBox.Show(
                this,
                $"A pattern named '{editedName}' already exists.\r\nPlease choose a different name.",
                "Duplicate Pattern Name",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            RefreshPatternNameEditor();
            txtPatternName.SelectAll();
            txtPatternName.Focus();
            return;
        }

        CurrentPattern.Name = editedName;
        var selectedIndex = lstPatterns.SelectedIndex;
        RefreshPatternList(selectedIndex);
        RefreshPatternNameEditor();
        UpdateStatus($"Pattern renamed to {CurrentPattern.Name}.");
    }

    private Rectangle GetCanvasGridBounds()
    {
        if (_patterns.Count == 0)
        {
            return Rectangle.Empty;
        }

        var pattern = CurrentPattern;
        var maxCell = Math.Max(
            12,
            Math.Min(
                canvasPanel.ClientSize.Width / Math.Max(pattern.Width, 1),
                canvasPanel.ClientSize.Height / Math.Max(pattern.Height, 1)));
        var cell = Math.Min(maxCell, 28);
        var width = pattern.Width * cell;
        var height = pattern.Height * cell;
        var left = (canvasPanel.ClientSize.Width - width) / 2;
        var top = (canvasPanel.ClientSize.Height - height) / 2;
        return new Rectangle(left, top, width, height);
    }

    private int GetCellSize()
    {
        var bounds = GetCanvasGridBounds();
        return _patterns.Count == 0 ? 0 : bounds.Width / CurrentPattern.Width;
    }

    private Point? GetPatternPointFromCanvas(Point location)
    {
        if (_patterns.Count == 0)
        {
            return null;
        }

        var bounds = GetCanvasGridBounds();
        if (!bounds.Contains(location))
        {
            return null;
        }

        var cell = GetCellSize();
        if (cell <= 0)
        {
            return null;
        }

        var x = (location.X - bounds.Left) / cell;
        var y = (location.Y - bounds.Top) / cell;
        if (x < 0 || y < 0 || x >= CurrentPattern.Width || y >= CurrentPattern.Height)
        {
            return null;
        }

        return new Point(x, y);
    }

    private void ApplyToolAt(Point cellPoint, EditorTool? overrideTool = null)
    {
        var pattern = CurrentPattern;
        var tool = overrideTool ?? _currentTool;
        if (IsMaskEditMode)
        {
            var nextMask = overrideTool != EditorTool.Eraser;
            if (pattern.GetMask(cellPoint.X, cellPoint.Y) == nextMask)
            {
                return;
            }

            pattern.SetMask(cellPoint.X, cellPoint.Y, nextMask);
            RefreshViews();
            return;
        }

        if (tool == EditorTool.Picker)
        {
            var picked = pattern.GetPixel(cellPoint.X, cellPoint.Y);
            if (picked >= 0 && picked < _activePalette.Count)
            {
                _currentColorIndex = picked;
                cmbPaletteSlot.SelectedIndex = picked;
                RefreshPalette();
                SaveAppSettings();
                UpdateStatus($"Picked color {picked}.");
            }

            return;
        }

        var nextValue = tool == EditorTool.Eraser ? 0 : _currentColorIndex;
        if (pattern.GetPixel(cellPoint.X, cellPoint.Y) == nextValue)
        {
            return;
        }

        pattern.SetPixel(cellPoint.X, cellPoint.Y, nextValue);
        if (tool == EditorTool.Pen)
        {
            pattern.SetMask(cellPoint.X, cellPoint.Y, true);
        }
        RefreshViews();
    }

    private void DrawLine(Point start, Point end, bool erase)
    {
        var x0 = start.X;
        var y0 = start.Y;
        var x1 = end.X;
        var y1 = end.Y;
        var dx = Math.Abs(x1 - x0);
        var sx = x0 < x1 ? 1 : -1;
        var dy = -Math.Abs(y1 - y0);
        var sy = y0 < y1 ? 1 : -1;
        var err = dx + dy;

        while (true)
        {
            ApplyToolAt(new Point(x0, y0), erase ? EditorTool.Eraser : EditorTool.Pen);
            if (x0 == x1 && y0 == y1)
            {
                break;
            }

            var e2 = 2 * err;
            if (e2 >= dy)
            {
                err += dy;
                x0 += sx;
            }

            if (e2 <= dx)
            {
                err += dx;
                y0 += sy;
            }
        }
    }

    private void FloodFill(Point start, bool erase)
    {
        var pattern = CurrentPattern;
        if (IsMaskEditMode)
        {
            var replacement = !erase;
            var target = pattern.GetMask(start.X, start.Y);
            if (target == replacement)
            {
                return;
            }

            var queue = new Queue<Point>();
            queue.Enqueue(start);
            while (queue.Count > 0)
            {
                var point = queue.Dequeue();
                if (point.X < 0 || point.Y < 0 || point.X >= pattern.Width || point.Y >= pattern.Height)
                {
                    continue;
                }

                if (pattern.GetMask(point.X, point.Y) != target)
                {
                    continue;
                }

                pattern.SetMask(point.X, point.Y, replacement);
                queue.Enqueue(new Point(point.X - 1, point.Y));
                queue.Enqueue(new Point(point.X + 1, point.Y));
                queue.Enqueue(new Point(point.X, point.Y - 1));
                queue.Enqueue(new Point(point.X, point.Y + 1));
            }

            RefreshViews();
            return;
        }

        var targetColor = pattern.GetPixel(start.X, start.Y);
        var replacementColor = erase ? 0 : _currentColorIndex;
        if (targetColor == replacementColor)
        {
            return;
        }

        var fillMaskOn = !erase;
        var colorQueue = new Queue<Point>();
        colorQueue.Enqueue(start);
        while (colorQueue.Count > 0)
        {
            var point = colorQueue.Dequeue();
            if (point.X < 0 || point.Y < 0 || point.X >= pattern.Width || point.Y >= pattern.Height)
            {
                continue;
            }

            if (pattern.GetPixel(point.X, point.Y) != targetColor)
            {
                continue;
            }

            pattern.SetPixel(point.X, point.Y, replacementColor);
            if (fillMaskOn)
            {
                pattern.SetMask(point.X, point.Y, true);
            }

            colorQueue.Enqueue(new Point(point.X - 1, point.Y));
            colorQueue.Enqueue(new Point(point.X + 1, point.Y));
            colorQueue.Enqueue(new Point(point.X, point.Y - 1));
            colorQueue.Enqueue(new Point(point.X, point.Y + 1));
        }

        RefreshViews();
    }

    private void ScrollCurrentPattern(int deltaX, int deltaY)
    {
        if (_patterns.Count == 0)
        {
            return;
        }

        var current = CurrentPattern;
        var shifted = new PatternItem(current.Name, current.Width, current.Height);
        for (var y = 0; y < current.Height; y++)
        {
            for (var x = 0; x < current.Width; x++)
            {
                var sourceX = (x - deltaX + current.Width) % current.Width;
                var sourceY = (y - deltaY + current.Height) % current.Height;
                shifted.SetPixel(x, y, current.GetPixel(sourceX, sourceY));
                shifted.SetMask(x, y, current.GetMask(sourceX, sourceY));
            }
        }

        ReplaceCurrentPattern(shifted);
    }

    private void ReplaceColorInCurrentPattern(int fromColor, int toColor)
    {
        if (_patterns.Count == 0 || fromColor == toColor)
        {
            return;
        }

        var pattern = CurrentPattern;
        var replaced = 0;
        for (var y = 0; y < pattern.Height; y++)
        {
            for (var x = 0; x < pattern.Width; x++)
            {
                if (pattern.GetPixel(x, y) != fromColor)
                {
                    continue;
                }

                pattern.SetPixel(x, y, toColor);
                replaced++;
            }
        }

        if (replaced > 0)
        {
            RefreshViews();
        }

        UpdateStatus(replaced > 0
            ? $"Replaced color {fromColor} with {toColor} ({replaced} pixels)."
            : $"Color {fromColor} was not used in the current pattern.");
    }

    private bool TryPromptReplaceColor(out int fromColor, out int toColor)
    {
        using var dialog = new ReplaceColorDialog(_activePalette.Count, _currentColorIndex);
        if (dialog.ShowDialog(this) == DialogResult.OK)
        {
            fromColor = dialog.FromColor;
            toColor = dialog.ToColor;
            return true;
        }

        fromColor = 0;
        toColor = 0;
        return false;
    }

    private void ImportImageToCurrentPattern()
    {
        using var dialog = new OpenFileDialog
        {
            Filter = "Images|*.png;*.jpg;*.jpeg;*.bmp|All files|*.*",
            Title = "Import Image"
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        var pattern = CurrentPattern;
        using var original = new Bitmap(dialog.FileName);
        using var scaled = new Bitmap(pattern.Width, pattern.Height, PixelFormat.Format32bppArgb);
        using (var graphics = Graphics.FromImage(scaled))
        {
            graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
            graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
            graphics.Clear(Color.Black);
            graphics.DrawImage(original, new Rectangle(0, 0, pattern.Width, pattern.Height));
        }

        for (var y = 0; y < pattern.Height; y++)
        {
            for (var x = 0; x < pattern.Width; x++)
            {
                pattern.SetPixel(x, y, FindNearestPaletteIndex(scaled.GetPixel(x, y)));
                pattern.SetMask(x, y, true);
            }
        }

        RefreshViews();
        UpdateStatus($"Imported image: {Path.GetFileName(dialog.FileName)}");
    }

    private int FindNearestPaletteIndex(Color source)
    {
        var bestIndex = 0;
        var bestDistance = double.MaxValue;
        for (var i = 0; i < _activePalette.Count; i++)
        {
            var color = _activePalette[i];
            var dr = source.R - color.R;
            var dg = source.G - color.G;
            var db = source.B - color.B;
            var distance = dr * dr + dg * dg + db * db;
            if (distance < bestDistance)
            {
                bestDistance = distance;
                bestIndex = i;
            }
        }

        return bestIndex;
    }

    private void ResizeCurrentPattern(PatternSizePreset newSize)
    {
        if (_patterns.Count == 0)
        {
            return;
        }

        var current = CurrentPattern;
        if (current.Width == newSize.Width && current.Height == newSize.Height)
        {
            return;
        }

        var resized = new PatternItem(current.Name, newSize.Width, newSize.Height);
        for (var y = 0; y < newSize.Height; y++)
        {
            for (var x = 0; x < newSize.Width; x++)
            {
                var sourceX = x * current.Width / newSize.Width;
                var sourceY = y * current.Height / newSize.Height;
                resized.SetPixel(x, y, current.GetPixel(sourceX, sourceY));
                resized.SetMask(x, y, current.GetMask(sourceX, sourceY));
            }
        }

        ReplaceCurrentPattern(resized);
        UpdateStatus($"Resized pattern to {newSize.Name}.");
    }

    private void ReplaceCurrentPattern(PatternItem replacement)
    {
        var index = lstPatterns.SelectedIndex;
        _patterns[index] = replacement;
        RefreshPatternList(index);
        SyncPatternSizeSelection();
        RefreshViews();
    }

    private void SyncPatternSizeSelection()
    {
        if (_patterns.Count == 0)
        {
            return;
        }

        var pattern = CurrentPattern;
        var preset = _sizePresets.FirstOrDefault(p => p.Width == pattern.Width && p.Height == pattern.Height);
        if (preset != null && !Equals(cmbPatternSize.SelectedItem, preset))
        {
            cmbPatternSize.SelectedItem = preset;
        }
    }

    private void SelectTool(EditorTool tool)
    {
        _currentTool = tool;
        btnPen.FlatStyle = tool == EditorTool.Pen ? FlatStyle.Popup : FlatStyle.Standard;
        btnEraser.FlatStyle = tool == EditorTool.Eraser ? FlatStyle.Popup : FlatStyle.Standard;
        btnLine.FlatStyle = tool == EditorTool.Line ? FlatStyle.Popup : FlatStyle.Standard;
        btnFill.FlatStyle = tool == EditorTool.Fill ? FlatStyle.Popup : FlatStyle.Standard;
        btnPicker.FlatStyle = tool == EditorTool.Picker ? FlatStyle.Popup : FlatStyle.Standard;
        var target = CurrentEditLayer.Key == "mask" ? "mask" : "color";
        var label = tool switch
        {
            EditorTool.Pen => "Pen",
            EditorTool.Eraser => "Eraser",
            EditorTool.Line => "Line",
            EditorTool.Fill => "Fill",
            EditorTool.Picker => "Picker",
            _ => "Tool"
        };
        UpdateStatus($"{label} selected for {target}.");
    }

    private void UpdateStatus(string text)
    {
        statusLabel.Text = text;
    }

    private void ClearCurrentPattern()
    {
        if (CurrentEditLayer.Key == "mask")
        {
            CurrentPattern.ClearMask();
            UpdateStatus("Mask cleared.");
        }
        else
        {
            CurrentPattern.ClearColors();
            UpdateStatus("Pattern colors cleared.");
        }

        RefreshViews();
    }

    private void RotateCurrentPattern(int quarterTurnsClockwise)
    {
        var normalized = ((quarterTurnsClockwise % 4) + 4) % 4;
        if (normalized == 0)
        {
            return;
        }

        var current = CurrentPattern;
        PatternItem rotated = normalized switch
        {
            1 => new PatternItem(current.Name, current.Height, current.Width),
            2 => new PatternItem(current.Name, current.Width, current.Height),
            3 => new PatternItem(current.Name, current.Height, current.Width),
            _ => new PatternItem(current.Name, current.Width, current.Height)
        };

        for (var y = 0; y < current.Height; y++)
        {
            for (var x = 0; x < current.Width; x++)
            {
                var value = current.GetPixel(x, y);
                var mask = current.GetMask(x, y);
                switch (normalized)
                {
                    case 1:
                        rotated.SetPixel(current.Height - 1 - y, x, value);
                        rotated.SetMask(current.Height - 1 - y, x, mask);
                        break;
                    case 2:
                        rotated.SetPixel(current.Width - 1 - x, current.Height - 1 - y, value);
                        rotated.SetMask(current.Width - 1 - x, current.Height - 1 - y, mask);
                        break;
                    case 3:
                        rotated.SetPixel(y, current.Width - 1 - x, value);
                        rotated.SetMask(y, current.Width - 1 - x, mask);
                        break;
                }
            }
        }

        ReplaceCurrentPattern(rotated);
        UpdateStatus($"Pattern rotated {quarterTurnsClockwise * 90} degrees.");
    }

    private void MirrorLeftToRight()
    {
        if (MessageBox.Show(
                this,
                "Mirror left half to right? This cannot be undone yet.",
                "Confirm Mirror",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) != DialogResult.Yes)
        {
            return;
        }

        var pattern = CurrentPattern;
        for (var y = 0; y < pattern.Height; y++)
        {
            for (var x = 0; x < pattern.Width / 2; x++)
            {
                pattern.SetPixel(pattern.Width - 1 - x, y, pattern.GetPixel(x, y));
                pattern.SetMask(pattern.Width - 1 - x, y, pattern.GetMask(x, y));
            }
        }

        RefreshViews();
        UpdateStatus("Mirrored left half to right.");
    }

    private void MirrorTopToBottom()
    {
        if (MessageBox.Show(
                this,
                "Mirror top half to bottom? This cannot be undone yet.",
                "Confirm Mirror",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) != DialogResult.Yes)
        {
            return;
        }

        var pattern = CurrentPattern;
        for (var y = 0; y < pattern.Height / 2; y++)
        {
            for (var x = 0; x < pattern.Width; x++)
            {
                pattern.SetPixel(x, pattern.Height - 1 - y, pattern.GetPixel(x, y));
                pattern.SetMask(x, pattern.Height - 1 - y, pattern.GetMask(x, y));
            }
        }

        RefreshViews();
        UpdateStatus("Mirrored top half to bottom.");
    }

    private void SaveJsonDocument()
    {
        using var dialog = new SaveFileDialog
        {
            Filter = "Pattern Set JSON|*.json|All files|*.*",
            Title = "Save Pattern Set",
            FileName = _currentJsonPath is null ? "pattern-set.json" : Path.GetFileName(_currentJsonPath)
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        var document = new PatternSetDocumentDto
        {
            Machine = CurrentMachine.Key,
            ColorMode = CurrentColorMode.Key,
            EditLayer = CurrentEditLayer.Key,
            MaskEnabled = _maskEnabled,
            DelimiterStyle = _delimiterStyle == DelimiterStyle.SquareBrackets ? "square" : "curly",
            PreviewZoom = _previewZoom,
            Palette4096 = _palette4096.Select(x => new PaletteEntryDto { R = x.R4, G = x.G4, B = x.B4 }).ToList(),
            Patterns = _patterns.Select(pattern => new PatternItemDto
            {
                Name = pattern.Name,
                Width = pattern.Width,
                Height = pattern.Height,
                Pixels = pattern.ToFlatArray().ToList(),
                Mask = pattern.ToFlatMaskArray().ToList()
            }).ToList()
        };

        var json = JsonSerializer.Serialize(document, new JsonSerializerOptions
        {
            WriteIndented = true
        });
        File.WriteAllText(dialog.FileName, json, Encoding.UTF8);
        _currentJsonPath = dialog.FileName;
        UpdateStatus($"Saved JSON: {Path.GetFileName(dialog.FileName)}");
    }

    private void LoadJsonDocument()
    {
        using var dialog = new OpenFileDialog
        {
            Filter = "Pattern Set JSON|*.json|All files|*.*",
            Title = "Open Pattern Set"
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        var json = File.ReadAllText(dialog.FileName, Encoding.UTF8);
        var document = JsonSerializer.Deserialize<PatternSetDocumentDto>(json);
        if (document is null)
        {
            MessageBox.Show(this, "Could not load JSON document.", "Open JSON", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        var machine = _machines.FirstOrDefault(x => x.Key == document.Machine) ?? _machines[0];
        var colorMode = _colorModes.FirstOrDefault(x => x.Key == document.ColorMode) ?? _colorModes[0];
        var editLayer = _editLayers.FirstOrDefault(x => x.Key == document.EditLayer) ?? _editLayers[0];
        var maskEnabled = document.MaskEnabled ?? true;
        _delimiterStyle = string.Equals(document.DelimiterStyle, "square", StringComparison.OrdinalIgnoreCase)
            ? DelimiterStyle.SquareBrackets
            : DelimiterStyle.CurlyBraces;
        RefreshDelimiterMenuChecks();

        cmbMachine.SelectedItem = machine;
        cmbColorMode.SelectedItem = colorMode;
        chkUseMask.Checked = maskEnabled;
        cmbEditLayer.SelectedItem = editLayer;

        _patterns.Clear();
        foreach (var patternDto in document.Patterns)
        {
            if (patternDto.Width <= 0 || patternDto.Height <= 0)
            {
                continue;
            }

            var pattern = new PatternItem(patternDto.Name, patternDto.Width, patternDto.Height);
            pattern.LoadFromFlatArray(patternDto.Pixels.ToArray());
            pattern.LoadMaskFromFlatArray(patternDto.Mask.ToArray());
            _patterns.Add(pattern);
        }

        if (_patterns.Count == 0)
        {
            AddPattern("PATTERN_001", _sizePresets[0]);
        }

        if (document.Palette4096.Count == 16)
        {
            _palette4096.Clear();
            _palette4096.AddRange(document.Palette4096.Select(x => new PaletteEntry4096(x.R, x.G, x.B)));
        }
        else
        {
            InitializePalette4096();
        }

        var previewZoomValue = $"{document.PreviewZoom}x";
        cmbPreviewZoom.SelectedItem = cmbPreviewZoom.Items.Contains(previewZoomValue) ? previewZoomValue : "8x";

        RefreshPatternList(0);
        cmbPaletteSlot.SelectedIndex = 0;
        RefreshPalette();
        RefreshExportText();
        _lastColorModeKey = CurrentColorMode.Key;
        _currentJsonPath = dialog.FileName;
        UpdateStatus($"Loaded JSON: {Path.GetFileName(dialog.FileName)}");
    }

    private void SaveTextExport(bool exportAllPatterns, bool splitInto8x8Tiles = false)
    {
        using var dialog = new SaveFileDialog
        {
            Filter = "Text File|*.txt|Header File|*.h|All files|*.*",
            Title = splitInto8x8Tiles
                ? (exportAllPatterns ? "Export All Patterns as 8x8 Tile Text" : "Export Active Pattern as 8x8 Tile Text")
                : (exportAllPatterns ? "Export All Patterns as Text" : "Export Active Pattern as Text"),
            FileName = splitInto8x8Tiles
                ? (exportAllPatterns ? "pattern-export-all-tiles.txt" : "pattern-export-active-tiles.txt")
                : (exportAllPatterns ? "pattern-export-all.txt" : "pattern-export-active.txt")
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        var exportText = BuildTextExport(exportAllPatterns, splitInto8x8Tiles);
        File.WriteAllText(dialog.FileName, exportText, Encoding.UTF8);
        var scope = exportAllPatterns ? "all patterns" : "active pattern";
        var mode = splitInto8x8Tiles ? " as 8x8 tiles" : string.Empty;
        UpdateStatus($"Exported {scope}{mode}: {Path.GetFileName(dialog.FileName)}");
    }

    private void CreateNewPatternSet()
    {
        if (_patterns.Count > 0)
        {
            var result = MessageBox.Show(
                this,
                "Create a new pattern set?\r\nUnsaved changes will be lost.",
                "New Pattern Set",
                MessageBoxButtons.OKCancel,
                MessageBoxIcon.Question);
            if (result != DialogResult.OK)
            {
                return;
            }
        }

        _patterns.Clear();
        _currentJsonPath = null;

        InitializePalette4096();
        cmbPaletteSlot.SelectedIndex = 0;
        _currentColorIndex = 1;

        var sizePreset = (PatternSizePreset)cmbPatternSize.SelectedItem!;
        AddPattern("PATTERN_001", sizePreset);
        RefreshPalette();
        RefreshPatternNameEditor();
        RefreshExportText();
        RefreshViews();
        _lastColorModeKey = CurrentColorMode.Key;
        SaveAppSettings();
        UpdateStatus("Created a new pattern set.");
    }

    private void SaveAppSettings()
    {
        if (_appSettingsUpdating)
        {
            return;
        }

        try
        {
            var directory = Path.GetDirectoryName(_appSettingsPath);
            if (!string.IsNullOrWhiteSpace(directory))
            {
                Directory.CreateDirectory(directory);
            }

            var settings = new AppSettingsDto
            {
                Machine = CurrentMachine.Key,
                PatternSize = cmbPatternSize.SelectedItem is PatternSizePreset sizePreset ? sizePreset.Name : "8x8",
                ColorMode = CurrentColorMode.Key,
                EditLayer = CurrentEditLayer.Key,
                MaskEnabled = _maskEnabled,
                DelimiterStyle = _delimiterStyle == DelimiterStyle.SquareBrackets ? "square" : "curly",
                PreviewZoom = _previewZoom,
                CurrentColorIndex = _currentColorIndex,
                PaletteSlotIndex = cmbPaletteSlot.SelectedIndex
            };

            var json = JsonSerializer.Serialize(settings, new JsonSerializerOptions
            {
                WriteIndented = true
            });
            File.WriteAllText(_appSettingsPath, json, Encoding.UTF8);
        }
        catch
        {
            // Keep the editor usable even if local settings cannot be written.
        }
    }

    private void LoadAppSettings()
    {
        if (!File.Exists(_appSettingsPath))
        {
            return;
        }

        try
        {
            var json = File.ReadAllText(_appSettingsPath, Encoding.UTF8);
            var settings = JsonSerializer.Deserialize<AppSettingsDto>(json);
            if (settings is null)
            {
                return;
            }

            _appSettingsUpdating = true;

            var machine = _machines.FirstOrDefault(x => x.Key == settings.Machine) ?? _machines[0];
            cmbMachine.SelectedItem = machine;

            if (_sizePresets.FirstOrDefault(x => x.Name == settings.PatternSize) is { } sizePreset &&
                !Equals(cmbPatternSize.SelectedItem, sizePreset))
            {
                cmbPatternSize.SelectedItem = sizePreset;
            }

            var supportedColorModes = _colorModes
                .Where(x => machine.SupportedColorModes.Contains(x.Key))
                .ToList();
            var colorMode = supportedColorModes.FirstOrDefault(x => x.Key == settings.ColorMode) ?? supportedColorModes[0];
            cmbColorMode.SelectedItem = colorMode;

            chkUseMask.Checked = settings.MaskEnabled ?? true;

            var editLayer = _editLayers.FirstOrDefault(x => x.Key == settings.EditLayer) ?? _editLayers[0];
            cmbEditLayer.SelectedItem = _maskEnabled ? editLayer : _editLayers[0];

            _delimiterStyle = string.Equals(settings.DelimiterStyle, "square", StringComparison.OrdinalIgnoreCase)
                ? DelimiterStyle.SquareBrackets
                : DelimiterStyle.CurlyBraces;
            RefreshDelimiterMenuChecks();

            var previewZoomText = $"{settings.PreviewZoom}x";
            cmbPreviewZoom.SelectedItem = cmbPreviewZoom.Items.Contains(previewZoomText) ? previewZoomText : "8x";

            var paletteCount = Math.Max(1, _activePalette.Count);
            _currentColorIndex = Math.Clamp(settings.CurrentColorIndex, 0, paletteCount - 1);

            var paletteSlotIndex = Math.Clamp(settings.PaletteSlotIndex, 0, Math.Max(0, cmbPaletteSlot.Items.Count - 1));
            cmbPaletteSlot.SelectedIndex = paletteSlotIndex;

            RefreshPalette();
            RefreshExportAvailability();
            RefreshMaskAvailabilityUi(updateStatus: false);
            RefreshExportText();
            RefreshViews();
            _lastColorModeKey = CurrentColorMode.Key;
            UpdateStatus("Loaded application settings.");
        }
        catch
        {
            // Ignore malformed local settings and keep defaults.
        }
        finally
        {
            _appSettingsUpdating = false;
        }
    }

    private void ExportActivePatternPng()
    {
        if (_patterns.Count == 0)
        {
            return;
        }

        using var dialog = new SaveFileDialog
        {
            Filter = "PNG Image|*.png|All files|*.*",
            Title = "Export Active Pattern as PNG",
            FileName = $"{SanitizePatternName(CurrentPattern.Name)}.png"
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        using var bitmap = RenderPatternBitmap(CurrentPattern);
        bitmap.Save(dialog.FileName, ImageFormat.Png);
        UpdateStatus($"Exported PNG: {Path.GetFileName(dialog.FileName)}");
    }

    private Bitmap RenderPatternBitmap(PatternItem pattern)
    {
        var bitmap = new Bitmap(pattern.Width, pattern.Height, PixelFormat.Format32bppArgb);
        for (var y = 0; y < pattern.Height; y++)
        {
            for (var x = 0; x < pattern.Width; x++)
            {
                var color = _activePalette[pattern.GetPixel(x, y)];
                var alpha = !_maskEnabled || pattern.GetMask(x, y) ? 255 : 0;
                bitmap.SetPixel(x, y, Color.FromArgb(alpha, color.R, color.G, color.B));
            }
        }

        return bitmap;
    }

    private void ImportTextFromFile(bool importAllPatterns)
    {
        using var dialog = new OpenFileDialog
        {
            Filter = "Text File|*.txt;*.h;*.inc|All files|*.*",
            Title = importAllPatterns ? "Import All Patterns from Text" : "Import Active Pattern from Text"
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        var text = File.ReadAllText(dialog.FileName, Encoding.UTF8);
        txtExport.Text = text;

        try
        {
            if (importAllPatterns)
            {
                ApplyTextToAllPatterns(text);
            }
            else
            {
                ApplyTextToCurrentPattern();
            }
        }
        catch (Exception ex) when (ex is InvalidOperationException or FormatException)
        {
            MessageBox.Show(this, ex.Message, "Import Text", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void cmbMachine_SelectedIndexChanged(object? sender, EventArgs e)
    {
        RefreshColorModesForCurrentMachine();
        RefreshExportAvailability();
        RefreshPalette();
        RefreshExportText();
        SaveAppSettings();
        UpdateStatus($"Machine: {CurrentMachine.Label}");
    }

    private void cmbPatternSize_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (_patterns.Count == 0)
        {
            return;
        }

        if (cmbPatternSize.SelectedItem is PatternSizePreset sizePreset)
        {
            ResizeCurrentPattern(sizePreset);
        }

        SaveAppSettings();
    }

    private void cmbColorMode_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (_lastColorModeKey is not null && _lastColorModeKey != CurrentColorMode.Key && HasAnyColoredPixels())
        {
            var result = MessageBox.Show(
                this,
                "Change color mode for existing patterns?\r\nColor data may be adjusted to fit the selected mode.",
                "Change Color Mode",
                MessageBoxButtons.OKCancel,
                MessageBoxIcon.Question);
            if (result != DialogResult.OK)
            {
                cmbColorMode.SelectedItem = _colorModes.First(x => x.Key == _lastColorModeKey);
                return;
            }
        }

        NormalizePatternsForColorMode(CurrentColorMode.Key);
        _lastColorModeKey = CurrentColorMode.Key;
        RefreshPalette();
        SaveAppSettings();
        UpdateStatus($"Color mode: {cmbColorMode.Text}");
    }

    private void cmbEditLayer_SelectedIndexChanged(object? sender, EventArgs e)
    {
        RefreshEditLayerUi();
        RefreshPaletteEditorControls();
        RefreshViews();
        SaveAppSettings();
        UpdateStatus(IsMaskEditMode
            ? "Mask layer selected. Left click = ON, right click = OFF."
            : "Color layer selected.");
    }

    private void chkUseMask_CheckedChanged(object? sender, EventArgs e)
    {
        RefreshMaskAvailabilityUi();
        RefreshExportText();
        SaveAppSettings();
    }

    private void cmbPreviewZoom_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (cmbPreviewZoom.SelectedItem is string text && text.EndsWith("x") && int.TryParse(text[..^1], out var zoom))
        {
            _previewZoom = zoom;
            grpPreview.Text = $"Preview ({_previewZoom}x)";
            previewPanel.Invalidate();
            SaveAppSettings();
            UpdateStatus($"Preview zoom: {_previewZoom}x");
        }
    }

    private void cmbPaletteSlot_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (CurrentColorMode.Key != "4096-16")
        {
            return;
        }

        if (cmbPaletteSlot.SelectedIndex >= 0)
        {
            _currentColorIndex = cmbPaletteSlot.SelectedIndex;
            RefreshPalette();
        }

        SaveAppSettings();
    }

    private void nudPalRgb_ValueChanged(object? sender, EventArgs e)
    {
        if (_paletteEditorUpdating || CurrentColorMode.Key != "4096-16" || cmbPaletteSlot.SelectedIndex < 0)
        {
            return;
        }

        var slot = cmbPaletteSlot.SelectedIndex;
        var entry = new PaletteEntry4096(
            (int)nudPalR.Value,
            (int)nudPalG.Value,
            (int)nudPalB.Value);
        _palette4096[slot] = entry;
        pnlSelectedColor.BackColor = entry.ToColor();
        RefreshPalette();
        SaveAppSettings();
        UpdateStatus($"Updated palette slot {slot}.");
    }

    private void lstPatterns_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (lstPatterns.SelectedIndex < 0 || lstPatterns.SelectedIndex >= _patterns.Count)
        {
            return;
        }

        SyncPatternSizeSelection();
        RefreshPatternNameEditor();
        RefreshViews();
        UpdateStatus($"Selected: {CurrentPattern.Name}");
    }

    private void btnAddPattern_Click(object? sender, EventArgs e)
    {
        var sizePreset = (PatternSizePreset)cmbPatternSize.SelectedItem!;
        AddPattern($"PATTERN_{_patterns.Count + 1:000}", sizePreset);
        UpdateStatus("Pattern added.");
    }

    private void btnDuplicatePattern_Click(object? sender, EventArgs e)
    {
        if (_patterns.Count == 0)
        {
            return;
        }

        var clone = CurrentPattern.Clone(BuildNextPatternName(CurrentPattern.Name));
        _patterns.Add(clone);
        RefreshPatternList(_patterns.Count - 1);
        UpdateStatus("Pattern duplicated.");
    }

    private void btnDeletePattern_Click(object? sender, EventArgs e)
    {
        if (_patterns.Count <= 1 || lstPatterns.SelectedIndex < 0)
        {
            return;
        }

        var removeIndex = lstPatterns.SelectedIndex;
        _patterns.RemoveAt(removeIndex);
        RefreshPatternList(Math.Max(0, removeIndex - 1));
        RefreshViews();
        UpdateStatus("Pattern deleted.");
    }

    private void btnImportImage_Click(object? sender, EventArgs e)
    {
        ImportImageToCurrentPattern();
    }

    private void newToolStripMenuItem_Click(object? sender, EventArgs e)
    {
        CreateNewPatternSet();
    }

    private void replaceColorToolStripMenuItem_Click(object? sender, EventArgs e)
    {
        if (_patterns.Count == 0)
        {
            return;
        }

        if (TryPromptReplaceColor(out var fromColor, out var toColor))
        {
            ReplaceColorInCurrentPattern(fromColor, toColor);
        }
    }

    private void scrollLeftToolStripMenuItem_Click(object? sender, EventArgs e)
    {
        ScrollCurrentPattern(-1, 0);
        UpdateStatus("Pattern scrolled left.");
    }

    private void scrollRightToolStripMenuItem_Click(object? sender, EventArgs e)
    {
        ScrollCurrentPattern(1, 0);
        UpdateStatus("Pattern scrolled right.");
    }

    private void scrollUpToolStripMenuItem_Click(object? sender, EventArgs e)
    {
        ScrollCurrentPattern(0, -1);
        UpdateStatus("Pattern scrolled up.");
    }

    private void scrollDownToolStripMenuItem_Click(object? sender, EventArgs e)
    {
        ScrollCurrentPattern(0, 1);
        UpdateStatus("Pattern scrolled down.");
    }

    private void importActivePatternTextToolStripMenuItem_Click(object? sender, EventArgs e)
    {
        ImportTextFromFile(false);
    }

    private void importAllPatternsTextToolStripMenuItem_Click(object? sender, EventArgs e)
    {
        ImportTextFromFile(true);
    }

    private void btnLoadJson_Click(object? sender, EventArgs e)
    {
        LoadJsonDocument();
    }

    private void btnSaveJson_Click(object? sender, EventArgs e)
    {
        SaveJsonDocument();
    }

    private void btnSaveText_Click(object? sender, EventArgs e)
    {
        SaveTextExport(false);
    }

    private void exportActivePatternTextToolStripMenuItem_Click(object? sender, EventArgs e)
    {
        SaveTextExport(false);
    }

    private void exportActivePatternPngToolStripMenuItem_Click(object? sender, EventArgs e)
    {
        ExportActivePatternPng();
    }

    private void exportActivePatternTilesTextToolStripMenuItem_Click(object? sender, EventArgs e)
    {
        SaveTextExport(false, true);
    }

    private void exportAllPatternsTilesTextToolStripMenuItem_Click(object? sender, EventArgs e)
    {
        SaveTextExport(true, true);
    }

    private void exportAllPatternsTextToolStripMenuItem_Click(object? sender, EventArgs e)
    {
        SaveTextExport(true);
    }

    private void btnCopyExport_Click(object? sender, EventArgs e)
    {
        if (!string.IsNullOrWhiteSpace(txtExport.Text))
        {
            Clipboard.SetText(txtExport.Text);
            UpdateStatus("Export text copied.");
        }
    }

    private void btnRefreshExport_Click(object? sender, EventArgs e)
    {
        RefreshExportText();
        UpdateStatus("Export text refreshed.");
    }

    private void btnApplyText_Click(object? sender, EventArgs e)
    {
        ApplyTextToCurrentPattern();
    }

    private void txtPatternName_Leave(object? sender, EventArgs e)
    {
        CommitPatternNameEdit();
    }

    private void txtPatternName_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode != Keys.Enter)
        {
            return;
        }

        CommitPatternNameEdit();
        e.Handled = true;
        e.SuppressKeyPress = true;
    }

    private void btnPen_Click(object? sender, EventArgs e)
    {
        SelectTool(EditorTool.Pen);
    }

    private void btnEraser_Click(object? sender, EventArgs e)
    {
        SelectTool(EditorTool.Eraser);
    }

    private void btnClear_Click(object? sender, EventArgs e)
    {
        ClearCurrentPattern();
    }

    private void btnRotateRight90_Click(object? sender, EventArgs e)
    {
        RotateCurrentPattern(1);
    }

    private void btnRotateLeft90_Click(object? sender, EventArgs e)
    {
        RotateCurrentPattern(3);
    }

    private void btnMirrorLeftRight_Click(object? sender, EventArgs e)
    {
        MirrorLeftToRight();
    }

    private void btnMirrorTopBottom_Click(object? sender, EventArgs e)
    {
        MirrorTopToBottom();
    }

    private void btnLine_Click(object? sender, EventArgs e)
    {
        SelectTool(EditorTool.Line);
    }

    private void btnFill_Click(object? sender, EventArgs e)
    {
        SelectTool(EditorTool.Fill);
    }

    private void btnPicker_Click(object? sender, EventArgs e)
    {
        SelectTool(EditorTool.Picker);
    }

    private void aboutToolStripMenuItem_Click(object? sender, EventArgs e)
    {
        var version =
            Assembly.GetExecutingAssembly().GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion
            ?? Application.ProductVersion;
        MessageBox.Show(
            this,
            $"RetroPcPatternEditor {version}\r\n\r\nMZ-2500 系向けパターンエディタ",
            "About RetroPcPatternEditor",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);
    }

    private void delimiterCurlyToolStripMenuItem_Click(object? sender, EventArgs e)
    {
        _delimiterStyle = DelimiterStyle.CurlyBraces;
        RefreshDelimiterMenuChecks();
        RefreshExportText();
        SaveAppSettings();
        UpdateStatus("Delimiter style: { }");
    }

    private void delimiterSquareToolStripMenuItem_Click(object? sender, EventArgs e)
    {
        _delimiterStyle = DelimiterStyle.SquareBrackets;
        RefreshDelimiterMenuChecks();
        RefreshExportText();
        SaveAppSettings();
        UpdateStatus("Delimiter style: [ ]");
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        SaveAppSettings();
        base.OnFormClosing(e);
    }

    private void RefreshDelimiterMenuChecks()
    {
        delimiterCurlyToolStripMenuItem.Checked = _delimiterStyle == DelimiterStyle.CurlyBraces;
        delimiterSquareToolStripMenuItem.Checked = _delimiterStyle == DelimiterStyle.SquareBrackets;
    }

    private void RefreshColorModesForCurrentMachine()
    {
        var previousKey = cmbColorMode.SelectedItem is ColorModeItem selected
            ? selected.Key
            : _lastColorModeKey ?? _colorModes[0].Key;
        var supported = _colorModes
            .Where(x => CurrentMachine.SupportedColorModes.Contains(x.Key))
            .ToList();
        cmbColorMode.DataSource = supported;
        cmbColorMode.SelectedItem = supported.FirstOrDefault(x => x.Key == previousKey) ?? supported[0];
    }

    private void RefreshExportAvailability()
    {
        var mzMode = !IsX1Machine;
        importActivePatternTextToolStripMenuItem.Enabled = true;
        importAllPatternsTextToolStripMenuItem.Enabled = true;
        exportActivePatternPngToolStripMenuItem.Enabled = mzMode;
        exportActivePatternTextToolStripMenuItem.Enabled = mzMode;
        exportAllPatternsTextToolStripMenuItem.Enabled = mzMode;
        exportActivePatternTilesTextToolStripMenuItem.Text = IsX1Machine
            ? "Active Pattern 8x8 PCG Text..."
            : "Active Pattern 8x8 Tiles...";
        exportAllPatternsTilesTextToolStripMenuItem.Text = IsX1Machine
            ? "All Patterns 8x8 PCG Text..."
            : "All Patterns 8x8 Tiles...";
        btnApplyText.Enabled = true;
    }

    private void canvasPanel_Paint(object? sender, PaintEventArgs e)
    {
        e.Graphics.Clear(Color.FromArgb(245, 245, 245));

        if (_patterns.Count == 0)
        {
            return;
        }

        var pattern = CurrentPattern;
        var bounds = GetCanvasGridBounds();
        var cell = GetCellSize();

        using var borderPen = new Pen(Color.FromArgb(90, 90, 90));
        using var gridPen = new Pen(Color.FromArgb(180, 180, 180));
        var maskView = IsMaskEditMode;

        for (var y = 0; y < pattern.Height; y++)
        {
            for (var x = 0; x < pattern.Width; x++)
            {
                var rect = new Rectangle(bounds.Left + (x * cell), bounds.Top + (y * cell), cell, cell);
                var pixelColor = maskView
                    ? (pattern.GetMask(x, y) ? Color.Black : Color.White)
                    : _activePalette[pattern.GetPixel(x, y)];
                using var brush = new SolidBrush(pixelColor);
                e.Graphics.FillRectangle(brush, rect);
                if (_maskEnabled && !maskView && !pattern.GetMask(x, y))
                {
                    using var overlay = new SolidBrush(Color.FromArgb(170, 255, 255, 255));
                    e.Graphics.FillRectangle(overlay, rect);
                    using var diagPen = new Pen(Color.FromArgb(170, 150, 150, 150));
                    e.Graphics.DrawLine(diagPen, rect.Left, rect.Top, rect.Right - 1, rect.Bottom - 1);
                    e.Graphics.DrawLine(diagPen, rect.Left, rect.Bottom - 1, rect.Right - 1, rect.Top);
                }
                e.Graphics.DrawRectangle(gridPen, rect);
            }
        }

        if (_currentTool == EditorTool.Line && _lineStartPoint.HasValue && _lineCurrentPoint.HasValue)
        {
            var previewFill = IsMaskEditMode
                ? (_lineStartErase ? Color.FromArgb(160, 255, 255, 255) : Color.FromArgb(160, 0, 0, 0))
                : (_lineStartErase ? Color.FromArgb(150, 255, 255, 255) : Color.FromArgb(150, _activePalette[_currentColorIndex]));
            using var previewBrush = new SolidBrush(previewFill);
            using var previewPen = new Pen(Color.OrangeRed, 2f);
            foreach (var point in EnumerateLinePoints(_lineStartPoint.Value, _lineCurrentPoint.Value))
            {
                var rect = new Rectangle(
                    bounds.Left + point.X * cell,
                    bounds.Top + point.Y * cell,
                    cell,
                    cell);
                e.Graphics.FillRectangle(previewBrush, rect);
                e.Graphics.DrawRectangle(previewPen, rect);
            }
        }

        e.Graphics.DrawRectangle(borderPen, bounds);
    }

    private void previewPanel_Paint(object? sender, PaintEventArgs e)
    {
        e.Graphics.Clear(Color.White);
        if (_patterns.Count == 0)
        {
            return;
        }

        var pattern = CurrentPattern;
        var drawWidth = pattern.Width * _previewZoom;
        var drawHeight = pattern.Height * _previewZoom;
        var startX = Math.Max(0, (previewPanel.ClientSize.Width - drawWidth) / 2);
        var startY = Math.Max(0, (previewPanel.ClientSize.Height - drawHeight) / 2);
        var maskView = IsMaskEditMode;

        DrawCheckerBackground(e.Graphics, new Rectangle(startX, startY, drawWidth, drawHeight), _previewZoom);

        for (var y = 0; y < pattern.Height; y++)
        {
            for (var x = 0; x < pattern.Width; x++)
            {
                if (_maskEnabled && !maskView && !pattern.GetMask(x, y))
                {
                    continue;
                }

                var pixelColor = maskView
                    ? (pattern.GetMask(x, y) ? Color.Black : Color.White)
                    : _activePalette[pattern.GetPixel(x, y)];
                using var brush = new SolidBrush(pixelColor);
                e.Graphics.FillRectangle(brush, startX + (x * _previewZoom), startY + (y * _previewZoom), _previewZoom, _previewZoom);
            }
        }

        using var outline = new Pen(Color.FromArgb(160, 160, 160));
        e.Graphics.DrawRectangle(outline, startX - 1, startY - 1, drawWidth + 1, drawHeight + 1);
    }

    private static void DrawCheckerBackground(Graphics graphics, Rectangle bounds, int cellSize)
    {
        using var lightBrush = new SolidBrush(Color.FromArgb(236, 236, 236));
        using var darkBrush = new SolidBrush(Color.FromArgb(208, 208, 208));
        for (var y = 0; y < bounds.Height; y += cellSize)
        {
            for (var x = 0; x < bounds.Width; x += cellSize)
            {
                var even = ((x / cellSize) + (y / cellSize)) % 2 == 0;
                var rect = new Rectangle(bounds.Left + x, bounds.Top + y, Math.Min(cellSize, bounds.Width - x), Math.Min(cellSize, bounds.Height - y));
                graphics.FillRectangle(even ? lightBrush : darkBrush, rect);
            }
        }
    }

    private void canvasPanel_MouseDown(object? sender, MouseEventArgs e)
    {
        if (e.Button != MouseButtons.Left && e.Button != MouseButtons.Right)
        {
            return;
        }

        _isPointerDown = true;
        _temporaryRightButtonErase = e.Button == MouseButtons.Right;

        var point = GetPatternPointFromCanvas(e.Location);
        if (!point.HasValue)
        {
            return;
        }

        switch (_currentTool)
        {
            case EditorTool.Line:
                _lineStartPoint = point.Value;
                _lineCurrentPoint = point.Value;
                _lineStartErase = _temporaryRightButtonErase;
                RefreshVisualsOnly();
                break;
            case EditorTool.Fill:
                FloodFill(point.Value, _temporaryRightButtonErase);
                _isPointerDown = false;
                _temporaryRightButtonErase = false;
                break;
            case EditorTool.Picker:
                if (!IsMaskEditMode)
                {
                    ApplyToolAt(point.Value, EditorTool.Picker);
                }

                _isPointerDown = false;
                _temporaryRightButtonErase = false;
                break;
            default:
                ApplyToolAt(point.Value, _temporaryRightButtonErase ? EditorTool.Eraser : null);
                break;
        }
    }

    private void canvasPanel_MouseMove(object? sender, MouseEventArgs e)
    {
        if (!_isPointerDown || _currentTool == EditorTool.Fill || _currentTool == EditorTool.Picker)
        {
            return;
        }

        var point = GetPatternPointFromCanvas(e.Location);
        if (_currentTool == EditorTool.Line)
        {
            if (point.HasValue && point != _lineCurrentPoint)
            {
                _lineCurrentPoint = point.Value;
                RefreshVisualsOnly();
            }

            return;
        }

        if (point.HasValue)
        {
            ApplyToolAt(point.Value, _temporaryRightButtonErase ? EditorTool.Eraser : null);
        }
    }

    private void canvasPanel_MouseUp(object? sender, MouseEventArgs e)
    {
        if (_currentTool == EditorTool.Line && _lineStartPoint.HasValue)
        {
            var point = GetPatternPointFromCanvas(e.Location);
            if (point.HasValue)
            {
                DrawLine(_lineStartPoint.Value, point.Value, _lineStartErase);
            }
        }

        _isPointerDown = false;
        _temporaryRightButtonErase = false;
        _lineStartPoint = null;
        _lineCurrentPoint = null;
        RefreshVisualsOnly();
    }

    private static IEnumerable<Point> EnumerateLinePoints(Point start, Point end)
    {
        var x0 = start.X;
        var y0 = start.Y;
        var x1 = end.X;
        var y1 = end.Y;
        var dx = Math.Abs(x1 - x0);
        var sx = x0 < x1 ? 1 : -1;
        var dy = -Math.Abs(y1 - y0);
        var sy = y0 < y1 ? 1 : -1;
        var err = dx + dy;

        while (true)
        {
            yield return new Point(x0, y0);
            if (x0 == x1 && y0 == y1)
            {
                yield break;
            }

            var e2 = 2 * err;
            if (e2 >= dy)
            {
                err += dy;
                x0 += sx;
            }

            if (e2 <= dx)
            {
                err += dx;
                y0 += sy;
            }
        }
    }

    private sealed record PatternSizePreset(string Name, int Width, int Height)
    {
        public override string ToString() => Name;
    }

    private sealed record MachineItem(string Label, string Key, string[] SupportedColorModes, MachineExportStyle ExportStyle)
    {
        public override string ToString() => Label;
    }

    private sealed record EditLayerItem(string Label, string Key)
    {
        public override string ToString() => Label;
    }

    private sealed record ColorModeItem(string Label, string Key)
    {
        public override string ToString() => Label;
    }

    private sealed class PatternItem(string name, int width, int height)
    {
        private readonly int[] _pixels = new int[width * height];
        private readonly bool[] _mask = Enumerable.Repeat(true, width * height).ToArray();

        public string Name { get; set; } = name;
        public int Width { get; } = width;
        public int Height { get; } = height;

        public int GetPixel(int x, int y) => _pixels[(y * Width) + x];
        public bool GetMask(int x, int y) => _mask[(y * Width) + x];

        public void SetPixel(int x, int y, int value) => _pixels[(y * Width) + x] = value;
        public void SetMask(int x, int y, bool value) => _mask[(y * Width) + x] = value;

        public void ClearColors() => Array.Fill(_pixels, 0);
        public void ClearMask() => Array.Fill(_mask, false);
        public void FillMask() => Array.Fill(_mask, true);

        public int[] ToFlatArray()
        {
            var copy = new int[_pixels.Length];
            Array.Copy(_pixels, copy, _pixels.Length);
            return copy;
        }

        public int[] ToFlatMaskArray() => _mask.Select(static x => x ? 1 : 0).ToArray();

        public void LoadFromFlatArray(int[] pixels)
        {
            Array.Clear(_pixels, 0, _pixels.Length);
            Array.Copy(pixels, _pixels, Math.Min(pixels.Length, _pixels.Length));
        }

        public void LoadMaskFromFlatArray(int[] maskValues)
        {
            FillMask();
            for (var i = 0; i < Math.Min(maskValues.Length, _mask.Length); i++)
            {
                _mask[i] = maskValues[i] != 0;
            }
        }

        public PatternItem Clone(string cloneName)
        {
            var clone = new PatternItem(cloneName, Width, Height);
            Array.Copy(_pixels, clone._pixels, _pixels.Length);
            Array.Copy(_mask, clone._mask, _mask.Length);
            return clone;
        }
    }

    private readonly record struct PaletteEntry4096(int R4, int G4, int B4)
    {
        public Color ToColor() => Color.FromArgb(R4 * 17, G4 * 17, B4 * 17);
    }

    private sealed class PatternSetDocumentDto
    {
        public string Machine { get; set; } = "mz2500";
        public string ColorMode { get; set; } = "16";
        public string EditLayer { get; set; } = "color";
        public bool? MaskEnabled { get; set; } = true;
        public string DelimiterStyle { get; set; } = "curly";
        public int PreviewZoom { get; set; } = 8;
        public List<PaletteEntryDto> Palette4096 { get; set; } = [];
        public List<PatternItemDto> Patterns { get; set; } = [];
    }

    private sealed class AppSettingsDto
    {
        public string Machine { get; set; } = "mz2500";
        public string PatternSize { get; set; } = "8x8";
        public string ColorMode { get; set; } = "16";
        public string EditLayer { get; set; } = "color";
        public bool? MaskEnabled { get; set; } = true;
        public string DelimiterStyle { get; set; } = "curly";
        public int PreviewZoom { get; set; } = 8;
        public int CurrentColorIndex { get; set; } = 1;
        public int PaletteSlotIndex { get; set; } = 0;
    }

    private sealed class PaletteEntryDto
    {
        public int R { get; set; }
        public int G { get; set; }
        public int B { get; set; }
    }

    private sealed class PatternItemDto
    {
        public string Name { get; set; } = string.Empty;
        public int Width { get; set; }
        public int Height { get; set; }
        public List<int> Pixels { get; set; } = [];
        public List<int> Mask { get; set; } = [];
    }

    private sealed record ArrayBlock(string Name, List<byte> Bytes, bool IsMask);

    private enum EditorTool
    {
        Pen,
        Eraser,
        Line,
        Fill,
        Picker
    }

    private enum MachineExportStyle
    {
        MzPlanar,
        X1RowRgbTiles
    }

    private enum DelimiterStyle
    {
        CurlyBraces,
        SquareBrackets
    }

    private sealed class ReplaceColorDialog : Form
    {
        private readonly ComboBox _cmbFrom;
        private readonly ComboBox _cmbTo;

        public int FromColor => _cmbFrom.SelectedIndex;
        public int ToColor => _cmbTo.SelectedIndex;

        public ReplaceColorDialog(int colorCount, int currentColor)
        {
            Text = "Replace Color";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent;
            MinimizeBox = false;
            MaximizeBox = false;
            ShowInTaskbar = false;
            ClientSize = new Size(300, 140);

            var lblFrom = new Label { Left = 16, Top = 18, Width = 70, Text = "From" };
            var lblTo = new Label { Left = 16, Top = 54, Width = 70, Text = "To" };
            _cmbFrom = new ComboBox { Left = 92, Top = 14, Width = 180, DropDownStyle = ComboBoxStyle.DropDownList };
            _cmbTo = new ComboBox { Left = 92, Top = 50, Width = 180, DropDownStyle = ComboBoxStyle.DropDownList };

            for (var i = 0; i < colorCount; i++)
            {
                var label = $"Color {i}";
                _cmbFrom.Items.Add(label);
                _cmbTo.Items.Add(label);
            }

            _cmbFrom.SelectedIndex = Math.Clamp(currentColor, 0, colorCount - 1);
            _cmbTo.SelectedIndex = Math.Clamp(currentColor, 0, colorCount - 1);

            var btnOk = new Button { Text = "OK", DialogResult = DialogResult.OK, Left = 116, Width = 75, Top = 96 };
            var btnCancel = new Button { Text = "Cancel", DialogResult = DialogResult.Cancel, Left = 197, Width = 75, Top = 96 };

            Controls.AddRange([lblFrom, lblTo, _cmbFrom, _cmbTo, btnOk, btnCancel]);
            AcceptButton = btnOk;
            CancelButton = btnCancel;
        }
    }
}
