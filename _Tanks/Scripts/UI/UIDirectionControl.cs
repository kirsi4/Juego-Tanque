using UnityEngine;

namespace Tanks.Complete
{
    // Controla la orientación de los elementos UI (como la barra de vida) en el mundo.
    // Garantiza que siempre estén alineados con la cámara o el tanque según se desee.
    public class UIDirectionControl : MonoBehaviour
    {
        [Tooltip("Si está activado, la UI mantendrá su rotación relativa al tanque.")]
        public bool m_UseRelativeRotation = true;

        private Quaternion m_RelativeRotation;

        private void Start()
        {
            // Guarda la rotación inicial relativa del Canvas al tanque
            m_RelativeRotation = transform.parent.localRotation;
        }

        private void Update()
        {
            // Si el tanque rota, la UI sigue manteniendo la orientación estable
            if (m_UseRelativeRotation)
                transform.rotation = m_RelativeRotation;
            else
                transform.rotation = Quaternion.identity;
        }
    }
}
