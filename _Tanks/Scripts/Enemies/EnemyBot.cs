using UnityEngine;
using Tanks.Complete;

public class EnemyBot : MonoBehaviour
{
    [Header("Movimiento")]
    public float moveSpeed = 3f;
    public float changeDirectionTime = 3f;
    public float detectionRange = 10f;
    private float timer;
    private Vector3 moveDirection;
    private Transform targetTank;

    [Header("Daño y Empuje")]
    public float damagePerHit = 15f;
    public float pushForce = 400f;
    public float attackCooldown = 1f;
    private float lastAttackTime;

    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        ChooseNewDirection();
    }

    void Update()
    {
        timer += Time.deltaTime;
        FindClosestTank();

        if (targetTank != null)
        {
            Vector3 dir = (targetTank.position - transform.position).normalized;
            rb.MovePosition(transform.position + dir * moveSpeed * Time.deltaTime);
            transform.rotation = Quaternion.LookRotation(dir);
        }
        else
        {
            rb.MovePosition(transform.position + moveDirection * moveSpeed * Time.deltaTime);
            if (timer >= changeDirectionTime)
            {
                ChooseNewDirection();
                timer = 0;
            }
        }

        // Limitar zona de movimiento
        float limit = 50f;
        Vector3 pos = transform.position;
        pos.x = Mathf.Clamp(pos.x, -limit, limit);
        pos.z = Mathf.Clamp(pos.z, -limit, limit);
        transform.position = pos;
    }

    void ChooseNewDirection()
    {
        float randomAngle = Random.Range(0f, 360f);
        moveDirection = new Vector3(Mathf.Cos(randomAngle), 0, Mathf.Sin(randomAngle));
        transform.rotation = Quaternion.LookRotation(moveDirection);
    }

    void FindClosestTank()
    {
        GameObject[] tanks = GameObject.FindGameObjectsWithTag("Player");
        float minDist = Mathf.Infinity;
        targetTank = null;

        foreach (GameObject t in tanks)
        {
            float dist = Vector3.Distance(transform.position, t.transform.position);
            if (dist < minDist && dist <= detectionRange)
            {
                minDist = dist;
                targetTank = t.transform;
            }
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            // Empuje físico
            Rigidbody rbTarget = collision.gameObject.GetComponent<Rigidbody>();
            if (rbTarget != null)
            {
                Vector3 pushDir = (collision.transform.position - transform.position).normalized;
                rbTarget.AddForce(pushDir * pushForce);
            }

            // Aplicar daño si pasó el cooldown
            if (Time.time - lastAttackTime >= attackCooldown)
            {
                TankHealth health = collision.gameObject.GetComponentInChildren<TankHealth>();
                if (health != null)
                {
                    health.TakeDamage(damagePerHit);
                    Debug.Log($"💥 EnemyBot dañó a {collision.gameObject.name}: -{damagePerHit} HP");
                }
                lastAttackTime = Time.time;
            }

            ChooseNewDirection();
        }
        else
        {
            ChooseNewDirection();
        }
    }
}
