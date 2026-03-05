using UnityEngine;

[CreateAssetMenu(menuName = "Game/Item Definition")]
public class ItemDefinition : ScriptableObject
{
    public string id;             // must match pickup itemId (ex: "Stick")
    public string displayName;
    public Sprite icon;

    public GameObject worldPrefab; // what spawns when dropped
}