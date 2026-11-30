using Alchemy.Inspector;
using TMPro;
using UnityEngine;

[CreateAssetMenu(fileName = "Tower Rarities Colors", menuName = "Scriptable Objects/Towers/Tower Rarity Colors")]
public class SO_TowerRaritiesColors : ScriptableObject
{
    [field: SerializeField] public Gradient Common_Gradient {  get; private set; }
    [field: SerializeField] public Gradient Rare_Gradient { get; private set; }
    [field: SerializeField] public Gradient VeryRare_Gradient { get; private set; }
    [field: SerializeField] public Gradient Epic_Gradient { get; private set; }
    [field: SerializeField] public Gradient Legendary_Gradient { get; private set; }

    [field: Space(10)]

    [field: SerializeField] public Color Common_TextGradient { get; private set; }
    [field: SerializeField] public Color Rare_TextGradient { get; private set; }
    [field: SerializeField] public Color VeryRare_TextGradient { get; private set; }
    [field: SerializeField] public Color Epic_TextGradient { get; private set; }
    [field: SerializeField] public Color Legendary_TextGradient { get; private set; }
}
