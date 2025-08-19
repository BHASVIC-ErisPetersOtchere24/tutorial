using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    private Transform player;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake() { 
    }
    
    void Start() {
        player = GameObject.FindWithTag("Player").transform;
    }

    // Update is called once per frame
    void LateUpdate()
    {
        if (!player)
        {
            return;
        }
        float xNew = player.position.x;
        if ((xNew < 60) && (xNew > -60)){
            transform.position = new Vector3(player.position.x, transform.position.y, -1);
        }
    }
}
