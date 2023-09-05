using UnityEngine;

public class leftDoorAnimation : MonoBehaviour
{
    static public bool leftDoorBool;

    public Animator animator2;

    //void setAnimationActive2()
    //{
    //    animator2.enabled = true;
    //}

    //void disableAnimation()
    //{
    //    animator2.enabled = false;
    //}


    void disableBool()
    {
        leftDoorBool = false;
    }
    // Start is called before the first frame update
    void Start()
    {
        animator2 = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        if (leftDoorBool == true)
        {

            animator2.SetBool("leftOne", true);

            //setAnimationActive2();
            Invoke("disableBool", 0.5f);
        }
        else if (leftDoorBool == false)
        {
            animator2.SetBool("leftOne", false);
            //disableAnimation();
        }
    }
}
