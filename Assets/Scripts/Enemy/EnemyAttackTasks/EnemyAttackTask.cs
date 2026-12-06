using System.Collections.Generic;
using UnityEngine;

namespace Enemy
{
    public class EnemyAttackTask
    {
        protected float SafeWindow;
        protected Vector2 TaskCompletedDelayBounds;
        protected PlayerStatus PlayerStatusComponent;
        protected string Message = "Ignore him";

        public EnemyAttackTask(float  safeWindow, Vector2 taskCompletedDelayBounds, string message,  PlayerStatus playerStatus)
        {
            this.SafeWindow = safeWindow;
            this.TaskCompletedDelayBounds = taskCompletedDelayBounds;
            this.PlayerStatusComponent = playerStatus;
            this.Message = message;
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

        public string GetMessage()
        {
            return Message;
        }
    }
    // hide, plugears, dontlook, safe, flashlightoff
}