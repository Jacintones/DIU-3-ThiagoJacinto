
using UnityEngine;

namespace Assets.Items
{

    public class ItemRotacao : MonoBehaviour
    {
        public float velocidadeRotacao = 180f;

        void Update()
        {
            transform.Rotate(0, 0, velocidadeRotacao * Time.deltaTime);
        }
    }
}
