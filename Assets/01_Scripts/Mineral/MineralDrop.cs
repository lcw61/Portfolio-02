using UnityEngine;

public class MineralDrop : MonoBehaviour
{
    private SpriteRenderer spriteRenderer;
    private MineralData mineralData;

    private int Value => mineralData.value;

    public MineralData Data => mineralData; 

    // 데이터 및 스프라이트 초기화
    public void Initialize(MineralData data)
    {
        if (spriteRenderer == null)
            spriteRenderer = GetComponent<SpriteRenderer>();

        mineralData = data;
        spriteRenderer.sprite = data.dropSprite;
    }
}
