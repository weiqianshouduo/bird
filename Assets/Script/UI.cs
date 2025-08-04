using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UI : MonoBehaviour
{
    public Text score;
    public GameObject GameOver;
    public GameObject reStart;
    public GameObject start;
    public GameObject tip;
    public GameObject m;
    public Text flag;
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }
    public void showStart()
    {
        start.SetActive(true);
    }
    public void ShowButton()
    {
        reStart.SetActive(true);
    }
    public void ShowGameOver()
    {
        GameOver.SetActive(true);
    }
    public void showanswer()
    {
        flag.text = "_reverse_unity}";
        tip.SetActive(true);
    }
    public void showm()
    {
        m.SetActive(true);

    }
    public void hidButton()
    {
        reStart.SetActive(false);
    }
    public void hidGameover()
    {
        GameOver.SetActive(false);
    }
    public void hidStart()
    {
        start.SetActive(false);
    }
    public void UpdateScore()
    {
        score.text = GameManager.instance.scores.ToString();
    }
}
