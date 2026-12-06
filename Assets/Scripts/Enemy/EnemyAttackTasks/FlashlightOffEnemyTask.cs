using UnityEngine;

namespace Enemy
{
    public class FlashlightOffEnemyTask : EnemyAttackTask
    {
        public FlashlightOffEnemyTask(PlayerStatus playerStatus) : base(2f, new Vector2(4f, 7f),"Turn Off Your Flashlight", playerStatus) {}

        public override bool IsTaskCompleted()
        {
            return !PlayerStatusComponent.IsFlashlightOn();
        }
    }
}