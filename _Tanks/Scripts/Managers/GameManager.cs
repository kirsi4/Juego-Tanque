using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine.InputSystem;

public class GameManager : MonoBehaviour
{
    public int m_NumRoundsToWin = 5;
    public float m_StartDelay = 3f;
    public float m_EndDelay = 3f;
    public CameraControl m_CameraControl;
    public TMP_Text m_MessageText;
    public GameObject m_TankPrefab;
    public TankManager[] m_Tanks;

    // UI final
    public GameObject m_Fin;
    public TMP_Text m_Ganador;
    public TMP_Text m_Tiempo;
    public TMP_Text m_Puntaje;

    private int m_RoundNumber;
    private WaitForSeconds m_StartWait;
    private WaitForSeconds m_EndWait;
    private TankManager m_RoundWinner;
    private TankManager m_GameWinner;

    // Temporizador
    private float m_GameStartTime;

    private void Start()
    {
        m_StartWait = new WaitForSeconds(m_StartDelay);
        m_EndWait = new WaitForSeconds(m_EndDelay);

        SpawnAllTanks();
        SetCameraTargets();

        m_GameStartTime = Time.time;

        // Asegurarse que el canvas final esté oculto al inicio
        if (m_Fin != null)
            m_Fin.SetActive(false);

        StartCoroutine(GameLoop());
    }

    private void SpawnAllTanks()
    {
        for (int i = 0; i < m_Tanks.Length; i++)
        {
            m_Tanks[i].m_Instance = Instantiate(
                m_TankPrefab,
                m_Tanks[i].m_SpawnPoint.position,
                m_Tanks[i].m_SpawnPoint.rotation
            );

            m_Tanks[i].m_PlayerNumber = i + 1;
            m_Tanks[i].Setup();

            var playerInput = m_Tanks[i].m_Instance.GetComponent<PlayerInput>();
            if (playerInput != null)
            {
                if (m_Tanks[i].m_PlayerNumber == 1)
                {
                    playerInput.defaultActionMap = "Player1";
                    playerInput.SwitchCurrentActionMap("Player1");
                }
                else if (m_Tanks[i].m_PlayerNumber == 2)
                {
                    playerInput.defaultActionMap = "Player2";
                    playerInput.SwitchCurrentActionMap("Player2");
                }

                Debug.Log($"✅ PlayerInput configurado para Jugador {m_Tanks[i].m_PlayerNumber}: {playerInput.defaultActionMap}");
            }
            else
            {
                Debug.LogWarning($"⚠️ El tanque {i + 1} no tiene PlayerInput asignado.");
            }
        }
    }

    private void SetCameraTargets()
    {
        Transform[] targets = new Transform[m_Tanks.Length];
        for (int i = 0; i < targets.Length; i++)
            targets[i] = m_Tanks[i].m_Instance.transform;

        m_CameraControl.m_Targets = targets;
    }

    private IEnumerator GameLoop()
    {
        yield return StartCoroutine(RoundStarting());
        yield return StartCoroutine(RoundPlaying());
        yield return StartCoroutine(RoundEnding());

        // No usar SceneManager.LoadScene(0) aquí si usamos la UI final para cerrar
        if (m_GameWinner != null)
        {
            yield break;
        }
        else
        {
            StartCoroutine(GameLoop());
        }
    }

    private IEnumerator RoundStarting()
    {
        ResetAllTanks();
        DisableTankControl();
        m_CameraControl.SetStartPositionAndSize();

        m_RoundNumber++;
        m_MessageText.text = "ROUND " + m_RoundNumber;

        yield return m_StartWait;
    }

    private IEnumerator RoundPlaying()
    {
        EnableTankControl();
        m_MessageText.text = string.Empty;

        while (!OneTankLeft())
            yield return null;
    }

    private IEnumerator RoundEnding()
    {
        DisableTankControl();
        m_RoundWinner = GetRoundWinner();

        if (m_RoundWinner != null)
            m_RoundWinner.m_Wins++;

        for (int i = 0; i < m_Tanks.Length; i++)
        {
            if (m_Tanks[i] != m_RoundWinner)
            {
                m_Tanks[i].m_Losses++;
                Debug.Log($"Jugador {m_Tanks[i].m_PlayerNumber} ha perdido {m_Tanks[i].m_Losses} veces.");
            }
        }

        for (int i = 0; i < m_Tanks.Length; i++)
        {
            if (m_Tanks[i].m_Losses >= 5)
            {
                int ganadorIndex = (i == 0) ? 1 : 0;
                m_GameWinner = m_Tanks[ganadorIndex];

                // Calcular tiempo
                float timeTaken = Time.time - m_GameStartTime;
                string timeFormatted = string.Format("{0:00}:{1:00}", Mathf.Floor(timeTaken / 60f), Mathf.Floor(timeTaken % 60f));

                // Mostrar UI final
                if (m_Fin != null)
                {
                    m_Fin.SetActive(true);
                    m_Ganador.text = m_GameWinner.m_ColoredPlayerText + " GANA EL JUEGO!";
                    m_Tiempo.text = "Tiempo: " + timeFormatted;
                    m_Puntaje.text = "Puntuación: " + m_GameWinner.m_Wins + " rondas ganadas";
                }

                // Esperar 10 segundos antes de cerrar
                yield return new WaitForSeconds(10f);

#if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying = false;
#else
                Application.Quit();
#endif
                yield break;
            }
        }

        m_GameWinner = GetGameWinner();
        string message = EndMessage();
        m_MessageText.text = message;

        yield return m_EndWait;
    }

    private bool OneTankLeft()
    {
        int numTanksLeft = 0;
        for (int i = 0; i < m_Tanks.Length; i++)
        {
            if (m_Tanks[i].m_Instance.activeSelf)
                numTanksLeft++;
        }
        return numTanksLeft <= 1;
    }

    private TankManager GetRoundWinner()
    {
        for (int i = 0; i < m_Tanks.Length; i++)
        {
            if (m_Tanks[i].m_Instance.activeSelf)
                return m_Tanks[i];
        }
        return null;
    }

    private TankManager GetGameWinner()
    {
        for (int i = 0; i < m_Tanks.Length; i++)
        {
            if (m_Tanks[i].m_Wins == m_NumRoundsToWin)
                return m_Tanks[i];
        }
        return null;
    }

    private string EndMessage()
    {
        string message = "EMPATE!";
        if (m_RoundWinner != null)
            message = m_RoundWinner.m_ColoredPlayerText + " GANA LA RONDA!";

        message += "\n\n\n\n";
        for (int i = 0; i < m_Tanks.Length; i++)
        {
            message += m_Tanks[i].m_ColoredPlayerText +
                       ": " + m_Tanks[i].m_Wins + " GANAS | " +
                       m_Tanks[i].m_Losses + " DERROTAS\n";
        }

        if (m_GameWinner != null)
            message = m_GameWinner.m_ColoredPlayerText + " GANA EL JUEGO!";

        return message;
    }

    private void ResetAllTanks()
    {
        for (int i = 0; i < m_Tanks.Length; i++)
            m_Tanks[i].Reset();
    }

    private void EnableTankControl()
    {
        for (int i = 0; i < m_Tanks.Length; i++)
            m_Tanks[i].EnableControl();
    }

    private void DisableTankControl()
    {
        for (int i = 0; i < m_Tanks.Length; i++)
            m_Tanks[i].DisableControl();
    }
}
