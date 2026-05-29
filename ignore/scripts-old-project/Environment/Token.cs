using UnityEngine;

[RequireComponent(typeof(Stats))]
public class Token : MonoBehaviour
{
    private Stats stats;
    private Renderer rend;
    private Color corOriginal;
    private float flashTimer;

    void Start()
    {
        stats = GetComponent<Stats>();
        rend = GetComponent<Renderer>();
        if (rend != null)
            corOriginal = rend.material.color;
        stats.OnDamage += OnDamage;
    }

    void OnDamage(int dano)
    {
        Debug.Log($"Token atingido! Dano: {dano}");
        // vida infinita: restaura HP
        stats.hp = stats.hpMax;
        flashTimer = 0.15f;
        if (rend != null)
            rend.material.color = Color.red;
    }

    void Update()
    {
        if (flashTimer > 0f)
        {
            flashTimer -= Time.deltaTime;
            if (flashTimer <= 0f && rend != null)
                rend.material.color = corOriginal;
        }
    }
}
