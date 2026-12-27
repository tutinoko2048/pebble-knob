# pebble-knob

Creative Pebble Pro の音量つまみで、いまの既定の出力先 (イヤホンなど) の音量を変える Windows 用ツール。

Windows は、つまみの信号で既定の出力先ではなく Pebble Pro 自身の音量を変える。そのため、イヤホンなどに出力しているときはつまみが効かない。このツールはつまみの信号を直接受け取り、既定の出力先の音量を 1 段ずつ変える。

- Pebble Pro から出力しているときは何もしない (Windows の動作のまま)。
- 裏で動いた Pebble Pro の音量は、回し終わって約 0.4 秒後に元に戻す。

## 使い方

.NET SDK でビルドする。

```powershell
dotnet build -c Release
```

`bin\Release\net48\PebbleKnob.exe` を起動すると動き始め、ウィンドウを閉じると終了する。自動起動はしない。

`PebbleKnob.exe 60` のように秒数を渡すと、その時間で自動終了する (動作確認用)。

## 整形

```powershell
dotnet format
```

## 構成

| ファイル | 役割 |
| --- | --- |
| `src/Program.cs` | 起動と二重起動の防止 |
| `src/KnobInputWindow.cs` | つまみの信号の受信 (Raw Input) |
| `src/KnobRedirector.cs` | 出力先の音量変更と、Pebble Pro の音量の復元 |
| `src/AudioOutput.cs` | 出力先の取得と音量操作 |
| `src/CoreAudio.cs` | Core Audio API の COM 定義 |
