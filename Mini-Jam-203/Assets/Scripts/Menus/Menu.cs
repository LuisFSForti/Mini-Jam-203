using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Menu : MonoBehaviour
{
    [SerializeField] public List<GameObject> telas;
    private int _telaAtual = 0;
    
    public void MudarTelas(int operacao)
    {
        telas[_telaAtual].SetActive(false);
        _telaAtual += operacao;
        telas[_telaAtual].SetActive(true);
    }

    public void CarregarCena(string cena)
    {
        SceneManager.LoadScene(cena);
    }
    
    public void ExitGame()
    {
        Application.Quit();
    }
}
