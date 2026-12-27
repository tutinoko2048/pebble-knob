using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Microsoft.Win32;

namespace PebbleKnob;

/// <summary>有効な音声出力先を取得する。</summary>
internal sealed class AudioOutputs
{
    private const int Render = 0;
    private const int RoleMultimedia = 1;
    private const int StateActive = 1;

    private readonly IMMDeviceEnumerator _enumerator = (IMMDeviceEnumerator)new MMDeviceEnumerator();

    public AudioOutput? GetDefault() =>
        _enumerator.GetDefaultAudioEndpoint(Render, RoleMultimedia, out var device) == 0
            ? new AudioOutput(device)
            : null;

    public List<AudioOutput> GetActive()
    {
        var outputs = new List<AudioOutput>();
        if (_enumerator.EnumAudioEndpoints(Render, StateActive, out var devices) != 0)
        {
            return outputs;
        }

        devices.GetCount(out var count);
        for (var i = 0; i < count; i++)
        {
            if (devices.Item(i, out var device) != 0)
            {
                continue;
            }

            try
            {
                outputs.Add(new AudioOutput(device));
            }
            catch (COMException)
            {
                // 列挙した直後に取り外された出力先は飛ばす。
            }
        }

        return outputs;
    }
}

/// <summary>音声出力先 1 つの名前と音量。</summary>
internal sealed class AudioOutput
{
    private const int ClsctxAll = 23;
    private const string RenderKey = @"SOFTWARE\Microsoft\Windows\CurrentVersion\MMDevices\Audio\Render\";
    private const string DeviceNameValue = "{b3f8fa53-0004-438e-9003-51a46e139bfc},6";

    private readonly IAudioEndpointVolume _volume;
    private Guid _eventContext = Guid.Empty;

    public AudioOutput(IMMDevice device)
    {
        device.GetId(out var id);
        Name = ReadName(id);

        var iid = typeof(IAudioEndpointVolume).GUID;
        Marshal.ThrowExceptionForHR(device.Activate(ref iid, ClsctxAll, IntPtr.Zero, out var volume));
        _volume = (IAudioEndpointVolume)volume;
    }

    public string Name { get; }

    public bool TryGetVolume(out float volume) => _volume.GetMasterVolumeLevelScalar(out volume) == 0;

    public bool TrySetVolume(float volume) => _volume.SetMasterVolumeLevelScalar(volume, ref _eventContext) == 0;

    public void Step(bool up)
    {
        if (up)
        {
            _volume.VolumeStepUp(ref _eventContext);
        }
        else
        {
            _volume.VolumeStepDown(ref _eventContext);
        }
    }

    private static string ReadName(string id)
    {
        var guid = id.Substring(id.LastIndexOf('{'));
        using var key = Registry.LocalMachine.OpenSubKey($@"{RenderKey}{guid}\Properties");
        return key?.GetValue(DeviceNameValue) as string ?? "";
    }
}
