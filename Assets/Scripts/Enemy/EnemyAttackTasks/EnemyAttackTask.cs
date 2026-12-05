using UnityEngine;

namespace Enemy
{
    public class EnemyAttackTask
    {
        protected float SafeWindow;
        protected Vector2 TaskCompletedDelayBounds;

        public EnemyAttackTask(float  safeWindow, Vector2 taskCompletedDelayBounds)
        {
            this.SafeWindow = safeWindow;
            this.TaskCompletedDelayBounds = taskCompletedDelayBounds;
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