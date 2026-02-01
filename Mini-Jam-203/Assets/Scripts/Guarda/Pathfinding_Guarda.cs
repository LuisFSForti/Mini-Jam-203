using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class Pathfinding_Guarda : MonoBehaviour
{
    private enum EstadosGuarda
    {
        Calmo = 0,
        Alerta = 1,
        Perseguindo = 2
    };

    [Serializable] private class ConfiguracoesMovimento
    {
        public float AtualizacoesPorSegundo, Velocidade, Aceleracao, VelocidadeAngular;
    }

    [SerializeField] private List<Transform> _posicoes;

    [SerializeField] private float _distanciaAviso, _tempoProcura;

    [SerializeField] private ConfiguracoesMovimento _movimentoCalmo, _movimentoAlerta, _movimentoPerseguindo;

    private NavMeshAgent _agente;

    private EstadosGuarda _estado;
    private Transform _alvoAtual;
    private int _posicaoAtual;
    private float _tempoSemAtualizar, _intervaloAtualizacoes, _fimPerseguicao;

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

                            _alvoAtual = _posicoes[_posicaoAtual];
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

    private void JogadorVisto(Transform posicaoJogador, float tempoPerseguicao)
    {
        if (Vector3.Distance(this.transform.position, posicaoJogador.position) >= _distanciaAviso * this.transform.localScale.y)
            return;

        _alvoAtual = posicaoJogador;

        _fimPerseguicao = Time.time + tempoPerseguicao + _tempoProcura;

        TrocarEstado(EstadosGuarda.Perseguindo);
    }
}
