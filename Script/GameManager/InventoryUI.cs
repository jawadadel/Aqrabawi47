using System.Collections.Generic;
using UnityEngine;
using Unity.Netcode;

public class InventoryUI : MonoBehaviour
{
    [Header("UI References")]
    public GameObject inventoryPanel;
    public Transform gridParent;
    public InventorySlotUI slotPrefab;

    [Header("Settings")]
    public int slotCount = 20;
    public KeyCode toggleKey = KeyCode.Tab;

    [Header("Drop Settings")]
    public KeyCode dropKey = KeyCode.Q;
    public Transform dropOrigin;          // usually MainCamera (or a child in front of player)
    public float dropDistance = 1.5f;
    public float dropUpOffset = 0.2f;
    public float dropForwardForce = 2f;

    [Header("Pause Behavior")]
    public bool pauseTime = false;
    public MonoBehaviour[] disableWhenOpen;

    [Header("Item Database")]
    public List<ItemDefinition> items;

    private readonly List<InventorySlotUI> slots = new List<InventorySlotUI>();
    private Dictionary<string, ItemDefinition> itemById = new Dictionary<string, ItemDefinition>();
    private bool isOpen;

    // Cache local player controller
    private NetPlayerController localPlayerController;

    private void Awake()
    {
        // Build lookup
        itemById.Clear();
        if (items != null)
        {
            foreach (var def in items)
            {
                if (def != null && !string.IsNullOrWhiteSpace(def.id))
                    itemById[def.id] = def;
            }
        }

        // Spawn slots
        for (int i = 0; i < slotCount; i++)
        {
            var slot = Instantiate(slotPrefab, gridParent);
            slot.Set("", null, 0);
            slots.Add(slot);
        }

        SetOpen(false);
    }

    private void Update()
    {
        if (Input.GetKeyDown(toggleKey))
            SetOpen(!isOpen);

        if (!isOpen) return;

        Refresh();

        // Drop one item from hovered slot
        if (Input.GetKeyDown(dropKey))
            TryDropHovered();
    }

    private NetPlayerController GetLocalPlayerController()
    {
        if (localPlayerController != null) return localPlayerController;

        // NGO local player object
        var playerObj = NetworkManager.Singleton?.LocalClient?.PlayerObject;
        if (playerObj != null)
        {
            localPlayerController = playerObj.GetComponent<NetPlayerController>();
            return localPlayerController;
        }

        // Fallback for offline testing
        localPlayerController = FindObjectOfType<NetPlayerController>();
        return localPlayerController;
    }

    private void SetOpen(bool open)
    {
        isOpen = open;

        if (inventoryPanel != null)
            inventoryPanel.SetActive(open);

        // ✅ Freeze LOOK only (movement still works)
        var controller = GetLocalPlayerController();
        if (controller != null)
            controller.SetLookBlocked(open, true);

        // Optional: disable other scripts while open
        if (disableWhenOpen != null)
        {
            foreach (var mb in disableWhenOpen)
                if (mb != null) mb.enabled = !open;
        }

        // Cursor handled by controller.SetLookBlocked, but keeping these is fine too
        Cursor.visible = open;
        Cursor.lockState = open ? CursorLockMode.None : CursorLockMode.Locked;

        if (pauseTime)
            Time.timeScale = open ? 0f : 1f;

        if (open) Refresh();
    }

    public void Refresh()
    {
        if (Inventory.Instance == null) return;

        // Clear
        for (int i = 0; i < slots.Count; i++)
            slots[i].Set("", null, 0);

        Dictionary<string, int> inv = Inventory.Instance.GetItems();

        int index = 0;
        foreach (var kvp in inv)
        {
            if (index >= slots.Count) break;

            itemById.TryGetValue(kvp.Key, out var def);
            Sprite icon = def != null ? def.icon : null;

            slots[index].Set(kvp.Key, icon, kvp.Value);
            index++;
        }
    }

    private void TryDropHovered()
    {
        var slot = InventorySlotUI.hoveredSlot;
        if (slot == null) return;
        if (string.IsNullOrWhiteSpace(slot.itemId) || slot.count <= 0) return;

        if (!itemById.TryGetValue(slot.itemId, out var def) || def == null)
        {
            Debug.LogWarning($"No ItemDefinition for id '{slot.itemId}'");
            return;
        }

        if (def.worldPrefab == null)
        {
            Debug.LogWarning($"Item '{slot.itemId}' has no worldPrefab assigned!");
            return;
        }

        // Remove 1 from inventory first
        bool removed = Inventory.Instance.Remove(slot.itemId, 1);
        if (!removed) return;

        // Spawn drop
        Transform origin = dropOrigin != null ? dropOrigin : Camera.main?.transform;
        if (origin == null)
        {
            Debug.LogWarning("No dropOrigin and no Camera.main found!");
            return;
        }

        Vector3 spawnPos = origin.position + origin.forward * dropDistance + Vector3.up * dropUpOffset;
        GameObject dropped = Instantiate(def.worldPrefab, spawnPos, Quaternion.identity);

        // Optional: push it forward a bit if it has Rigidbody
        Rigidbody rb = dropped.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.AddForce(origin.forward * dropForwardForce, ForceMode.Impulse);
        }

        Refresh();
    }
}