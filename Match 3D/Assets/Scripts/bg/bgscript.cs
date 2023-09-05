using UnityEngine;

public class bgscript : MonoBehaviour
{
    public static bgscript bgInstance;
    public AudioSource Audio;

    private void Awake()
    {
        if (bgInstance != null && bgInstance != this)
        {
            Destroy(this.gameObject);
            return;
        }
        bgInstance = this;
        DontDestroyOnLoad(this);
    }

    private void Start()
    {
        Audio = GetComponent<AudioSource>();
    }
}
