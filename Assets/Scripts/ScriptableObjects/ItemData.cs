using UnityEngine;

namespace ConquerOnline.Data
{
    /// <summary>
    /// ScriptableObject defining item properties.
    /// </summary>
    [CreateAssetMenu(fileName = "NewItemData", menuName = "Conquer Online/Item Data")]
    public class ItemData : ScriptableObject
    {
        [Header("Item Info")]
        public string itemName;
        [TextArea(2, 3)]
        public string description;
        public Sprite icon;
        public ItemType itemType;

        [Header("Properties")]
        [Range(0f, 1f)]
        public float restorePercentage = 0.3f; // 30% of max HP/MP
        public int silverValue = 10; // for silver coins

        [Header("Visual")]
        public Color itemColor = Color.white;
        public GameObject worldPrefab; // prefab when dropped on ground
    }

    public enum ItemType
    {
        HealthPotion,
        ManaPotion,
        SilverCoin
    }
}
