using UnityEngine;

public class buttonScript : MonoBehaviour
{
    public static buttonScript buttonInstance;

    private void Awake()
    {
        if (buttonInstance != null && buttonInstance != this)
        {
            Destroy(this.gameObject);
            return;
        }
        buttonInstance = this;
        DontDestroyOnLoad(this);
    }
}
