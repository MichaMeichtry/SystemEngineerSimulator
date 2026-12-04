using System;
using UnityEngine;

// Sits on a device that has been installed in the rack.
public class InstalledDevice : MonoBehaviour
{
    public DeviceData Data { get; set; }
    public int BottomIndex { get; set; }

    public int ScrewsTotal { get; set; }
    public int ScrewsTightened { get; private set; }
    public bool IsSecured => ScrewsTotal > 0 && ScrewsTightened >= ScrewsTotal;

    // Raised once, when the last screw has been tightened.
    public event Action<InstalledDevice> Secured;

    public void RegisterTightScrew()
    {
        if (IsSecured) return;

        ScrewsTightened++;

        if (IsSecured)
        {
            Secured?.Invoke(this);
        }
    }
}