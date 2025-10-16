using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public Text ScoreText;

    public GameObject GameoverPanel;

    public void SetScoreText(string txt)
    {
        if (ScoreText)
        {
            ScoreText.text = txt;
        }
    }

    public void ShowGameoverPanel(bool isShow)
    {
        if (GameoverPanel)
        {
            GameoverPanel.SetActive(isShow);
        }
    }
}
