using UnityEngine;

public class Parallax : VanMonoBeha
{
    MeshRenderer meshRenderer;
    [SerializeField] float animationSpeed = 1f;
    protected override void Awake()
    {
        base.Awake();
        meshRenderer = GetComponent<MeshRenderer>();    
    }
    private void Update()
    {
        meshRenderer.material.mainTextureOffset += new Vector2(animationSpeed * Time.deltaTime,0);
    }
}
