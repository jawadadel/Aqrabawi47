using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;

public class InventorySlotUI : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public Image icon;
    public TMP_Text countText;

    [HideInInspector] public string itemId;
    [HideInInspector] public int count;

    public static InventorySlotUI hoveredSlot;

    public void Set(string newItemId, Sprite sprite, int newCount)
    {
        itemId = newItemId;
        count = newCount;

        bool hasCount = newCount > 0;

        if (icon != null)
        {
            icon.sprite = sprite;
            icon.enabled = (sprite != null && hasCount);
        }

        if (countText != null)
            countText.text = hasCount ? $"x{newCount}" : "";
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        hoveredSlot = this;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (hoveredSlot == this) hoveredSlot = null;
    }
}