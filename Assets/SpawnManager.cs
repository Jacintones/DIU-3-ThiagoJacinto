using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    public GameObject inimigoPrefab;
    public float intervaloInicial = 5f;
    public float intervaloMinimo = 1f;
    public float velocidadeInicial = 2f;
    public float velocidadeMaxima = 6f;

    private float timer = 0f;
    private float intervaloAtual;
    private float velocidadeAtual;

    void Start()
    {
        intervaloAtual = intervaloInicial;
        velocidadeAtual = velocidadeInicial;
    }

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= intervaloAtual)
        {
            timer = 0f;
            SpawnarInimigo();

            intervaloAtual = Mathf.Max(intervaloMinimo, intervaloAtual - 0.3f);
            velocidadeAtual = Mathf.Min(velocidadeMaxima, velocidadeAtual + 0.2f);
        }
    }

    void SpawnarInimigo()
    {
        float lado = Random.value > 0.5f ? 10f : -10f;
        Vector3 posicao = new Vector3(lado, 0f, 0f);

        GameObject inimigo = Instantiate(inimigoPrefab, posicao, Quaternion.identity);
        inimigo.GetComponent<InimigoController>().velocidade = velocidadeAtual;
    }
}