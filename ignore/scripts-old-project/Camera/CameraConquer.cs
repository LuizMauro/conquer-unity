using UnityEngine;
using UnityEngine.InputSystem;

public class CameraConquer : MonoBehaviour
{
    public Transform alvo;
    public float distancia = 15f;
    public float distanciaMin = 5f;
    public float distanciaMax = 25f;
    public float anguloX = 55f;
    public float suavidade = 5f;
    public float velocidadeZoom = 10f;
    public GameObject mapa;
    public float margem = 3f;

    private float alturaBase;
    private Vector2 limiteMinXZ;
    private Vector2 limiteMaxXZ;

    void Start()
    {
        if (alvo != null)
            alturaBase = alvo.position.y;

        if (mapa != null)
        {
            Renderer r = mapa.GetComponent<Renderer>();
            Vector3 centro = r.bounds.center;
            Vector3 tamanho = r.bounds.extents;
            limiteMinXZ = new Vector2(centro.x - tamanho.x + margem, centro.z - tamanho.z + margem);
            limiteMaxXZ = new Vector2(centro.x + tamanho.x - margem, centro.z + tamanho.z - margem);
        }
    }

    void LateUpdate()
    {
        if (alvo == null) return;

        float scroll = Mouse.current.scroll.ReadValue().y;
        distancia -= scroll * velocidadeZoom * Time.deltaTime;
        distancia = Mathf.Clamp(distancia, distanciaMin, distanciaMax);

        Quaternion rotacao = Quaternion.Euler(anguloX, 0f, 0f);
        Vector3 offset = rotacao * new Vector3(0f, 0f, -distancia);
        Vector3 alvoChao = new Vector3(alvo.position.x, alturaBase, alvo.position.z);
        float clampX = Mathf.Clamp(alvoChao.x, limiteMinXZ.x, limiteMaxXZ.x);
        float clampZ = Mathf.Clamp(alvoChao.z, limiteMinXZ.y, limiteMaxXZ.y);
        Vector3 alvoClamped = new Vector3(clampX, alturaBase, clampZ);
        Vector3 posDesejada = alvoClamped + offset;

        transform.position = Vector3.Lerp(transform.position, posDesejada, suavidade * Time.deltaTime);
        transform.rotation = rotacao;
    }
}
