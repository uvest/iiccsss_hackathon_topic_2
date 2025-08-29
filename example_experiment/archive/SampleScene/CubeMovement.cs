using UnityEngine;

public class CubeMovement : MonoBehaviour
{
    // public GameObject cube;

    public float MaxLift; // Maximum y position change of cube
    public float Speed; // unit [m/s]

    // private Vector3 direction;
    // private float myspeed;

    private float startYPos;
    
    void Start()
    {
        startYPos = transform.position.y;
        // yPos = 0;
        // myspeed = Speed;
        // direction = new Vector3(0, -0.02f * Speed, 0);

    }

    // Update is called once per frame
    void FixedUpdate()
    {
        float dy = Speed * Time.fixedDeltaTime;
        // Debug.Log(Time.fixedDeltaTime);
        transform.position += new Vector3(0, dy, 0);

        if ((transform.position.y >= MaxLift + startYPos) || (transform.position.y <= startYPos)){
            Speed = -1f * Speed;
        }
        
        // if (myspeed != Speed)
        // {
        //     direction.y *= Speed/myspeed;
        //     myspeed = Speed;
        // }
        // if (yPos <= 0 || yPos >= MaxLift)
        // {
        //     direction.y *= (-1);
        // }

        // yPos +=  direction.y;
        // cube.transform.position += direction; 
    }

}
