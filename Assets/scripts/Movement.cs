using UnityEngine;
using UnityEngine.InputSystem;

public class Movement : MonoBehaviour
{
    private Vector3 direction;//방향성
    public float speed = 10f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        float xOffset = direction.x * speed * Time.deltaTime;
        float yOffset = direction.y * speed * Time.deltaTime;
        
        transform.position += new Vector3(xOffset, yOffset,0);
    }

    public void OnMove(InputValue value)
    {
        direction = value.Get<Vector2>();
    } 
}
