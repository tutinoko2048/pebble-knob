using System;
using System.Threading;
using System.Windows.Forms;

namespace PebbleKnob;

internal static class Program
{
    /// <param name="args">秒数を渡すと、その時間で自動終了する (動作確認用)。</param>
    [STAThread]
    private static void Main(string[] args)
    {
        using var mutex = new Mutex(true, "PebbleKnob", out var isFirstInstance);
        if (!isFirstInstance)
        {
            Console.WriteLine("すでに起動しています");
            return;
        }

        using var redirector = new KnobRedirector();
        using var window = new KnobInputWindow(redirector.Turn);

        if (args.Length > 0)
        {
            var exitTimer = new System.Windows.Forms.Timer { Interval = int.Parse(args[0]) * 1000 };
            exitTimer.Tick += (_, _) => Application.Exit();
            exitTimer.Start();
        }

        Application.Run();
    }
}
