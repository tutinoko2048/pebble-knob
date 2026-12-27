using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;

namespace PebbleKnob;

/// <summary>Raw Input で Pebble Pro のつまみの信号だけを受け取る、非表示のウィンドウ。</summary>
internal sealed class KnobInputWindow : NativeWindow, IDisposable
{
    private const string PebbleHardwareId = "VID_041E&PID_3287";
    private const byte KnobReportId = 0x04;
    private const byte VolumeUpBit = 0x01;
    private const byte VolumeDownBit = 0x02;

    private const int WmInput = 0x00FF;
    private const uint RidInput = 0x10000003;
    private const uint RidiDeviceName = 0x20000007;
    private const uint RidevInputSink = 0x00000100;
    private const int RimTypeHid = 2;

    // x64 の RAWINPUT 構造体のオフセット
    private const int HeaderSize = 24;
    private const int DeviceOffset = 8;
    private const int ReportSizeOffset = 24;
    private const int ReportCountOffset = 28;
    private const int ReportsOffset = 32;

    private readonly Action<bool> _onTurn;

    public KnobInputWindow(Action<bool> onTurn)
    {
        _onTurn = onTurn;
        CreateHandle(new CreateParams());

        // コンシューマー制御デバイス (音量キーなど) を、非アクティブ時も受け取る。
        var device = new RawInputDevice { UsagePage = 0x0C, Usage = 0x01, Flags = RidevInputSink, Target = Handle };
        if (!RegisterRawInputDevices([device], 1, (uint)Marshal.SizeOf<RawInputDevice>()))
        {
            throw new Win32Exception();
        }
    }

    public void Dispose() => DestroyHandle();

    protected override void WndProc(ref Message m)
    {
        if (m.Msg == WmInput)
        {
            try
            {
                HandleInput(m.LParam);
            }
            catch (Exception e)
            {
                Console.WriteLine($"エラー: {e.Message}");
            }
        }

        base.WndProc(ref m);
    }

    private void HandleInput(IntPtr rawInput)
    {
        uint size = 0;
        GetRawInputData(rawInput, RidInput, null, ref size, HeaderSize);
        var data = new byte[size];
        if (GetRawInputData(rawInput, RidInput, data, ref size, HeaderSize) != data.Length
            || data.Length < ReportsOffset
            || BitConverter.ToInt32(data, 0) != RimTypeHid
            || !IsPebble((IntPtr)BitConverter.ToInt64(data, DeviceOffset)))
        {
            return;
        }

        var reportSize = BitConverter.ToInt32(data, ReportSizeOffset);
        var reportCount = BitConverter.ToInt32(data, ReportCountOffset);
        if (reportSize < 2)
        {
            return;
        }

        for (var i = 0; i < reportCount; i++)
        {
            var offset = ReportsOffset + i * reportSize;
            if (data[offset] != KnobReportId)
            {
                continue;
            }

            var buttons = data[offset + 1];
            if ((buttons & VolumeUpBit) != 0)
            {
                _onTurn(true);
            }

            if ((buttons & VolumeDownBit) != 0)
            {
                _onTurn(false);
            }
        }
    }

    private static bool IsPebble(IntPtr device)
    {
        var name = new StringBuilder(512);
        var length = (uint)name.Capacity;
        GetRawInputDeviceInfo(device, RidiDeviceName, name, ref length);
        return name.ToString().IndexOf(PebbleHardwareId, StringComparison.OrdinalIgnoreCase) >= 0;
    }

    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool RegisterRawInputDevices(RawInputDevice[] devices, uint count, uint size);

    [DllImport("user32.dll")]
    private static extern uint GetRawInputData(IntPtr rawInput, uint command, byte[]? data, ref uint size, uint headerSize);

    [DllImport("user32.dll", CharSet = CharSet.Unicode, EntryPoint = "GetRawInputDeviceInfoW")]
    private static extern uint GetRawInputDeviceInfo(IntPtr device, uint command, StringBuilder data, ref uint size);

    [StructLayout(LayoutKind.Sequential)]
    private struct RawInputDevice
    {
        public ushort UsagePage;
        public ushort Usage;
        public uint Flags;
        public IntPtr Target;
    }
}
