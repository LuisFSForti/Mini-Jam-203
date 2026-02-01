using System.Collections;
using UnityEngine;

public class MusicaFundo : MonoBehaviour
{
    [SerializeField] private AudioClip _intro, _musicaCalma, _musicaAlerta, _musicaPerseguicao;

    [SerializeField] private float _volumeIntroPerseguicao, _volumeCalmoAlerta, _tempoFadeOut, _tempoExtraPerseguicao;

    private AudioSource _fonteAudioIntroPerseguicao, _fonteAudioCalmoAlerta;
    private float _fimPerseguicao;
    private bool _perseguindo, _estaoAlerta;

    private Coroutine _corrotinaFadeout;

    void Start()
    {
        _fonteAudioIntroPerseguicao = this.gameObject.AddComponent<AudioSource>();
        _fonteAudioCalmoAlerta = this.gameObject.AddComponent<AudioSource>();

        _fonteAudioIntroPerseguicao.volume = _volumeIntroPerseguicao;
        _fonteAudioCalmoAlerta.volume = _volumeCalmoAlerta;

        _perseguindo = false;
        _estaoAlerta = false;
        _fimPerseguicao = 0f;

        double dspInicio = AudioSettings.dspTime;

        _fonteAudioIntroPerseguicao.clip = _intro;
        _fonteAudioIntroPerseguicao.loop = false;
        _fonteAudioIntroPerseguicao.PlayScheduled(dspInicio);

        _fonteAudioCalmoAlerta.clip = _musicaCalma;
        _fonteAudioCalmoAlerta.loop = true;
        _fonteAudioCalmoAlerta.PlayScheduled(dspInicio + _intro.length);

        EventPlayerVisto.JogadorVistoEvento.AddListener(AlertaPerseguicao);
    }

    void Update()
    {
        if (_perseguindo && Time.time >= _fimPerseguicao)
        {
            _perseguindo = false;

            if(_corrotinaFadeout != null)
                StopCoroutine(_corrotinaFadeout);

            _corrotinaFadeout = StartCoroutine(FadeOut());
        }
    }

    IEnumerator FadeOut()
    {
        float volumeAlerta = 0f;
        float volumePerseguicao = _volumeIntroPerseguicao;

        _fonteAudioCalmoAlerta.Play();

        float tempo = 0f;
        while (tempo < _tempoFadeOut)
        {
            tempo += Time.deltaTime;
            _fonteAudioCalmoAlerta.volume = Mathf.Lerp(volumeAlerta, _volumeCalmoAlerta, tempo/_tempoFadeOut);
            _fonteAudioIntroPerseguicao.volume = Mathf.Lerp(volumePerseguicao, 0f, tempo/_tempoFadeOut);
            yield return null;
        }

        _fonteAudioIntroPerseguicao.Stop();
    }


    void AlertaPerseguicao(Transform transformJogador, float distanciaAviso, float intervaloAvisos)
    {
        _fimPerseguicao = Time.time + intervaloAvisos + _tempoExtraPerseguicao;

        if (!_perseguindo)
        {
            if(_corrotinaFadeout != null)
            {
                StopCoroutine(_corrotinaFadeout);
                _fonteAudioIntroPerseguicao.volume = _volumeIntroPerseguicao;
            }

            _fonteAudioCalmoAlerta.Stop();

            if (!_estaoAlerta)
            {
                _fonteAudioCalmoAlerta.clip = _musicaAlerta;
                _fonteAudioCalmoAlerta.loop = true;

                _fonteAudioIntroPerseguicao.Stop();
                _fonteAudioIntroPerseguicao.clip = _musicaPerseguicao;
                _fonteAudioIntroPerseguicao.loop = true;
            }

            _fonteAudioIntroPerseguicao.Play();
        }

        _estaoAlerta = true;
        _perseguindo = true;
    }
}
