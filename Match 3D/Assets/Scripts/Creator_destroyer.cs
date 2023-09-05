using System.Collections.Generic;
using UnityEngine;

public class Creator_destroyer : MonoBehaviour
{
    static public int z = 174;                                                                           //representing the number of elements to be added into levels from the resource folder
    public int i;
    static public int x = 0;
    public bool test = true;
    public bool test2 = true;
    static public Object[] prefab = new GameObject[200];                                               //for arrays
    public Object[] store = new GameObject[200];                                                       //for arrays
    public GameObject pre_object;
    //static public List<GameObject> prefab = new List<GameObject>();
    //static public List<GameObject> store = new List<GameObject>();


    public GameObject tutorialHand;
    static public GameObject tempo = null;
    public Vector3 handInitial;
    public iTween.EaseType EaseType2;
    public iTween.LoopType loopType2;












    // Start is called before the first frame update
    void Start()
    {
        //x = z / 2;
        x = Levels_Manager.y / 2;


        matcher.temp = this.gameObject;

        tutorialHand = (GameObject)Resources.Load("stuff/hand", typeof(GameObject));
        handInitial = new Vector3(2f, 1.5f, 1.5f);

    }


    private void FixedUpdate()
    {
        if (test)
        {
            instantiateObjects();
        }

        if (!test2)
        {
            destroyObjects();
        }
    }




    void instantiateObjects()
    {
        //for instantiating objects at first level for the tutorial
        if (Levels_Manager.levelCounter == 1)
        {
            initiateTutorial();
            var st = new List<Vector3>();
            st.Add(new Vector3(-2.30999994f, 0.799000025f, 6.63459873f));
            st.Add(new Vector3(2.17999983f, 0.799000025f, 6.6500001f));
            st.Add(new Vector3(-2.0999999f, 0.799000025f, 2.49000001f));
            st.Add(new Vector3(2.17000008f, 0.799000025f, 2.49000001f));
            for (i = 0; i < z; i++)                                                   //for arrays
            {
                store[i] = Instantiate(prefab[i], st[i], Quaternion.Euler(-90, 0, 0));
                test = false;
            }
        }
        //for instantiating objects at random positions
        else if (Levels_Manager.levelCounter > 1)
        {
            var st = new List<Vector3>();
            for (i = 0; i < z; i++)                                                   //for arrays
            {
                again:

                Vector3 randomPos = new Vector3(Random.Range(-5, 5), Random.Range(1, 4) /*2*/, Random.Range(1f, 15f));
                if (st.Contains(randomPos))                                                                                                 // check for dual elements selection
                {
                    goto again;
                }
                st.Add(randomPos);



                store[i] = Instantiate(prefab[i], st[i], Quaternion.identity);
                //store.AddRange(Instantiate())
                test = false;
            }
        }





    }



    void destroyObjects()
    {
        for (int j = 0; j < z; j++)
        {
            Destroy(store[j]);
            test2 = true;
        }

    }








    public void disableTest2()
    {
        test2 = false;
    }

    public void enableTest()
    {
        test = true;
    }

    //static public void canvisDisable()
    //{
    //    gameOver.enabled = true;
    //}



    public void initiateTutorial()
    {
        if (tempo == null)
        {
            tempo = Instantiate(tutorialHand, handInitial, Quaternion.Euler(90, 0, 0));
            iTween.MoveTo(tempo, iTween.Hash("x", 0.300000012f, "z", -4.26000023f, "time", 1.5f, "loopType", loopType2, "easetype", EaseType2));
        }

    }





}
