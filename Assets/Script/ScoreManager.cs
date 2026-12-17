using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using System;

public class ScoreManager : MonoBehaviour
{
    public int score = 0;
    public TextMeshProUGUI scoretext;
    private SwipeScript sb;

    private void Start()
    {
        sb = GameObject.FindObjectOfType(typeof(SwipeScript)) as SwipeScript;
        if (sb == null)
        {
            Debug.LogError("SpawnBall component not found!");
        }
        else
        {
            sb.respawned = false;
        }

        if (scoretext == null)
        {
            Debug.LogError("Score text is not assigned!");
        }
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Meteor") && sb != null && sb.respawned == true)
        {
            scoreUpdate();
        }
    }

    private void scoreUpdate()
    {
        score += 5;
        if (scoretext != null)
        {
            scoretext.SetText("Score : " + score);
        }
        Debug.Log("Score = " + score);
        sb.respawned = false;
    }
}
