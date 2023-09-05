using UnityEngine;

public class rightDoorAnimation : MonoBehaviour
{
    static public bool rightDoorBool;
    public Animator animator;




    // Start is called before the first frame update
    void Start()
    {
        animator = GetComponent<Animator>();
    }




    // Update is called once per frame
    void Update()
    {
        if (rightDoorBool == true)
        {
            animator.SetBool("rightOne", true);
            //setAnimationActive();
            Invoke("disableBool2", 0.5f);

        }
        else if (rightDoorBool == false)
        {
            animator.SetBool("rightOne", false);
            //disableAnimation2();
        }
    }





    //void setAnimationActive()
    //{
    //    animator.enabled = true;
    //}




    //void disableAnimation2()
    //{
    //    animator.enabled = false;
    //}


    void disableBool2()
    {
        rightDoorBool = false;
    }

}
