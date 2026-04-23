using UnityEngine;
using UnityEngine.UI;

public class VigorUI : MonoBehaviour
{
    public Image preenchimento;

    public void AtualizarVigor(float valorAtual, float valorMax)
    {
        preenchimento.fillAmount = valorAtual / valorMax;
    }
}