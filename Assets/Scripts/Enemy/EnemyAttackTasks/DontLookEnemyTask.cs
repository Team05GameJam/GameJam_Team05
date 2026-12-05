using UnityEngine;

namespace Enemy
{
    public class DontLookEnemyTask : EnemyAttackTask
    {
        public DontLookEnemyTask() : base(2f, new Vector2(4f, 7f)) {}

        public override bool IsTaskCompleted()
        {
            return false;
        }
    }
}