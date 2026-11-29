using UnityEngine;

public class Waterfall : MonoBehaviour
{
    [SerializeField]
    GameObject player;

    private FMODUnity.StudioEventEmitter emitter;

    Vector3 myPos;

    void Awake()
    {
        emitter = GetComponent<FMODUnity.StudioEventEmitter>();
    }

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
