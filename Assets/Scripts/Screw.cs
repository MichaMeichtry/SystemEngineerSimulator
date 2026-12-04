using UnityEngine;

// Sits on one screw of an installed device.
public class Screw : MonoBehaviour
{
    public InstalledDevice Owner { get; set; }
    public bool IsTightened { get; private set; }

    public void Tighten(Material tightMaterial)
    {
        if (IsTightened) return;

        IsTightened = true;
        GetComponent<Renderer>().sharedMaterial = tightMaterial;
        Owner.RegisterTightScrew();
    }
}