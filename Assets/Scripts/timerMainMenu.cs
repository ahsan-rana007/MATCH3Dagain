using TMPro;
using UnityEngine;

public class timerMainMenu : MonoBehaviour
{
    public TMP_Text timerText;
    public TMP_Text livesText;


    public GameObject casualPlay;
    public GameObject newPlay;


    public int minutes;
    public int seconds;


    public float time;









    private void Start()
    {
        if (Timer.lives.Count < 5)
        {
            time = PlayerPrefs.GetFloat("times");
        }
        else if (Timer.lives.Count == 5)
        {
            time = 1500f;

        }



    }
    // Update is called once per frame
    void Update()
    {
        displayLives();

        if (Timer.lives.Count < 5)                                                  //CONDITION; the timer only starts when the lives are smaller than 5
        {
            startTimer();


            if (time <= 1)                                                              //condition(in the function) :if the timer hits 0 increase the live and restart the timer
            {
                time = 1500f;
                incrementLives();
            }



        }
        else
            if (Timer.lives.Count == 5)                                             // condition ; when lives are 5 stop timer
        {
            stopTimer();
        }




        if (Timer.lives.Count == 0)
        {
            disableCasual();
            activeNew();
        }
        else if (Timer.lives.Count > 0)
        {
            activeCasual();
            disableNew();
        }

    }






    void displayTime()
    {



        minutes = Mathf.FloorToInt(time / 60);
        seconds = Mathf.FloorToInt(time - minutes * 60);

        timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);

    }


    void displayLives()
    {
        livesText.text = Timer.lives.Count.ToString();
    }


    void incrementLives()
    {

        Timer.lives.Add(1);
        if (Timer.lives.Count < 5)                                                 // precaution for increasing or restarting the timer if life is smaller than 5
        {
            startTimer();
            //Invoke("startTimer", 1.0f);
        }


    }



    void startTimer()
    {


        time -= Time.deltaTime;
        displayTime();
    }


    void stopTimer()
    {
        time = 0f;
        displayTime();
    }

    void activeCasual()
    {
        casualPlay.SetActive(true);
    }



    void activeNew()
    {
        newPlay.SetActive(true);
    }



    void disableCasual()
    {
        casualPlay.SetActive(false);
    }


    void disableNew()
    {
        newPlay.SetActive(false);
    }




}
