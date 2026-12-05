using UnityEngine;

namespace Enemy
{
    public class FlashlightOffEnemyTask : EnemyAttackTask
    {
        public FlashlightOffEnemyTask() : base(2f, new Vector2(4f, 7f)) {}

        public override bool IsTaskCompleted()
        {
            return true;
        }
    }
}