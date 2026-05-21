# RetroPcPatternEditor

Windows 用のレトロ PC 向けパターンエディタです。  
MZ-2500 系のパターン編集を中心に、現在は X1 向け 8x8 PCG テキスト出力にも対応しています。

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
- `Use Mask` によるマスクプレーン ON / OFF
- `Color` / `Mask` 編集レイヤー
- 編集ツール
  - `Pen`
  - `Eraser`
  - `Picker`
  - `Line`
  - `Fill`
- 変形・補助機能
  - `Clear`
  - `Rot R90`
  - `Rot L90`
  - `Mirror L->R`
  - `Mirror T->B`
  - ループスクロール (`←`, `→`, `↑`, `↓`)
  - `Replace Color...`
- PNG / JPEG の画像インポート
- JSON 保存 / 読み込み
- テキスト出力 / テキスト取り込み
- `Active Pattern PNG...` による PNG 出力
- `8x8` タイル分割テキスト出力
- `Export > Delimiter Style` で `{ }` / `[ ]` を切り替え可能
- 再起動時の設定復元
  - `Machine`
  - `Pattern Size`
  - `Color Mode`
  - `Use Mask`
  - `Edit Layer`
  - `Preview Zoom`
  - `Delimiter Style`
  - 現在色
  - 4096 色用パレットスロット

## Machine

現在の `Machine` 設定は次の 2 種類です。

- `MZ-2500`
  - `8 / 16 / 4096-16` 色モード
  - MZ-2500 向けプレーン出力
- `X1`
  - `8 colors` のみ
  - `8x8` PCG テキスト出力を想定した並びで出力

## Text Format

### MZ-2500 系

- 8 色
  - `B, R, G` plane
- 16 色系
  - `B, R, G, I` plane
- `1 byte = horizontal 8 dots`
- `bit0 = leftmost pixel`
- `bit7 = rightmost pixel`
- rows are stored from top to bottom

`Use Mask` が有効な場合は、別配列として `*_MASK[...]` を出力します。

- `bit1 = transparent/off`
- `bit0 = visible/on`

### X1

- `8x8` 単位へ分割した PCG テキスト出力
- row-by-row `B, R, G` bytes
- `1 byte = horizontal 8 dots`
- `bit0 = leftmost pixel`
- `bit7 = rightmost pixel`

## File Menu

`File` メニューから主な入出力を行えます。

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
  - `Delimiter Style`

※ `Machine = X1` のときは、X1 向けの 8x8 PCG テキスト出力を使います。

## Build

```powershell
dotnet build .\RetroPcPatternEditor.sln
```

## Notes

本ツールは個人開発のソフトウェアです。可能な範囲で動作確認を行っていますが、すべての環境での動作を保証するものではありません。  
生成されたデータの利用や編集内容の扱いは、利用者自身の責任で行ってください。必要に応じてバックアップを取ることをおすすめします。

記載されている機種名・製品名などは各権利者に帰属します。

## License

[MIT](LICENSE)
