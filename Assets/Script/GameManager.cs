
using UnityEditor;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    public Player player;
    public UI ui;
    public int scores;
    private void Awake()
    {
        if (instance != null)
        {
            Destroy(instance.gameObject);
        }
        else
        {
            instance = this;
        }
        Pause();
     
        ui.showStart();
        ui.hidGameover();
        ui.UpdateScore();
    }
    public void play()
    {

        scores = 0;
        Time.timeScale = 1;
        player.transform.position = Vector3.zero;
        player.direction = Vector3.zero;
        player.enabled = true;
        ui.hidStart();
        ui.UpdateScore();
        ui.hidButton();
        ui.hidGameover();
        Pipe[] pipes = FindObjectsOfType<Pipe>();
        foreach (var pipe in pipes)
        {
            Destroy(pipe.gameObject);
        }
        player.open = true;
    }

    // Update is called once per frame
    void Update()
    {
        IS();
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Application.Quit();
        }

    }

    private void IS()
    {
        if (scores == 100)
        {
            ui.showanswer();
        }
    }

    public void Pause()
    {
        Time.timeScale = 0f;
        player.enabled = false;
    }
    public void GameOver()
    {
        ui.ShowGameOver();
        ui.ShowButton();
        Pause();
    }
    public void AddScore()
    {
        scores++;
        ui.UpdateScore();
    }
    public void Showm()
    {
        ui.showm();
    }
    public void ExitGame()
    {
        Debug.Log(1);
          Application.Quit(); 
    }
}
