using UnityEngine;

namespace Enemy
{
    public class DontLookEnemyTask : EnemyAttackTask
    {
        public DontLookEnemyTask(PlayerStatus playerStatus) : base(2f, new Vector2(4f, 7f),"Don't Look At Him",
            playerStatus){}

        public override bool IsTaskCompleted()
        {
        //     Vector2 playerPosition = PlayerStatusComponent.GetPlayerPosition();
        //     Vector2 enemyPosition = EnemyBody.position;
        //     Vector2 enemyPlayerVectorNormalized = (playerPosition - enemyPosition).normalized;
        //     Vector2 playerOrientationVector = PlayerStatusComponent.GetPlayerOrientationVector();
        //     if (enemyPlayerVectorNormalized.x >= -0.5f && enemyPlayerVectorNormalized.x <= 0.5f)
        //     {
        //         if (enemyPlayerVectorNormalized.y >= 0.5f)
        //         {
        //             //góra
        //             if (playerOrientationVector.y < 0) return false;
        //         }
        //         else
        //         {
        //             //dół
        //             if(playerOrientationVector.y > 0) return false;
        //         }
        //     }
        //     else
        //     {
        //         if (enemyPlayerVectorNormalized.x < -0.5f)
        //         {
        //             //lewo
        //             if(playerOrientationVector.x > 0) return false;
        //         }
        //         else
        //         {
        //            //prawo 
        //            if(playerOrientationVector.x < 0) return false;
        //         }
        //     }
        //
        // return true;
            return !PlayerStatusComponent.IsEnemyInSight(); 
        }
    }
}