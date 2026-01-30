using UnityEngine;
using UnityEngine.Events;

public class EventPlayerVisto : MonoBehaviour
{
    //Transform do jogador e tempo máximo de perseguição
    public static UnityEvent<Transform, float> JogadorVistoEvento = new UnityEvent<Transform, float>();
    public static float IntervaloAvisos = 2f;
}
