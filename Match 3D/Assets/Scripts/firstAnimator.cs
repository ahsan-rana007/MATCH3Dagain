using UnityEngine;

public class firstAnimator : MonoBehaviour
{
    static public int compare2 = 0;
    static public bool anime = false;
    static public bool played = false;
    static public Animator animator3 = null;


    // Update is called once per frame
    void Update()
    {
        animationOnOFf();
    }



    private void Start()
    {
        animator3 = GetComponent<Animator>();
    }




    void animationOnOFf()
    {
        if (anime == true)                                                                          //for activating the animator
        {
            setActiveBool();
            //Error_resolver.stop.GetComponent<Collider>().enabled = true;                            //sets the error resolver as active
            matcher.trigger.enabled = false;                                                        //sets the collider of matcher inactive


            if (!played)                                                                            // for particle system
            {
                Invoke("playParticleSystem", 0.22f);

                played = true;
            }

            /*Invoke("endMatchEnime", 0.8f); */                                                         //set the InsideAnimatorBool as false
            Invoke("afterCompletionPosition", 0.35f);                                                   //set up new position after the match has been completed
            /*Invoke("oncomplete", 1.4f); */                                                                                       //Invoke("oncomplete", 1f);                                                             //sets animator as unActive

        }

        else if (anime == false && compare2 > 0)
        {
            //endMatchEnime();

            outAnimation();
        }
    }





    void endMatchEnime()
    {
        animator3.SetBool("MatchAnime", false);
    }




    void setActiveBool()
    {
        if (matcher.firstObjAnime == null)
        {

        }
        else

            matcher.firstObjAnime.enabled = true;
    }




    void outAnimation()
    {
        matcher.firstObjAnime.enabled = false;
    }




    void afterCompletionPosition()
    {
        //matcher.firstObject.transform.position = new Vector3(9.90999985f, 43.7200012f, -44.6699982f);
        //matcher.firstObject.gameObject.GetComponent<Rigidbody>().constraints = RigidbodyConstraints.FreezeAll;
        compare2 = 0;
        Destroy(matcher.firstObject, 0.1f);
    }




    void oncomplete()
    {
        anime = false;
    }




    void playParticleSystem()
    {
        PartSys.poof.Play();
    }
}
