using UnityEngine;

[CreateAssetMenu(fileName = "Items", menuName = "Scriptable Objects/Items")]
public class Items : ScriptableObject
{
    // heal
    public class Heal
    {
        [SerializeField] public string medkit = "Аптечка";
        [SerializeField] public int medkitHeal = 20;
    }
}
