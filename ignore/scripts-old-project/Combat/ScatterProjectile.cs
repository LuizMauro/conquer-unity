using UnityEngine;

public class ScatterProjectile : MonoBehaviour
{
    private Vector3 direcao;
    private float velocidade;
    private float distanciaMax;
    private float distanciaPercorrida;
    private int dano;
    private Collider dono;

    private GameObject alvo;


    public void Init(Vector3 direcao, float velocidade, float alcance, int dano, Collider dono = null, GameObject alvo = null)
    {
        this.direcao = direcao.normalized;
        this.velocidade = velocidade;
        this.distanciaMax = alcance;
        this.dano = dano;
        this.dono = dono;
    }

    void Update()
    {
        float move = velocidade * Time.deltaTime;
        transform.position += direcao * move;
        distanciaPercorrida += move;

        Debug.Log(alvo);
        Debug.Log(transform.position);

        if (alvo.gameObject.CompareTag("Enemy"))
        {
                 if(Vector3.Distance(alvo.transform.position, transform.position) > distanciaMax)
        {
            alvo.GetComponent<Stats>().TakeDamage(dano);
            Destroy(gameObject);
            return;
        }
        }
   

     
    
    }
 
}
