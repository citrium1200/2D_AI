using System;
using System.Threading;
using JetBrains.Annotations;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;

public class timeManager : MonoBehaviour
{
    [SerializeField] float timer;
    [SerializeField] TextMeshProUGUI scoreText;
    [SerializeField] GameObject deathScreen;
    void Update()
    {
        timer += Time.deltaTime;

        float seconds = Mathf.RoundToInt(timer);

        if (deathScreen.activeInHierarchy == true)
        {
            timer = seconds;
        }
        else
        {
            scoreText.text = seconds.ToString();
        }
    }
}
