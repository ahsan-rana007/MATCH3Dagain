using TMPro;
using UnityEngine;

public class MainMenu : MonoBehaviour
{
    public TMP_Text level1;
    public TMP_Text totalScore;


    static public int CountLevel;




    public GameObject playButton;
    public Vector3 size;
    public iTween.EaseType EaseType3;
    public iTween.LoopType loopType3;

    public GameObject adPrefab;

    static public bool ActivePrefab = false;



    // Start is called before the first frame update
    void Start()
    {
        if (!ActivePrefab)
        {
            ActivePrefab = true;
            DontDestroyOnLoad(Instantiate(adPrefab));
        }

        //Levels_Manager.levelCounter = 1;
        CountLevel = 1;
        buttonDubDub();
    }

    // Update is called once per frame
    void Update()
    {
        levelCount();

        totalScoreCount();

    }


    void levelCount()
    {


        //level1.text = string.Format("{0:00}", CountLevel);
        level1.text = string.Format("{0:00}", Levels_Manager.levelCounter);


    }


    void totalScoreCount()
    {
        totalScore.text = Timer.totatScore.ToString();
    }

    public void setDragDropActive()
    {
        drag_n_drop.damn = true;
    }

    public void disableDragDrop()
    {
        drag_n_drop.damn = false;
    }



    public void buttonDubDub()
    {
        iTween.ScaleFrom(playButton, iTween.Hash("x", 0.9f, "y", 0.9f, "time", 1f, "loopType", loopType3, "easetype", EaseType3));
    }





    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~for google ads~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~//


    public void showRewardAd()
    {
        if (Ads_Script.current.ShowRewardedVideoAd())
        {
            GoogleMobileAdsDemoScript.VideoDone += rewardLife;
        }
    }

    public void rewardLife(bool isDone)
    {
        if (isDone)
        {
            if (Timer.lives.Count < 5)
            {
                Timer.lives.Add(1);
            }
        }
        else
        {
            Toast.current.Show("Ad is not available at the moment");
        }
        GoogleMobileAdsDemoScript.VideoDone -= rewardLife;
    }



}
