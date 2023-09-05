using UnityEngine;

public class Error_resolver : MonoBehaviour
{
    static public Collider stop;

    private void Start()
    {
        stop = gameObject.GetComponent<Collider>();
    }

    static void setActiveStop()
    {
        stop.GetComponent<Collider>().enabled = true;
    }

    static void disableStop()
    {
        stop.GetComponent<Collider>().enabled = false;
    }
}
