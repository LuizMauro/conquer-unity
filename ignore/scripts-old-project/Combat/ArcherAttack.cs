using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Stats))]
[RequireComponent(typeof(NavMeshAgent))]
public class ArcherAttack : MonoBehaviour
{
    public GameObject projetilPrefab;
    public Transform pontoDisparo;

    private Stats stats;
    private NavMeshAgent agent;
    private Scatter scatter;
    private Stats alvo;
    private float cooldown;

    void Start()
    {
        stats = GetComponent<Stats>();
        agent = GetComponent<NavMeshAgent>();
        scatter = GetComponent<Scatter>();
    }

    void Update()
    {
        cooldown -= Time.deltaTime;

        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            alvo = null;
        }

        if (Mouse.current.rightButton.wasPressedThisFrame)
        {
            // Scatter ativo: dispara pra todos inimigos no range
            if (scatter != null && scatter.PodeUsar())
            {
                scatter.Usar();
                return;
            }

            Ray ray = Camera.main.ScreenPointToRay(Mouse.current.position.ReadValue());
            if (Physics.Raycast(ray, out RaycastHit hit))
            {
                Stats s = hit.collider.GetComponent<Stats>();
                if (s != null && s != stats)
                    alvo = s;
                else
                    alvo = null;
            }
        }

        if (alvo == null) return;

        float dist = Vector3.Distance(transform.position, alvo.transform.position);

        if (dist <= stats.attackRange && cooldown <= 0f)
        {
            Atacar();
            cooldown = 1f / stats.attackSpeed;
        }
    }

    void Atacar()
    {
        Vector3 origem = pontoDisparo != null ? pontoDisparo.position : transform.position + Vector3.up;
        Vector3 dir = (alvo.transform.position - transform.position).normalized;
        Quaternion rot = Quaternion.LookRotation(dir) * Quaternion.Euler(90f, 0f, 0f);
        GameObject proj = Object.Instantiate(projetilPrefab, origem, rot);
        proj.GetComponent<Projectile>().Init(alvo.transform, stats.atk);
    }
}
