using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class ScoreUiManager : MonoBehaviour
{
    public TextMeshProUGUI txtScore;
    public int score = 0;
    void Start()
    {
        txtScore.text = score.ToSrting();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
