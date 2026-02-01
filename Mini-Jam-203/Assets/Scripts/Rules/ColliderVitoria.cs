using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ColliderVitoria : MonoBehaviour
{
    private void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.CompareTag("Player") || other.gameObject.CompareTag("Jogador"))
        {
            Cursor.visible = true;
            SceneManager.LoadScene("Vitoria");
        }
    }
}
