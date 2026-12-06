using System;
using UnityEngine;

public class Exhibit : MonoBehaviour
{
    public enum MusemRoom
    {
        Red, Green, Blue, Yellow, WestCorridor,
        EastCorridor, NorthCorridor, MainHall
    }

    public static event Action<Exhibit> OnExhibitBroken;
    public static event Action<Exhibit> OnExhibitRepaired;

    [SerializeField] MusemRoom room = MusemRoom.MainHall;
    [SerializeField] protected string taskDescription = "Repair the exhibit";

    [SerializeField] protected bool isBroken = false;
    [SerializeField] protected float repairDuration = 0f;

    [SerializeField] private Sprite brokenSprite;
    [SerializeField] private Sprite repairedSprite;

    [SerializeField] private Color brokenColor = Color.red;
    [SerializeField] private Color repairedColor = Color.green;

    private SpriteRenderer spriteRenderer;
    private float currentRepairTime = 0f;

    public bool ExhibitIsBroken => isBroken;
    public string TaskLabel => $"{taskDescription} in the {room} room";

    public float RepairDuration => repairDuration;

    public float RepairProgress =>
        repairDuration > 0f
        ? Mathf.Clamp01(currentRepairTime / repairDuration)
        : 1f;

    void Awake()
    {
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        UpdateVisuals(isBroken);
    }

    public virtual void BreakExhibit()
    {
        if (isBroken)
        {
            return;
        }

        if (Zegar.Instance != null && !Zegar.Instance.CanExhibitsBreak)
        {
            return;
        }

        isBroken = true;
        ResetRepairProgress();
        UpdateVisuals(true);
        OnExhibitBroken?.Invoke(this);
    }

    public void MakeRepair(float deltaTime)
    {
        if (!isBroken)
        {
            return;
        }

        currentRepairTime += deltaTime;

        if (currentRepairTime >= repairDuration)
        {
            RepairExhibit();
        }
    }

    public void ResetRepairProgress()
    {
        currentRepairTime = 0f;
    }

    public virtual void RepairExhibit()
    {
        if (!isBroken)
        {
            return;
        }

        currentRepairTime = 0f;
        UpdateVisuals(false);
        OnExhibitRepaired?.Invoke(this);
    }

    private void UpdateVisuals(bool broken)
    {
        isBroken = broken;
        

        if (spriteRenderer == null)
        {
            return;
        }
        if (isBroken)
        {
            spriteRenderer.sprite = brokenSprite != null ? brokenSprite : spriteRenderer.sprite;
        }
        else
        {
            spriteRenderer.sprite = repairedSprite != null ? repairedSprite : spriteRenderer.sprite;
        }
    }
}