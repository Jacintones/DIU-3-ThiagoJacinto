using UnityEngine;

public class DanoEspada : MonoBehaviour
{
    public int danoAtual = 1;

    void OnTriggerEnter2D(Collider2D col)
    {
        if (col.CompareTag("Inimigo"))
        {
            InimigoController inimigo = col.GetComponent<InimigoController>();
            if (inimigo != null)
                inimigo.ReceberDano(danoAtual);
        }
    }
}