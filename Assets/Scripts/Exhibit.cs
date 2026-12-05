using UnityEngine;

public class Exhibit : MonoBehaviour
{ 


    [SerializeField] bool isBroken = true;
    [SerializeField] float repairDuration = 0f;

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

    public void BreakExhibit()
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



    public void RepairExhibit()
    {
        if (!isBroken)
        {
            return;
        }
        UpdateVisuals(false);
        currentRepairTime = 0f;
        Debug.Log("Repaired exhibit");
    }




    private void UpdateVisuals(bool broken)
    {
        isBroken = broken;
        spriteRenderer.color = isBroken ? brokenColor : repairedColor;
    }

}
