using Fusion;
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PulsePlayPlayer : NetworkBehaviour
{
    [SerializeField] private float moveSpeed = 6f;
    [SerializeField] private float gravity = -22f;
    [SerializeField] private float jumpHeight = 1.4f;
    [SerializeField] private Transform cameraPivot;

    private CharacterController controller;
    private float verticalVelocity;
    private float yaw;
    private float pitch = 15f;
    private Vector2 touchMove;
    private bool jumpQueued;
    private bool placeQueued;
    private bool removeQueued;

    public override void Spawned()
    {
        controller = GetComponent<CharacterController>();
        if (Object.HasStateAuthority)
        {
            var cam = Camera.main;
            if (cam != null)
            {
                cam.transform.SetParent(cameraPivot, false);
                cam.transform.localPosition = new Vector3(0, 2.8f, -5.5f);
                cam.transform.localRotation = Quaternion.Euler(15, 0, 0);
            }
        }
    }

    private void Update()
    {
        if (Object == null || !Object.HasStateAuthority) return;

        Vector2 keyboard = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
        Vector2 move = keyboard.sqrMagnitude > 0.01f ? keyboard : touchMove;
        move = Vector2.ClampMagnitude(move, 1f);

        yaw += Input.GetAxis("Mouse X") * 2.5f;
        pitch = Mathf.Clamp(pitch - Input.GetAxis("Mouse Y") * 2f, -10f, 55f);
        transform.rotation = Quaternion.Euler(0, yaw, 0);
        if (cameraPivot != null) cameraPivot.localRotation = Quaternion.Euler(pitch, 0, 0);

        Vector3 direction = transform.forward * move.y + transform.right * move.x;
        if (controller != null)
        {
            if (controller.isGrounded && verticalVelocity < 0) verticalVelocity = -2f;
            if (jumpQueued && controller.isGrounded)
                verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
            verticalVelocity += gravity * Time.deltaTime;
            controller.Move((direction * moveSpeed + Vector3.up * verticalVelocity) * Time.deltaTime);
        }
        jumpQueued = false;

        if (placeQueued)
        {
            var launcher = FindObjectOfType<PulsePlayLauncher>();
            if (launcher != null)
            {
                Vector3 p = transform.position + transform.forward * 3f;
                p.y = Mathf.Round(p.y);
                launcher.PlaceBlock(p);
            }
        }
        if (removeQueued)
        {
            var ray = new Ray(cameraPivot.position, cameraPivot.forward);
            if (Physics.Raycast(ray, out RaycastHit hit, 7f))
            {
                var block = hit.collider.GetComponentInParent<PulsePlayBlock>();
                if (block != null) block.TryRemove();
            }
        }
        placeQueued = removeQueued = false;
    }

    public void SetTouchMove(Vector2 value) => touchMove = Vector2.ClampMagnitude(value, 1f);
    public void QueueJump() => jumpQueued = true;
    public void QueuePlace() => placeQueued = true;
    public void QueueRemove() => removeQueued = true;
}
