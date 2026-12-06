using UnityEngine;

public class Exhibit : MonoBehaviour
{ 


    [SerializeField] protected bool isBroken = true;
    [SerializeField] protected float repairDuration = 0f;
    public float RepairDuration => repairDuration;

    [SerializeField] private Sprite brokenSprite;
    [SerializeField] private Sprite repairedSprite;

    [SerializeField] private Color brokenColor = Color.red;
    [SerializeField] private Color repairedColor = Color.green;

    private SpriteRenderer spriteRenderer;
    private float currentRepairTime = 0f;

    public bool ExhibitIsBroken => isBroken;

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        UpdateVisuals(isBroken);
    }

    public virtual void BreakExhibit()
    {
        if (isBroken)
        {
            return;
        }
        UpdateVisuals(true);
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
    }




    private void UpdateVisuals(bool broken)
    {
        isBroken = broken;
        spriteRenderer.color = isBroken ? brokenColor : repairedColor;
    }

}
