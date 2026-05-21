# Changelog

## 0.1.1-alpha - 2026-05-21

- `Machine` に `X1` を追加
- X1 向け `8x8` PCG テキスト出力に対応
- X1 向けテキスト取り込みを追加
- `Export > Delimiter Style` を追加し、`{ }` / `[ ]` を切り替え可能に変更
- 再起動時の設定復元を追加
  - `Machine`
  - `Pattern Size`
  - `Color Mode`
  - `Use Mask`
  - `Edit Layer`
  - `Preview Zoom`
  - `Delimiter Style`
  - 現在色
  - 4096 色用パレットスロット
- X1 向けの出力制御とテキスト入出力の流れを整理

## 0.1.0-alpha - 2026-05-21

- 初回公開版
- `8x8`, `16x8`, `8x16`, `16x16`, `24x16`, `16x24`, `32x16` の編集に対応
- `8 colors`, `16 colors`, `16 colors (4096 palette)` に対応
- `Use Mask` によるマスクプレーン ON/OFF に対応
- `Color` / `Mask` 編集レイヤーに対応
- `Pen`, `Eraser`, `Picker`, `Line`, `Fill` を実装
- `Clear`, `Rot R90`, `Rot L90`, `Mirror L->R`, `Mirror T->B` を実装
- ループスクロール (`←`, `→`, `↑`, `↓`) を実装
- PNG / JPEG の画像インポートに対応
- JSON 保存 / 読み込みに対応
- テキスト出力 / テキスト取り込みに対応
- `Active Pattern PNG...` 出力に対応
- `8x8` タイル分割テキスト出力に対応
- `Help > About` を追加
