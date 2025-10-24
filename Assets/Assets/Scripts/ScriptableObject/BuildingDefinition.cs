using UnityEngine;

public enum AnimalType { None, Chicken, Cow }

[CreateAssetMenu(menuName = "Game/Building Definition")]
public class BuildingDefinition : ScriptableObject {
    [Header("Identity")]
    public string id;                 // "coop_t1", "barn_t1"
    public string displayName;
    public Sprite icon;

    [Header("Prefab & Size")]
    public GameObject prefab;
    public Vector2Int sizeInCells = new Vector2Int(4, 3); // W×H theo cell

    [Header("Economy & Time")]
    public int price = 2000;
    public float buildSeconds = 0f;   // 0 = ??t xong ngay

    [Header("Function")]
    public AnimalType accepts = AnimalType.None;
    public int capacity = 0;
    public BuildingDefinition upgradeTo; // null n?u không có

    [TextArea] public string description;
}
