using UnityEngine;

public class MineralDrop : MonoBehaviour
{
    private SpriteRenderer spriteRenderer;
    private MineralData mineralData;

    private int Value => mineralData.value;

    public void Initialize(MineralData data)
    {
        if (spriteRenderer == null)
            spriteRenderer = GetComponent<SpriteRenderer>();

        mineralData = data;
        spriteRenderer.sprite = data.dropSprite;
    }
}
