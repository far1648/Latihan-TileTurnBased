using TMPro;
using UnityEngine;

public class MenuManager : MonoBehaviour
{
    public static MenuManager Instance;
    [SerializeField] private GameObject selectedUnitObject, tileUnitObject, gameOverObject;
    [SerializeField] private GameObject victoryObject, defeatObject, resetObject;
    [SerializeField] private TextMeshProUGUI tileUnitNameText, tileUnitHpText, tileUnitAttText;

    private Tile hoveredTile;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        victoryObject.SetActive(false);
        
        defeatObject.SetActive(false);
    }

    public void ShowTileInfo(Tile tile)
    {
        if (DialogManager.Instance.IsPlaying) return;
        
        hoveredTile = tile;

        if (tile == null)
        {
            tileUnitObject.SetActive(false);
            return;
        }
        
        if (tile.OccupiedUnit)
        {
            var unit = tile.OccupiedUnit;

            tileUnitNameText.text = unit.UnitName;

            string hp = $"HP {unit.CurrentHealth}/{unit.MaxHealth}";
            if (unit is BossEnemy boss) hp += $"\nSHIELD {boss.Shield}/{boss.MaxShield}";
            tileUnitHpText.text = hp;

            string att = $"ATT {unit.AttackPower}";
            if (unit.HasAttackBuff) att += $"\nBUFF ({unit.BuffTurnsLeft})";
            tileUnitAttText.text = att;

            tileUnitObject.SetActive(true);
        } 
        else
        {
            tileUnitObject.SetActive(false);
        }
    }

    public void ShowSelectedUnit(BaseUnit unit)
    {
        if (unit == null) 
        {
            selectedUnitObject.SetActive(false);
            return;
        }
        
        selectedUnitObject.GetComponentInChildren<TextMeshProUGUI>().text = unit.UnitName;
        selectedUnitObject.SetActive(true);
    }

    public void ShowGameOver(Faction winner)
    {
        if (winner == Faction.Hero) 
        {
            victoryObject.SetActive(true);
            resetObject.SetActive(false);
        }
        else if (winner == Faction.Enemy) 
        {
            defeatObject.SetActive(true);
            resetObject.SetActive(true);
        }
        gameOverObject.SetActive(true);
    }

    public void RefreshTileInfo()
    {
        ShowTileInfo(hoveredTile);
    }
}