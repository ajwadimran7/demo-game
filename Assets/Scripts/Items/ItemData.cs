using UnityEngine;

namespace SurvivalGame.Core
{
    public enum ItemType { Resource, Consumable, Weapon, Armor, Buildable }
    public enum ResourceType { Wood, Stone, Metal, Fiber, Food, Water }

    [CreateAssetMenu(fileName = "NewItem", menuName = "Survival/Item")]
    public class ItemData : ScriptableObject
    {
        public string itemName;
        public string description;
        public Sprite icon;
        public ItemType itemType;
        public int maxStack = 99;
        public GameObject prefab;

        [Header("Consumable")]
        public float healthRestore;
        public float hungerRestore;
        public float thirstRestore;
    }
}
