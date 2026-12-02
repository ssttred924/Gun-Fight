using System.Collections.Generic;

namespace GunFight.AI.BehaviorTree
{
    public class BTParallel : BTNode
    {
        private List<BTNode> children = new List<BTNode>();

        public BTParallel(string nodeName) : base(WaitType.NoWait, nodeName)
        {
        }
        //public BTParallel(WaitType waitType) : base(waitType) { }

        public void AddChildNode(BTNode node)
        {
            node.Parent = this;
            children.Add(node);
        }

        public override void Execute()
        {
            if (children == null || children.Count == 0)
            {
                throw new System.Exception("Parallel node can not be leaf.");
            }

            Status = Status.Running;

            // 執行所有子節點的 Execute
            foreach (BTNode child in children)
            {
                if (child.GetStatus != Status.Finish)
                {
                    Status = Status.Running;
                    child.Execute();
                }
                else
                {
                    child.Reset();
                }
            }
        }

        public override void Reset()
        {
            Status = Status.Idle;
            foreach (BTNode child in children)
            {
                child.Reset();
            }
        }
    }
}
