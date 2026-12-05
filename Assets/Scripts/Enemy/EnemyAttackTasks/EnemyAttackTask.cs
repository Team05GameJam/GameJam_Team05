using UnityEngine;

namespace Enemy
{
    public class EnemyAttackTask
    {
        protected float SafeWindow = 2f;
        protected Vector2 TaskCompletedDelayBounds = new Vector2(1f, 10f);

        public EnemyAttackTask()
        {
            Debug.Log("Task: " + this.GetType() + "Safe window: " + SafeWindow + ", TaskCompletedDelay: " + TaskCompletedDelayBounds);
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