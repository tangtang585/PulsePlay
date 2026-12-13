using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class PulsePlayMobileUI : MonoBehaviour
{
    [SerializeField] private PulsePlayLauncher launcher;
    [SerializeField] private Text statusText;
    [SerializeField] private GameObject joinPanel;

    private PulsePlayPlayer localPlayer;

    private void Update()
    {
        if (statusText != null && launcher != null) statusText.text = launcher.Status;
        if (localPlayer == null)
            localPlayer = FindObjectOfType<PulsePlayPlayer>();
    }

    public void Join() => launcher?.JoinSandbox();
    public void Leave() => launcher?.LeaveSandbox();
    public void Jump() => localPlayer?.QueueJump();
    public void Place() => localPlayer?.QueuePlace();
    public void Remove() => localPlayer?.QueueRemove();

    public void SetMoveX(float x)
    {
        if (localPlayer != null) localPlayer.SetTouchMove(new Vector2(x, 0));
    }

    public void SetMoveY(float y)
    {
        if (localPlayer != null) localPlayer.SetTouchMove(new Vector2(0, y));
    }
}
