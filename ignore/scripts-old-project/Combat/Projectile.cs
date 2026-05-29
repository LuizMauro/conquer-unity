using UnityEngine;

public class Projectile : MonoBehaviour
{
    public float velocidade = 20f;

    private Transform alvo;
    private int dano;

    public void Init(Transform alvo, int dano)
    {
        this.alvo = alvo;
        this.dano = dano;
    }

    void Update()
    {
        if (alvo == null)
        {
            Destroy(gameObject);
            return;
        }

        Vector3 destino = alvo.position + Vector3.up * 0.5f;
        transform.position = Vector3.MoveTowards(transform.position, destino, velocidade * Time.deltaTime);
        transform.LookAt(destino);

        if (Vector3.Distance(transform.position, destino) < 0.2f)
        {
            Stats s = alvo.GetComponent<Stats>();
            if (s != null) s.TakeDamage(dano);
            Destroy(gameObject);
        }
    }
}
