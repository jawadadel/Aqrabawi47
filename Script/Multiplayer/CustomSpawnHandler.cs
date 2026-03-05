using System.Collections.Generic;
using Unity.Netcode;
using Unity.Netcode.Components;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CustomSpawnHandler : MonoBehaviour
{
    [Header("Scene name that contains SpawnManager + terrain")]
    public string gameplaySceneName = "SampleScene";

    private NetworkManager nm;

    private void Awake()
    {
        nm = GetComponent<NetworkManager>();
    }

    private void OnEnable()
    {
        if (nm == null) nm = GetComponent<NetworkManager>();
        if (nm == null) return;

        nm.OnClientConnectedCallback += OnClientConnected;

        // ✅ THIS event is the reliable one across NGO versions
        if (nm.SceneManager != null)
            nm.SceneManager.OnSceneEvent += OnSceneEvent;
    }

    private void OnDisable()
    {
        if (nm == null) return;

        nm.OnClientConnectedCallback -= OnClientConnected;

        if (nm.SceneManager != null)
            nm.SceneManager.OnSceneEvent -= OnSceneEvent;
    }

    private void OnClientConnected(ulong clientId)
    {
        if (!nm.IsServer) return;

        // If the gameplay scene is already active (late join), place immediately
        if (SceneManager.GetActiveScene().name == gameplaySceneName)
        {
            Debug.Log($"[Spawn] Client {clientId} connected while in gameplay scene. Placing now...");
            PlacePlayer(clientId);
        }
        else
        {
            Debug.Log($"[Spawn] Client {clientId} connected, but NOT in gameplay scene yet. Will place after scene load.");
        }
    }

    private void OnSceneEvent(SceneEvent sceneEvent)
    {
        if (!nm.IsServer) return;

        // We want: when the gameplay scene load finishes
        if (sceneEvent.SceneEventType != SceneEventType.LoadEventCompleted)
            return;

        if (sceneEvent.SceneName != gameplaySceneName)
            return;

        Debug.Log($"[Spawn] LoadEventCompleted for '{sceneEvent.SceneName}'. Placing ALL players...");

        foreach (ulong clientId in nm.ConnectedClientsIds)
        {
            PlacePlayer(clientId);
        }
    }

    private void PlacePlayer(ulong clientId)
    {
        if (!nm.IsServer) return;
        if (!nm.ConnectedClients.ContainsKey(clientId)) return;

        NetworkObject playerObj = nm.ConnectedClients[clientId].PlayerObject;
        if (playerObj == null)
        {
            Debug.LogWarning($"[Spawn] PlayerObject is null for client {clientId}");
            return;
        }

        // Find SpawnManager in the currently loaded scene (SampleScene)
        SpawnManager spawner = FindObjectOfType<SpawnManager>();
        if (spawner == null)
        {
            Debug.LogWarning("[Spawn] No SpawnManager found in the gameplay scene. Did you put it in SampleScene?");
            return;
        }

        Vector3 spawnPos = spawner.GetSpawnPosition();
        Quaternion spawnRot = Quaternion.identity;

        // Disable CC while moving (prevents clipping into terrain)
        CharacterController cc = playerObj.GetComponent<CharacterController>();
        if (cc != null) cc.enabled = false;

        // ✅ IMPORTANT: Use NetworkTransform.Teleport so it doesn't snap back
        NetworkTransform nt = playerObj.GetComponent<NetworkTransform>();
        if (nt != null)
        {
            nt.Teleport(spawnPos, spawnRot, playerObj.transform.localScale);
            Debug.Log($"[Spawn] Teleported client {clientId} using NetworkTransform.Teleport to {spawnPos}");
        }
        else
        {
            playerObj.transform.SetPositionAndRotation(spawnPos, spawnRot);
            Debug.Log($"[Spawn] Moved client {clientId} using transform.SetPositionAndRotation to {spawnPos} (no NetworkTransform found)");
        }

        if (cc != null) cc.enabled = true;
    }
}