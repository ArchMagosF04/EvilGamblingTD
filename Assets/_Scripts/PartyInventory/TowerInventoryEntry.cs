using Alchemy.Inspector;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TowerInventoryEntry : MonoBehaviour
{
    [SerializeField] private SO_PlayerSavedData savedData;
    [SerializeField] private SO_TowerData towerData;
    [SerializeField] private SO_TowerRaritiesColors colors;
    [SerializeField] private bool leaveEmpty;

    [BoxGroup("Components"), SerializeField] private Button button;
    [BoxGroup("Components"), SerializeField] private TMP_Text nameText;
    [BoxGroup("Components"), SerializeField] private Image image;
    [BoxGroup("Components"), SerializeField] private ChangeEquippedTowers EquippedTowers;

    private void Awake()
    {
        button.onClick.AddListener(SendTowerToSlot);
    }

    private void OnEnable()
    {
        CheckIfTowerIsUnlocked();
    }

    public void CheckIfTowerIsUnlocked()
    {
        if (towerData == null)
        {
            if (!leaveEmpty) button.interactable = false;
            nameText.color = Color.white;
            return;
        }

        nameText.text = towerData.TowerName;
        image.sprite = towerData.InventoryImage;
        image.color = Color.white;

        if (savedData.IsTowerUnlocked(towerData.ID))
        {
            button.interactable = true;
            SetNameColor();
        }
        else
        {
            nameText.color = Color.white;
            button.interactable = false;
            nameText.text = "Locked";
        }
    }

    public void SendTowerToSlot()
    {
        EquippedTowers.SetSelectedTower(towerData);
    }

    public void SetNameColor()
    {
        switch (towerData.Rarity)
        {
            case TowerRarities.Common:
                nameText.color = colors.Common_TextGradient;
                break;
            case TowerRarities.Rare:
                nameText.color = colors.Rare_TextGradient;
                break;
            case TowerRarities.VeryRare:
                nameText.color = colors.VeryRare_TextGradient;
                break;
            case TowerRarities.Epic:
                nameText.color = colors.Epic_TextGradient;
                break;
            case TowerRarities.Legendary:
                nameText.color = colors.Legendary_TextGradient;
                break;
            default:
                nameText.color = Color.white;
                break;
        }
    }
}
