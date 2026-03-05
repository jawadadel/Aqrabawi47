using System.Collections.Generic;
using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    [Header("Spawn points in the scene (drag them here)")]
    public List<Transform> spawnPoints = new List<Transform>();

    [Header("Ground Snap")]
    public float rayDistance = 2000f;
    public float extraHeight = 2f;
    public LayerMask groundMask = ~0;

    private int nextIndex = 0;

    public Vector3 GetSpawnPosition()
    {
        if (spawnPoints == null || spawnPoints.Count == 0)
            return SnapToGround(new Vector3(0f, 300f, 0f));

        Transform sp = spawnPoints[nextIndex % spawnPoints.Count];
        nextIndex++;

        return SnapToGround(sp.position);
    }

    private Vector3 SnapToGround(Vector3 startPos)
    {
        if (Physics.Raycast(startPos, Vector3.down, out RaycastHit hit, rayDistance, groundMask, QueryTriggerInteraction.Ignore))
            return hit.point + Vector3.up * extraHeight;

        return startPos + Vector3.up * extraHeight;
    }
}