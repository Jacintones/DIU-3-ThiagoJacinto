using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{
    public float velocidade = 5f;
    public float forcaPulo = 10f;
    public GameObject hitboxEspada;
    public LayerMask camadaChao;

    private Rigidbody2D rb;
    private bool noChao = false;
    private bool atacando = false;
    private Animator anim;
    private SpriteRenderer sr;
    private bool morto = false;

    public int vida = 3;
    public int vidaMax = 3;
    private float tempoDano = 0f;
    public float cooldownDano = 0.5f;
    public VidaUI vidaUI;

    public float vigor = 500f;
    public float vigorMax = 500f;
    public float regenVigor = 20f;
    public float custoVigorPulo = 5f;
    public VigorUI vigorUI;

    public int score = 0;

    public GameObject flechaPrefab;
    public Transform pontoDeDisparo; 
    public float forcaFlecha = 15f;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        sr = GetComponent<SpriteRenderer>();
        hitboxEspada.SetActive(false);
        vidaUI.AtualizarVida(vida, vidaMax);
    }

    void Update()
    {
        if (morto) return;

        noChao = VerificarChao();
        float h = Input.GetAxis("Horizontal");

        // A TRAVA MAGICA: Se estiver atacando, forçamos o input horizontal ser 0
        // Isso faz o boneco parar imediatamente para bater
        if (atacando)
        {
            h = 0f;
        }

        float velocidadeAtual = velocidade;
        bool tentandoCorrer = Input.GetKey(KeyCode.LeftShift);

        // Adicionei 'h != 0' aqui. Assim ele não gasta vigor tentando correr parado na hora do ataque
        if (tentandoCorrer && vigor > 0 && h != 0)
        {
            velocidadeAtual = velocidade * 1.8f;
            vigor -= 40f * Time.deltaTime;
            vigor = Mathf.Max(0, vigor);
            vigorUI.AtualizarVigor(vigor, vigorMax);
        }
        else if (!tentandoCorrer && vigor < vigorMax)
        {
            vigor += regenVigor * Time.deltaTime;
            vigor = Mathf.Min(vigor, vigorMax);
            vigorUI.AtualizarVigor(vigor, vigorMax);
        }

        // Aplica a movimentação (se estiver atacando, h será 0, então a velocidade X será 0)
        rb.linearVelocity = new Vector2(h * velocidadeAtual, rb.linearVelocity.y);

        // Adicionei '!atacando' para ele não conseguir pular no meio de um golpe
        if (Input.GetKeyDown(KeyCode.Space) && noChao && vigor >= custoVigorPulo && !atacando)
        {
            vigor -= custoVigorPulo;
            vigorUI.AtualizarVigor(vigor, vigorMax);
            rb.AddForce(Vector2.up * forcaPulo, ForceMode2D.Impulse);
        }

        // Virar o sprite apenas se estiver realmente se movendo
        if (h > 0) sr.flipX = false;
        else if (h < 0) sr.flipX = true;

        anim.SetFloat("Speed", Mathf.Abs(h));
        anim.SetBool("Pulando", !noChao);

        if (Input.GetKey(KeyCode.LeftControl))
            transform.localScale = new Vector3(1, 0.5f, 1);
        else
            transform.localScale = new Vector3(1, 1, 1);

        // Gatilhos de Ataque (O !atacando garante que ele não inicie um ataque novo durante outro)
        if (Input.GetKeyDown(KeyCode.Z) && !atacando && noChao)
            StartCoroutine(Atacar());

        if (Input.GetKeyDown(KeyCode.X) && !atacando && noChao && vigor >= 40f)
            StartCoroutine(AtaqueEspecial());

        if (Input.GetKeyDown(KeyCode.Q) && !atacando && noChao)
        {
            StartCoroutine(AtirarArco());
        }
    }

    bool VerificarChao()
    {
        return Physics2D.Raycast(transform.position, Vector2.down, 0.8f, camadaChao);
    }

    IEnumerator Atacar()
    {
        atacando = true;
        anim.SetTrigger("Ataque");
        Vector3 pos = hitboxEspada.transform.localPosition;
        pos.x = sr.flipX ? -Mathf.Abs(pos.x) : Mathf.Abs(pos.x);
        hitboxEspada.transform.localPosition = pos;
        hitboxEspada.SetActive(true);
        yield return new WaitForSeconds(0.3f);
        hitboxEspada.SetActive(false);
        yield return new WaitForSeconds(0.3f);
        atacando = false;
    }

    IEnumerator AtaqueEspecial()
    {
        atacando = true;
        vigor -= 40f;
        vigorUI.AtualizarVigor(vigor, vigorMax);
        anim.SetTrigger("Ataque-2");

        hitboxEspada.GetComponent<DanoEspada>().danoAtual = 3;
        hitboxEspada.transform.localScale = new Vector3(2f, 2f, 1f);
        Vector3 pos = hitboxEspada.transform.localPosition;
        pos.x = sr.flipX ? -Mathf.Abs(pos.x) : Mathf.Abs(pos.x);
        hitboxEspada.transform.localPosition = pos;

        hitboxEspada.SetActive(true);
        yield return new WaitForSeconds(0.5f);
        hitboxEspada.SetActive(false);
        hitboxEspada.GetComponent<DanoEspada>().danoAtual = 1;
        hitboxEspada.transform.localScale = Vector3.one;
        yield return new WaitForSeconds(0.3f);
        atacando = false;
    }
    void OnCollisionStay2D(Collision2D col)
    {
        if (col.gameObject.CompareTag("Inimigo") && Time.time >= tempoDano)
        {
            tempoDano = Time.time + cooldownDano;
            TomarDano();
        }
    }

    void OnTriggerEnter2D(Collider2D col)
    {
        if (col.CompareTag("ItemVida") && vida < vidaMax)
        {
            vida++;
            vidaUI.AtualizarVida(vida, vidaMax);
            Destroy(col.gameObject);
        }

        if (col.CompareTag("Lava"))
            Morrer();

        if (col.CompareTag("Moeda"))
        {
            score += 10;
            Destroy(col.gameObject);
        }
    }

    IEnumerator PiscarDano()
    {
        for (int i = 0; i < 3; i++)
        {
            sr.color = Color.red;
            yield return new WaitForSeconds(0.1f);
            sr.color = Color.white;
            yield return new WaitForSeconds(0.1f);
        }
    }

    void TomarDano()
    {
        if (morto) return;
        vida--;
        vidaUI.AtualizarVida(vida, vidaMax);
        StartCoroutine(PiscarDano());
        if (vida <= 0)
            Morrer();
    }

    void Morrer()
    {
        if (morto) return;
        morto = true;
        rb.linearVelocity = Vector2.zero;
        anim.SetTrigger("Morte");
        StartCoroutine(ReiniciarJogo());
    }

    IEnumerator ReiniciarJogo()
    {
        yield return new WaitForSeconds(1f);
        sr.enabled = false;
        PlayerPrefs.SetInt("Score", score);
        yield return new WaitForSeconds(1f);
        SceneManager.LoadScene("GameOver");
    }
    public void AtirarFlecha()
    {
        GameObject flecha = Instantiate(flechaPrefab, pontoDeDisparo.position, Quaternion.identity);

        Vector2 direcao = sr.flipX ? Vector2.left : Vector2.right;

        if (sr.flipX)
        {
            Vector3 escalaFlecha = flecha.transform.localScale;
            escalaFlecha.x = -Mathf.Abs(escalaFlecha.x);
            flecha.transform.localScale = escalaFlecha;
        }

        Rigidbody2D rbFlecha = flecha.GetComponent<Rigidbody2D>();
        if (rbFlecha != null)
        {
            rbFlecha.linearVelocity = direcao * forcaFlecha;
        }
    }

    IEnumerator AtirarArco()
    {
        atacando = true;
        anim.ResetTrigger("Atirar");
        anim.SetTrigger("Atirar");
        yield return new WaitForSeconds(0.2f);
        AtirarFlecha();
        yield return new WaitForSeconds(0.4f);
        atacando = false;
    }

}