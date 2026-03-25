using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class movementPlayer : MonoBehaviour
{
    Animator animator;
    int walkingHash;

    public float speed = 3f;
    public float turnSpeed = 100f; // degrees per second for turning

    void Start()
    {
        animator = GetComponent<Animator>();
        walkingHash = Animator.StringToHash("walking");
    }

    void Update()
    {
        bool isWalkingOn = animator.GetBool("isWalkingOn");
        bool walking = animator.GetBool(walkingHash);

        bool forwardPressed = Input.GetKey(KeyCode.W);
        bool walkingOnPressed = Input.GetKey(KeyCode.A);
        bool walkingRightPressed = Input.GetKey(KeyCode.D);

        // --- YOUR ORIGINAL LOGIC ---

        if (!walking && forwardPressed)
        {
            animator.SetBool(walkingHash, true);
        }

        if (walking && !forwardPressed)
        {
            animator.SetBool(walkingHash, false);
        }

        if (!isWalkingOn && (forwardPressed && walkingOnPressed))
        {
            animator.SetBool("isWalkingOn", true);
        }

        if (isWalkingOn && (!forwardPressed || !walkingOnPressed))
        {
            animator.SetBool("isWalkingOn", false);
        }

        // --- ONLY ADD THIS PART ---

        if (forwardPressed && walkingOnPressed)
        {
            // Move forward
            transform.position += transform.forward * speed * Time.deltaTime;

            // Turn left if pressing A
            transform.Rotate(0, -turnSpeed * Time.deltaTime, 0);
        }

        if (forwardPressed && walkingRightPressed)
        {
            // Move forward
            transform.position += transform.forward * speed * Time.deltaTime;

            // Turn right if pressing D
            transform.Rotate(0, turnSpeed * Time.deltaTime, 0);
        }
    }
}