using UnityEngine;
using FMODUnity;
using FMOD.Studio;

public class CaveSnapshotZone : MonoBehaviour
{
    public string snapshotPath = "snapshot:/Cave";

    public EventInstance snapshotInstance;
    private bool isInside;

    private void Start()
    {
        snapshotInstance = RuntimeManager.CreateInstance(snapshotPath);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !isInside)
        {
            snapshotInstance.start();
            isInside = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.GetComponent<MovementPlayer>() != null)
        {
            snapshotInstance.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
            isInside = false;
        }
    }

    private void OnDestroy()
    {
        snapshotInstance.release();
    }
}

