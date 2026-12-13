using Fusion;
using UnityEngine;

public class PulsePlayBlock : NetworkBehaviour
{
    public void TryRemove()
    {
        if (Object != null && Object.HasStateAuthority)
        {
            var launcher = FindObjectOfType<PulsePlayLauncher>();
            if (launcher != null) launcher.RemoveBlock(Object);
        }
    }
}
