using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InteractiveArea : MonoBehaviour
{
    public ScoreUiManager ScoreUimgr;
    void OnCollisionEnter(Collision col)
    {
        if(col.gameObject.CompareTag("PICKABLE"))

        {
            Destroy(col.gameObject);
            ScoreUimgr.AddPointAndUpdateScore();

           
        }

        if(col.gameObject.CompareTag("Hurting"))
        {
            Destroy(col.gameObject);
            ScoreUimgr.SubstractVidaAndUpdateScore();
        }
    }



}
