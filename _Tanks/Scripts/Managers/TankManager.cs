using System;
using UnityEngine;
using Tanks.Complete;  // ✅ Importa el namespace donde vive TankShooting


[Serializable]
public class TankManager
{
    public Color m_PlayerColor;            // Color para el tanque
    public Transform m_SpawnPoint;         // Punto de aparición
    [HideInInspector] public int m_PlayerNumber;       // Número del jugador
    [HideInInspector] public string m_ColoredPlayerText; // Texto con color del jugador
    [HideInInspector] public GameObject m_Instance;     // Instancia del tanque
    [HideInInspector] public int m_Wins;                // Victorias
    [HideInInspector] public int m_Losses = 0; // Número de derrotas acumuladas
    private TankMovement m_Movement;       // Referencia al movimiento
    private TankShooting m_Shooting;       // Referencia al disparo
    private GameObject m_CanvasGameObject; // Canvas del tanque

    public void Setup()
    {
        // Referencias de los componentes
        m_Movement = m_Instance.GetComponent<TankMovement>();
        m_Shooting = m_Instance.GetComponent<TankShooting>();
        m_CanvasGameObject = m_Instance.GetComponentInChildren<Canvas>().gameObject;

        // Igualamos número de jugador
        m_Movement.m_PlayerNumber = m_PlayerNumber;
        m_Shooting.m_PlayerNumber = m_PlayerNumber;

        // Texto con color
        m_ColoredPlayerText = "<color=#" + ColorUtility.ToHtmlStringRGB(m_PlayerColor) + 
                              ">PLAYER " + m_PlayerNumber + "</color>";

        // Cambiar color de materiales
        MeshRenderer[] renderers = m_Instance.GetComponentsInChildren<MeshRenderer>();
        for (int i = 0; i < renderers.Length; i++)
        {
            renderers[i].material.color = m_PlayerColor;
        }
    }

    public void DisableControl()
    {
        m_Movement.enabled = false;
        m_Shooting.enabled = false;
        m_CanvasGameObject.SetActive(false);
    }

    public void EnableControl()
    {
        m_Movement.enabled = true;
        m_Shooting.enabled = true;
        m_CanvasGameObject.SetActive(true);
    }

    public void Reset()
    {
        m_Instance.transform.position = m_SpawnPoint.position;
        m_Instance.transform.rotation = m_SpawnPoint.rotation;

        m_Instance.SetActive(false);
        m_Instance.SetActive(true);
    }
}
