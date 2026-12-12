using UnityEngine;

[CreateAssetMenu(menuName = "Data/Mineral")]
public class MineralData : ScriptableObject
{
    public int id;
    public Sprite sprite;
    public float colliderRadius;
    public int value;
}
