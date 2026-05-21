# RetroPcPatternEditor

MZ-2500 系向けのグラフィックパターンを作成・編集するための Windows パターンエディタです。

![RetroPcPatternEditor screenshot](PatternEditorShot.png)

## Features

- パターンサイズ切り替え
  - `8x8`
  - `16x8`
  - `8x16`
  - `16x16`
  - `24x16`
  - `16x24`
  - `32x16`
- 色モード切り替え
  - `8 colors`
  - `16 colors`
  - `16 colors (4096 palette)`
- `Use Mask` によるマスクプレーン ON/OFF
- `Color` / `Mask` レイヤー編集
- `Pen`
- `Eraser`
- `Picker`
- `Line`
- `Fill`
- `Clear`
- `Rot R90` / `Rot L90`
- `Mirror L->R` / `Mirror T->B`
- ループ型スクロール (`←`, `→`, `↑`, `↓`)
- PNG / JPEG の画像インポート
- JSON 保存 / 読込
- テキスト出力 / テキスト取込
- Active Pattern PNG 出力
- 8x8 タイル分割テキスト出力

## Text Format

色データの出力形式:

- 8 色:
  - `B, R, G` plane
- 16 色系:
  - `B, R, G, I` plane
- `1 byte = horizontal 8 dots`
- `bit0 = leftmost pixel`
- `bit7 = rightmost pixel`
- rows are stored from top to bottom

マスクを有効にしている場合は、別配列として `*_MASK[...]` を出力します。

- `bit1 = transparent/off`
- `bit0 = visible/on`

## Import / Export

`File` メニューから以下を利用できます。

- `New`
- `Open JSON...`
- `Save JSON...`
- `Import`
  - `Import Image...`
  - `Active Pattern Text...`
  - `All Patterns Text...`
- `Export`
  - `Active Pattern PNG...`
  - `Active Pattern 8x8 Tiles...`
  - `All Patterns 8x8 Tiles...`
  - `Active Pattern Text...`
  - `All Patterns Text...`

## Build

```powershell
dotnet build .\RetroPcPatternEditor.sln
```

## Notes

本ツールは個人開発のソフトウェアです。動作確認は可能な範囲で行っていますが、すべての環境での動作を保証するものではありません。

生成されたデータの利用や、実機・エミュレータでの読み込みは、利用者ご自身の責任で行ってください。重要なデータを扱う場合は、事前にバックアップを取ることをおすすめします。

記載されている機種名・製品名などは各権利者に帰属します。

## License

[MIT](LICENSE)
