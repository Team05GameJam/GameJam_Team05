using System.Collections.Generic;
using UnityEngine;

namespace Enemy
{
    public class EnemyAttackTask
    {
        protected float SafeWindow;
        protected Vector2 TaskCompletedDelayBounds;
        protected PlayerStatus PlayerStatusComponent;
        protected List<string> Messages = new List<string>();

        public EnemyAttackTask(float  safeWindow, Vector2 taskCompletedDelayBounds,  PlayerStatus playerStatus)
        {
            this.SafeWindow = safeWindow;
            this.TaskCompletedDelayBounds = taskCompletedDelayBounds;
            this.PlayerStatusComponent = playerStatus;
        }

        public float GetSafeWindowTime()
        {
            return SafeWindow;
        }

        public Vector2 GetTaskCompletedDelayBounds()
        {
            return TaskCompletedDelayBounds;
        }

        public virtual bool IsTaskCompleted()
        {
            return true;
        }
    }
    // hide, plugears, dontlook, safe, flashlightoff
}