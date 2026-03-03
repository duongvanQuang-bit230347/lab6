using UnityEngine;

public class PlayerController_Optimized : MonoBehaviour
{
    private Animator animator;
    private int speedHash;
    private int attackHash;

    private float currentSpeed = 0f;

    void Start()
    {
        animator = GetComponent<Animator>();
        speedHash = Animator.StringToHash("Speed");
        attackHash = Animator.StringToHash("Attack");
    }

    void Update()
    {
        float move = Input.GetAxis("Horizontal");
        float newSpeed = Mathf.Abs(move);
        if (newSpeed != currentSpeed)
        {
            animator.SetFloat(speedHash, newSpeed);
            currentSpeed = newSpeed;
        }

        transform.Translate(Vector3.right * move * 5f * Time.deltaTime);
        if (Input.GetKeyDown(KeyCode.Space))
        {
            animator.SetTrigger(attackHash);
        }
    }
}