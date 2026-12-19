using UnityEngine;

[CreateAssetMenu(menuName = "Data/Mineral")]
public class MineralData : ScriptableObject
{
    public MineralGrade grade; // 등급
    public int id; // 아이디

    public Sprite sprite; // 광물 이미지
    public Sprite dropSprite; // 광물 '아이템' 이미지

    public float colliderRadius;
    public int value; // 광물 가치 (=점수)

    [Min(0)] public int spawnWeight; // 스폰 가중치
    [Min(0f)] public float respawnTime; // 리스폰 시간
}

public enum MineralGrade { Common, Uncommon, Rare }
