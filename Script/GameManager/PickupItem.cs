using UnityEngine;

public class PickupItem : MonoBehaviour
{
    public string itemId = "Stick";
    public int amount = 1;

    public void PickUp()
    {
        Debug.Log("PickupItem.PickUp() called!");

        if (Inventory.Instance != null)
            Inventory.Instance.Add(itemId, amount);
        else
            Debug.LogError("Inventory.Instance is NULL!");

        Destroy(gameObject);
    }
}