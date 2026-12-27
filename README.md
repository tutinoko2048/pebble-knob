# pebble-knob

> **English:** Make the volume knob on Creative Pebble Pro speakers control whatever output device you are using on Windows, such as headphones or Bluetooth earbuds.
>
> Normally, when another device is the default output, turning the knob shows the Windows volume bar but the volume you hear does not change. Windows applies the knob to the Pebble Pro's own volume instead. This tool listens to the knob and changes the default output device's volume.
>
> To install, download `PebbleKnob.exe` from the [latest release](https://github.com/tutinoko2048/pebble-knob/releases/latest) and run it. It runs in the background with no window. To start it when you sign in, put a shortcut to it in the `shell:startup` folder. To stop it, end `PebbleKnob` in Task Manager. Tested only with the Pebble Pro (USB ID `041E:3287`) on Windows 11.

Creative Pebble Pro の音量つまみで、いまの既定の出力先 (イヤホンなど) の音量を変える Windows 用ツール。

Windows は、つまみの信号で既定の出力先ではなく Pebble Pro 自身の音量を変える。そのため、イヤホンなどに出力しているときはつまみが効かない。このツールはつまみの信号を直接受け取り、既定の出力先の音量を 1 段ずつ変える。

- Pebble Pro から出力しているときは何もしない (Windows の動作のまま)。
- 裏で動いた Pebble Pro の音量は、回し終わって約 0.4 秒後に元に戻す。

## インストール

Windows 11 (x64) で動く。ランタイムの追加インストールは要らない。

1. [最新の Release](https://github.com/tutinoko2048/pebble-knob/releases/latest) から `PebbleKnob.exe` をダウンロードし、消さない場所 (例: `%LOCALAPPDATA%\Programs\PebbleKnob`) に置く。
2. `PebbleKnob.exe` を起動する。画面には何も出ず、すぐにつまみが効くようになる。
3. ログイン時に自動で起動させるには、`Win + R` で `shell:startup` を開き、そこに `PebbleKnob.exe` のショートカットを置く。

exe には署名がないので、初回の起動時に「Windows によって PC が保護されました」と出ることがある。その場合は「詳細情報」→「実行」を選ぶ。

止めるには、タスクマネージャーで `PebbleKnob` を終了する。アンインストールするには、終了してから exe とショートカットを消す。

### ソースからインストールする

.NET 11 SDK が必要。ビルド、`%LOCALAPPDATA%\Programs\PebbleKnob` への配置、ログイン時の自動起動 (`HKCU` の `Run`) の登録、起動までをまとめて行う。コードを変えたときも、同じコマンドで入れ替わる。

```powershell
git clone https://github.com/tutinoko2048/pebble-knob.git
cd pebble-knob
powershell -ExecutionPolicy Bypass -File .\install.ps1
```

常駐をやめるには、最後のコマンドに `-Uninstall` を付けて実行する。

## 開発

```powershell
dotnet build -c Release
```

`PebbleKnob.exe 60` のように秒数を渡すと、その時間で自動終了する (動作確認用)。
### 整形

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

## ライセンス

[MIT](LICENSE)
