using UnityEngine;

public class FallingObject : MonoBehaviour
{
    public float fallSpeed = 5f;
    private float bottomY = -6f; 

    void Update()
    {
        transform.Translate(Vector3.down * fallSpeed * Time.deltaTime);

       
        if (transform.position.y < bottomY)
        {
            gameObject.SetActive(false);
        }
    }
}
