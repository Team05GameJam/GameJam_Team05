using UnityEngine;

public class Painting : Exhibit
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
