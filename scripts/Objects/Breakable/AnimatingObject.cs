
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Serialization;

public class AnimatingObject : MonoBehaviour
{
 public static readonly int Hash_FallValue = Animator.StringToHash("isFalling");
 public static readonly int Hash_GroundValue = Animator.StringToHash("isGrounded");
 

 
 [Header("GroundCheck")] 
 [SerializeField] private Vector2 boxSize;
 [SerializeField] private Vector2 boxOffset;
 [SerializeField] private LayerMask groundLayer;

 [FormerlySerializedAs("isBroken")] [Header("Breaking")] 
 public bool canBeBroken;
 public float fallingTime;
 public float breakingTime = 1f;
 public LayerMask ply;
 public string playerPrefKey;
 public AudioSource audioSource;
 public AudioClip breakingSound;
 public UnityEvent OnBreak;


 
 private Animator anim;
 private Collider2D cl;
 private Rigidbody2D rb;
 public bool isGrounded;
 public bool preventCollision;

 void Start()
 {
  
  // checks if the gameObject has the playerPrefKey and the number 0, if it does not have the number 0 but has the key, 
  //the gameobject will be turned off
  if (PlayerPrefs.HasKey(playerPrefKey))
  {
   print($"Keyvalue: {PlayerPrefs.GetInt(playerPrefKey)}");
   gameObject.SetActive(PlayerPrefs.GetInt(playerPrefKey) == 0);
  }
 }

 private void Awake()
 {
  anim = GetComponent<Animator>();
  cl = GetComponent<Collider2D>();
  rb = GetComponent<Rigidbody2D>();
 }
 
 private void FixedUpdate()
 {
  CheckGround();
 }

 private void LateUpdate()
 {
  UpdateAnimator();
 }

 // checks if the collider is disabled and enables it as soon as the fallingTime has passed.
 public void FallingDown()
 {
  preventCollision = true;
  isGrounded = false;
  cl.enabled = false;
  anim.SetTrigger(Hash_FallValue);

  Invoke("TurnColliderOn", fallingTime);
  Invoke("ExcludePlayer", breakingTime);
  canBeBroken = true;
  SetInt(playerPrefKey, 1);
 }




 #region Physics

 void CheckGround()
 {
  isGrounded = Physics2D. OverlapBox(boxOffset + (Vector2)transform.position, boxSize, 0f, groundLayer) && !preventCollision;
 }

 void OnCollisionEnter2D(Collision2D col)
 {
  if (canBeBroken)
  {
   OnBreak?.Invoke();
  }
 }
 
 #endregion
 
 
 #region Gizmos

// Draws a box for the Object and goes from red to green when the box touches the ground
 private void OnDrawGizmos()
 {
  Gizmos.color = isGrounded ? Color.green : Color.red;

  Gizmos.DrawWireCube(boxOffset + (Vector2)transform.position, boxSize);
 }
 #endregion

 #region animation Events
 
 
 // plays the breaking animation when the Objects hits the ground
 void UpdateAnimator()
 {
  anim.SetBool(Hash_GroundValue, isGrounded);
 }
 
 

 public void AnimEvent_PlayBreakingSound()
 {
  audioSource.PlayOneShot(breakingSound);
 }
 #endregion
 
 
 
 /// turns the collider of the gameObject back on
 
 public void TurnColliderOn()
 {
  preventCollision = false;
  cl.enabled = true;
 }

 
 /// Excludes the player from the collider, so that the player can walk through the collider and collect the treat
 
 public void ExcludePlayer()
 {
  cl.excludeLayers = ply;
 }
 
 

 public void SetInt(string KeyName, int Value)
 {
  PlayerPrefs.SetInt(KeyName, Value);
  PlayerPrefs.Save();
 }
 
 
 
 
}
