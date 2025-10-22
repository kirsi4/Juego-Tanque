using UnityEngine;
using UnityEngine.UI;

namespace Tanks.Complete
{
    public class TankHealth : MonoBehaviour
    {
        [Header("Configuración de Salud")]
        public float m_StartingHealth = 100f;               // Salud inicial del tanque.
        public Slider m_Slider;                             // Barra de salud en UI.
        public Image m_FillImage;                           // Imagen del relleno de la barra.
        public Color m_FullHealthColor = Color.green;       // Color con salud completa.
        public Color m_ZeroHealthColor = Color.red;         // Color con salud vacía.
        public GameObject m_ExplosionPrefab;                // Prefab de explosión al morir.
        [HideInInspector] public bool m_HasShield;          // Indica si tiene escudo activo.

        // 🔹 Componentes privados
        private AudioSource m_ExplosionAudio;
        private ParticleSystem m_ExplosionParticles;
        private float m_CurrentHealth;
        private bool m_Dead;
        private float m_ShieldValue;
        private bool m_IsInvincible;

        private void Awake()
        {
            // Instanciar el efecto de explosión y obtener sus componentes
            if (m_ExplosionPrefab != null)
            {
                m_ExplosionParticles = Instantiate(m_ExplosionPrefab).GetComponent<ParticleSystem>();
                m_ExplosionAudio = m_ExplosionParticles.GetComponent<AudioSource>();
                m_ExplosionParticles.gameObject.SetActive(false);
            }

            // Configurar el slider
            if (m_Slider != null)
                m_Slider.maxValue = m_StartingHealth;
        }

        private void OnDestroy()
        {
            if (m_ExplosionParticles != null)
                Destroy(m_ExplosionParticles.gameObject);
        }

        private void OnEnable()
        {
            // Reiniciar valores de salud y estado
            m_CurrentHealth = m_StartingHealth;
            m_Dead = false;
            m_HasShield = false;
            m_ShieldValue = 0;
            m_IsInvincible = false;

            SetHealthUI();
        }

        // ===============================
        // 🔹 Método principal para daño
        // ===============================
        public void TakeDamage(float amount)
        {
            if (m_Dead) return; // Evitar aplicar daño si ya está muerto

            if (!m_IsInvincible)
            {
                // Aplicar reducción por escudo
                m_CurrentHealth -= amount * (1 - m_ShieldValue);
                m_CurrentHealth = Mathf.Max(0, m_CurrentHealth); // Evitar valores negativos

                Debug.Log($"🩸 {gameObject.name} recibió {amount} de daño. Salud actual: {m_CurrentHealth}");

                SetHealthUI();

                if (m_CurrentHealth <= 0f && !m_Dead)
                {
                    Debug.Log($"💀 {gameObject.name} ha sido destruido.");
                    OnDeath();
                }
            }
        }

        // Método alternativo para otros sistemas (ej. explosiones, trampas)
        public void ReceiveHit(float damage)
        {
            TakeDamage(damage);
        }

        // ===============================
        // 🔹 Curación
        // ===============================
        public void IncreaseHealth(float amount)
        {
            if (m_Dead) return;

            m_CurrentHealth = Mathf.Min(m_CurrentHealth + amount, m_StartingHealth);
            SetHealthUI();
        }

        // ===============================
        // 🔹 Escudo e invencibilidad
        // ===============================
        public void ToggleShield(float shieldAmount)
        {
            m_HasShield = !m_HasShield;
            m_ShieldValue = m_HasShield ? shieldAmount : 0;
        }

        public void ToggleInvincibility()
        {
            m_IsInvincible = !m_IsInvincible;
        }

        // ===============================
        // 🔹 Actualizar barra de salud
        // ===============================
        private void SetHealthUI()
        {
            if (m_Slider == null || m_FillImage == null) return;

            m_Slider.value = m_CurrentHealth;
            m_FillImage.color = Color.Lerp(m_ZeroHealthColor, m_FullHealthColor, m_CurrentHealth / m_StartingHealth);
        }

        // ===============================
        // 🔹 Muerte del tanque
        // ===============================
        private void OnDeath()
        {
            m_Dead = true;

            if (m_ExplosionParticles != null)
            {
                m_ExplosionParticles.transform.position = transform.position;
                m_ExplosionParticles.gameObject.SetActive(true);
                m_ExplosionParticles.Play();
            }

            if (m_ExplosionAudio != null)
                m_ExplosionAudio.Play();

            // Desactivar el tanque
            gameObject.SetActive(false);
        }
    }
}
