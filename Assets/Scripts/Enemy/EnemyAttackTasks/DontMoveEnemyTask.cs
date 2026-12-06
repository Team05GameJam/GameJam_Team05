using UnityEngine;

namespace Enemy
{
    public class DontMoveEnemyTask : EnemyAttackTask
    {
        public DontMoveEnemyTask(PlayerStatus playerStatus) : base(2f, new Vector2(4f,10f),"Don't Move", playerStatus)
        {}

        public override bool IsTaskCompleted()
        {
            return !PlayerStatusComponent.IsPlayerMoving();
        }
    }
}