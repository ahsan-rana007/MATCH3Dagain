using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;


public class Timer : MonoBehaviour
{
    public int k = 1;
    static public int totatScore = 0;
    static public int compare3 = 0;
    static public int startG = 0;

    public TMP_Text textTimer;
    public TMP_Text textScore;
    public TMP_Text textScore2;
    public TMP_Text scoreLose;
    public TMP_Text scoreWon;
    public TMP_Text totalScores;


    public TMP_Text levels;
    public TMP_Text levelPause;
    public TMP_Text levelLose;
    public TMP_Text levelWon;


    static public List<int> lives = new List<int>() { 1, 1, 1, 1, 1 };


    public const int levelTime = 20;
    public int multiplier = 1;

    static public bool isTimer = false;
    public bool complete = false;
    public bool timePaused = false;
    public bool check = true;
    public bool temp = false;
    static public float tempTime = 120f;
    static public float timer = 120f;
    public const int standard = 361;

    [SerializeField] public GameObject gameOver;
    [SerializeField] public GameObject gamePlay;
    [SerializeField] public GameObject gameWon;
    [SerializeField] public GameObject pauseButton;
    [SerializeField] public GameObject WonPanel;
    [SerializeField] public GameObject LosePanel;
    [SerializeField] public GameObject StartPanel;
    [SerializeField] public GameObject LoseScale;
    [SerializeField] public GameObject WonScale;
    [SerializeField] public GameObject StartScale;




    [SerializeField] public GameObject gamePause;
    [SerializeField] public GameObject lessLives;


    [SerializeField] public AudioSource bgMusicPlay;



    GoogleMobileAdsDemoScript adObject;


    private void Start()
    {
        k = 1;
        complete = true;
        isTimer = true;
        timer = tempTime;

    }




    private void FixedUpdate()
    {
        if (isTimer)
        {
            //AdsManager.instance.RequestInterstitial();
            if (timePaused == false)
            {
                timer -= Time.deltaTime;
                DisplayTime();
            }
            else if (timePaused == true)
            {

                DisplayTime();
            }

            scoreCounter();
            levelCount();

            if (compare3 == Levels_Manager.y / 2 /*Creator_destroyer.x*/ /*|| timer <= 1*/)                                     // condition 1; level cleared: IF ALL OBJECTS ARE SOLVED THAN TIMER STOPS AND HERE WE CAN ADD YOU WON UI
            {
                complete = false;

                //isTimer = false;
            }
            if (!complete)
            {
                Invoke("wonPanelVar", 1f);

                if (k == 0)
                {

                    gameWon.gameObject.SetActive(true);
                    complete = true;
                    Invoke("scalingW", 0.2f);
                }

                pauseButton.gameObject.SetActive(false);
                pauseTime();
                //gamePlay.gameObject.SetActive(false);
            }



            if (timer <= 1)                                                                                   //condition 2; game over: IF THE TIMER SHUTS OFF BEFORE COMPLETING ALL THE OBJECTS THE TIMER STOPS AND HERE WE CAN ADD LOSE UI
            {


                //temp = true;

                drag_n_drop.damn = false;
                isTimer = false;
                if (lives.Count > 0)                                             // for decreasing the value of life after every lose
                {
                    //lives.RemoveAt(lives.Count - 1);
                }
                else if (lives.Count == 0)                                       //here put action to be taken if there are none lives remaining
                {
                    gamePause.SetActive(false);
                    lessLives.SetActive(true);
                    if (timer == 0)
                    {

                    }
                }


            }

        }

        else if (!isTimer)                                                                                   //same condition 2 part, showoing the gameover panel
        {

            gameOver.gameObject.SetActive(true);
            disableDragDrop();

            Invoke("scaling", 0.2f);
            pauseButton.gameObject.SetActive(false);
            pauseTime();

            //if (temp)
            //{

            //    adObject.RequestRewardedAd();
            //    //Ads_Script.current.ShowInterstitialAd();
            //    temp = false;
            //}

            //AdsManager.instance.ShowInterstitial();

            //AdsManager.instance.ShowInterstitial();
            //gamePlay.gameObject.SetActive(false);
            //gameOver.enabled = false;


            //for showing ad on game over



        }

    }




    void DisplayTime()
    {
        int minutes = Mathf.FloorToInt(timer / 60.0f);
        int seconds = Mathf.FloorToInt(timer - minutes * 60);
        textTimer.text = string.Format("{0:00}:{1:00}", minutes, seconds);
    }



    public void setTimerActive()
    {
        isTimer = true;
        timer = tempTime;
    }


    public void nextLevel()
    {

        if (timer > 1)
        {
            if (Levels_Manager.levelCounter <= 4)
            {
                timer = 360f;
                tempTime = timer;
            }
            else if (Levels_Manager.levelCounter < 10 && Levels_Manager.levelCounter > 4)
            {
                decreaseTime();
            }
            else if (Levels_Manager.levelCounter == 10)
            {
                setStandardTime();
            }
            else if (Levels_Manager.levelCounter < 14 && Levels_Manager.levelCounter > 10)
            {
                decreaseTime();
            }
            else if (Levels_Manager.levelCounter == 14)
            {
                setStandardTime();
            }
            else if (Levels_Manager.levelCounter < 18 && Levels_Manager.levelCounter > 14)
            {
                decreaseTime();
            }
            else if (Levels_Manager.levelCounter == 18)
            {
                setStandardTime();
            }
            else if (Levels_Manager.levelCounter < 20 && Levels_Manager.levelCounter > 18)
            {
                decreaseTime();
            }
            else if (Levels_Manager.levelCounter == 20)
            {
                setStandardTime();
            }
        }
    }




    public void pauseTime()
    {
        timePaused = true;
    }

    public void unpauseTime()
    {
        timePaused = false;
    }


    public void disableWonPanel()
    {
        gameWon.gameObject.SetActive(false);
        k = 1;
        matcher.compare = 0;
        complete = true;
        compare3 = 0;
    }

    public void enableWonPanel()
    {
        gameWon.gameObject.SetActive(true);
        wonPanelVar();
    }


    public void disableLosePanel()
    {
        gameOver.gameObject.SetActive(false);

    }


    public void disableDragDrop()
    {
        drag_n_drop.damn = false;
    }

    public void setDragDropActive()
    {
        drag_n_drop.damn = true;
    }



    public void wonPanelVar()
    {
        k = 0;

    }

    public void wonPanel1()
    {
        k = 1;
        complete = true;
    }



    public void setScoreZero()
    {
        matcher.compare = 0;
        compare3 = 0;
        matcher.mainScore = 0;

    }
    void scoreCounter()
    {
        textScore.text = matcher.compare.ToString();
        textScore2.text = matcher.compare.ToString();
        //textScore3.text = matcher.compare.ToString();
        //scorePause.text = matcher.compare.ToString();
        scoreLose.text = matcher.compare.ToString();
        scoreWon.text = matcher.compare.ToString();

    }

    void levelCount()
    {
        levels.text = Levels_Manager.levelCounter.ToString();
        levelPause.text = Levels_Manager.levelCounter.ToString();
        levelLose.text = Levels_Manager.levelCounter.ToString();
        levelWon.text = Levels_Manager.levelCounter.ToString();
    }








    static public void totalScoreIncrement()
    {
        totatScore = totatScore + matcher.mainScore;
        PlayerPrefs.SetInt("score", totatScore);
        //Debug.Log(totatScore);
    }



    public void backToHome()
    {
        gamePause.SetActive(true);
        SceneManager.LoadScene("MainMenu");

        lessLives.SetActive(false);
    }



    public void onOffBgMusic()
    {
        if (check)
        {
            bgMusicPlay.Play();
        }
        else if (!check)
        {
            bgMusicPlay.Pause();
        }
    }



    public void decreaseTime()
    {
        timer = standard - levelTime * multiplier;
        multiplier++;
        tempTime = timer;

    }

    public void setStandardTime()
    {
        multiplier = 1;
        timer = standard;
        tempTime = timer;
    }





    public void scaling()
    {
        iTween.ScaleTo(LosePanel, new Vector3(1, 1, 1), 0.5f);
    }


    public void scalingW()
    {
        iTween.ScaleTo(WonPanel, new Vector3(1, 1, 1), 0.5f);
    }

    public void scalingStart()
    {
        iTween.ScaleTo(StartPanel, new Vector3(1, 1, 1), 0.5f);
    }


    public void decrementLife()
    {

        if (lives.Count > 0)                                             // for decreasing the value of life after every lose
        {
            lives.RemoveAt(lives.Count - 1);
        }
    }


    public void addTime()
    {
        isTimer = true;
        timer += 0.1f;
        unpauseTime();

        pauseButton.gameObject.SetActive(true);
    }




    public void setScaleZero()
    {
        LoseScale.transform.localScale = new Vector3(0, 0, 0);
    }


    public void setScaleZeroW()
    {
        WonScale.transform.localScale = new Vector3(0, 0, 0);
    }


    public void setScaleZeroS()
    {
        StartScale.transform.localScale = new Vector3(0, 0, 0);
    }






    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~ for google ads~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~//


    public void showRewardAd()
    {
        if (Ads_Script.current.ShowRewardedVideoAd())
        {
            GoogleMobileAdsDemoScript.VideoDone += reward;
        }

    }

    public void reward(bool isDone)
    {
        if (isDone)
        {
            addTime();

            timer = 60f;
        }
        else
        {
            Toast.current.Show("Ad is not available at the moment");
        }
        GoogleMobileAdsDemoScript.VideoDone -= reward;
    }




    public void interstitialAddShow()
    {

        Ads_Script.current.ShowInterstitialAd();
    }


    //public TMP_Text levels;
    //public TMP_Text levelPause;
    //public TMP_Text levelLose;
    //public TMP_Text levelWon;












    //public float timeRemaining = 10;
    //public bool timerIsRunning = false;
    //public Text timeText;


    //// Start is called before the first frame update
    //void Start()
    //{
    //    timerIsRunning = true;
    //}

    //// Update is called once per frame
    //void Update()
    //{
    //    if (timerIsRunning)
    //    {
    //        if (timeRemaining > 0)
    //        {
    //            timeRemaining -= Time.deltaTime;
    //            DisplayTime(timeRemaining);
    //        }
    //        else
    //        {
    //            Debug.Log("Time has run out");
    //            timeRemaining = 0;
    //            timerIsRunning = false;
    //        }


    //    }
    //}

    //void DisplayTime(float timeToDisplay)
    //{
    //    timeToDisplay += 1;
    //    float minutes = Mathf.FloorToInt(timeToDisplay / 60);
    //    float seconds = Mathf.FloorToInt(timeToDisplay % 60);
    //    timeText.text = string.Format("{0:00} : {1:00}", minutes, seconds);
    //    Debug.Log(timeText);
    //}
}
