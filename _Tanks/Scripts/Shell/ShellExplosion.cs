using UnityEngine;

namespace Tanks.Complete
{
    public class ShellExplosion : MonoBehaviour
    {
        public LayerMask m_TankMask;                        // Used to filter what the explosion affects, this should be set to "Players".
        public ParticleSystem m_ExplosionParticles;         // Reference to the particles that will play on explosion.
        public AudioSource m_ExplosionAudio;                // Reference to the audio that will play on explosion.
        [HideInInspector] public float m_MaxLifeTime = 2f;  // The time in seconds before the shell is removed.

        // All those are hidden in inspector as they will actually come from the TankShooting scripts
        [HideInInspector] public float m_MaxDamage = 100f;                    // The amount of damage done if the explosion is centred on a tank.
        [HideInInspector] public float m_ExplosionForce = 50f;                // The amount of force added to a tank at the centre of the explosion.
        [HideInInspector] public float m_ExplosionRadius = 5f;                // The maximum distance away from the explosion tanks can be and are still affected.


        private void Start ()
        {
            // If it isn't destroyed by then, destroy the shell after its lifetime.
            Destroy (gameObject, m_MaxLifeTime);
        }


    private void OnTriggerEnter(Collider other)
{
    // 1️⃣ Busca todos los colliders dentro del radio de la explosión
    Collider[] colliders = Physics.OverlapSphere(transform.position, m_ExplosionRadius, m_TankMask);

    foreach (Collider collider in colliders)
    {
        // 2️⃣ Obtén el rigidbody
        Rigidbody targetRigidbody = collider.GetComponent<Rigidbody>();
        if (!targetRigidbody)
            continue;

        // 3️⃣ Aplica la fuerza de explosión correctamente
        TankMovement movement = targetRigidbody.GetComponent<TankMovement>();
        if (movement != null)
            movement.AddExplosionForce(m_ExplosionForce, transform.position, m_ExplosionRadius);

        // 4️⃣ Busca el TankHealth en el objeto raíz (usa GetComponentInParent)
        TankHealth targetHealth = collider.GetComponentInParent<TankHealth>();
        if (!targetHealth)
            continue;

        // 5️⃣ Calcula el daño en base a la distancia
        float damage = CalculateDamage(targetRigidbody.position);

        // 6️⃣ Aplica el daño
        targetHealth.TakeDamage(damage);
    }

    // 7️⃣ Efectos visuales y destrucción
    m_ExplosionParticles.transform.parent = null;
    m_ExplosionParticles.Play();
    m_ExplosionAudio.Play();

    ParticleSystem.MainModule mainModule = m_ExplosionParticles.main;
    Destroy(m_ExplosionParticles.gameObject, mainModule.duration);
    Destroy(gameObject);
}


        private float CalculateDamage (Vector3 targetPosition)
        {
            // Create a vector from the shell to the target.
            Vector3 explosionToTarget = targetPosition - transform.position;

            // Calculate the distance from the shell to the target.
            float explosionDistance = explosionToTarget.magnitude;

            // Calculate the proportion of the maximum distance (the explosionRadius) the target is away.
            float relativeDistance = (m_ExplosionRadius - explosionDistance) / m_ExplosionRadius;

            // Calculate damage as this proportion of the maximum possible damage.
            float damage = relativeDistance * m_MaxDamage;

            // Make sure that the minimum damage is always 0.
            damage = Mathf.Max (0f, damage);

            return damage;
        }
    }
}