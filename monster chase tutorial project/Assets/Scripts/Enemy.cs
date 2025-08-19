using UnityEngine;

public class Enemy : MonoBehaviour
{
    private float speed;
    public void SetSpeed(float s) {
        speed = s;
    }

    private Rigidbody2D myBody;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        myBody = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        myBody.linearVelocity = new Vector2(speed, myBody.linearVelocity.y);

    }
}
