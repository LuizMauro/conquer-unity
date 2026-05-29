using UnityEngine;
using ConquerOnline.Core;
using ConquerOnline.Data;

namespace ConquerOnline.Items
{
    /// <summary>
    /// Represents an item dropped in the world that can be collected by the player.
    /// 3D version with rotation and bob animation.
    /// </summary>
    public class ItemWorld : MonoBehaviour
    {
        [Header("Item Data")]
        [SerializeField] private ItemData itemData;

        [Header("Visual")]
        [SerializeField] private float bobSpeed = 2f;
        [SerializeField] private float bobHeight = 0.15f;
        [SerializeField] private float rotateSpeed = 90f;

        private Vector3 _startPosition;
        private float _timer = 0f;
        private bool _isCollected = false;

        public ItemData Data => itemData;

        private void Start()
        {
            _startPosition = transform.position;
            Destroy(gameObject, 30f);
        }

        /// <summary>
        /// Initialize with item data.
        /// </summary>
        public void Initialize(ItemData data)
        {
            itemData = data;
            gameObject.name = $"Item_{data.itemName}";
        }

        private void Update()
        {
            if (_isCollected) return;

            _timer += Time.deltaTime;

            // Bob up and down
            float yOffset = Mathf.Sin(_timer * bobSpeed) * bobHeight;
            transform.position = new Vector3(_startPosition.x, _startPosition.y + yOffset, _startPosition.z);

            // Rotate
            transform.Rotate(Vector3.up, rotateSpeed * Time.deltaTime);
        }

        /// <summary>
        /// Collect this item and add to inventory.
        /// </summary>
        public void Collect()
        {
            if (_isCollected) return;
            _isCollected = true;

            if (itemData == null) return;

            switch (itemData.itemType)
            {
                case ItemType.HealthPotion:
                    InventoryManager.Instance?.AddHealthPotion(1);
                    GameEvents.OnItemCollected?.Invoke(itemData.itemName, 1);
                    GameEvents.LogCombat("Pocao de Vida coletada.", Color.green);
                    break;

                case ItemType.ManaPotion:
                    InventoryManager.Instance?.AddManaPotion(1);
                    GameEvents.OnItemCollected?.Invoke(itemData.itemName, 1);
                    GameEvents.LogCombat("Pocao de Mana coletada.", Color.blue);
                    break;

                case ItemType.SilverCoin:
                    InventoryManager.Instance?.AddSilver(itemData.silverValue);
                    GameEvents.OnItemCollected?.Invoke(itemData.itemName, itemData.silverValue);
                    GameEvents.LogCombat($"+{itemData.silverValue} Silvers.", Color.white);
                    break;
            }

            StartCoroutine(CollectAnimation());
        }

        private System.Collections.IEnumerator CollectAnimation()
        {
            var player = GameObject.FindGameObjectWithTag("Player");
            if (player == null)
            {
                Destroy(gameObject);
                yield break;
            }

            float duration = 0.3f;
            float timer = 0f;
            Vector3 startPos = transform.position;

            while (timer < duration)
            {
                timer += Time.deltaTime;
                float t = timer / duration;
                transform.position = Vector3.Lerp(startPos, player.transform.position + Vector3.up, t);
                transform.localScale = Vector3.one * (1f - t) * 0.3f;
                yield return null;
            }

            Destroy(gameObject);
        }
    }
}
