using UnityEngine;

public class Mineral : MonoBehaviour
{
    private SpriteRenderer spriteRenderer;
    private CircleCollider2D circleCollider;

    private MineralData mineralData;
    private MineralManager mineralManager;

    private int remainingHits;

    public MineralData Data => mineralData;
    public MineralGrade Grade => mineralData.grade;
    public int Id => mineralData.id;
    public int Value => mineralData.value;

    // 초기화
    public void Initialize(MineralData data, MineralManager manager)
    {
        if (spriteRenderer == null)
            spriteRenderer = GetComponent<SpriteRenderer>();

        if (circleCollider == null)
            circleCollider = GetComponent<CircleCollider2D>();

        mineralData = data;
        mineralManager = manager;

        spriteRenderer.sprite = data.sprite;
        circleCollider.radius = data.colliderRadius;

        remainingHits = Mathf.Max(1, data.hitsToMine);
    }

    public void TakeHit()
    {
        if (!isActiveAndEnabled || remainingHits <= 0)
            return;

        remainingHits--;

        if (remainingHits == 0)
            Mine();
    }

    // 광물 채취
    [ContextMenu("Mine")]
    public void Mine()
    {
        if (mineralManager != null)
            mineralManager.OnMineralMined(this);
    }
}
