# pebble-knob

Creative Pebble Pro の音量つまみで、いまの既定の出力先 (イヤホンなど) の音量を変える Windows 用ツール。

Windows は、つまみの信号で既定の出力先ではなく Pebble Pro 自身の音量を変える。そのため、イヤホンなどに出力しているときはつまみが効かない。このツールはつまみの信号を直接受け取り、既定の出力先の音量を 1 段ずつ変える。

- Pebble Pro から出力しているときは何もしない (Windows の動作のまま)。
- 裏で動いた Pebble Pro の音量は、回し終わって約 0.4 秒後に元に戻す。

## 使い方

ビルドして常駐させる (.NET SDK が必要)。コードを変えたときも、同じコマンドで入れ替わる。

```powershell
.\install.ps1
```

`%LOCALAPPDATA%\Programs\PebbleKnob` に exe を置き、ログイン時の自動起動 (`HKCU` の `Run`) に登録して起動する。画面には何も出ない。

- 一時的に止める: `Stop-Process -Name PebbleKnob`
- 常駐をやめる: `.\install.ps1 -Uninstall`

`PebbleKnob.exe 60` のように秒数を渡すと、その時間で自動終了する (動作確認用)。

## 整形

```powershell
dotnet format
```

## リリース

`v` で始まる注釈付きタグを push すると、GitHub Actions がビルドして `PebbleKnob.exe` を Release に公開する。タグのメッセージがリリースノートになる。

```powershell
git tag -a v0.1.0 -m "- 変更点"
git push origin v0.1.0
```

## 構成

| ファイル | 役割 |
| --- | --- |
| `src/Program.cs` | 起動と二重起動の防止 |
| `src/KnobInputWindow.cs` | つまみの信号の受信 (Raw Input) |
| `src/KnobRedirector.cs` | 出力先の音量変更と、Pebble Pro の音量の復元 |
| `src/AudioOutput.cs` | 出力先の取得と音量操作 |
| `src/CoreAudio.cs` | Core Audio API の COM 定義 |
