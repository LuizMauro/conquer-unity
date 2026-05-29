using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;

[RequireComponent(typeof(NavMeshAgent))]
public class Inicio : MonoBehaviour
{
    public Color corLuz = Color.yellow;
    public float alturaMaxSalto = 3f;
    public float distanciaMaxSalto = 15f;
    public float velocidadeSalto = 8f;

    private NavMeshAgent agent;
    private bool noChao = true;
    private bool pulando = false;

    private Vector3 pontoInicio;
    private Vector3 pontoFim;
    private float progressoPulo;
    private float duracaoPulo;

    private bool temProximoPulo;
    private Vector3 proximoPuloDestino;
    private Quaternion rotacaoPulo;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    void Update()
    {
        if (Mouse.current.leftButton.wasPressedThisFrame && Keyboard.current.leftCtrlKey.isPressed)
        {
            Ray ray = Camera.main.ScreenPointToRay(Mouse.current.position.ReadValue());
            int layerMask = ~(1 << gameObject.layer);
            if (Physics.Raycast(ray, out RaycastHit hit, Mathf.Infinity, layerMask))
            {
                CriarLuz(hit.point);
                if (pulando)
                {
                    temProximoPulo = true;
                    proximoPuloDestino = hit.point;
                }
                else if (noChao)
                {
                    Pular(hit.point);
                }
            }
        }

        if (pulando)
        {
            progressoPulo += Time.deltaTime / duracaoPulo;
            if (progressoPulo >= 1f)
            {
                progressoPulo = 1f;
                transform.position = pontoFim;

                if (temProximoPulo)
                {
                    temProximoPulo = false;
                    Pular(proximoPuloDestino);
                }
                else
                {
                    pulando = false;
                    noChao = true;
                    agent.enabled = true;
                    agent.Warp(pontoFim);
                    agent.ResetPath();
                    agent.velocity = Vector3.zero;
                    agent.updateRotation = true;
                    agent.updateUpAxis = true;
                }
            }
            else
            {
                float t = progressoPulo;
                Vector3 posHorizontal = Vector3.Lerp(pontoInicio, pontoFim, t);
                float distancia = Vector3.Distance(pontoInicio, pontoFim);
                float alturaReal = alturaMaxSalto * Mathf.Clamp01(distancia / distanciaMaxSalto);
                float altura = 4f * alturaReal * t * (1f - t);
                transform.position = posHorizontal + Vector3.up * altura;
                transform.rotation = rotacaoPulo;
            }
            return;
        }

        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            Ray ray = Camera.main.ScreenPointToRay(Mouse.current.position.ReadValue());
            int layerMask = ~(1 << gameObject.layer);
            if (Physics.Raycast(ray, out RaycastHit hit, Mathf.Infinity, layerMask))
            {
                agent.SetDestination(hit.point);
                CriarLuz(hit.point);
            }
        }
    }

    void Pular(Vector3 destino)
    {
        Vector3 destinoChao = new Vector3(destino.x, transform.position.y, destino.z);
        float distancia = Vector3.Distance(transform.position, destinoChao);

        if (distancia > distanciaMaxSalto)
        {
            Vector3 dir = (destinoChao - transform.position).normalized;
            destinoChao = transform.position + dir * distanciaMaxSalto;
        }

        pontoInicio = transform.position;
        pontoFim = destinoChao;
        duracaoPulo = Vector3.Distance(pontoInicio, pontoFim) / velocidadeSalto;
        progressoPulo = 0f;
        pulando = true;
        noChao = false;

        agent.updateRotation = false;
        agent.updateUpAxis = false;
        agent.enabled = false;

        Vector3 dirPulo = new Vector3(pontoFim.x - pontoInicio.x, 0f, pontoFim.z - pontoInicio.z);
        if (dirPulo != Vector3.zero)
            rotacaoPulo = Quaternion.LookRotation(dirPulo);
        else
            rotacaoPulo = transform.rotation;
        transform.rotation = rotacaoPulo;
    }

    void CriarLuz(Vector3 posicao)
    {
        GameObject obj = new GameObject("LuzClick");
        obj.transform.position = posicao + Vector3.up * 0.1f;
        Light luz = obj.AddComponent<Light>();
        luz.type = LightType.Point;
        luz.color = corLuz;
        luz.intensity = 2f;
        luz.range = 3f;
        obj.AddComponent<LuzClick>();
    }
}
