using UnityEngine;
using System;

public class Stats : MonoBehaviour
{
    public int hpMax = 100;
    public int hp;
    public int atk = 10;
    public int def = 5;
    public float attackSpeed = 1f; // ataques por segundo
    public float attackRange = 8f;

    public event Action<int> OnDamage;

    void Awake()
    {
        hp = hpMax;
    }

    public void TakeDamage(int dano)
    {
        int danoReal = Mathf.Max(1, dano - def);
        hp -= danoReal;
        if (hp < 0) hp = 0;
        OnDamage?.Invoke(danoReal);
    }

    public bool IsDead => hp <= 0;
}
