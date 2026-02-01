using UnityEngine;
using UnityEngine.Events;

public class EventPlayerVisto : MonoBehaviour
{
    //Transform do jogador, distância do aviso e tempo máximo de perseguição
    public static UnityEvent<Transform, float, float> JogadorVistoEvento = new UnityEvent<Transform, float, float>();
    public static float IntervaloAvisos = 2f;
}
