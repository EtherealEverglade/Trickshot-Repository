using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

public class BulletScript : MonoBehaviour
{
    private Rigidbody rb;
    private InputAction myMoveAction;
    private InputAction LTurnAction;
    private InputAction RTurnAction;
    //private InputAction dodgeAction;
    private InputAction dashAction;
    //private InputAction shootAction;

    private bool LTurnPressed;
    private bool LTurnHeld;
    private bool LTurnReleased;

    private bool RTurnPressed;
    private bool RTurnHeld;
    private bool RTurnReleased;

    private bool DashHeld;

    //private bool ShootPressed;

    private float bulletSpeed = 45f;
    private float normalSpeed = 45f; 
    private float dashSpeed = 80f;
    private float horiTurnSpeed = 150f;
    private float vertTurnSpeed = 100f;
    private float triggerTurnMultiply = 1.6f;

    [Header("Tilt Limits")]
    public float minTilt = -45f;
    public float maxTilt = 45f;

    public float currentYaw;
    private float currentTilt;

    /*
    [Header("Dodge")]
    private float dodgeSpeed = 200f;
    private float dodgeDuration = 0.1f;
    private float dodgeCooldown = 0.5f;

    private bool canDodge = true;
    */

    [SerializeField] private GameManager gameManager;
    [SerializeField] private ScoreManager scoreManager;

    private bool isFalling = false;

    public GameObject HitEffect;



    [Header("Out of Bounds")]
    [SerializeField] private float timeBeforeDeath = 3f;
    private float outOfBoundsTimer = 0f;
    private bool isOutOfBounds = false;

    // Tracks overlapping Border triggers
    private HashSet<Collider> borderColliders = new HashSet<Collider>();

    private OutOfBoundsManager outOfBoundsManager;

    [Header("Gas Meter")]
    private float gasMeter = 30f;
    private float maxGasMeter = 30f;

    [SerializeField] private Image radialIndicatorUI = null;
    private float gasMultiplier = 1f;

    [SerializeField] private LevelManager levelManager;


    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.useGravity = false;
        rb.isKinematic = true;

        myMoveAction = InputSystem.actions.FindAction("Move");
        LTurnAction = InputSystem.actions.FindAction("LeftTurn");
        RTurnAction = InputSystem.actions.FindAction("RightTurn");
        //dodgeAction = InputSystem.actions.FindAction("Dodge");
        dashAction = InputSystem.actions.FindAction("Dash");
        //shootAction = InputSystem.actions.FindAction("Shoot");


        Vector3 angles = transform.eulerAngles;
        currentYaw = angles.y;
        currentTilt = angles.x;

        if (currentTilt > 180f)
            currentTilt -= 360f;


        if (gameManager == null)
        {
            gameManager = FindFirstObjectByType<GameManager>();
        }

        if (scoreManager == null)
        {
            scoreManager = FindFirstObjectByType<ScoreManager>();
        }

        radialIndicatorUI = GameObject.FindGameObjectWithTag("GasMeter").GetComponent<Image>();

        HitEffect.SetActive(false);

        outOfBoundsManager = FindFirstObjectByType<OutOfBoundsManager>();

        gasMeter = maxGasMeter;
    }

    void Update()
    {

        // Out of bounds timer
        if (isOutOfBounds && !isFalling)
        {
            outOfBoundsTimer += Time.deltaTime;

            if (outOfBoundsTimer >= timeBeforeDeath)
            {
                isOutOfBounds = false;
                outOfBoundsManager?.ExitOutOfBounds();
                borderColliders.Clear();

                gameManager.bulletHit = true;
                BeginFall();
            }
        }



        gasMeter -= Time.deltaTime * gasMultiplier;
        gasMeter = Mathf.Clamp(gasMeter, 0f, maxGasMeter);

        radialIndicatorUI.fillAmount = gasMeter / maxGasMeter;

        if (gasMeter <= 0f)
        {
            gameManager.bulletHit = true;
            BeginFall();
        }

        


        if (isFalling) return;

        Vector2 moveInput = myMoveAction.ReadValue<Vector2>();

        LTurnHeld = LTurnAction.IsPressed();
        RTurnHeld = RTurnAction.IsPressed();
        DashHeld = dashAction.IsPressed();
        //ShootPressed = dashAction.IsPressed();


        // horizontal turn w/ triggers to turn harder
        if (LTurnHeld)
        {
            currentYaw -= horiTurnSpeed * triggerTurnMultiply * Time.deltaTime;
        }

        if (RTurnHeld)
        {
            currentYaw -= -horiTurnSpeed * triggerTurnMultiply * Time.deltaTime;
        }

        if (!LTurnHeld && !RTurnHeld)
        {
            currentYaw += moveInput.x * horiTurnSpeed * Time.deltaTime;
            gasMultiplier = 1f;
        }

        currentYaw = Mathf.Repeat(currentYaw, 360f);

        // vertical tilt
        currentTilt -= moveInput.y * vertTurnSpeed * Time.deltaTime;

        // Keep tilt within limits
        currentTilt = Mathf.Clamp(currentTilt, minTilt, maxTilt);

        //Quaternion targetRotation = Quaternion.Euler(currentTilt, currentYaw, 0f);

        /*
        if (dodgeAction.WasPressedThisFrame() && canDodge)
        {
            float dodgeDirection = dodgeAction.ReadValue<float>();
            StartCoroutine(Dodge(dodgeDirection));
        }*/

        if (DashHeld)
        {
            bulletSpeed = dashSpeed;
            gasMultiplier = 1.2f;
        }
        if (!DashHeld)
        {
            bulletSpeed = normalSpeed;
            gasMultiplier = 1f;
        }



        if (LTurnHeld || RTurnHeld)
        {
            gasMultiplier = 1.2f;
            radialIndicatorUI.color = Color.yellow;
        }

        if (DashHeld)
        {
            gasMultiplier = 1.2f;
            radialIndicatorUI.color = Color.yellow;
        }

        if ((LTurnHeld || RTurnHeld) && DashHeld)
        {
            gasMultiplier = 1.4f;
            radialIndicatorUI.color = Color.orange;
        }

        if (!LTurnHeld && !RTurnHeld && !DashHeld)
        {
            gasMultiplier = 1f;
            radialIndicatorUI.color = Color.white;
        }

        // Always move forward
        //transform.position += transform.forward * bulletSpeed * Time.deltaTime;
    }

    void FixedUpdate()
    {
        if (isFalling) return;

        //applies tilt
        Quaternion targetRotation = Quaternion.Euler(
            currentTilt,
            currentYaw,
            0f
        );

        rb.MoveRotation(targetRotation);

        rb.MovePosition(
            rb.position + targetRotation * Vector3.forward
            * bulletSpeed * Time.fixedDeltaTime
        );
    }



    void OnCollisionEnter(Collision collision)
    {
        Collider other = collision.collider;

        if (other.CompareTag("Target"))
        {
            TargetScript target = other.GetComponentInParent<TargetScript>();

            if (target == null || target.data == null)
                return;

            if (!target.TryHit())
                return;

            // Check whether the target is glass then break
            if (target.data.objectType == TargetObjectType.glass)
            {
                Destroy(target.gameObject);
                return;
            }

            scoreManager.AddScore(target.data.points);

            StartCoroutine(ShowHitEffect());

            // Apply impact force
            Rigidbody otherRb = other.GetComponentInParent<Rigidbody>();

            if (otherRb != null)
            {
                Vector3 impactDirection = transform.forward;
                Vector3 impactPoint = other.ClosestPoint(transform.position);

                otherRb.AddForceAtPosition(
                    impactDirection * 200f,
                    impactPoint,
                    ForceMode.Impulse
                );
            }
        }
    }


    void OnTriggerEnter(Collider other)
    {
        // Out of bounds detection
        if (other.CompareTag("Border"))
        {
            // Only start timer on first entry
            if (borderColliders.Add(other) && !isOutOfBounds)
            {
                isOutOfBounds = true;
                outOfBoundsTimer = 0f;

                outOfBoundsManager?.EnterOutOfBounds();
            }
        }

        // Obstacle detection
        if (other.CompareTag("Obstacle"))
        {
            gameManager.bulletHit = true;
            BeginFall();
        }

        if (other.CompareTag("Mom"))
        {
            gameManager.bulletHit = true;
            gameManager.momKill = true;
            BeginFall();
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Border")) return;

        borderColliders.Remove(other);

        // Only exit when no Border triggers remain
        if (borderColliders.Count == 0)
        {
            isOutOfBounds = false;
            outOfBoundsTimer = 0f;

            outOfBoundsManager?.ExitOutOfBounds();
        }
    }

    /*
    IEnumerator Dodge(float direction)
    {
        canDodge = false;

        float timer = 0f;

        while (timer < dodgeDuration)
        {
            transform.position += transform.right * direction
                * dodgeSpeed * Time.deltaTime;

            timer += Time.deltaTime;
            yield return null;
        }

        yield return new WaitForSeconds(dodgeCooldown);

        canDodge = true;
    }
    */

    public void BeginFall()
    {
        if (isFalling) return;

        isFalling = true;

        rb.useGravity = true;
        rb.isKinematic = false;

        //rb.linearVelocity = transform.forward * bulletSpeed * 1.2f;
    }

    IEnumerator ShowHitEffect()
    {
        HitEffect.SetActive(true);

        yield return new WaitForSeconds(.5f);

        HitEffect.SetActive(false);
    }

    public void DieOutOfBounds()
    {
        if (isFalling) return;

        gameManager.bulletHit = true;
        BeginFall();
    }
}