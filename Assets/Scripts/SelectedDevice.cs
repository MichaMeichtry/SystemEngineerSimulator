using System;
using UnityEngine;

public class SelectedDevice : MonoBehaviour
{
    public DeviceData Current { get; private set; }

    public event Action<DeviceData> Changed;

    public void Select(DeviceData device)
    {
        Current = device;
        Changed?.Invoke(device);
    }
}