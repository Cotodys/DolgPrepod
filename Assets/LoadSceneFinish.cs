using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LoadSceneFinish : MonoBehaviour
{

    [SerializeField] private Transform _player;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            SceneManager.LoadScene("ThanksForGame");
        }
    }
}
