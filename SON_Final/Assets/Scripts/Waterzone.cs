using UnityEngine;

public class Waterzone : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.GetComponent<MovementPlayer>() != null)
            other.GetComponent<FMODUnity.StudioEventEmitter>().SetParameter("Surface", 1);
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.GetComponent<MovementPlayer>() != null)
            other.GetComponent<FMODUnity.StudioEventEmitter>().SetParameter("Surface", 0);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
