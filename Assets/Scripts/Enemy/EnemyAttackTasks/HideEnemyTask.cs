using UnityEngine;

namespace Enemy
{
    public class HideEnemyTask : EnemyAttackTask
    {
        public HideEnemyTask() : base(7f, new Vector2(5f, 8f)) {}
    }
}