using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class DogWalking : MonoBehaviour
{
    [Header("Timing sec")]
    [SerializeField] Vector2 idleTime = new Vector2(2f, 3f);
    [SerializeField] Vector2 walkTime = new Vector2(3f, 4f);

    [Header("Movement")]
    [SerializeField] float walkSpeed = 1f;
    [SerializeField] float turnSpeed = 150f;
    [SerializeField] float gravity = -20f;

    [Header("Turning")]
    [Range(0f, 1f)][SerializeField] float turnAroundChance = 0.5f;

    [Header("Animator values (match your Blend Tree)")]
    [SerializeField] float walkVert = 1f;
    [SerializeField] float walkState = 0f;
    [SerializeField] float dampTime = 0.1f;

    CharacterController cc;
    Animator anim;
    bool walking;
    float timer, targetYaw, yVel;

    static readonly int VertID = Animator.StringToHash("Vert");
    static readonly int StateID = Animator.StringToHash("State");

    void Awake()
    {
        cc = GetComponent<CharacterController>();
        anim = GetComponent<Animator>();
    }

    void Start() => StartIdle();

    void Update()
    {
        timer -= Time.deltaTime;

        if (timer <= 0f)
        {
            if (walking) StartIdle();
            else StartWalk();
        }

        // Smoothly rotate toward target direction
        float newYaw = Mathf.MoveTowardsAngle(transform.eulerAngles.y, targetYaw, turnSpeed * Time.deltaTime);
        transform.rotation = Quaternion.Euler(0f, newYaw, 0f);

        bool facingTarget = Mathf.Abs(Mathf.DeltaAngle(newYaw, targetYaw)) < 10f;
        bool moving = walking && facingTarget;

        // Gravity
        if (cc.isGrounded && yVel < 0f) yVel = -2f;
        yVel += gravity * Time.deltaTime;

        Vector3 velocity = (moving ? transform.forward * walkSpeed : Vector3.zero) + Vector3.up * yVel;
        cc.Move(velocity * Time.deltaTime);

        // Animator
        anim.SetFloat(VertID, moving ? walkVert : 0f, dampTime, Time.deltaTime);
        anim.SetFloat(StateID, walkState, dampTime, Time.deltaTime);
    }

    void StartWalk()
    {
        walking = true;
        timer = Random.Range(walkTime.x, walkTime.y);

        float currentYaw = transform.eulerAngles.y;
        targetYaw = Random.value < turnAroundChance ? currentYaw + 180f + Random.Range(-30f, 30f) : currentYaw + Random.Range(-90f, 90f);
    }

    void StartIdle()
    {
        walking = false;
        timer = Random.Range(idleTime.x, idleTime.y);
    }
}