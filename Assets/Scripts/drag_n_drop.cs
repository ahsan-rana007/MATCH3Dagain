using UnityEngine;

public class drag_n_drop : MonoBehaviour
{


    //public GameObject touched;
    static public bool damn = true;
    public bool foul = true;
    private GameObject selectedObject;
    static public bool check = false;
    Camera cam;

    public Vector3 currentPos;
    public Vector3 previousPos;
    public Vector3 newPos;
    public Vector3 worldPosition;
    public Vector3 position;

    public iTween.EaseType easeType4;


    Vector3[] prevPositions = new Vector3[31];

    public Vector3 offset;
    public Vector3 offset2;
    public float one = 0.3f;
    public float Ione = -0.3f;


    public bool up;
    public bool down;

    public Rigidbody rb;

    private void Awake()
    {
        Input.multiTouchEnabled = false;
    }

    private void Start()
    {
        offset = new Vector3(one, one, one);
        offset2 = new Vector3(Ione, Ione, Ione);

        currentPos = Vector3.zero;
        previousPos = Vector3.zero;
        newPos = Vector3.back;
        worldPosition = Vector3.zero;
        position = Vector3.zero;
        cam = Camera.main;


    }


    private void OnMouseDown()
    {
        if (damn)
        {
            selectedObject = this.gameObject;
            rb = selectedObject.GetComponent<Rigidbody>();


            selectedObject.GetComponent<Rigidbody>().isKinematic = false;
            selectedObject.GetComponent<Collider>().isTrigger = false;
        }



        //Vector3 position2 = new Vector3(Input.mousePosition.x, Input.mousePosition.y, Camera.main.WorldToScreenPoint(selectedObject.transform.position).z);
        //Vector3 worldPosition2 = Camera.main.ScreenToWorldPoint(position);
        //rb.MovePosition(new Vector3(worldPosition.x, 1.3f, worldPosition.z));

    }



    private void OnMouseDrag()
    {
        if (damn)
        {
            Destroy(Creator_destroyer.tempo);
            position = new Vector3(Input.mousePosition.x, Input.mousePosition.y, Camera.main.WorldToScreenPoint(selectedObject.transform.position).z);
            worldPosition = Camera.main.ScreenToWorldPoint(position);
            rb.MovePosition(new Vector3(worldPosition.x + (5 * Time.deltaTime), 2.3f, worldPosition.z + (5 * Time.deltaTime)));

        }
    }



    private void OnMouseUp()
    {
        if (damn)
        {
            selectedObject.GetComponent<Rigidbody>().isKinematic = false;
            selectedObject.GetComponent<Collider>().isTrigger = false;
            rb.linearVelocity = Vector3.zero;
            selectedObject = null;

        }


    }






    public void gravityCheck()                                                                      // function which turns gravity on when the object is released and turns it off when the object is grabbed 
    {
        if (Stay_inside.check == true)
        {
            //selectedObject.GetComponent<Rigidbody>().useGravity = true;
            gameObject.GetComponent<Rigidbody>().useGravity = true;
        }
        if (Stay_inside.check == false)
        {
            //selectedObject.GetComponent<Rigidbody>().useGravity = false;

            gameObject.GetComponent<Rigidbody>().useGravity = false;
        }
    }

























    //private void FixedUpdate()
    //{
    //    if (damn == true)
    //    {
    //        on_off();
    //    }
    //}






    //void on_off()
    //{


    //    if (down == true   /*Input.GetMouseButtonDown(0)*/)                                               //when button is pressed
    //    {
    //        check = true;
    //        //Destroy(Creator_destroyer.tempo);

    //        if (selectedObject == null)
    //        {
    //            RaycastHit hit = castRay();
    //            if (hit.collider != null)
    //            {
    //                if (hit.collider.gameObject.layer == 0)                                 //distinction of the objects by layers
    //                {
    //                    //Debug.Log(hit);
    //                    return;
    //                }
    //                selectedObject = hit.collider.gameObject;
    //                rb = selectedObject.GetComponent<Rigidbody>();
    //                //Cursor.visible = false;
    //            }


    //        }

    //    }

    //    if (selectedObject != null)                                                           //for changing lifting the object and placing where the screen is being touched
    //    {

    //        Destroy(Creator_destroyer.tempo);
    //        selectedObject.GetComponent<Rigidbody>().isKinematic = false;
    //        selectedObject.GetComponent<MeshCollider>().isTrigger = false;
    //        //touched = this.gameObject;
    //        position = new Vector3(Input.mousePosition.x, Input.mousePosition.y, Camera.main.WorldToScreenPoint(selectedObject.transform.position).z);
    //        worldPosition = Camera.main.ScreenToWorldPoint(position);





    //        // A1; for press n hold n making object go to the matcher
    //        //prevPositions[0] = worldPosition;


    //        //for (int i = prevPositions.Length - 1; i > 0; i--)
    //        //{
    //        //    prevPositions[i] = prevPositions[i - 1];
    //        //}

    //        //if (prevPositions[prevPositions.Length - 1] != Vector3.zero)
    //        //{
    //        //    prevPositions[prevPositions.Length - 1] = Vector3.zero;
    //        //}


    //        rb.MovePosition(new Vector3(worldPosition.x + (5 * Time.deltaTime), 2.3f, worldPosition.z + (5 * Time.deltaTime)));

    //        //selectedObject.transform.position = new Vector3(worldPosition.x + (5 * Time.deltaTime), 2.3f, worldPosition.z + (5 * Time.deltaTime));

    //        down = false;



    //    }

    //    //else
    //    //{

    //    if (up == true && selectedObject != null/*Input.GetMouseButtonUp(0)*/)                                                      //when touch or button is released and releases the object as well from the touch
    //    {








    //        //selectedObject.GetComponent<Rigidbody>().AddForce(newPos2 * 3);                             //this line for adding force in the direction the ball has previously beeen released in


    //        //A1
    //        //newPos = prevPositions[0] - prevPositions[15];
    //        //Vector3 position1 = new Vector3(Input.mousePosition.x, Input.mousePosition.y, Camera.main.WorldToScreenPoint(selectedObject.transform.position).z);
    //        //Vector3 worldPosition1 = Camera.main.ScreenToWorldPoint(position1);










    //        //A1
    //        //if (newPos.x < offset.x && newPos.z < offset.z && newPos.x > offset2.x && newPos.z > offset2.z)
    //        //{

    //        //    iTween.MoveTo(selectedObject, iTween.Hash("x", -0.954f, "y", 0.922f, "z", -3.83999991f, "time", 0.7f, "easetype", easeType4));


    //        //}


    //        //A1
    //        //selectedObject.transform.position = new Vector3(worldPosition1.x, 2.3f, worldPosition1.z);



    //        selectedObject = null;
    //        //Cursor.visible = true;

    //        up = false;


    //    }


    //    //}

    //}

    //private RaycastHit castRay()                                                        // contains functions which are used in above statements for object movement with touch
    //{
    //    Vector3 screenMousePositionFar = new Vector3(
    //        Input.mousePosition.x,
    //        Input.mousePosition.y,
    //        Camera.main.farClipPlane);

    //    Vector3 screenMousePositionNear = new Vector3(
    //        Input.mousePosition.x,
    //        Input.mousePosition.y,
    //        Camera.main.nearClipPlane);

    //    Vector3 worldMousePositionFar = Camera.main.ScreenToWorldPoint(screenMousePositionFar);
    //    Vector3 worldMousePositionNear = Camera.main.ScreenToWorldPoint(screenMousePositionNear);

    //    RaycastHit hit;
    //    Physics.Raycast(worldMousePositionNear, worldMousePositionFar - worldMousePositionNear, out hit);
    //    return hit;



    //}




    //private void OnMouseDown()
    //{
    //    down = true;
    //}

    //private void OnMouseUp()
    //{
    //    up = true;
    //}
}
