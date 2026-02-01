using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public enum EstadosGuarda
{
    Calmo = 0,
    Alerta = 1,
    Perseguindo = 2
};

[Serializable] public class ConfiguracoesMovimentoGuarda
{
    public float AtualizacoesPorSegundo, Velocidade, Aceleracao, VelocidadeAngular;
}

[RequireComponent(typeof(NavMeshAgent))]
public class Pathfinding_Guarda : MonoBehaviour
{
    [SerializeField] private List<Transform> _posicoes;

    [SerializeField] private float _tempoProcura;

    [SerializeField] private ConfiguracoesMovimentoGuarda _movimentoCalmo, _movimentoAlerta, _movimentoPerseguindo;

    private NavMeshAgent _agente;

    private EstadosGuarda _estado;
    private Transform _alvoAtual;
    private int _posicaoAtual;
    private float _tempoSemAtualizar, _intervaloAtualizacoes, _fimPerseguicao;

    public EstadosGuarda EstadoGuarda
    {
        get => this._estado;
        set {}
    }

    public ConfiguracoesMovimentoGuarda MovimentoCalmo
    {
        get => _movimentoCalmo;
        set { }
    }

    public ConfiguracoesMovimentoGuarda MovimentoAlerta
    {
        get => _movimentoAlerta;
        set { }
    }

    public ConfiguracoesMovimentoGuarda MovimentoPerseguicao
    {
        get => _movimentoPerseguindo;
        set { }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        EventPlayerVisto.JogadorVistoEvento.AddListener(this.JogadorVisto);

        _agente = this.gameObject.GetComponent<NavMeshAgent>();

        _posicaoAtual = 0;
        _alvoAtual = _posicoes[_posicaoAtual];

        _tempoSemAtualizar = 0f;
        TrocarEstado(EstadosGuarda.Calmo);
    }

    // Update is called once per frame
    void Update()
    {
        _tempoSemAtualizar += Time.deltaTime;

        if(_tempoSemAtualizar >= _intervaloAtualizacoes)
        {
            _tempoSemAtualizar = 0f;
            switch (_estado)
            {
                case EstadosGuarda.Calmo:
                case EstadosGuarda.Alerta:
                        if (Vector3.Distance(this.transform.position, _alvoAtual.position) <= 1f + this.transform.localScale.y/2f)
                        {
                            _posicaoAtual++;
                            _posicaoAtual %= _posicoes.Count;

                            _alvoAtual = _posicoes[_posicaoAtual];
                        }
                        break;

                case EstadosGuarda.Perseguindo:
                        if (Time.time >= _fimPerseguicao)
                        {
                            TrocarEstado(EstadosGuarda.Alerta);

                            PosicaoMaisProxima();
                        }
                        break;

                default:
                    Debug.Log("ERRO!!!");
                    Debug.Break();
                    break;
            }

            _agente.SetDestination(_alvoAtual.position);
        }
    }

    private void TrocarEstado(EstadosGuarda estado)
    {
        float escala = this.transform.localScale.x;

        switch (estado)
        {
            case EstadosGuarda.Calmo:
                _intervaloAtualizacoes = 1f/_movimentoCalmo.AtualizacoesPorSegundo;

                _agente.speed = _movimentoCalmo.Velocidade * escala;
                _agente.acceleration = _movimentoCalmo.Aceleracao * escala;

                _agente.angularSpeed = _movimentoCalmo.VelocidadeAngular * escala;

                break;
            case EstadosGuarda.Alerta:
                _intervaloAtualizacoes = 1f/_movimentoAlerta.AtualizacoesPorSegundo;

                _agente.speed = _movimentoAlerta.Velocidade * escala;
                _agente.acceleration = _movimentoAlerta.Aceleracao * escala;

                _agente.angularSpeed = _movimentoAlerta.VelocidadeAngular * escala;

                break;
            case EstadosGuarda.Perseguindo:
                _intervaloAtualizacoes = 1f/_movimentoPerseguindo.AtualizacoesPorSegundo;

                _agente.speed = _movimentoPerseguindo.Velocidade * escala;
                _agente.acceleration = _movimentoPerseguindo.Aceleracao * escala;

                _agente.angularSpeed = _movimentoPerseguindo.VelocidadeAngular * escala;

                break;
            default:
                Debug.Log("ERRO!!!");
                Debug.Break();
                break;
        }
        _estado = estado;
    }

    private void PosicaoMaisProxima()
    {
        int posMaisProx = 1;
        float distMaisProx = Vector3.Distance(this.transform.position, _posicoes[posMaisProx].position);

        for (int i = 1; i < _posicoes.Count; i++)
        {
            float dist = Vector3.Distance(this.transform.position, _posicoes[i].position);
            if (dist < distMaisProx)
            {
                posMaisProx = i;
                distMaisProx = dist;
            }
        }
        _posicaoAtual = posMaisProx;
        _alvoAtual = _posicoes[_posicaoAtual];
    }

    private void JogadorVisto(Transform posicaoJogador, float distanciaAviso, float tempoPerseguicao)
    {
        if (Vector3.Distance(this.transform.position, posicaoJogador.position) >= distanciaAviso)
            return;

        _alvoAtual = posicaoJogador;

        _fimPerseguicao = Time.time + tempoPerseguicao + _tempoProcura;

        TrocarEstado(EstadosGuarda.Perseguindo);
    }
}
