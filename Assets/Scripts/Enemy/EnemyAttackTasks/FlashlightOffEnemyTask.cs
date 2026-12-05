namespace Enemy
{
    public class FlashlightOffEnemyTask : EnemyAttackTask
    {
        public override bool IsTaskCompleted()
        {
            return true;
        }
    }
}