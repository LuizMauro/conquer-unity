using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using ConquerOnline.Core;

namespace ConquerOnline.UI
{
    /// <summary>
    /// Combat log display showing recent combat messages with fade-out.
    /// </summary>
    public class CombatLogUI : MonoBehaviour
    {
        [Header("Settings")]
        [SerializeField] private int maxMessages = 5;
        [SerializeField] private float messageDuration = 5f;
        [SerializeField] private float fadeSpeed = 2f;

        [Header("References")]
        [SerializeField] private Transform messageContainer;
        [SerializeField] private GameObject messagePrefab;

        private List<LogEntry> _entries = new List<LogEntry>();

        private class LogEntry
        {
            public GameObject gameObject;
            public Text text;
            public float timer;
            public float duration;
        }

        private void OnEnable()
        {
            GameEvents.OnCombatLog += AddMessage;
        }

        private void OnDisable()
        {
            GameEvents.OnCombatLog -= AddMessage;
        }

        private void Update()
        {
            // Update fade timers
            for (int i = _entries.Count - 1; i >= 0; i--)
            {
                var entry = _entries[i];
                entry.timer += Time.deltaTime;

                if (entry.timer >= entry.duration)
                {
                    // Fade out
                    float fadeProgress = (entry.timer - entry.duration) / (1f / fadeSpeed);
                    if (entry.text != null)
                    {
                        Color c = entry.text.color;
                        c.a = 1f - fadeProgress;
                        entry.text.color = c;
                    }

                    if (fadeProgress >= 1f)
                    {
                        if (entry.gameObject != null)
                            Destroy(entry.gameObject);
                        _entries.RemoveAt(i);
                    }
                }
            }
        }

        private void AddMessage(string message, Color color)
        {
            // Remove oldest if at max
            while (_entries.Count >= maxMessages)
            {
                if (_entries[0].gameObject != null)
                    Destroy(_entries[0].gameObject);
                _entries.RemoveAt(0);
            }

            // Create new message
            GameObject msgGO;
            if (messagePrefab != null && messageContainer != null)
            {
                msgGO = Instantiate(messagePrefab, messageContainer);
            }
            else
            {
                // Fallback: create simple text
                msgGO = new GameObject("LogMessage");
                if (messageContainer != null)
                    msgGO.transform.SetParent(messageContainer, false);
                else
                    msgGO.transform.SetParent(transform, false);

                var text = msgGO.AddComponent<Text>();
                text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
                text.fontSize = 12;
                text.horizontalOverflow = HorizontalWrapMode.Overflow;
                text.verticalOverflow = VerticalWrapMode.Overflow;
            }

            var textComponent = msgGO.GetComponent<Text>();
            if (textComponent == null)
                textComponent = msgGO.GetComponentInChildren<Text>();

            if (textComponent != null)
            {
                textComponent.text = message;
                textComponent.color = color;
            }

            var entry = new LogEntry
            {
                gameObject = msgGO,
                text = textComponent,
                timer = 0f,
                duration = messageDuration
            };

            _entries.Add(entry);
        }
    }
}
