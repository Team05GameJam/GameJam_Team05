using UnityEngine;

public class Statue : Exhibit
{

    private void Reset()
    {
        repairDuration = 1f;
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
