using UnityEngine;
using UnityEngine.InputSystem;

public class Scatter : MonoBehaviour
{
    public GameObject projetilPrefab;
    public Transform pontoDisparo;
    public float alcance = 12f;
    public float velocidadeProjetil = 15f;
    public int danoBase = 8;
    public float cooldown = 1.5f;

    private float cooldownTimer;
    public bool ativo { get; private set; }

    void Update()
    {
        cooldownTimer -= Time.deltaTime;

        if (Keyboard.current.digit1Key.wasPressedThisFrame)
        {
            ativo = !ativo;
            Debug.Log(ativo ? "Scatter ATIVADO" : "Scatter DESATIVADO");
        }
    }

    public bool PodeUsar() => ativo && cooldownTimer <= 0f;

    public void Usar()
    {
        cooldownTimer = cooldown;
        Vector3 origem = pontoDisparo != null ? pontoDisparo.position : transform.position + Vector3.up;
        Collider donoColl = GetComponent<Collider>();

        Collider[] cols = Physics.OverlapSphere(transform.position, alcance);
        foreach (Collider col in cols)
        {
            Stats s = col.GetComponent<Stats>();
           
    

            if (s == null && s != donoColl)
            {
                continue;    
            }
            

            Vector3 dir = (s.transform.position + Vector3.up * 0.5f - origem).normalized;
            GameObject proj = Object.Instantiate(projetilPrefab, origem, Quaternion.LookRotation(dir) * Quaternion.Euler(90f, 0f, 0f));
            proj.GetComponent<ScatterProjectile>().Init(dir, velocidadeProjetil, alcance, danoBase, donoColl, s.gameObject);

        }
    }
}
