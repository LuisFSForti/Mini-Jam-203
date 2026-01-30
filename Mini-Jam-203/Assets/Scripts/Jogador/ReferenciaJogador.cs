using UnityEngine;

public class ReferenciaJogador : MonoBehaviour
{
    public static GameObject GameObjectJogador;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GameObjectJogador = this.gameObject;
    }
}
