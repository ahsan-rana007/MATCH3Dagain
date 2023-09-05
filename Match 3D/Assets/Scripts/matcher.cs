using System.Collections.Generic;
using UnityEngine;

public class matcher : MonoBehaviour
{

    int counter = 0;
    public bool testBool = true;
    static public int compare;
    public bool test = true;
    public bool exitTrigger = false;
    public bool matchComplete = false;
    static public bool freeze = false;
    public string firstLayer = null;
    public string secondLayer = null;
    static public Collider trigger;
    static public GameObject firstObject = null;
    static public GameObject secondObject = null;
    public GameObject rejected = null;
    static public Animator firstObjAnime = null;
    static public Animator secondObjAnime = null;
    
    

    public List<int> matchObjects = new List<int>();



    public float animationTime = 0.5f;
    public iTween.EaseType EaseType;
    public GameObject StarObject;
    static public GameObject temp;
    public Vector3 startPosition;




    [SerializeField] public AudioSource acceptance;
    [SerializeField] public AudioSource rejection;



    static public int mainScore = 0;

    public Vector3 testing;


    private void Start()
    {
        testing = Vector3.zero;
        StarObject = (GameObject)Resources.Load("stuff/Square", typeof(GameObject));
        startPosition = new Vector3(0.100000001f, 2.75999999f, -3.6500001f);







        trigger = gameObject.GetComponent<Collider>();
    }


    private void OnTriggerEnter(Collider other)
    {


        //if (firstAnimator.anime == true)                                              // here draw a bool which would unactivate this position and this is only active when two objects are animating 
        //{

        //    other.GetComponent<Rigidbody>().AddForce(new Vector3(0, 250, 0), ForceMode.Force);


        //    counter++;
        //    testBool = true;
        //    Debug.Log("test");

        //}



        if (testBool == true)                                               // first object touches trigger, 
        {
            freeze = true;

            firstObject = other.gameObject;

            firstLayer = firstObject.tag;

            // this is for saving the value of y axis when the collider touches the object





            //Debug.Log("First tag, " + firstLayer);

            //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~>

            firstObject.transform.eulerAngles = new Vector3(-90, -90, -90);
            firstObject.GetComponent<Rigidbody>().isKinematic = true;
            firstObject.GetComponent<Collider>().isTrigger = true;


            freeze = false;
            matchComplete = false;




            testBool = false;
            matchObjects.Add(1);

            testing.y = firstObject.GetComponent<Transform>().position.y;
            firstObject.transform.position = new Vector3(-0.954f, 1, -3.83999991f);

            testing = Vector3.zero;


        }


        else if (testBool == false && other.gameObject.tag != firstLayer)                         // second object if tags are not equal
        {
            rejection.Play();

            testing = Vector3.zero;
            //other.transform.position = new Vector3(1.16999996f, 0.819999993f, -1.88999999f);
            other.GetComponent<Rigidbody>().AddForce(new Vector3(0, 500, 650.0f), ForceMode.Force);


            testBool = false;


        }


        else if (testBool == false && other.gameObject.tag == firstObject.tag)                         // second object touches if the second element's tag equal to first element's tag
        {
            matchObjects.Add(1);
            acceptance.Play();
            compare++;
            Timer.compare3++;
            mainScore++;
            //Debug.Log(Timer.compare3);
            secondObject = other.gameObject;
            secondLayer = other.gameObject.tag;

            other.transform.position = new Vector3(1.24f, 0.922f, -3.83999991f);
            secondObject.GetComponent<Rigidbody>().isKinematic = true;
            testBool = false;
            counter = 2;

            CreatorStar();
            //Debug.Log(counter);
            //Debug.Log("Second tag, " + secondLayer);


            secondObject.transform.position = new Vector3(11.1000004f, 52.0691757f, -46.9599991f);
            secondObject.transform.eulerAngles = new Vector3(-90, -90, -90);

            freeze = false;


            //setUnActiveTrigger();



            if (counter == 2)
            {

                firstAnimator.anime = true;
                secondObjAnime = secondObject.GetComponent<Animator>();
                firstObjAnime = firstObject.GetComponent<Animator>();
                //firstAnimator.anime = true;
                firstAnimator.compare2 = compare;
                Invoke("setAnimeDisable", 0.45f);
                Invoke("errorResolved", 1.3f);
                Invoke("setUnActiveTrigger", 1.4f);

                //Destroy(firstObject, 0.55f);
                //Destroy(secondObject, 0.44f);
                rightDoorAnimation.rightDoorBool = true;
                leftDoorAnimation.leftDoorBool = true;



            }


            //firstLayer = null;
            //secondLayer = null;
            //testBool = true;
            //Debug.Log("testbool " + testBool);
            matchObjects.Clear();

            testing = Vector3.zero;
        }


    }



    private void OnTriggerExit(Collider other)
    {


        if (other.gameObject.tag == firstLayer)
        {

            exitTrigger = true;
            counter = 0;


            //Debug.Log(testBool);
            firstLayer = null;
            secondLayer = null;
            testBool = true;
            matchObjects.Clear();
        }
        if (/*testBool &&*/ drag_n_drop.check)
        {
            //GameObject.FindGameObjectWithTag(firstLayer).GetComponent<Rigidbody>().isKinematic = false;
            firstObject.GetComponent<Rigidbody>().isKinematic = false;
            firstObject.GetComponent<Collider>().isTrigger = false;
            //if (secondObject == null)
            //{

            //}
            //else
            //{
            //    secondObject.GetComponent<MeshCollider>().isTrigger = false;
            //}
            //secondObject.GetComponent<Rigidbody>().isKinematic = false;
            drag_n_drop.check = false;
        }


    }








    public void setUnActiveTrigger()
    {
        trigger.enabled = true;
        //Invoke("setActiveTrigger", 1f);
    }

    //public void setActiveTrigger()
    //{
    //    trigger.isTrigger = true;
    //}

    void setAnimeDisable()
    {
        testBool = true;
        firstAnimator.anime = false;
        firstAnimator.played = false;
    }


    void errorResolved()
    {
        if (Error_resolver.stop == null)
        {

        }
        else

            Error_resolver.stop.GetComponent<Collider>().enabled = false;
    }


    public void setMatcherZero()
    {
        firstLayer = null;
        secondLayer = null;
        firstObject = null;
        secondObject = null;
        testBool = true;
    }






    //for the star movement
    public void CreatorStar()
    {

        temp = Instantiate(StarObject, startPosition, Quaternion.Euler(90f, 0f, 0f));
        iTween.MoveTo(temp, iTween.Hash("x", -6.13f, "z", 14.64f, "time", animationTime, "easetype", EaseType));
        Destroy(temp, 1.0f);


    }








}
