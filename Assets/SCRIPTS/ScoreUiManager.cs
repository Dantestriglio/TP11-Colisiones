using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class ScoreUiManager : MonoBehaviour
{
    public TextMeshProUGUI txtScore;
    public TextMeshProUGUI txtvida;
    public int Score = 0;
    public int vida = 3;

    void Start()
    {
        txtScore.text = Score.ToString(); 
        txtvida.text = vida.ToString();
    }

    public void AddPointAndUpdateScore()
    {
        Score ++ ;
        txtScore.text = Score.ToString(); 

        if(Score >= 3)
        {
            txtScore.text = "Ganaste";
        }
    }

    public void SubstractVidaAndUpdateScore()
    {
        vida -- ;
        txtvida.text = vida.ToString();
        if(vida <= 0)
        {
            txtvida.text = "Perdiste";
        }
    }
}