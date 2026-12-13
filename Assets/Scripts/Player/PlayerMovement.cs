using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class PlayerMovement : MonoBehaviour
{
    public float SwordAngularVelocity
    {
        get => m_SwordAngularVelocity.magnitude;
        private set {}
    }

    [SerializeField] GameObject m_GameOverUI;
    [SerializeField] GameObject m_DefeatTextUI;

    Rigidbody m_PlayerRigidbody;

    [Header("Player Character Movement Settings")]

    [SerializeField] InputAction m_WalkAction;
    [Tooltip("How quick the player moves in straight line.")]
    [SerializeField] float m_WalkSpeed;

    [SerializeField] InputAction m_TurnAction;
    [Tooltip("How quick the player rotates along its Y axis.")]
    [SerializeField] float m_TurnSpeed;

    [SerializeField] InputAction m_RunAction;
    [SerializeField] float m_RunSpeed = 3.5f;

    Vector3 m_LinearMotion;
    Quaternion m_PlayerRotation;

    [Header("Player Character Animation")]

    [Tooltip("Reference to the player model Animator component.")]
    [SerializeField] Animator m_PlayerAnimator;

    [Tooltip("The Animator walking-related parameter name.")]
    [SerializeField] string m_WalkStateName = "IsWalking";

    int m_AnimStateHash;

    [Header("Sword Mouse Control Settings")]

    [Tooltip("The position relative to the player from which the sword will rotate.")]
    [SerializeField] Transform m_SwordPivot;

    [Tooltip("How sensitive the sword rotation throughout the X axis is.")]
    [SerializeField] float m_SensitivityX = 1f;
    [Tooltip("How sensitive the sword rotation throughout the Y axis is.")]
    [SerializeField] float m_SensitivityY = 1f;
    [Tooltip("The lowest sword possible pitch angle")]
    [SerializeField] float m_MinPitch = 15f;
    [Tooltip("The highest sword reacheable pitch angle.")]
    [SerializeField] float m_MaxPitch = 25f;
    [Tooltip("How much yaw angle can be achieved when manipulating the sword.")]
    [SerializeField] float m_YawThreshold = 50f;

    Vector2 m_MouseDelta;
    Vector3 m_SwordAngularVelocity;

    float m_SwordPitch;
    float m_SwordYaw;

    void Start()
    {
        m_PlayerRigidbody = GetComponent<Rigidbody>();

        m_WalkAction.Enable();
        m_TurnAction.Enable();
        m_RunAction.Enable();

        m_AnimStateHash = Animator.StringToHash(m_WalkStateName);

        LockCursor();
    }

    void FixedUpdate()
    {
        float fxdDeltaTime = Time.fixedDeltaTime;
        MovePlayer(fxdDeltaTime);
        SwordControl();
    }

    void Update()
    {
        if (Pointer.current != null)
            m_MouseDelta = Pointer.current.delta.ReadValue();
    }

    void MovePlayer(float fxdDeltaTime)
    {
        float walkInput = m_WalkAction.ReadValue<float>();
        float turnInput = m_TurnAction.ReadValue<float>();

        float speedFactor;
        if (m_RunAction.IsPressed())
            speedFactor = m_RunSpeed;
        else
            speedFactor = m_WalkSpeed;

        m_LinearMotion = walkInput * speedFactor * fxdDeltaTime * transform.forward;

        bool isWalkInput = !Mathf.Approximately(Mathf.Abs(walkInput), 0f);
        bool isTurnInput = !Mathf.Approximately(Mathf.Abs(turnInput), 0f);
        bool isWalking = isWalkInput || isTurnInput;
        AnimatePlayer(isWalking);

        m_PlayerRigidbody.MovePosition(m_PlayerRigidbody.position + m_LinearMotion);

        Quaternion rotationInput = Quaternion.Euler(0f, turnInput * m_TurnSpeed * fxdDeltaTime, 0f);
        m_PlayerRotation = m_PlayerRigidbody.rotation * rotationInput;
        m_PlayerRigidbody.MoveRotation(m_PlayerRotation);
    }

    void SwordControl()
    {
        m_SwordAngularVelocity = new (m_MouseDelta.x * m_SensitivityX, -m_MouseDelta.y * m_SensitivityY, 0f);
        m_SwordPitch = Mathf.Clamp(m_SwordPitch + m_SwordAngularVelocity.y, -m_MaxPitch, m_MinPitch);
        m_SwordYaw = Mathf.Clamp(m_SwordYaw + m_SwordAngularVelocity.x, -m_YawThreshold, m_YawThreshold);
        m_SwordPivot.localRotation = Quaternion.Slerp(m_SwordPivot.localRotation, Quaternion.Euler(m_SwordPitch, m_SwordYaw, 0f), 0.5f);
    }

    void AnimatePlayer(bool isWalking)
    {
        m_PlayerAnimator.SetBool(m_AnimStateHash, isWalking);
    }

    void OnApplicationFocus(bool focus)
    {
        if (focus)
            LockCursor();
    }

    void LockCursor()
    {
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }

    public void GetDamaged(bool isDead)
    {
        if (isDead)
        {
            Defeat();
        }
        else
        {
            m_PlayerRigidbody.MovePosition(m_PlayerRigidbody.position - transform.forward);
        }
    }

    void Defeat()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        m_GameOverUI.SetActive(true);
        m_DefeatTextUI.SetActive(true);

        Time.timeScale = 0f;
        Destroy(gameObject);
    }
}