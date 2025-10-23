using UnityEngine;

public class Player : VanMonoBeha
{

    Vector3 direction;
    [SerializeField] protected float gravity = -9.8f;
    [SerializeField] protected float strength = 5f;

    private SpriteRenderer spriteRender;
    public Sprite[] spirites;

    private int spriteIndex;
    

    protected override void Awake()
    {
        base.Awake();
        spriteRender = GetComponent<SpriteRenderer>();
    }
    protected override void Start()
    {
        base.Start();
        InvokeRepeating(nameof(AnimateSprite),0.15f,0.15f);
    }
    private void OnEnable()
    {
        Vector3 position = transform.position;
        position.y = 0f;
        transform.position = position;
        direction = Vector3.zero;
    }
    private void Update()
    {
        if(Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0))
        {
            direction = Vector3.up * strength;
        }

        // input cho dien thoai
        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0); // chi lay cai cham dau tien

            if (touch.phase == TouchPhase.Began)
            {
                direction = Vector3.up * strength;
            }

        }
        direction.y += gravity * strength * Time.deltaTime;
        transform.position += direction * Time.deltaTime ;
    }
    void AnimateSprite()
    {
        spriteIndex++;
        if (spriteIndex >= spirites.Length) spriteIndex = 0;
        spriteRender.sprite = spirites[spriteIndex];
        
    }
}
