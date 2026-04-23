using UnityEngine;
using UnityEngine.UI;

public class VidaUI : MonoBehaviour
{
    public Image preenchimento;

    public void Inicializar(int vidaMax) { }

    public void AtualizarVida(int vidaAtual, int vidaMax)
    {
        preenchimento.fillAmount = (float)vidaAtual / vidaMax;
    }
}