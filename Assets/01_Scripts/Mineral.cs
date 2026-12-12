using UnityEngine;

public class Mineral : MonoBehaviour
{
    private SpriteRenderer spriteRenderer;
    private CircleCollider2D circleCollider;

    private MineralData mineralData;

    public int Id => mineralData.id;
    public int Value => mineralData.value;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        circleCollider = GetComponent<CircleCollider2D>();
    }

    public void Initialize(MineralData date)
    {
        mineralData = date;

        spriteRenderer.sprite = date.sprite;
        circleCollider.radius = date.colliderRadius;
    }
}
