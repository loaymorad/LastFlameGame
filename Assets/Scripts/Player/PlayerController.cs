using UnityEngine;

[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(FlameSystem))]
public class PlayerController : MonoBehaviour
{
    [Header("Speeds (units/sec)")]
    public float walkSpeed = 3.5f;
    public float sprintBonus = 1.5f;
    public float crouchPenalty = 1.0f;
    public float turnSpeed = 720f;
    public bool IsCrouching { get; private set; }
    public bool IsSprinting { get; private set; }
    public bool IsMoving { get; private set; }
    public float CurrentSpeed { get; private set; }

    CharacterController cc;
    FlameSystem flame;
    Animator anim;
    public bool inputEnabled = true;

public GameBalanceConfig balance;
    void Awake()
    {
        cc = GetComponent<CharacterController>();
        flame = GetComponent<FlameSystem>();
        anim = GetComponentInChildren<Animator>();
        
        
if (balance != null) { walkSpeed = balance.walkSpeed; sprintBonus = balance.sprintBonus; crouchPenalty = balance.crouchPenalty; }

    }

    void Update()
    {
        Vector3 input = Vector3.zero;
        if (inputEnabled)
            input = new Vector3(Input.GetAxisRaw("Horizontal"), 0f, Input.GetAxisRaw("Vertical")).normalized;

        IsMoving = input.sqrMagnitude > 0.01f;
        IsCrouching = inputEnabled && (Input.GetKey(KeyCode.Space) || Input.GetKey(KeyCode.LeftControl));
        IsSprinting = inputEnabled && IsMoving && !IsCrouching && Input.GetKey(KeyCode.LeftShift);
        flame.IsSprinting = IsSprinting;

        float speed = walkSpeed + (IsSprinting ? sprintBonus : 0f) - (IsCrouching ? crouchPenalty : 0f);
        CurrentSpeed = IsMoving ? speed : 0f;

        Vector3 move = input * speed;
        move.y = -2f; // keeps the controller grounded
        cc.Move(move * Time.deltaTime);

        if (IsMoving)
        {
            Quaternion target = Quaternion.LookRotation(input, Vector3.up);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, target, turnSpeed * Time.deltaTime);
        }

        if (anim != null)
        {
            anim.SetFloat("Speed", CurrentSpeed);
            anim.SetBool("Crouching", IsCrouching);
        }
    }
}
