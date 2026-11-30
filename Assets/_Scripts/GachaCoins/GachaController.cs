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

    [BoxGroup("SettingsVFX"), SerializeField] private int Common_ParticleCount;
    [BoxGroup("SettingsVFX"), SerializeField] private Gradient Common_Gradient;
    [BoxGroup("SettingsVFX"), SerializeField] private int Rare_ParticleCount;
    [BoxGroup("SettingsVFX"), SerializeField] private Gradient Rare_Gradient;
    [BoxGroup("SettingsVFX"), SerializeField] private int VeryRare_ParticleCount;
    [BoxGroup("SettingsVFX"), SerializeField] private Gradient VeryRare_Gradient;
    [BoxGroup("SettingsVFX"), SerializeField] private int Epic_ParticleCount;
    [BoxGroup("SettingsVFX"), SerializeField] private Gradient Epic_Gradient;
    [BoxGroup("SettingsVFX"), SerializeField] private int Legendary_ParticleCount;
    [BoxGroup("SettingsVFX"), SerializeField] private Gradient Legendary_Gradient;

    [SerializeField] private List<SO_TowerData> towersInTheGame = new List<SO_TowerData>();

    //[BoxGroup("Components"), SerializeField] private int ParticleCunt;

    //VFX materialPropertyID
    private static readonly int SplashArtTextureID = Shader.PropertyToID("SplashArtTexture");
    private static readonly int ParticleColorID = Shader.PropertyToID("ParticleColor");
    private static readonly int ParticleCountID = Shader.PropertyToID("ParticleCount");

    private int ParticleCountVFX;
    private Gradient GradientVFX;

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
            ParticleCountVFX = Common_ParticleCount;
            GradientVFX = Common_Gradient;
            RollTower(commonTowers);
            return;
        }
        
        randomValue -= table.commonWeight;

        if (randomValue < table.rareWeight)
        {
            ParticleCountVFX = Rare_ParticleCount;
            GradientVFX = Rare_Gradient;
            RollTower(rareTowers);
            return;
        }

        randomValue -= table.rareWeight;

        if (randomValue < table.veryRareWeight)
        {
            ParticleCountVFX = VeryRare_ParticleCount;
            GradientVFX = VeryRare_Gradient;
            RollTower(veryRareTowers);
            return;
        }

        randomValue -= table.veryRareWeight;

        if (randomValue < table.epicWeight)
        {
            ParticleCountVFX = Epic_ParticleCount;
            GradientVFX = Epic_Gradient;
            RollTower(epicTowers);
            return;
        }

        ParticleCountVFX = Legendary_ParticleCount;
        GradientVFX = Legendary_Gradient;
        RollTower(legendaryTowers);
    }

    private void RollTower(List<SO_TowerData> rarityList)
    {
        int random = Random.Range(0, rarityList.Count);

        unlockedTowerImageVFX.SetInt(ParticleCountID, ParticleCountVFX);
        unlockedTowerImageVFX.SetGradient(ParticleColorID, GradientVFX);
        unlockedTowerImageVFX.SetTexture(SplashArtTextureID, rarityList[random].GachaImage);

        unlockedTowerImageVFX.Reinit();
        unlockedTowerImageVFX.Play();

        savedData.UnlockTower(rarityList[random].ID);
    }
}
