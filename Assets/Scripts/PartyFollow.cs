using System.Collections.Generic;
using UnityEngine;

public class PartyFollow : MonoBehaviour
{
    private struct PositionStep
    {
        public Vector3 position;
        public Vector3 direction;
        public bool isMoving;
    }

    [Header("Target Setup")]
    public Transform leader;
    public int delaySteps = 15;
    public float stoppingDistance = 1.2f;
    public float moveSpeed = 5f; // Match or slightly exceed your leader's speed

    [Header("Animation Parameters")]
    public string horizontalParam = "Horizontal";
    public string verticalParam = "Vertical";
    public string lastHorizontalParam = "LastHorizontal";
    public string lastVerticalParam = "LastVertical";
    public string isMovingBoolParam = "IsMoving";

    private Queue<PositionStep> positionHistory = new Queue<PositionStep>();
    private Animator anim;
    private Vector3 leaderLastPosition;
    private Vector3 targetMovePosition;
    private bool hasTargetPosition = false;

    void Start()
    {
        anim = GetComponentInChildren<Animator>();
        if (leader != null)
        {
            leaderLastPosition = leader.position;
            targetMovePosition = transform.position;
        }
    }

    void FixedUpdate()
    {
        if (leader == null) return;

        // 1. Calculate leader movement vector
        Vector3 leaderMovement = leader.position - leaderLastPosition;
        leaderLastPosition = leader.position;

        bool leaderIsMovingNow = leaderMovement.sqrMagnitude > 0.0001f;

        // 2. Package leader's data
        PositionStep currentStep;
        currentStep.position = leader.position;
        currentStep.isMoving = leaderIsMovingNow;
        currentStep.direction = Vector3.zero;

        if (currentStep.isMoving)
        {
            currentStep.direction.x = Mathf.Abs(leaderMovement.x) > Mathf.Abs(leaderMovement.y) ? Mathf.Sign(leaderMovement.x) : 0f;
            currentStep.direction.y = Mathf.Abs(leaderMovement.y) >= Mathf.Abs(leaderMovement.x) ? Mathf.Sign(leaderMovement.y) : 0f;
        }

        // Always record history while the leader moves to maintain a smooth trail
        if (leaderIsMovingNow)
        {
            positionHistory.Enqueue(currentStep);
        }

        // 3. Process the queue to find the next target position
        if (positionHistory.Count > delaySteps)
        {
            PositionStep delayedStep = positionHistory.Dequeue();

            // Only update our target position if we are outside the stopping bubble
            if (Vector3.Distance(transform.position, leader.position) > stoppingDistance)
            {
                targetMovePosition = delayedStep.position;
                hasTargetPosition = true;

                // Keep animations going while we travel through past steps
                UpdateAnimator(delayedStep.isMoving, delayedStep.direction);
            }
        }

        // 4. Smoothly step towards the target position (NO TELEPORTING)
        if (hasTargetPosition)
        {
            float distanceToTarget = Vector3.Distance(transform.position, targetMovePosition);

            if (distanceToTarget > 0.01f)
            {
                // Smooth frame-rate independent physics step
                transform.position = Vector3.MoveTowards(transform.position, targetMovePosition, moveSpeed * Time.fixedDeltaTime);
            }
            else
            {
                hasTargetPosition = false;

                // Go idle only if the leader has stopped and we have caught up
                if (!leaderIsMovingNow)
                {
                    UpdateAnimator(false, Vector3.zero);
                }
            }
        }
        else if (!leaderIsMovingNow)
        {
            UpdateAnimator(false, Vector3.zero);
        }
    }

    void UpdateAnimator(bool isMoving, Vector3 direction)
    {
        if (anim == null) return;

        anim.SetBool(isMovingBoolParam, isMoving);

        if (isMoving)
        {
            anim.SetFloat(horizontalParam, direction.x);
            anim.SetFloat(verticalParam, direction.y);

            anim.SetFloat(lastHorizontalParam, direction.x);
            anim.SetFloat(lastVerticalParam, direction.y);
        }
        else
        {
            anim.SetFloat(horizontalParam, 0f);
            anim.SetFloat(verticalParam, 0f);
        }

        anim.Update(0f);
    }
}
