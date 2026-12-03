using System.Collections.Generic;

namespace GunFight.AI.BehaviorTree
{
    public class BTSequence : BTNode
    {
        private List<BTNode> _children = new List<BTNode>();
        private BTNode _runningNode = null;

        /// <summary>
        /// 目前執行中的子節點，供除錯顯示使用；尚未開始或已完成時為 null。
        /// </summary>
        public BTNode RunningNode
        {
            get { return _runningNode; }
        }

        public BTSequence(string nodeName) : base(WaitType.NoWait, nodeName)
        {
        }
        //public BTSequence(WaitType waitType) : base(waitType) { }

        public void AddChildNode(BTNode node)
        {
            node.Parent = this;
            _children.Add(node);
        }

        public override void Execute()
        {
            if (Status == Status.Finish) 
                return;

            if (_children == null || _children.Count == 0)
                throw new System.Exception("Sequence node can not be leaf.");

            Status = Status.Running;
            if (_runningNode != null)
            {
                if (_runningNode.GetStatus == Status.Running)
                {
                    _runningNode.Execute();
                    return;
                }
            }
            _runningNode = null;
            foreach (BTNode child in _children)
            {
                if (child.GetStatus == Status.Idle)
                {
                    _runningNode = child;
                    break;
                }
            }
            if (_runningNode == null)
            {
                Status = Status.Finish;
            }
            else
            {
                _runningNode.Execute();
            }
        }

        public override void Reset()
        {
            Status = Status.Idle;
            _runningNode = null;
            foreach (BTNode child in _children)
            {
                child.Reset();
            }
        }
    }
}
