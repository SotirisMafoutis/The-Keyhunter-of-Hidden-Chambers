using UnityEngine;

public class PlayerAnimatorController : MonoBehaviour
{
    private Animator animator;
    private CharacterController controller;
    public PlayerMotor motor;

    [Header("Ground Check Settings")]
    [SerializeField] private LayerMask groundLayer; // Βάλε εδώ το Layer του εδάφους
    [SerializeField] private float groundCheckDistance = 0.2f;
    private bool isActuallyGrounded;

    void Start()
    {
        animator = GetComponentInChildren<Animator>();
        controller = GetComponent<CharacterController>();
        motor = GetComponent<PlayerMotor>();
    }

    void Update()
    {
        // 1. Σταθερός έλεγχος εδάφους με Raycast/SphereCast αντί για το απλό controller.isGrounded
        isActuallyGrounded = CheckIfGrounded();

        // 2. Υπολογισμός ταχύτητας
        Vector3 horizontalVelocity = new Vector3(controller.velocity.x, 0, controller.velocity.z);
        float speed = horizontalVelocity.magnitude;

        // 3. Ενημέρωση Animator
        animator.SetFloat("Speed", speed);
        animator.SetBool("IsGrounded", isActuallyGrounded);
        animator.SetBool("IsCrouching", motor.isCrouching);

        // 4. Προαιρετικό: Έλεγχος για "Falling" αν η ταχύτητα Y είναι αρνητική
        // animator.SetFloat("VerticalVelocity", controller.velocity.y);
    }

    private bool CheckIfGrounded()
    {
        // Αν το CharacterController λέει ότι πατάμε, το δεχόμαστε
        if (controller.isGrounded) return true;

        // Αν το controller χάσει το έδαφος, ρίχνουμε μια αόρατη ακτίνα (Raycast) προς τα κάτω 
        // για να δούμε αν το έδαφος είναι όντως μακριά ή αν είναι απλά ένα μικρό "κενό".
        return Physics.Raycast(transform.position, Vector3.down, groundCheckDistance, groundLayer);
    }
}