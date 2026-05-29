using UnityEngine;

public class LuzClick : MonoBehaviour
{
    public float duracao = 0.5f;
    private Light luz;
    private float timer;

    void Start()
    {
        luz = GetComponent<Light>();
        timer = duracao;
    }

    void Update()
    {
        timer -= Time.deltaTime;
        luz.intensity = Mathf.Lerp(0f, 2f, timer / duracao);
        if (timer <= 0f)
            Destroy(gameObject);
    }
}
