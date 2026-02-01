using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
[RequireComponent(typeof(AudioLowPassFilter))]
[RequireComponent(typeof(AudioReverbFilter))]
[RequireComponent(typeof(Pathfinding_Guarda))]
public class Passos_Guarda : MonoBehaviour
{
    [SerializeField] private List<AudioClip> _passos;
    [SerializeField] private float _passosPorSegundoCalmo, _variacaoMaximaSegundos;

    [SerializeField] private LayerMask _layerParedeGrossa, _layerParedeLeve;

    private float _intervaloPassosCalmo, _intervaloPassosAlerta, _intervaloPassosPerseguicao, _ultimoPassoDado;

    private AudioSource _fonteAudio;
    private AudioLowPassFilter _lowPass;
    private AudioReverbFilter _reverb;
    private Pathfinding_Guarda _pathfinding;
    private float _abafoPorParede = 7500f, _ecoPorParede = 500f, _velocidadeTransicao = 5f;

    void Start()
    {
        _fonteAudio = GetComponent<AudioSource>();
        _lowPass = GetComponent<AudioLowPassFilter>();
        _reverb = GetComponent<AudioReverbFilter>();
        _pathfinding = GetComponent<Pathfinding_Guarda>();

        _lowPass.cutoffFrequency = 22000f;
        _reverb.reverbLevel = -10000f;

        _intervaloPassosCalmo = 1f / _passosPorSegundoCalmo;
        _ultimoPassoDado = 0f;

        _intervaloPassosAlerta = _intervaloPassosCalmo * _pathfinding.MovimentoCalmo.Velocidade / _pathfinding.MovimentoAlerta.Velocidade;
        _intervaloPassosPerseguicao = _intervaloPassosCalmo * _pathfinding.MovimentoCalmo.Velocidade / _pathfinding.MovimentoPerseguicao.Velocidade;

        //"Clipe fantasma" para corrigir um erro da unity
        _fonteAudio.clip = _passos[0];
    }

    void Update()
    {
        HandleOcclusion();

        float intervaloAtual = _intervaloPassosCalmo;
        switch (_pathfinding.EstadoGuarda)
        {
            case EstadosGuarda.Alerta:
                intervaloAtual = _intervaloPassosAlerta;
                break;
            case EstadosGuarda.Perseguindo:
                intervaloAtual = _intervaloPassosPerseguicao;
                break;
        }

        _ultimoPassoDado += Time.deltaTime;
        if (_ultimoPassoDado >= intervaloAtual)
        {
            _ultimoPassoDado = Random.Range(-1f, 1f) * _variacaoMaximaSegundos;

            _fonteAudio.PlayOneShot(_passos[Random.Range(0, _passos.Count)]);
        }
    }

    private void HandleOcclusion()
    {
        Vector3 direcaoJogador = ReferenciaJogador.GameObjectJogador.transform.position - transform.position;
        
        RaycastHit[] hits = Physics.RaycastAll(transform.position, direcaoJogador, direcaoJogador.magnitude, _layerParedeLeve);
        int qtdParedes = hits.Length;

        hits = Physics.RaycastAll(transform.position, direcaoJogador, direcaoJogador.magnitude, _layerParedeGrossa);
        int qtdParedesGrossas = hits.Length;

        float freqFiltro;
        if(qtdParedesGrossas > 0)
            freqFiltro = 0f;
        else
            freqFiltro = Mathf.Max(500f, 22000f - (qtdParedes * _abafoPorParede));
        float reverb = Mathf.Min(0f, -5000f + (qtdParedes * _ecoPorParede));
        float reverbDry = 0 - 500 * qtdParedes;

        // Apply smoothing
        _lowPass.cutoffFrequency = Mathf.Lerp(_lowPass.cutoffFrequency, freqFiltro, Time.deltaTime * _velocidadeTransicao);
        _reverb.reverbLevel = Mathf.Lerp(_reverb.reverbLevel, reverb, Time.deltaTime * _velocidadeTransicao);
        _reverb.dryLevel = Mathf.Lerp(_reverb.dryLevel, reverbDry, Time.deltaTime * _velocidadeTransicao);
    }
}