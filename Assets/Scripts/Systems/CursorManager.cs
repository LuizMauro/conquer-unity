using UnityEngine;
using ConquerOnline.Core;
using ConquerOnline.Combat;

namespace ConquerOnline.Systems
{
    /// <summary>
    /// Manages cursor appearance based on context.
    /// 3D version using Physics.Raycast.
    /// </summary>
    public class CursorManager : MonoBehaviour
    {
        [Header("Cursor Textures")]
        [SerializeField] private Texture2D normalCursor;
        [SerializeField] private Texture2D jumpCursor;
        [SerializeField] private Texture2D attackCursor;
        [SerializeField] private Texture2D skillCursor;

        private CursorState _currentState = CursorState.Normal;
        private int _selectedSkillIndex = -1;

        private enum CursorState { Normal, Jump, Attack, Skill }

        private void Start()
        {
            GeneratePlaceholderCursors();
            SetCursor(CursorState.Normal);
        }

        private void OnEnable()
        {
            GameEvents.OnSkillSelected += OnSkillSelected;
        }

        private void OnDisable()
        {
            GameEvents.OnSkillSelected -= OnSkillSelected;
        }

        private void Update()
        {
            UpdateCursorState();
        }

        private void UpdateCursorState()
        {
            if (Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl))
            {
                SetCursor(CursorState.Jump);
                return;
            }

            // Raycast to check what's under cursor
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit, 100f))
            {
                var damageable = hit.collider.GetComponent<Damageable>();
                if (damageable != null && !damageable.IsDead && damageable.IsEnemy)
                {
                    if (_selectedSkillIndex >= 0)
                        SetCursor(CursorState.Skill);
                    else
                        SetCursor(CursorState.Attack);
                    return;
                }
            }

            if (_selectedSkillIndex >= 0)
            {
                SetCursor(CursorState.Skill);
                return;
            }

            SetCursor(CursorState.Normal);
        }

        private void OnSkillSelected(int skillIndex)
        {
            _selectedSkillIndex = skillIndex;
        }

        private void SetCursor(CursorState state)
        {
            if (_currentState == state) return;
            _currentState = state;

            Texture2D cursorTex = null;
            Vector2 hotspot = Vector2.zero;

            switch (state)
            {
                case CursorState.Normal:
                    cursorTex = normalCursor;
                    break;
                case CursorState.Jump:
                    cursorTex = jumpCursor;
                    break;
                case CursorState.Attack:
                    cursorTex = attackCursor;
                    hotspot = new Vector2(8, 8);
                    break;
                case CursorState.Skill:
                    cursorTex = skillCursor;
                    hotspot = new Vector2(8, 8);
                    break;
            }

            if (cursorTex != null)
                Cursor.SetCursor(cursorTex, hotspot, CursorMode.Auto);
        }

        private void GeneratePlaceholderCursors()
        {
            if (normalCursor == null)
                normalCursor = CreateCursorTexture(Color.white, false);
            if (jumpCursor == null)
                jumpCursor = CreateCursorTexture(Color.cyan, false);
            if (attackCursor == null)
                attackCursor = CreateCursorTexture(Color.red, true);
            if (skillCursor == null)
                skillCursor = CreateCursorTexture(Color.yellow, true);
        }

        private Texture2D CreateCursorTexture(Color color, bool isCrosshair)
        {
            int size = 16;
            Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            Color[] pixels = new Color[size * size];

            for (int i = 0; i < pixels.Length; i++)
                pixels[i] = Color.clear;

            if (isCrosshair)
            {
                int center = size / 2;
                for (int i = 0; i < size; i++)
                {
                    pixels[center * size + i] = color;
                    pixels[i * size + center] = color;
                }
            }
            else
            {
                for (int y = 0; y < size; y++)
                {
                    int width = Mathf.Min(y / 2 + 1, 6);
                    for (int x = 0; x < width; x++)
                    {
                        pixels[(size - 1 - y) * size + x] = color;
                    }
                }
            }

            tex.SetPixels(pixels);
            tex.Apply();
            tex.filterMode = FilterMode.Point;
            return tex;
        }
    }
}
