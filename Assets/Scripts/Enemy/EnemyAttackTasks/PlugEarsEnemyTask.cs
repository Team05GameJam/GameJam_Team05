using UnityEngine;

namespace Enemy
{
    public class PlugEarsEnemyTask : EnemyAttackTask
    {
        public PlugEarsEnemyTask(PlayerStatus playerStatus) : base(2f, new Vector2(4f, 7f),"Plug Your Ears", playerStatus) {}
    }
}