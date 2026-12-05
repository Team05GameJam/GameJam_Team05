using UnityEngine;

namespace Enemy
{
    public class SafeEnemyTask : EnemyAttackTask
    {
        public SafeEnemyTask() : base(2f, new Vector2(4f, 7f)) {}
    }
}