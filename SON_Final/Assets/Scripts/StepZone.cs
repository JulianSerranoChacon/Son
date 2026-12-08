using UnityEngine;

public class StepZone : MonoBehaviour
{
    [SerializeField]
    private int stepParam;

    private void OnTriggerEnter(Collider other)
    {
        MovementPlayer mP= other.GetComponent<MovementPlayer>();
        if (mP != null)
            mP.changeStepParam(stepParam);
    }
}
