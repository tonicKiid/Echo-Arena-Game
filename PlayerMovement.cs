using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")]
    public float speed = 3f;
    public float turnSpeed = 100f;

    [Header("Controls")]
    public KeyCode forwardKey;
    public KeyCode backwardKey;
    public KeyCode leftKey;
    public KeyCode rightKey;

    [Header("Animation")]
    public Animator animator;

    private int walkingHash;

    void Start()
    {
        if (animator == null)
            animator = GetComponent<Animator>();

        walkingHash = Animator.StringToHash("walking");
    }

    void Update()
    {
        // --- INPUT ---
        bool forward = Input.GetKey(forwardKey);
        bool backward = Input.GetKey(backwardKey);
        bool left = Input.GetKey(leftKey);
        bool right = Input.GetKey(rightKey);

        // --- ANIMATION ---
        bool isWalking = forward || backward;
        animator.SetBool(walkingHash, isWalking);

        // --- MOVEMENT ---
        if (forward)
            transform.position += transform.forward * speed * Time.deltaTime;

        if (backward)
            transform.position -= transform.forward * speed * Time.deltaTime;

        if (left)
            transform.Rotate(0, -turnSpeed * Time.deltaTime, 0);

        if (right)
            transform.Rotate(0, turnSpeed * Time.deltaTime, 0);
    }
}