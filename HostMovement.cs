using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HostMovement : MonoBehaviour
{
    public float speed = 2f;
    public float turnSpeed = 100f;

    private bool isWalking = true;
    private float actionCounter = 0f;

    public float minWalkTime = 5f;  // walk for at least 5 seconds
    public float maxWalkTime = 10f; // walk up to 10 seconds
    public float minTurnTime = 1f;  // pause/turn time
    public float maxTurnTime = 3f;

    private Animator animator;

    void Start()
    {
        animator = GetComponent<Animator>();
        ChooseNextAction();
    }

    void Update()
    {
        if (isWalking)
        {
            // Move forward
            transform.position += transform.forward * speed * Time.deltaTime;

            actionCounter -= Time.deltaTime;
            if (actionCounter <= 0)
            {
                // Switch to turning/pause
                isWalking = false;
                actionCounter = Random.Range(minTurnTime, maxTurnTime);
            }
        }
        else
        {
            // Turn randomly while paused
            float turnDirection = Random.Range(-1f, 1f);
            transform.Rotate(0, turnDirection * turnSpeed * Time.deltaTime, 0);

            actionCounter -= Time.deltaTime;
            if (actionCounter <= 0)
            {
                // Start walking again
                ChooseNextAction();
            }
        }

        // Animate walking
        if (animator != null)
        {
            animator.SetBool("walking", isWalking);
        }
    }

    void ChooseNextAction()
    {
        isWalking = true;
        actionCounter = Random.Range(minWalkTime, maxWalkTime);

        // Optional: rotate a little before walking
        float randomAngle = Random.Range(-45f, 45f);
        transform.Rotate(0, randomAngle, 0);
    }
}