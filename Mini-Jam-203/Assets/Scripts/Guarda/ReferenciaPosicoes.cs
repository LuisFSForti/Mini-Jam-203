using System.Collections.Generic;
using UnityEngine;

public class ReferenciaPosicoes : MonoBehaviour
{
    public static List<Transform> TodasAsPosicoes = new List<Transform>();

    void Awake()
    {
        TodasAsPosicoes.Clear();

        GetFilhos(this.gameObject.tag, this.transform);
    }

    void GetFilhos(string tagReferencia, Transform pai)
    {
        //Pega todos os filhos do objeto
        foreach (Transform obj in pai)
        {
            //Se for uma posição
            if (obj.CompareTag(tagReferencia))
            {
                TodasAsPosicoes.Add(obj);
            }
            else if (obj.childCount > 0)
            {
                GetFilhos(tagReferencia, obj);
            }
        }
    }
}
