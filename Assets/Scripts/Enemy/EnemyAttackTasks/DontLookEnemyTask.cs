namespace Enemy
{
    public class DontLookEnemyTask : EnemyAttackTask
    {
        public override bool IsTaskCompleted()
        {
            return false;
        }
    }
}