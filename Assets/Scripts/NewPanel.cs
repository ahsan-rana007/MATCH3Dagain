using UnityEngine;

public class NewPanel : MonoBehaviour
{
    public GameObject Panel;

    public bool Active = false;
    // Start is called before the first frame update
    void Start()
    {

        Panel = this.gameObject;

    }



    public void scaling()
    {
        iTween.ScaleTo(Panel, new Vector3(1, 1, 1), 0.5f);
    }



    public void ScaleToOne()
    {
        Invoke("scaling", 0.1f);
    }

    public void ScaleToZero()
    {

        Panel.transform.localScale = new Vector3(0, 0, 0);
    }
}
