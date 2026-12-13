using UnityEngine;

public class Mineral : MonoBehaviour
{
    private SpriteRenderer spriteRenderer;
    private CircleCollider2D circleCollider;

    private MineralData mineralData;

    private MineralManager mineralManager;

    public MineralData Data => mineralData;
    public MineralGrade Grade => mineralData.grade;
    public int Id => mineralData.id;
    public int Value => mineralData.value;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        circleCollider = GetComponent<CircleCollider2D>();
    }

    public void Initialize(MineralData date, MineralManager manager)
    {
        mineralManager = manager;

        if (spriteRenderer == null)
            spriteRenderer = GetComponent<SpriteRenderer>();

        if (circleCollider == null)
            circleCollider = GetComponent<CircleCollider2D>();

        mineralData = date;

        spriteRenderer.sprite = date.sprite;
        circleCollider.radius = date.colliderRadius;
    }

    public void Mine()
    {
        if (mineralManager != null)
            mineralManager.OnMineralMined(this);
    }
}
