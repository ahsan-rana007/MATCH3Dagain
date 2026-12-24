using UnityEngine;

public class testMatcher : MonoBehaviour
{
    public bool testBool1 = true;
    string firstTag1;


    //used in onTriggerEnter for first element which touched
    void setFirst1()
    {
        Debug.Log("Accepted");
    }


    //used in onTriggerEnter for second element which touched
    void compareSetSecond1()
    {
        Debug.Log("Not matching");
    }



    private void OnCollisionEnter(Collision other)
    {
        if (testBool1 == true)                                               // first object touches trigger, 
        {
            Debug.Log("called");
            firstTag1 = other.gameObject.layer.ToString();
            setFirst1();
            testBool1 = false;
            other.transform.position = new Vector3(-0.1f, 0.1f, -3.96f);
        }
        else if (other.gameObject.tag == firstTag1)                         // second object touches if the second element's tag equal to first element's tag
        {

            setFirst1();
            testBool1 = true;
            other.transform.position = new Vector3(0.35f, 0.11f, -3.96f);
        }
        else if (other.gameObject.layer.ToString() != firstTag1)                         // second object if tags are not equal
        {
            other.transform.position = new Vector3(0, 10f, 3);
            compareSetSecond1();
            testBool1 = true;
        }
    }

    //private void OnTriggerEnter(Collider other)
    //{


    //    if (testBool1 == true)                                               // first object touches trigger, 
    //    {
    //        firstTag1 = other.gameObject.tag;
    //        setFirst1();
    //        testBool1 = false;
    //        other.transform.position = new Vector3(-0.1f, 0.1f, -3.96f);
    //    }
    //    else if (other.gameObject.tag == firstTag1)                         // second object touches if the second element's tag equal to first element's tag
    //    {

    //        setFirst1();
    //        testBool1 = true;
    //        other.transform.position = new Vector3(0.35f, 0.11f, -3.96f);
    //    }
    //    else if (other.gameObject.tag != firstTag1)                         // second object if tags are not equal
    //    {
    //        other.transform.position = new Vector3(0, 10f, 3);
    //        compareSetSecond1();
    //        testBool1 = true;
    //    }




    //    //if ()
    //    //{
    //    //    
    //    //    
    //    //}
    //    //else
    //    //    if ()
    //    //{
    //    //    
    //    //    Debug.Log("Rejected");
    //    //}

    //}
}
