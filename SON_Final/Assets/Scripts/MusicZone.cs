using UnityEngine;

public class MusicZone : MonoBehaviour
{
    [SerializeField]
    GameObject player;
    [SerializeField]
    private FMODUnity.StudioEventEmitter emitter;

    Vector3 myPos;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        myPos = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        float distance = (myPos - player.transform.position).magnitude;
        emitter.SetParameter("Distancia", distance);
    }
}
