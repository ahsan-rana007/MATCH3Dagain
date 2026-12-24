using UnityEngine;

public class secondAnimator : MonoBehaviour
{


    // Update is called once per frame
    void Update()
    {
        AnimationOnOff();
    }



    void AnimationOnOff()
    {
        if (firstAnimator.anime == true)
        {
            setActiveBool2();
            //Destroy(matcher.secondObject, 0.45f);
            Invoke("afterCompletion", 0.35f);
            Invoke("onComplete2", 0.9f);
        }
        else if (firstAnimator.anime == false)
        {
            outAnimation2();
        }
    }




    void setActiveBool2()
    {
        if (matcher.secondObjAnime == null)
        {

        }
        else

            matcher.secondObjAnime.enabled = true;
    }



    void outAnimation2()
    {
        if (firstAnimator.anime == true)
            matcher.secondObjAnime.enabled = false;
    }



    void onComplete2()
    {
        firstAnimator.anime = false;
    }



    void afterCompletion()
    {
        Destroy(matcher.secondObject, 0.1f);
        //matcher.secondObject.gameObject.transform.position = new Vector3(9.90999985f, 43.7200012f, -44.6699982f);
        //matcher.secondObject.gameObject.GetComponent<Rigidbody>().constraints = RigidbodyConstraints.FreezeAll;

    }

}
