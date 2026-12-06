using UnityEngine;

namespace Enemy
{
    public class HideEnemyTask : EnemyAttackTask
    {
        private Rigidbody2D _body;

        public HideEnemyTask(PlayerStatus playerStatus, Rigidbody2D body) : base(7f, new Vector2(5f, 8f), "Hide", playerStatus)
        {
            _body = body;
        }

        public override bool IsTaskCompleted()
        {
            return PlayerStatusComponent.IsObstacleBlocking(_body.position);
        }
    }
}