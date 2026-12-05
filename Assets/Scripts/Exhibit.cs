using UnityEngine;

public class Exhibit : MonoBehaviour
{ 


    [SerializeField] bool isBroken = true;

    [SerializeField] private Color brokenColor = Color.red;
    [SerializeField] private Color repairedColor = Color.green;

    private SpriteRenderer spriteRenderer;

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

    public void RepairExhibit()
    {
        if (!isBroken)
        {
            return;
        }
        UpdateVisuals(false);
        Debug.Log("Repaired exhibit");
    }




    private void UpdateVisuals(bool broken)
    {
        isBroken = broken;
        spriteRenderer.color = isBroken ? brokenColor : repairedColor;
    }

}
