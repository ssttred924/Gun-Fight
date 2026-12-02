using System.Net.NetworkInformation;
using UnityEngine.Video;

namespace GunFight.AI.BehaviorTree
{
    public enum Status
    {
        Idle,
        Finish,
        Running
    }

    public enum WaitType
    {
        NoWait,
        Wait
    }

    public delegate int PriorityDelegate();

    public abstract class BTNode
    {
        private Status _status;
        private WaitType _waitType;
        private string _nodeName;

        public BTNode Parent { get; set; }
        public PriorityDelegate Priority { get; set; }

        protected Status Status
        {
            get { return _status; }
            set { _status = value; }
        }

        public Status GetStatus
        {
            get { return _status; }
        }

        public WaitType GetWaitType
        {
            get { return _waitType; }
        }

        public string NodeName
        {
            get { return _nodeName; }
        }

        public BTNode(WaitType waitType, string nodeName)
        {
            Parent = null;
            _status = Status.Idle;
            _waitType = waitType;
            _nodeName = nodeName;
        }

        public abstract void Execute();
        public abstract void Reset();
    }
}
