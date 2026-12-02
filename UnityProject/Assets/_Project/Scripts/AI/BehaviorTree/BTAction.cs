using UnityEngine;
using UnityEngine.Events;

namespace GunFight.AI.BehaviorTree
{
    public class BTAction : BTNode
    {
        protected float duration;
        protected float runTime;
        public event UnityAction OnEnter;
        public event UnityAction<BTAction> OnUpdate;
        public event UnityAction OnExit;

        private bool _isInit = false;

        public BTAction(string nodeName) : base(WaitType.Wait, nodeName)
        {
            this.duration = 0;
            runTime = 0;
        }

        public BTAction(float duration, string nodeName) : base(WaitType.Wait, nodeName)
        {
            this.duration = duration;
            runTime = 0;
        }

        public BTAction(float duration, WaitType waitType, string nodeName) : base(waitType, nodeName)
        {
            this.duration = duration;
            runTime = 0;
        }

        public override void Execute()
        {
            if (Status == Status.Finish)
                return;

            // duration 為 -1 會永遠執行直到被 Reset，為 0 會執行一幀
            if (duration < 0)
            {
                Status = Status.Running;
            }
            else
            {
                if (runTime > duration)
                {
                    Finish();
                }
                else
                {
                    Status = Status.Running;
                    runTime += Time.deltaTime;
                }
            }

            if (Status == Status.Running)
            {
                if (!_isInit)
                {
                    _isInit = true;
                    OnEnter?.Invoke();
                }
                else
                {
                    //Debug.Log(NodeName);
                    OnUpdate?.Invoke(this);
                }
            }
        }

        public void Finish()
        {
            Status = Status.Finish;
            OnExit?.Invoke();
        }

        public override void Reset()
        {
            if (Status == Status.Running)
                OnExit?.Invoke();
            runTime = 0;
            Status = Status.Idle;
            _isInit = false;
        }
    }
}
