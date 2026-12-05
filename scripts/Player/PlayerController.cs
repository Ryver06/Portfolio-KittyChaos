
using UnityEngine;
using UnityEngine.InputSystem;
using Random = UnityEngine.Random;

public class PlayerController : MonoBehaviour
{

 public static readonly int Hash_MovementValue = Animator.StringToHash("MovementValue");
 public static readonly int Hash_GroundValue = Animator.StringToHash("isGrounded");
 public static readonly int Hash_ActionTriggerValue = Animator.StringToHash("ActionTrigger");
 public static readonly int Hash_ActionIdValue = Animator.StringToHash("ActionId");
 public static readonly int Hash_isJumpingValue = Animator.StringToHash("isJumping");



 #region Input Actions

 public GameInput inputActions;
 private InputAction moveAction;
 private InputAction jumpAction;
 private InputAction attackAction;
 private InputAction runAction;
 private InputAction meowAction;


 #endregion

 #region Inspector

 [Header("Movement")] [SerializeField] private float walkSpeed = 5f;
 [SerializeField] private float runSpeed = 8f;
 [SerializeField] private float jumpPower = 10f;
 public bool isRunning;

 
 [Header("GroundCheck")] [SerializeField]
 private Vector2 boxSize;

 
 [SerializeField] private Vector2 boxOffset;
 [SerializeField] private LayerMask groundLayer;
 
 
 public AudioSource audioSource;
 public AudioClip[] meowSound;
 
 #endregion

 #region private Variables

 private Rigidbody2D rb;
 private BreakingObject breakingObject;
 private Vector2 moveInput;
 private float movementSpeed;

 private bool isFacingRight;

 private bool isJumping;
 private bool isGrounded;
 private bool canJump;
 private bool isAttacking;


 private Animator anim;



 #endregion

 #region Event Functions

  private void Awake()
   {
     movementSpeed = walkSpeed;
     canJump = true;
  

     rb = GetComponent<Rigidbody2D>();
     anim = GetComponent<Animator>();
     breakingObject = GetComponent<BreakingObject>();


     inputActions = new GameInput();
     moveAction = inputActions.Player.Move;
     jumpAction = inputActions.Player.Jump;
     attackAction = inputActions.Player.Attack;
     runAction = inputActions.Player.Run;
     meowAction = inputActions.Player.Meow;
   }

  private void OnEnable()
   {
    inputActions.Enable();
    moveAction.performed += Move;
    moveAction.canceled += Move;

    runAction.performed += Run;
    runAction.canceled += Run;

    jumpAction.performed += Jump;

    attackAction.performed += Attack;

    meowAction.performed += Meow;

   }

  private void FixedUpdate()
   {
    CheckGround();

    rb.velocity = new Vector2(moveInput.x * movementSpeed, rb.velocity.y);
  
    UpdateAnimator();
   }

   private void OnDisable()
   {
    inputActions.Disable();

    moveAction.performed -= Move;
    moveAction.canceled -= Move;

    runAction.performed -= Run;
    runAction.canceled -= Run;

    jumpAction.performed -= Jump;

    attackAction.performed -= Attack;

    meowAction.performed -= Meow;
   }

 #endregion

 #region Physics

 void CheckGround()
 {
  isGrounded = Physics2D.OverlapBox(boxOffset + (Vector2)transform.position, boxSize, 0f, groundLayer);
 }

 #endregion



 #region Animation Methods

// updates the animator in the fixed Update Method
 void UpdateAnimator()
 {
  anim.SetFloat(Hash_MovementValue, Mathf.Abs(rb.velocity.x));
  anim.SetBool(Hash_GroundValue, isGrounded);

 }


 ///you can call up the method and put in a number into the actionId. 
 /// the animation with the same actionId number gets played
 void AnimAction(int actionId)
 {
  anim.SetTrigger(Hash_ActionTriggerValue);
  anim.SetInteger(Hash_ActionIdValue, actionId);
 }


 public void AnimEvent_EndJump()
 {
  canJump = true;
 }

 public void AnimEvent_EndAttack()
 {
  movementSpeed = walkSpeed;
 }

 #endregion

 #region Input Methods

  // makes the player move when pressing A or D and turns them into the correct direction
 private void Move(InputAction.CallbackContext ctx)
   {
    moveInput = ctx.ReadValue<Vector2>();

      if (moveInput.x < 0) //Left
     {
       isFacingRight = false;
       transform.rotation = Quaternion.Euler(0, 180, 0);
     }
      else if (moveInput.x > 0) //Right
     {
       isFacingRight = true;
       transform.rotation = Quaternion.Euler(0, 0, 0);
     }
   }



  //is allowing the player to jump whenever he is grounded
   private void Jump(InputAction.CallbackContext ctx)
   {
      if (isGrounded)
      {
       isJumping = true;
       canJump = false;
       rb.AddForce(Vector2.up * jumpPower, ForceMode2D.Impulse);
       anim.SetTrigger(Hash_isJumpingValue);
      }

   }


   private void Run(InputAction.CallbackContext ctx)
   {
    isRunning = !isRunning;
    //movement speed = question     if it's true   or    if it's false
    movementSpeed = isRunning ? runSpeed : walkSpeed;
   }
   
   // sets the player's movementSpeed to 0 and Invokes the method Breaking int the breakingObject script
   private void Attack(InputAction.CallbackContext ctx)
   {
    AnimAction(5);
    movementSpeed = 0f;
    breakingObject.Breaking();
  
   }

   private void Meow(InputAction.CallbackContext ctx)
   {
    PlayRandomSound(meowSound);
   }


 #endregion

 #region Gizmos

  // Draws a box on the player and goes from red to green when it touches the ground
   private void OnDrawGizmos()
   {
    Gizmos.color = isGrounded ? Color.green : Color.red;

    Gizmos.DrawWireCube(boxOffset + (Vector2)transform.position, boxSize);
   }

 #endregion
 
 
 
 
  /// <summary>
  /// ///Plays a random sound between 0 and the length of the Array
  /// </summary>
   void PlayRandomSound(AudioClip[] audioClips)
   {
    int index = Random.Range(0, audioClips.Length);
    audioSource.PlayOneShot(audioClips[index]);
   }
}