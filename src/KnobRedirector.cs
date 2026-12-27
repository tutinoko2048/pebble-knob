using System;
using System.Windows.Forms;

namespace PebbleKnob;

/// <summary>つまみの操作を、いまの既定の出力先の音量に反映する。</summary>
internal sealed class KnobRedirector : IDisposable
{
    private const string PebbleName = "Pebble Pro";
    private const int PollIntervalMs = 100;
    private const int SearchIntervalMs = 2000;
    private const int RestoreDelayMs = 400;

    private readonly AudioOutputs _outputs = new();
    private readonly Timer _timer = new() { Interval = PollIntervalMs };
    private AudioOutput? _pebble;
    private float _pebbleVolume;
    private bool _restorePending;
    private int _restoreAt;

    public KnobRedirector()
    {
        FindPebble();
        Console.WriteLine(_pebble == null
            ? "Pebble Pro が見つかりません (接続を待ちます)"
            : $"動作中です。Pebble={_pebbleVolume:P0}");

        _timer.Tick += (_, _) => OnTick();
        _timer.Start();
    }

    public void Turn(bool up)
    {
        // Pebble から出力しているときは Windows が音量を変えるので、何もしない。
        var output = _outputs.GetDefault();
        if (output == null || IsPebble(output))
        {
            return;
        }

        output.TryGetVolume(out var before);
        output.Step(up);
        output.TryGetVolume(out var after);
        Console.WriteLine($"{(up ? "＋" : "－")} {output.Name} {before:P0} -> {after:P0}");

        _restorePending = true;
        _restoreAt = Environment.TickCount + RestoreDelayMs;
    }

    public void Dispose() => _timer.Dispose();

    private static bool IsPebble(AudioOutput output) => output.Name.Contains(PebbleName);

    private void FindPebble()
    {
        _pebble = _outputs.GetActive().Find(IsPebble);
        _pebble?.TryGetVolume(out _pebbleVolume);
        _timer.Interval = _pebble == null ? SearchIntervalMs : PollIntervalMs;
    }

    /// <summary>
    /// Windows はつまみの信号で Pebble 自身の音量も動かす。
    /// ふだんの音量を覚えておき、回し終わったら元に戻す。
    /// </summary>
    private void OnTick()
    {
        if (_pebble == null)
        {
            FindPebble();
            return;
        }

        if (!_restorePending)
        {
            // 失敗したら取り外されたとみなし、次回から探し直す。
            if (!_pebble.TryGetVolume(out var volume))
            {
                _pebble = null;
                return;
            }

            _pebbleVolume = volume;
            return;
        }

        // TickCount の桁あふれに備えて、差で比べる。
        if (Environment.TickCount - _restoreAt < 0)
        {
            return;
        }

        _restorePending = false;
        if (_pebble.TrySetVolume(_pebbleVolume))
        {
            Console.WriteLine($"Pebble の音量を {_pebbleVolume:P0} に戻しました");
        }
        else
        {
            _pebble = null;
        }
    }
}
