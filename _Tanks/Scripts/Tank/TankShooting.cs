using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Tanks.Complete
{
    public class TankShooting : MonoBehaviour
    {
        [Header("Configuración general")]
        public int m_PlayerNumber = 1;
        public Rigidbody m_Shell;
        public Transform m_FireTransform;
        public Slider m_AimSlider;
        public AudioSource m_ShootingAudio;
        public AudioClip m_ChargingClip;
        public AudioClip m_FireClip;
        public float m_MinLaunchForce = 5f;
        public float m_MaxLaunchForce = 20f;
        public float m_MaxChargeTime = 0.75f;
        public float m_ShotCooldown = 1f;

        [Header("Propiedades de la explosión")]
        public float m_MaxDamage = 100f;
        public float m_ExplosionForce = 50f;
        public float m_ExplosionRadius = 5f;

        [HideInInspector]
        public TankInputUser m_InputUser;

        private float m_CurrentLaunchForce;
        private float m_ChargeSpeed;
        private bool m_Fired;
        private bool m_IsCharging;
        private float m_ShotCooldownTimer;
        private float m_BaseMinLaunchForce;

        private void OnEnable()
        {
            m_CurrentLaunchForce = m_MinLaunchForce;
            m_BaseMinLaunchForce = m_MinLaunchForce;
            if (m_AimSlider != null)
            {
                m_AimSlider.value = m_BaseMinLaunchForce;
                m_AimSlider.minValue = m_MinLaunchForce;
                m_AimSlider.maxValue = m_MaxLaunchForce;
            }
        }

        private void Start()
        {
            m_ChargeSpeed = (m_MaxLaunchForce - m_MinLaunchForce) / m_MaxChargeTime;
        }

        private void Update()
        {
            if (m_ShotCooldownTimer > 0)
                m_ShotCooldownTimer -= Time.deltaTime;

            if (!m_IsCharging && m_AimSlider != null)
                m_AimSlider.value = m_MinLaunchForce;

            HandleInput();
        }

        private void HandleInput()
        {
            // Jugador 1 -> Espacio | Jugador 2 -> Enter
            bool firePressed = false;
            bool fireReleased = false;

            if (m_PlayerNumber == 1)
            {
                firePressed = Keyboard.current.spaceKey.wasPressedThisFrame;
                fireReleased = Keyboard.current.spaceKey.wasReleasedThisFrame;
            }
            else if (m_PlayerNumber == 2)
            {
                firePressed = Keyboard.current.enterKey.wasPressedThisFrame;
                fireReleased = Keyboard.current.enterKey.wasReleasedThisFrame;
            }

            // Comienzo de carga
            if (firePressed && m_ShotCooldownTimer <= 0)
            {
                m_Fired = false;
                m_IsCharging = true;
                m_CurrentLaunchForce = m_MinLaunchForce;

                if (m_ShootingAudio && m_ChargingClip)
                {
                    m_ShootingAudio.clip = m_ChargingClip;
                    m_ShootingAudio.Play();
                }
            }

            // Mientras mantiene presionado
            if (m_IsCharging && !m_Fired)
            {
                m_CurrentLaunchForce += m_ChargeSpeed * Time.deltaTime;
                if (m_AimSlider != null)
                    m_AimSlider.value = m_CurrentLaunchForce;

                if (m_CurrentLaunchForce >= m_MaxLaunchForce)
                {
                    m_CurrentLaunchForce = m_MaxLaunchForce;
                    Fire();
                }
            }

            // Al soltar la tecla
            if (fireReleased && m_IsCharging && !m_Fired)
            {
                Fire();
            }
        }

        private void Fire()
        {
            m_Fired = true;
            m_IsCharging = false;
            m_ShotCooldownTimer = m_ShotCooldown;

            // Crear proyectil
            Rigidbody shellInstance =
                Instantiate(m_Shell, m_FireTransform.position, m_FireTransform.rotation);

            shellInstance.linearVelocity = m_CurrentLaunchForce * m_FireTransform.forward;

            // Configurar daño
            var explosionData = shellInstance.GetComponent<ShellExplosion>();
            if (explosionData != null)
            {
                explosionData.m_ExplosionForce = m_ExplosionForce;
                explosionData.m_ExplosionRadius = m_ExplosionRadius;
                explosionData.m_MaxDamage = m_MaxDamage;
            }

            // Sonido de disparo
            if (m_ShootingAudio && m_FireClip)
            {
                m_ShootingAudio.clip = m_FireClip;
                m_ShootingAudio.Play();
            }

            // Reiniciar fuerza
            m_CurrentLaunchForce = m_MinLaunchForce;
        }


          public void EquipSpecialShell(float damageMultiplier)
        {
            m_MaxDamage *= damageMultiplier;
            Debug.Log($"💥 PowerUp activado para Jugador {m_PlayerNumber}: daño aumentado x{damageMultiplier}");
        }
    }

    // --- MÉTODO RESTAURADO PARA COMPATIBILIDAD CON PowerUpDetector ---

}
