using UnityEngine;

public class Pipes : VanMonoBeha
{

    [SerializeField] float speed = 5f;
    float leftEdge;

    protected override void Start()
    {
        base.Start();
        leftEdge = Camera.main.ScreenToWorldPoint(Vector3.zero).x-1f;
    }

    private void Update()
    {
        transform.position += Vector3.left * speed * Time.deltaTime;
        if (transform.position.x <= leftEdge)
            Destroy(this.gameObject);
    }
}
