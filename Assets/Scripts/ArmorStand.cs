using UnityEngine;

public class ArmorStand : Exhibit
{

    private void Reset()
    {
        repairDuration = 2f;
    }

    public override void BreakExhibit()
    {
        base.BreakExhibit();
    }

    public override void RepairExhibit()
    {
        base.RepairExhibit();
    }

}
