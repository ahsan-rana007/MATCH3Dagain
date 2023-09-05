using UnityEngine;

public class PartSys : MonoBehaviour
{
    static public ParticleSystem poof;
    // Start is called before the first frame update
    private void Start()
    {
        poof = gameObject.GetComponent<ParticleSystem>();
    }


}
