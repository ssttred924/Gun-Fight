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
        private Status status;
        private WaitType waitType;
        private string nodeName;

        public BTNode Parent { get; set; }
        public PriorityDelegate Priority { get; set; }

        protected Status Status
        {
            get { return status; }
            set { status = value; }
        }

        public Status GetStatus
        {
            get { return status; }
        }

        public WaitType GetWaitType
        {
            get { return waitType; }
        }

        public string NodeName
        {
            get { return nodeName; }
        }

        public BTNode(WaitType waitType, string nodeName)
        {
            Parent = null;
            status = Status.Idle;
            this.waitType = waitType;
            this.nodeName = nodeName;
        }

        public abstract void Execute();
        public abstract void Reset();
    }
}
