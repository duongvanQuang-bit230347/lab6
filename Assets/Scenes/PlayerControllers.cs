using UnityEngine;

public class PlayerControllers : MonoBehaviour
{
    private Animator anim;
    private float currentSpeed;

    private int speedHash;
    private int attackHash;

    void Start()
    {
        anim = GetComponent<Animator>();

        speedHash = Animator.StringToHash("Speed");
        attackHash = Animator.StringToHash("Attack");
    }

    void Update()
    {
        float move = Input.GetAxis("Horizontal");
        float speed = Mathf.Abs(move);

        if (speed != currentSpeed)
        {
            anim.SetFloat(speedHash, speed);
            currentSpeed = speed;
        }

        if (Input.GetKeyDown(KeyCode.Space))
        {
            anim.SetTrigger(attackHash);
        }

        transform.Translate(Vector3.right * move * 3f * Time.deltaTime);
    }
}