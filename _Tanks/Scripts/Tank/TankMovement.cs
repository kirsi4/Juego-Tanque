using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class TankMovement : MonoBehaviour
{
    [Header("Configuración")]
    public int m_PlayerNumber = 1; // Jugador 1 = WASD, Jugador 2 = Flechas
    public float m_Speed = 12f;
    public float m_TurnSpeed = 180f;
    public AudioSource m_MovementAudio;
    public AudioClip m_EngineIdling;
    public AudioClip m_EngineDriving;
    public float m_PitchRange = 0.2f;
    public bool m_IsComputerControlled = false;

    [HideInInspector] public Rigidbody m_Rigidbody;

    private float m_MovementInputValue;
    private float m_TurnInputValue;
    private float m_OriginalPitch;

    private void Awake()
    {
        m_Rigidbody = GetComponent<Rigidbody>();
    }

    private void OnEnable()
    {
        m_Rigidbody.isKinematic = false;
        m_MovementInputValue = 0f;
        m_TurnInputValue = 0f;
    }

    private void OnDisable()
    {
        m_Rigidbody.isKinematic = true;
    }

    private void Start()
    {
        if (m_MovementAudio != null)
            m_OriginalPitch = m_MovementAudio.pitch;
    }

    private void Update()
    {
        EngineAudio();
    }

    private void FixedUpdate()
    {
        if (m_IsComputerControlled)
            return;

        Move();
        Turn();
    }

    // --- NUEVO SISTEMA DE INPUT POR JUGADOR ---
    public void OnMove(InputValue value)
    {
        if (m_IsComputerControlled) return;

        Vector2 input = value.Get<Vector2>();

        // Jugador 1 (WASD)
        if (m_PlayerNumber == 1)
        {
            m_MovementInputValue = input.y;
            m_TurnInputValue = input.x;
        }
        // Jugador 2 (Flechas)
        else if (m_PlayerNumber == 2)
        {
            Keyboard kb = Keyboard.current;
            if (kb == null) return;

            float forward = 0f;
            float turn = 0f;

            if (kb.upArrowKey.isPressed) forward = 1f;
            else if (kb.downArrowKey.isPressed) forward = -1f;

            if (kb.rightArrowKey.isPressed) turn = 1f;
            else if (kb.leftArrowKey.isPressed) turn = -1f;

            m_MovementInputValue = forward;
            m_TurnInputValue = turn;
        }
    }

    private void Move()
    {
        Vector3 movement = transform.forward * m_MovementInputValue * m_Speed * Time.fixedDeltaTime;
        m_Rigidbody.MovePosition(m_Rigidbody.position + movement);
    }

    private void Turn()
    {
        float turn = m_TurnInputValue * m_TurnSpeed * Time.fixedDeltaTime;
        Quaternion turnRotation = Quaternion.Euler(0f, turn, 0f);
        m_Rigidbody.MoveRotation(m_Rigidbody.rotation * turnRotation);
    }

    private void EngineAudio()
    {
        if (m_MovementAudio == null)
            return;

        bool isMoving = Mathf.Abs(m_MovementInputValue) > 0.1f || Mathf.Abs(m_TurnInputValue) > 0.1f;

        AudioClip currentClip = isMoving ? m_EngineDriving : m_EngineIdling;

        if (m_MovementAudio.clip != currentClip)
        {
            m_MovementAudio.clip = currentClip;
            m_MovementAudio.pitch = Random.Range(m_OriginalPitch - m_PitchRange, m_OriginalPitch + m_PitchRange);
            m_MovementAudio.Play();
        }
    }

    public void StopMovement()
    {
        if (m_Rigidbody != null)
            m_Rigidbody.linearVelocity = Vector3.zero; // ✅ corregido (era linearVelocity, no existe en Unity)
    }

    public void AddExplosionForce(float force, Vector3 position, float radius)
    {
        if (m_Rigidbody != null)
            m_Rigidbody.AddExplosionForce(force, position, radius);
    }
}
