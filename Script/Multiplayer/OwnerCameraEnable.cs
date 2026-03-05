using Unity.Netcode;
using UnityEngine;

public class OwnerCameraEnable : NetworkBehaviour
{
    [SerializeField] Camera playerCamera;
    [SerializeField] AudioListener audioListener;

    public override void OnNetworkSpawn()
    {
        // Only the local player keeps their camera/audio
        if (playerCamera != null) playerCamera.enabled = IsOwner;
        if (audioListener != null) audioListener.enabled = IsOwner;
    }
}