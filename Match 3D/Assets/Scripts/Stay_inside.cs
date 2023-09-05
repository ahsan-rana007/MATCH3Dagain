using UnityEngine;

public class Stay_inside : MonoBehaviour
{
    static public bool check = true;
    static public bool inputMouseDown = false;
    static public bool inputMouseUp = false;


    // Update is called once per frame
    void Update()
    {
        transform.position = new Vector3(Mathf.Clamp(transform.position.x, -4.6f, 5f), Mathf.Clamp(transform.position.y, 0.05f, 5f), Mathf.Clamp(transform.position.z, -3.5f, 15f));

        //if (Input.GetMouseButtonDown(0))                                                                //these next two statements are used in drag_n_drop script
        //{
        //    //check = false;
        //    inputMouseDown = true;
        //}

        //if (Input.GetMouseButtonUp(0))
        //{
        //    //check = true;
        //    inputMouseUp = true;
        //}
    }


}
