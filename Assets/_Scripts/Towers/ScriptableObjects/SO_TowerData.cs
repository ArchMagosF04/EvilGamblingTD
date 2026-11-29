using Alchemy.Inspector;
using Ami.BroAudio;
using UnityEngine;

[CreateAssetMenu(fileName = "Tower Data", menuName = "Scriptable Objects/Towers/Tower Data")]
public class SO_TowerData : ScriptableObject
{
    [field: SerializeField] public TowerIndex ID {  get; private set; }

    #region Gacha/Inventory Settings

    [field: BoxGroup("Gacha Inventory Settings"), SerializeField] public TowerRarities Rarity { get; private set; }
    [field: BoxGroup("Gacha Inventory Settings"), SerializeField] public string TowerName { get; private set; }
    [field: BoxGroup("Gacha Inventory Settings"), SerializeField] public Sprite InventoryImage { get; private set; }

    [field: BoxGroup("Gacha Inventory Settings"), SerializeField] public Texture2D GachaImage { get; private set; }

    #endregion

    #region Buy Settings

    [field: BoxGroup("Buy Settings"), SerializeField, AssetsOnly] public TowerController TowerPrefab {  get; private set; }
    [field: BoxGroup("Buy Settings"), SerializeField] public int TowerCost { get; private set; }
    [field: BoxGroup("Buy Settings"), SerializeField, AssetsOnly] public Sprite TowerButtonSprite { get; private set; }

    #endregion

    #region Tower Stats

    [field: BoxGroup("Attack Settings"), SerializeField, AssetsOnly] public AttackObject AttackPrefab { get; private set; }
    [field: BoxGroup("Attack Settings"), SerializeField] public float AttackSpeed { get; private set; } = 1.5f;
    [field: BoxGroup("Attack Settings"), SerializeField, Min(1)] public int NumberOfShots { get; private set; } = 1;
    [field: BoxGroup("Attack Settings"), SerializeField, Range(0, 360)] public float ShotSpread { get; private set; } = 0;
    [field: BoxGroup("Attack Settings"), SerializeField] public bool TrackTarget { get; private set; }
    [field: BoxGroup("Tower Stats"), SerializeField] public float MaxHealth { get; private set; } = 5f;

    #endregion

    #region Detection Range

    [field: BoxGroup("DetectionRange"), SerializeField] public TowerRangeType RangeType { get; private set; }
    [field: BoxGroup("DetectionRange"), SerializeField] public LayerMask EnemyLayer { get; private set; }
    [field: BoxGroup("DetectionRange"), SerializeField] public float DetectionRange { get; private set; }
    [field: BoxGroup("DetectionRange"), SerializeField] public float DetectionRadius { get; private set; }
    [field: BoxGroup("DetectionRange"), SerializeField] public Vector3 DetectionOriginOffset { get; private set; }
    [field: BoxGroup("DetectionRange"), SerializeField, Range(0f, 180f)] public float DetectionAngle { get; private set; } = -1f;


    #endregion

    [field: BoxGroup("Sounds"), SerializeField] public SoundID DeathSound { get; private set; }
    [field: BoxGroup("Sounds"), SerializeField] public SoundID AttackSound { get; private set; }

    [Button]
    public void GiveTowerDataToPrefab()
    {
        if (TowerPrefab == null)
        {
            Debug.LogWarning("No tower prefab found.");
            return;
        }

        TowerPrefab.ReceiveTowerData(this);
    }
}

public enum TowerRangeType
{
    ForwardLine,
    VerticalLine,
    Radius,
    ForwardCone,
    //VerticalCone,
}

public enum TowerRarities
{
    Common,
    Rare,
    VeryRare,
    Epic,
    Legendary
}
