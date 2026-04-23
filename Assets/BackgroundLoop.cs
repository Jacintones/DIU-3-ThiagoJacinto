using UnityEngine;

public class BackgroundLoop : MonoBehaviour
{
    private float largura;
    private Transform cam;

    void Start()
    {
        cam = Camera.main.transform;
        largura = GetComponent<SpriteRenderer>().bounds.size.x;
    }

    void Update()
    {
        float distancia = cam.position.x - transform.position.x;
        if (Mathf.Abs(distancia) >= largura)
        {
            transform.position += new Vector3(largura * Mathf.Sign(distancia), 0, 0);
        }
    }
}