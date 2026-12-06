using UnityEngine;

namespace Enemy
{
    public class SafeEnemyTask : EnemyAttackTask
    {
        public SafeEnemyTask(PlayerStatus playerStatus) : base(2f, new Vector2(4f, 7f), "Ignore Him", playerStatus) {}
    }
}