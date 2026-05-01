using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    public Vector2 moveVal;
    public bool canInteract = false;
    public GameObject collisionObject;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "Person")
        {
            canInteract = true;
        }
    }
    void OnMove(InputValue value)
    {
        moveVal = value.Get<Vector2>();
    }

    void OnInteract(InputValue value)
    {
        
    }
    // Update is called once per frame
    void Update()
    {
        transform.Translate(new Vector3(moveVal.x,0,moveVal.y) * 10 * Time.deltaTime);
    }
}
