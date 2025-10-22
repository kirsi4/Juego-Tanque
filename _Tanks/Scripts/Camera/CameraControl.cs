using UnityEngine;

public class CameraControl : MonoBehaviour
{
    [Header("Configuración general")]
    public float m_DampTime = 0.2f;                // Suavidad del movimiento
    public float m_ScreenEdgeBuffer = 4f;          // Espacio de margen en los bordes
    public float m_MinSize = 6.5f;                 // Tamaño mínimo de zoom

    [Header("Objetivos a seguir")]
    [HideInInspector]                              // 🔹 Oculta la variable en el Inspector
    public Transform[] m_Targets;                  // Los tanques a seguir

    private Camera m_Camera;                       // Referencia a la cámara
    private float m_ZoomSpeed;                     // Velocidad de zoom
    private Vector3 m_MoveVelocity;                // Velocidad del movimiento
    private Vector3 m_DesiredPosition;             // Posición deseada de la cámara


    private void Awake()
    {
        // Obtenemos la cámara asociada a este objeto
        m_Camera = GetComponentInChildren<Camera>();
    }

    private void FixedUpdate()
    {
        Move(); // Mueve la cámara
        Zoom(); // Ajusta el tamaño de la cámara
    }

    private void Move()
    {
        // Calcula la posición promedio entre todos los tanques activos
        FindAveragePosition();

        // Desplazamiento suave hacia la posición deseada
        transform.position = Vector3.SmoothDamp(transform.position, m_DesiredPosition, ref m_MoveVelocity, m_DampTime);
    }

    private void FindAveragePosition()
    {
        Vector3 averagePos = new Vector3();
        int numTargets = 0;

        // Calcula la media de las posiciones de los tanques activos
        for (int i = 0; i < m_Targets.Length; i++)
        {
            if (m_Targets[i] == null || !m_Targets[i].gameObject.activeSelf)
                continue;

            averagePos += m_Targets[i].position;
            numTargets++;
        }

        if (numTargets > 0)
            averagePos /= numTargets;

        // Mantenemos la altura Y original
        averagePos.y = transform.position.y;

        // Actualizamos la posición deseada
        m_DesiredPosition = averagePos;
    }

    private void Zoom()
    {
        // Calcula el tamaño necesario según la distancia entre los tanques
        float requiredSize = FindRequiredSize();

        // Transición suave del tamaño de la cámara (zoom)
        m_Camera.orthographicSize = Mathf.SmoothDamp(m_Camera.orthographicSize, requiredSize, ref m_ZoomSpeed, m_DampTime);
    }

    private float FindRequiredSize()
    {
        // Posición deseada local (en relación a la cámara)
        Vector3 desiredLocalPos = transform.InverseTransformPoint(m_DesiredPosition);
        float size = 0f;

        // Calcula la distancia máxima entre la cámara y los tanques activos
        for (int i = 0; i < m_Targets.Length; i++)
        {
            if (m_Targets[i] == null || !m_Targets[i].gameObject.activeSelf)
                continue;

            // Posición local del tanque
            Vector3 targetLocalPos = transform.InverseTransformPoint(m_Targets[i].position);

            // Diferencia entre la posición deseada y la del tanque
            Vector3 desiredPosToTarget = targetLocalPos - desiredLocalPos;

            // Calcula el tamaño necesario (vertical y horizontal)
            size = Mathf.Max(size, Mathf.Abs(desiredPosToTarget.y));
            size = Mathf.Max(size, Mathf.Abs(desiredPosToTarget.x) / m_Camera.aspect);
        }

        // Aplica el margen de seguridad
        size += m_ScreenEdgeBuffer;

        // Nunca permite un zoom menor al mínimo
        size = Mathf.Max(size, m_MinSize);

        return size;
    }

    // Llamado desde GameManager para reajustar la cámara al inicio de cada ronda
    public void SetStartPositionAndSize()
    {
        FindAveragePosition();

        // Posicionamos la cámara sin interpolación
        transform.position = m_DesiredPosition;

        // Ajustamos el zoom instantáneamente
        m_Camera.orthographicSize = FindRequiredSize();
    }
}
