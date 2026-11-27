using UnityEngine;

[CreateAssetMenu(fileName = "NewDevice", menuName = "Server Simulator/Device")]
public class DeviceData : ScriptableObject
{
    public string model;
    public string deviceType;
    [Min(1)] public int heightInUnits = 1;
    public Color color = new Color(0.5f, 0.5f, 0.5f, 1f);
}