using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class FPSController : MonoBehaviour
{
    public Camera playerCamera;
    public float walkSpeed = 6f;
    public float runSpeed = 12f;
    public float jumpPower = 7f;
    public float gravity = 10f;
    
    public float lookSpeed = 2f;
    public float lookXLimit = 45f;
    
    public float dashSpeed = 20f;
    public float dashDuration = 0.2f;

    [SerializeField, Min(0f)] private float shieldKnockbackForce = 8f;
    [SerializeField, Min(0f)] private float shieldStunDuration = 1.5f;
    [SerializeField, Min(0f)] private float rubblePushForce = 5f;

    private float dashTimeRemaining;
    private Vector3 dashDirection;
    private bool shieldDashActive;
    private readonly HashSet<EnemyHealth> enemiesHitThisDash = new HashSet<EnemyHealth>();

    private Vector3 moveDirection = Vector3.zero;
    private float rotationX;

    public bool canMove = true;

    
    private CharacterController characterController;
    private BarsFunctionality barsFunctionality;
    private int jumpsRemaining;

    void Start()
    {
        characterController = GetComponent<CharacterController>();
        barsFunctionality = GetComponent<BarsFunctionality>();
        if (barsFunctionality == null)
        {
            Debug.LogError("FPSController needs BarsFunctionality on the same GameObject.", this);
        }

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {

        #region Handles Movment
        Vector3 forward = transform.TransformDirection(Vector3.forward);
        Vector3 right = transform.TransformDirection(Vector3.right);
        // Press Left Shift to run
        bool isRunning = Input.GetKey(KeyCode.LeftShift);
        float curSpeedX = canMove ? (isRunning ? runSpeed : walkSpeed) * Input.GetAxis("Vertical") : 0;
        float curSpeedY = canMove ? (isRunning ? runSpeed : walkSpeed) * Input.GetAxis("Horizontal") : 0;
        float movementDirectionY = moveDirection.y;

        moveDirection = (forward * curSpeedX) + (right * curSpeedY);

        Vector3 horizontalMove = new Vector3(moveDirection.x, 0f, moveDirection.z);
        if (Input.GetKeyDown(KeyCode.LeftControl) && horizontalMove.sqrMagnitude > 0.01f)
        {
            dashDirection = horizontalMove.normalized;
            dashTimeRemaining = dashDuration;
            shieldDashActive = barsFunctionality != null &&
                barsFunctionality.HasShieldInRightHand;
            enemiesHitThisDash.Clear();
        }

        bool dashingThisFrame = false;
        if (dashTimeRemaining > 0f)
        {
            dashingThisFrame = true;
            moveDirection.x = dashDirection.x * dashSpeed;
            moveDirection.z = dashDirection.z * dashSpeed;
            dashTimeRemaining = Mathf.Max(0f, dashTimeRemaining - Time.deltaTime);
        }

        #endregion

        #region Handles Jumping
        moveDirection.y = movementDirectionY;

        if (characterController.isGrounded)
        {
            jumpsRemaining = 2;
        }

        if (Input.GetButtonDown("Jump") && canMove)
        {
            bool isGroundJump = characterController.isGrounded;
            bool canDoubleJump = jumpsRemaining > 0 &&
                barsFunctionality != null &&
                barsFunctionality.HasBloodForDoubleJump;

            if (isGroundJump || canDoubleJump)
            {
                moveDirection.y = jumpPower;
                jumpsRemaining--;
            }
        }

        if (!characterController.isGrounded)
        {
            moveDirection.y -= gravity * Time.deltaTime;
        }

        #endregion

       
        #region Handles Rotation
        characterController.Move(moveDirection * Time.deltaTime);

        if (dashingThisFrame && shieldDashActive)
        {
            CheckShieldDashHits();
        }
        else if (!dashingThisFrame)
        {
            shieldDashActive = false;
        }

        if (canMove)
        {
            rotationX += -Input.GetAxis("Mouse Y") * lookSpeed;
            rotationX = Mathf.Clamp(rotationX, -lookXLimit, lookXLimit);
            playerCamera.transform.localRotation = Quaternion.Euler(rotationX, 0, 0);
            transform.rotation *= Quaternion.Euler(0, Input.GetAxis("Mouse X") * lookSpeed, 0);
        }

        #endregion
    }

    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        Rigidbody body = hit.collider.attachedRigidbody;
        if (body == null || body.isKinematic)
        {
            return;
        }

        Vector3 pushDirection = hit.moveDirection;
        pushDirection.y = 0f;

        if (pushDirection.sqrMagnitude > 0.001f)
        {
            body.AddForce(pushDirection.normalized * rubblePushForce, ForceMode.Impulse);
        }
    }

    private void CheckShieldDashHits()
    {
        Vector3 hitCheckPosition = characterController.bounds.center +
            dashDirection * (characterController.radius + 0.2f);
        Collider[] nearbyColliders = Physics.OverlapSphere(
            hitCheckPosition,
            characterController.radius + 0.3f,
            Physics.DefaultRaycastLayers,
            QueryTriggerInteraction.Collide);

        foreach (Collider nearbyCollider in nearbyColliders)
        {
            EnemyHealth enemyHealth = nearbyCollider.GetComponentInParent<EnemyHealth>();
            if (enemyHealth == null || !enemiesHitThisDash.Add(enemyHealth))
            {
                continue;
            }

            EnemyMovement enemyMovement = enemyHealth.GetComponentInParent<EnemyMovement>();
            if (enemyMovement != null)
            {
                Vector3 knockbackDirection =
                    enemyHealth.transform.position - transform.position;
                knockbackDirection.y = 0f;

                if (knockbackDirection.sqrMagnitude < 0.001f)
                {
                    knockbackDirection = dashDirection;
                }

                enemyMovement.KnockBack(
                    knockbackDirection.normalized,
                    shieldKnockbackForce,
                    shieldStunDuration);
            }

            enemyHealth.TakeDamage(20);
        }
    }
}