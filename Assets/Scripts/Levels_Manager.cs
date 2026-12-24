using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;
public class Levels_Manager : MonoBehaviour
{
    static public int levelCounter = 1;
    static public int y = 4;
    //public GameObject[] Level1 = new GameObject[24];
    public GameObject[] Levels = new GameObject[200];                                                             //for arrays
                                                                                                                  //public List<GameObject> Levels = new List<GameObject>();



    static public bool x = true;
    static public bool z = true;




    [SerializeField] public AudioSource buttonClick;
    [SerializeField] public AudioSource bgMusic;

    [SerializeField] public GameObject musicOn;
    [SerializeField] public GameObject musicOff;

    [SerializeField] public GameObject soundOn;
    [SerializeField] public GameObject soundOff;

    public timerMainMenu TimerMainMenu;

    Timer timerObject;
    matcher MatcherObject;
    GoogleMobileAdsDemoScript object2;





    // Test iOS ID ca-app-pub-3940256099942544~3347511713
    public static string bannerID1 = "ca-app-pub-3940256099942544/6300978111";
    public static string bannerID2 = "ca-app-pub-3940256099942544/6300978111";
    public static string interstitialID = "ca-app-pub-3940256099942544/1033173712";
    public static string videoID = "ca-app-pub-3940256099942544/5224354917";
    public static string rewardedInterstitialID = "ca-app-pub-3940256099942544/5354046379";





    ////testing IDs for google ads

    //public static string bannerID1 = "ca-app-pub-3940256099942544/6300978111";
    //public static string bannerID2 = "ca-app-pub-3940256099942544/6300978111";
    //public static string interstitialID = "ca-app-pub-3940256099942544/1033173712";
    //public static string videoID = "ca-app-pub-3940256099942544/5224354917";
    //public static string rewardedInterstitialID = "ca-app-pub-3940256099942544/5354046379";


    // Start is called before the first frame update
    void Start()
    {


        //PlayerPrefs.DeleteAll();                                                                //for deleting all the playerpreference values
        if (PlayerPrefs.GetInt("start") == 0)
        {
            levelCounter = 1;
            y = 4;
        }
        else if (PlayerPrefs.GetInt("start") > 0)
        {
            Timer.tempTime = PlayerPrefs.GetFloat("tempTime");
            //Timer.timer = PlayerPrefs.GetFloat("time");
            levelCounter = PlayerPrefs.GetInt("level");                                           //for setting playerpref value at start of the game for the levels
            y = PlayerPrefs.GetInt("NoObjects");                                                  //for setting playerPref value at start of the game for number of objects
            Timer.totatScore = PlayerPrefs.GetInt("score");
            Timer.lives.Clear();
            for (int i = 0; i < PlayerPrefs.GetInt("life"); i++)                                       //as a list was used to get the total lives so this method was adopted
            {
                Timer.lives.Add(1);
            }
        }


        //y = 6;
        //int[] evenNumbers = new int[104];
        //int k = 0;
        //while (k < 104)
        //{
        //    int num = Random.Range(0, 177) * 2;
        //    if (!evenNumbers.Contains(num))
        //    {
        //        evenNumbers[k] = num;
        //        k++;
        //    }
        //}


        int j = 0;

        //MOST IMPORTANT FOR LOOP FOR CREATING AN ARRAY OF OBJECTS THAT ARE SELECTED RANDOMLY FROM THE RESOURCES FORLDER IN COUPLE
        for (j = 0; j < Creator_destroyer.z; j += 2)                                                                                             //this for loop for accessing all the objects present in the resources folder
        {
            //var loaded = new List<GameObject>(); //loaded[j] = Resources.LoadAll("GameObjects", typeof(GameObject)).Cast<GameObject>();//Levels[j] = (GameObject)Resources.Load("Prefab/j", typeof(GameObject));
            again:
            int randomName = Random.Range(0, 88) * 2;
            GameObject randomObject = (GameObject)Resources.Load("Prefab/" + randomName, typeof(GameObject));
            GameObject randomObject2 = (GameObject)Resources.Load("Prefab/" + ++randomName, typeof(GameObject));
            if (!Levels.Contains(randomObject))
            {
                Levels[j] = randomObject;
                Levels[j + 1] = randomObject2;
                //goto again;
            }
            else
            {
                goto again;
            }


        }



        //Creator_destroyer.prefab.AddRange(Levels);


        for (int i = 0; i < y; i += 2)                                                                                    //for arrays
        {
            again2:
            int randomName = Random.Range(0, 88) * 2;
            GameObject randomObject = (GameObject)Resources.Load("Prefab/" + randomName, typeof(GameObject));
            GameObject randomObject2 = (GameObject)Resources.Load("Prefab/" + ++randomName, typeof(GameObject));

            if (!Creator_destroyer.prefab.Contains(randomObject))
            {
                Creator_destroyer.prefab[i] = randomObject;
                Creator_destroyer.prefab[i + 1] = randomObject2;
                //goto again;
            }
            else
            {
                goto again2;
            }






            //Creator_destroyer.prefab[i] = Levels[i];
        }



    }


    private void Update()
    {


        if (SceneManager.GetActiveScene().name == "MainMenu")
        {
            if (z)                                                                                      //for the setting's music buttons to be turned off and on
            {
                musicOff.SetActive(true);
                musicOn.SetActive(false);
            }
            else if (!z)
            {
                musicOff.SetActive(false);
                musicOn.SetActive(true);
            }




            if (x)
            {

                soundOff.SetActive(true);
                soundOn.SetActive(false);
            }

            else if (!x)
            {
                soundOff.SetActive(false);
                soundOn.SetActive(true);
            }
        }

    }

    private void OnApplicationQuit()
    {
        loadMainMenu();
    }


    public void incrementObjects()
    {
        if (y < 104)
        {
            y += 20;
        }
        else if (levelCounter == 10)
        {
            y += 20;
        }
        else if (levelCounter == 14)
        {
            y += 20;
        }
        else if (levelCounter == 18)
        {
            y += 20;
        }
        else if (levelCounter == 20)
        {
            y += 10;
        }
        else if (y == Creator_destroyer.z)
        {
            y = Creator_destroyer.z;
        }
        //else if (y == Creator_destroyer.z)
        //{
        //    y = Creator_destroyer.z;
        //}

        //Debug.Log("Value of y is:");
        //Debug.Log(y);
        //Debug.Log(Timer.compare3);
        //Debug.Log("value of compare is: " + Timer.compare3);
        Timer.totalScoreIncrement();
        Invoke("setzero", 1.0f);
        Creator_destroyer.x = Levels_Manager.y / 2;
        for (int i = 0; i < y; i++)
        {
            Creator_destroyer.prefab[i] = Levels[i];
        }
        PlayerPrefs.SetInt("NoObjects", y);                                                                       //for setting playerpref value at start of the game for the number of objects
    }

    public void incrementLevel()
    {
        Timer.startG = 1;
        levelCounter++;
        MainMenu.CountLevel = levelCounter;
        PlayerPrefs.SetInt("level", levelCounter);                                                        //for setting playerpref value at end of the game for the levels
        PlayerPrefs.SetInt("life", Timer.lives.Count);
        PlayerPrefs.SetInt("start", Timer.startG);

    }

    public void setzero()
    {
        Timer.compare3 = 0;
        matcher.mainScore = 0;
        //Debug.Log("value of compare is: " + Timer.compare3);

    }


    public void playButton()
    {
        SceneManager.LoadScene("GamePlay");
        if (Timer.lives.Count == 5)                                                     // logic for setting the timer of the main manu player prefs
        {
            PlayerPrefs.SetFloat("times", 1500f);

        }
        else if (Timer.lives.Count < 5)
        {

            PlayerPrefs.SetFloat("times", TimerMainMenu.time);
            Debug.Log("player pref has been set " + TimerMainMenu.time);

        }

        for (int j = 0; j < Creator_destroyer.z; j++)                                                                                             //this for loop for accessing all the objects present in the resources folder
        {
            //var loaded = new List<GameObject>(); //loaded[j] = Resources.LoadAll("GameObjects", typeof(GameObject)).Cast<GameObject>();//Levels[j] = (GameObject)Resources.Load("Prefab/j", typeof(GameObject));

            Levels[j] = (GameObject)Resources.Load("Prefab/" + j, typeof(GameObject));
        }



        for (int i = 0; i < y; i++)
        {
            Creator_destroyer.prefab[i] = Levels[i];
        }
    }



    public void loadMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
        PlayerPrefs.SetInt("life", Timer.lives.Count);

        //PlayerPrefs.SetFloat("time", Timer.timer);
        PlayerPrefs.SetFloat("tempTime", Timer.tempTime);
    }

    public void clickSound()
    {
        if (x)
        {


            buttonClick.Play();
            if (SceneManager.GetActiveScene().name == "MainMenu")
            {
                soundOff.SetActive(true);
                soundOn.SetActive(false);
            }
        }

        else if (!x)
        {

            buttonClick.Pause();
            if (SceneManager.GetActiveScene().name == "MainMenu")
            {
                soundOff.SetActive(false);
                soundOn.SetActive(true);
            }
        }
    }

    //public void bgSound()
    //{
    //    if (z)
    //    {
    //        bgMusic.playOnAwake = true;
    //        bgMusic.Play();
    //    }
    //    else if (!z)
    //    {
    //        bgMusic.playOnAwake = false;
    //        bgMusic.Pause();
    //    }
    //}



    public void bgSound()
    {
        if (z)
        {
            bgscript.bgInstance.Audio.Play();

            musicOff.SetActive(true);
            musicOn.SetActive(false);

        }
        else if (!z)
        {
            bgscript.bgInstance.Audio.Pause();

            musicOff.SetActive(false);
            musicOn.SetActive(true);

        }
    }


    public void setSoundFalse()
    {
        x = false;
    }



    public void setSoundTrue()
    {
        x = true;
    }


    public void setBoolFalse()
    {
        z = false;
    }



    public void setBoolTrue()
    {
        z = true;
    }




    public void setDragDropActive()
    {
        drag_n_drop.damn = true;
    }



    public void incrementLife()
    {
        if (Timer.lives.Count < 5)
        {
            Timer.lives.Add(1);
        }
    }



    public void setScoreZero()
    {
        Timer.timer = Timer.tempTime;
    }


    public void setTimerPrefs()
    {

        PlayerPrefs.SetFloat("tempTime", Timer.tempTime);
    }



    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~ADs id~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~//

    public void showRewardAd2()
    {
        if (Ads_Script.current.ShowRewardedVideoAd())
        {
            GoogleMobileAdsDemoScript.VideoDone += rewardLife2;
        }
    }

    public void rewardLife2(bool isDone)
    {
        if (isDone)
        {
            incrementLife();
        }
        else
        {
            Toast.current.Show("Ad is not available at the moment");
        }
        GoogleMobileAdsDemoScript.VideoDone -= rewardLife2;
    }


}
