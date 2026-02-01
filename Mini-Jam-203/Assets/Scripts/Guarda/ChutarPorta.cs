using UnityEngine;

public class ChutarPorta : MonoBehaviour
{
    [SerializeField] private LayerMask _layerPorta;

    void OnCollisionEnter(Collision collision)
    {
        if (((1 << collision.gameObject.layer) & _layerPorta) != 0)
        {
            collision.gameObject.GetComponent<Porta>().ForcarPortaAberta();
        }
    }
}
