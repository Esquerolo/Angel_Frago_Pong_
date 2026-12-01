using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Game_Manager : MonoBehaviour
{
    public int puntosJugador1 = 0;
    public int puntosJugador2 = 0;
    public string marcador;
    public AudioClip pointsScoredSound;
    public AudioClip WinSound;
    public AudioSource _AudioSource;
    public TMP_Text textomarcador;
    public GameObject winPanel;
    public TMP_Text resultado;

    // Start is called before the first frame update
    void Start()
    {
        Time.timeScale = 1f;
        _AudioSource = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        textomarcador.text = puntosJugador1 + " | " + puntosJugador2;
    }
    public void UpdatePointsText()
    {
        marcador = puntosJugador1 + " | " + puntosJugador2;
        textomarcador.text = marcador;

        if (puntosJugador1 >= 5 || puntosJugador2 >= 5)
        {
            if (puntosJugador1 >= 5)
            {
                resultado.text = "YOU WIN!";
            }
            else
            {
                resultado.text = "YOU LOSE!";
            }

            _AudioSource.clip = WinSound;
            winPanel.SetActive(true);
            Time.timeScale = 0f;
        }
        else
        {
            _AudioSource.clip = pointsScoredSound;
        }

        _AudioSource.Play();
    }
}


