using UnityEngine;
using System.Collections;

public class InimigoController : MonoBehaviour
{
    public float velocidade = 2f;
    public float distanciaDeteccao = 5f;
    public float distanciaAtaque = 0.5f;
    public float distanciaPatrulha = 2f;
    public int hp = 1;
    public LayerMask camadaLava;
    public GameObject itemVidaPrefab;
    public GameObject itemMoedaPrefab;
    public bool dropVida = false;
    public bool dropMoeda = true;

    private Transform player;
    private Rigidbody2D rb;
    private Animator anim;
    private SpriteRenderer sr;
    private bool morto = false;
    private Vector3 posicaoInicial;
    private int direcaoPatrulha = 1;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        sr = GetComponent<SpriteRenderer>();
        player = GameObject.FindWithTag("Player").transform;
        posicaoInicial = transform.position;
    }

    void Update()
    {
        if (morto) return;
        float distancia = Vector2.Distance(transform.position, player.position);
        if (distancia <= distanciaDeteccao)
            Perseguir();
        else
            Patrulhar();
    }

    void Perseguir()
    {
        Vector2 direcao = (player.position - transform.position).normalized;
        rb.linearVelocity = new Vector2(direcao.x * velocidade, rb.linearVelocity.y);
        anim.SetFloat("Speed", Mathf.Abs(direcao.x));
        sr.flipX = direcao.x > 0;
    }

    void Patrulhar()
    {
        float limiteEsquerdo = posicaoInicial.x - distanciaPatrulha;
        float limiteDireito = posicaoInicial.x + distanciaPatrulha;

        if (transform.position.x >= limiteDireito) direcaoPatrulha = -1;
        else if (transform.position.x <= limiteEsquerdo) direcaoPatrulha = 1;

        Vector2 frente = new Vector2(direcaoPatrulha * 0.6f, -0.5f);
        bool lavaFrente = Physics2D.Raycast(transform.position, frente.normalized, 1f, camadaLava);
        if (lavaFrente) direcaoPatrulha *= -1;

        rb.linearVelocity = new Vector2(direcaoPatrulha * velocidade, rb.linearVelocity.y);
        anim.SetFloat("Speed", velocidade);
        sr.flipX = direcaoPatrulha > 0;
    }

    void OnTriggerEnter2D(Collider2D col)
    {
        if (col.CompareTag("HitboxEspada"))
        {
            hp--;
            StartCoroutine(PiscarDano());
            if (hp <= 0)
                StartCoroutine(Morrer());
        }
        if (col.CompareTag("Lava"))
            StartCoroutine(Morrer());

        if (col.CompareTag("Flecha"))
        {
            ReceberDano(1);
            Destroy(col.gameObject);
        }
    }

    IEnumerator PiscarDano()
    {
        sr.color = Color.red;
        yield return new WaitForSeconds(0.15f);
        sr.color = Color.white;
    }

    public void ReceberDano(int dano)
    {
        if (morto) return;
        hp -= dano;
        StartCoroutine(PiscarDano());
        if (hp <= 0)
            StartCoroutine(Morrer());
    }

    IEnumerator Morrer()
    {
        if (morto) yield break;
        morto = true;
        rb.linearVelocity = Vector2.zero;
        anim.SetTrigger("Morte");
        yield return new WaitForSeconds(0.8f);

        if (dropVida && itemVidaPrefab != null)
            Instantiate(itemVidaPrefab, transform.position, Quaternion.identity);

        if (dropMoeda && itemMoedaPrefab != null)
            Instantiate(itemMoedaPrefab, transform.position, Quaternion.identity);

        gameObject.SetActive(false);
        yield return new WaitForSeconds(3f);
        Respawn();
    }

    void Respawn()
    {
        transform.position = posicaoInicial;
        morto = false;
        gameObject.SetActive(true);
    }
}