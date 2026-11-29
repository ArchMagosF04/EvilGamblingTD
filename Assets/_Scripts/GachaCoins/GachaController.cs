using Alchemy.Inspector;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.VFX;

public class GachaController : MonoBehaviour
{
    [BoxGroup("Components"), SerializeField] private SO_PlayerSavedData savedData;
    [BoxGroup("Components"), SerializeField] private MainMenuGachaCoinText gachaCoinUI;
    [BoxGroup("Components"), SerializeField] private BuyChestButton[] chestButtons;
    [BoxGroup("Components"), SerializeField] private VisualEffect unlockedTowerImageVFX;

    [SerializeField] private List<SO_TowerData> towersInTheGame = new List<SO_TowerData>();

    private static readonly int SplashArtTextureID = Shader.PropertyToID("SplashArtTexture");
    private List<SO_TowerData> commonTowers = new List<SO_TowerData>();
    private List<SO_TowerData> rareTowers = new List<SO_TowerData>();
    private List<SO_TowerData> veryRareTowers = new List<SO_TowerData>();
    private List<SO_TowerData> epicTowers = new List<SO_TowerData>();
    private List<SO_TowerData> legendaryTowers = new List<SO_TowerData>();

    private void Awake()
    {
        for (int i = 0; i < towersInTheGame.Count; i++)
        {
            switch (towersInTheGame[i].Rarity)
            {
                case TowerRarities.Common:
                    commonTowers.Add(towersInTheGame[i]);
                    break;
                case TowerRarities.Rare:
                    rareTowers.Add(towersInTheGame[i]);
                    break;
                case TowerRarities.VeryRare:
                    veryRareTowers.Add(towersInTheGame[i]);
                    break;
                case TowerRarities.Epic:
                    epicTowers.Add(towersInTheGame[i]);
                    break;
                case TowerRarities.Legendary:
                    legendaryTowers.Add(towersInTheGame[i]);
                    break;
            }
        }
    }

    private void OnEnable()
    {
        unlockedTowerImageVFX.Stop();
    }

    public void RollRarity(ProbabilityTable table, int cost)
    {
        savedData.SpendGachaCoins(cost);
        gachaCoinUI.UpdateTextValue();

        foreach (BuyChestButton chestButton in chestButtons)
        {
            chestButton.CheckIfCanBuy();
        }

        float totalWeight = table.commonWeight + table.rareWeight + table.veryRareWeight + table.epicWeight + table.legendaryWeight;

        float randomValue = Random.Range(0, totalWeight);

        if (randomValue < table.commonWeight)
        {
            RollTower(commonTowers);
            return;
        }
        
        randomValue -= table.commonWeight;

        if (randomValue < table.rareWeight)
        {
            RollTower(rareTowers);
            return;
        }

        randomValue -= table.rareWeight;

        if (randomValue < table.veryRareWeight)
        {
            RollTower(veryRareTowers);
            return;
        }

        randomValue -= table.veryRareWeight;

        if (randomValue < table.epicWeight)
        {
            RollTower(epicTowers);
            return;
        }

        RollTower(legendaryTowers);
    }

    private void RollTower(List<SO_TowerData> rarityList)
    {
        int random = Random.Range(0, rarityList.Count);

        unlockedTowerImageVFX.SetTexture(SplashArtTextureID, rarityList[random].GachaImage);
        unlockedTowerImageVFX.Reinit();
        unlockedTowerImageVFX.Play();

        savedData.UnlockTower(rarityList[random].ID);
    }
}
