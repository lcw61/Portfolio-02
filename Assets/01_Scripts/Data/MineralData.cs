using UnityEngine;

[CreateAssetMenu(menuName = "Data/Mineral")]
public class MineralData : ScriptableObject
{
    public MineralGrade grade;
    public int id;
    public Sprite sprite;
    public Sprite dropSprite;
    public float colliderRadius;
    public int value;
}

public enum MineralGrade { Common, Uncommon, Rare }
