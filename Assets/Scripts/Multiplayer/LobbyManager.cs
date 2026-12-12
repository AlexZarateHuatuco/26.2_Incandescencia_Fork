using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TMPro;
using Unity.Services.Multiplayer;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public class LobbyManager : MonoBehaviour
{
    [SerializeField] private GameObject lobbyCanvas;

    [SerializeField] private GameObject sessionListContainer;
    [SerializeField] private GameObject sessionListItemPrefab;

    [SerializeField] private Button hostButton;
    [SerializeField] private Button refreshButton;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    async void Start()
    {
        hostButton.onClick.AddListener(Host);
        refreshButton.onClick.AddListener(Refresh);
        await MultiplayerServiceManager.Instance.InitializeServiceAsync();

        Refresh();
    }


    private async void Host()
    {
        try
        {
            await MultiplayerServiceManager.Instance.CreateSessionAsync();
            Destroy(lobbyCanvas);
        }
        catch (Exception e)
        {
            Debug.LogError($"Failed to host a session: {e.Message}"); 
        }
    }


    private async void Refresh()
    {
        try
        {
            foreach (Transform child in sessionListContainer.transform)
            {
                if (child.gameObject != sessionListContainer)
                {
                    Destroy(child.gameObject);
                }
            }

            IList<ISessionInfo> sessions = await MultiplayerServiceManager.Instance.GetSessionsAsync();
            if (sessions.Count > 0)
            {
                foreach (ISessionInfo session in sessions)
                {
                    GameObject obj = Instantiate(sessionListItemPrefab, sessionListContainer.transform);
                    obj.GetComponentInChildren<TextMeshProUGUI>().text = $"Join {session.Id}";
                    obj.GetComponent<Button>().onClick.AddListener(() => JoinSession(session.Id));
                }
            }

        }
        catch (Exception e)
        {
            Debug.LogError($"Failed to refresh sessions: {e.Message}");
        }
    }

    private async void JoinSession(string sessionId)
    {
        try
        {
            await MultiplayerServiceManager.Instance.JoinSessionByIdAsync(sessionId);
            Destroy(lobbyCanvas);
        }
        catch (Exception e)
        {
            Debug.LogError($"Failed to join session: {e.Message}");
        }
    }
}
