using UnityEngine;

public class PlayerMotor : MonoBehaviour
{
    private CharacterController controller;
    private Vector3 playerVelocity;
    private bool isGrounded;

    [Header("Movement")]
    public float walkSpeed = 5f;
    public float sprintSpeed = 9f;
    public float crouchSpeed = 2.5f;
    public float gravity = -9.8f;
    public float jumpHeight = 3f;

    [Header("Crouch")]
    public float standHeight = 2f;
    public float crouchHeight = 1f;
    public float crouchCamHeight = 0.5f;
    private float standCamHeight;

    public bool isSprinting = false;
    public bool isCrouching = false;
    public float speed;
    private Camera cam;

    public void Awake()
    {
        Physics.IgnoreLayerCollision(11, 19, true);
        Physics.IgnoreLayerCollision(19, 11, true);
    }

    void Start()
    {
        controller = GetComponent<CharacterController>();
        int playerLayer = gameObject.layer;
        int enemyLayer = LayerMask.NameToLayer("Enemy");
        Debug.Log($"Player layer: {playerLayer} ({LayerMask.LayerToName(playerLayer)})");
        Debug.Log($"Enemy layer: {enemyLayer}");
        Physics.IgnoreLayerCollision(playerLayer, enemyLayer, true);

        cam = GetComponentInChildren<Camera>(true); // true = βρισκει και disabled
        if (cam != null)
            standCamHeight = cam.transform.localPosition.y;

        speed = walkSpeed;
    }

    void Update()
    {
        isGrounded = controller.isGrounded;
    }

    public void ProcessMove(Vector2 input)
    {
        Vector3 moveDirection = new Vector3(input.x, 0, input.y);
        controller.Move(transform.TransformDirection(moveDirection) * speed * Time.deltaTime);
        playerVelocity.y += gravity * Time.deltaTime;
        if (isGrounded && playerVelocity.y < 0)
            playerVelocity.y = -2f;
        controller.Move(playerVelocity * Time.deltaTime);
    }

    public void Jump()
    {
        if (isGrounded && !isCrouching)
            playerVelocity.y = Mathf.Sqrt(jumpHeight * -3.0f * gravity);
    }

    public void Sprint(bool sprinting)
    {
        if (isCrouching) return;
        isSprinting = sprinting;
        speed = isSprinting ? sprintSpeed : walkSpeed;
    }

    public void Crouch(bool crouching)
    {
        isCrouching = crouching;
        if (cam == null) cam = GetComponentInChildren<Camera>(true);

        if (isCrouching)
        {
            controller.height = crouchHeight;
            speed = crouchSpeed;
            if (cam != null)
                cam.transform.localPosition = new Vector3(
                    cam.transform.localPosition.x,
                    standCamHeight - crouchCamHeight,
                    cam.transform.localPosition.z);
        }
        else
        {
            controller.height = standHeight;
            speed = walkSpeed;
            if (cam != null)
                cam.transform.localPosition = new Vector3(
                    cam.transform.localPosition.x,
                    standCamHeight,
                    cam.transform.localPosition.z);
        }
    }

    void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if (hit.gameObject.layer == LayerMask.NameToLayer("Enemy"))
        {
            Rigidbody rb = hit.collider.attachedRigidbody;
            if (rb != null)
            {
                rb.velocity = Vector3.zero;
                rb.angularVelocity = Vector3.zero;
            }
        }
    }
}