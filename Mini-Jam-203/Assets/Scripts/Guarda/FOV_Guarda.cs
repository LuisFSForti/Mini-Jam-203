using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(SphereCollider))]
public class FOV_Guarda : MonoBehaviour
{
    //========================== FOV ========================

    [Range(0f, 100f)]
    [SerializeField] private float _analisesPorSegundo;

    [Range(0f, 180f)]
    [SerializeField] private float _anguloFOV;

    [SerializeField] private LayerMask _layers;

    [SerializeField] private float _distanciaAviso;

    private float _distanciaMax, _prodEscalarAngulo, _intervaloAnalises, _tempoSemAnalise;
    private bool _jogadorNaArea;

    //=========================== Evento de aviso ======================
    private float _ultimoAviso;

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject == ReferenciaJogador.GameObjectJogador)
        {
            _jogadorNaArea = true;
            _tempoSemAnalise = 0f;
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.gameObject == ReferenciaJogador.GameObjectJogador)
        {
            _jogadorNaArea = false;
            _tempoSemAnalise = 0f;
        }
    }

    void Start()
    {
        _distanciaMax = this.gameObject.GetComponent<SphereCollider>().radius * this.transform.localScale.y;

        //Para não calcular acos futuramente, salva o limite do FOV em forma de cosseno
        _prodEscalarAngulo = Mathf.Cos(Mathf.Deg2Rad * _anguloFOV / 2f);

        _intervaloAnalises = 1f / _analisesPorSegundo;
        _tempoSemAnalise = 0f;

        EventPlayerVisto.JogadorVistoEvento.AddListener((Transform jogador, float distanciaAviso, float tempo) => {
            this._ultimoAviso = Time.time;
        });
        _ultimoAviso = Time.time;
    }

    // Update is called once per frame
    void Update()
    {
        if (_jogadorNaArea)
        {
            _tempoSemAnalise += Time.deltaTime;

            if(_tempoSemAnalise >= _intervaloAnalises)
            {
                _tempoSemAnalise = 0f;

                AnalisarFOV();
            }
        }
    }

    void AnalisarFOV()
    {
        Vector3 direcaoJogador = (ReferenciaJogador.GameObjectJogador.transform.position - this.transform.position).normalized;

        //Como o cosseno diminui quanto mais longe de 0, então compara por maior
        if (Vector3.Dot(this.transform.forward, direcaoJogador) >= _prodEscalarAngulo)
        {
            if (Physics.Raycast(this.transform.position, direcaoJogador, out RaycastHit hit, _distanciaMax, _layers))
            {
                if(hit.transform.gameObject == ReferenciaJogador.GameObjectJogador)
                {
                    JogadorVisto(hit.transform);
                }
            }
        }
    }

    void JogadorVisto(Transform jogador)
    {
        if (_ultimoAviso + EventPlayerVisto.IntervaloAvisos <= Time.time)
        {
            Debug.Log("ATUALIZANDO POSICAO");
            EventPlayerVisto.JogadorVistoEvento.Invoke(jogador, _distanciaAviso * this.transform.localScale.y, EventPlayerVisto.IntervaloAvisos);
        }
    }
}
