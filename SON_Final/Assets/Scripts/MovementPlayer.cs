using UnityEngine;

public class MovementPlayer : MonoBehaviour
{
    Transform mTrans;
    Transform mCam;
    Rigidbody mBod;

    FMODUnity.StudioEventEmitter steps;

    [SerializeField]
    private int stepParam;

    private float speed;

    public float initialSpeed;

    public float midSpeedBoost;

    public float highSpeedBoost;

    private bool moving;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        mTrans = GetComponent<Transform>();
        mCam = mTrans.GetChild(0).transform;
        mBod = GetComponent<Rigidbody>();
        steps = GetComponent<FMODUnity.StudioEventEmitter>();
        moving = false;
    }

    // Update is called once per frame
    void Update()
    {
        moving = false;

        if (Input.GetKey(KeyCode.W))
        {
            mBod.MovePosition(mTrans.position + mTrans.forward * speed * Time.deltaTime);
            //mBod.AddForce(mTrans.forward * speed * Time.deltaTime);
            moving = true;
        }
        else if (Input.GetKey(KeyCode.S))
        {
            mBod.MovePosition(mTrans.position + mTrans.forward * speed * -1 * Time.deltaTime);
            moving = true;
        }

        if (Input.GetKey(KeyCode.A))
        {
            mBod.MovePosition(mTrans.position + mTrans.right * speed * -1 * Time.deltaTime);
            moving = true;
        }
        else if (Input.GetKey(KeyCode.D))
        {
            mBod.MovePosition(mTrans.position + mTrans.right * speed * Time.deltaTime);
            moving = true;
        }

        if(Input.GetKey(KeyCode.LeftShift))
        {
            if(speed != initialSpeed + midSpeedBoost)
            {
                speed = initialSpeed + midSpeedBoost;
                steps.SetParameter("stepsVel",1);
            }
            
        }
        else if (Input.GetKey(KeyCode.RightShift))
        {
            if(speed != initialSpeed + highSpeedBoost)
            {
                speed = initialSpeed + highSpeedBoost;
                steps.SetParameter("stepsVel",2);
            } 
        }
        else
        {
            if(speed != initialSpeed)
            {
                speed = initialSpeed;
                steps.SetParameter("stepsVel",0);
            }
        }

        if (Input.GetKey(KeyCode.LeftArrow))
            mTrans.Rotate(Vector3.up, -90 * Time.deltaTime);
        else if (Input.GetKey(KeyCode.RightArrow))
            mTrans.Rotate(Vector3.up, 90 * Time.deltaTime);
        else if (Input.GetKey(KeyCode.UpArrow))
            mCam.Rotate(Vector3.left, 90 * Time.deltaTime);
        else if (Input.GetKey(KeyCode.DownArrow))
            mCam.Rotate(Vector3.left, -90 * Time.deltaTime);

        Steps();
    }

    void Steps()
    {
        if (steps.IsPlaying() && !moving)
            steps.Stop();

        if (!steps.IsPlaying() && moving)
        {
            steps.Play();
            steps.SetParameter("Surface", stepParam);
        }

    }

    public void changeStepParam(int nstep)
    {
        stepParam = nstep;
        steps.SetParameter("Surface", stepParam);
    }
}
