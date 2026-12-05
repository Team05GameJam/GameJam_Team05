using UnityEngine;

public class Vase : Exhibit
{

    private void Reset()
    {
        repairDuration = 0.5f;
    }

    public override void BreakExhibit()
    {
        base.BreakExhibit();
    }

    public override void RepairExhibit()
    {
        base.RepairExhibit();
        Debug.Log("Repaired Vase");
    }
    
}
