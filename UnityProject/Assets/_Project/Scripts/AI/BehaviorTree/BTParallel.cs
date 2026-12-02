using System.Collections.Generic;

namespace GunFight.AI.BehaviorTree
{
    public class BTParallel : BTNode
    {
        private List<BTNode> _children = new List<BTNode>();

        public BTParallel(string nodeName) : base(WaitType.NoWait, nodeName)
        {
        }
        //public BTParallel(WaitType waitType) : base(waitType) { }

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
                throw new System.Exception("Parallel node can not be leaf.");

            Status = Status.Running;

            bool isAllChildrenFinish = true;

            // 執行所有子節點的 Execute
            foreach (BTNode child in _children)
            {
                if (child.GetStatus != Status.Finish)
                {
                    Status = Status.Running;
                    child.Execute();
                    isAllChildrenFinish = false;
                }
            }

            if (isAllChildrenFinish == true)
                Status = Status.Finish;
        }

        public override void Reset()
        {
            Status = Status.Idle;
            foreach (BTNode child in _children)
            {
                child.Reset();
            }
        }
    }
}
