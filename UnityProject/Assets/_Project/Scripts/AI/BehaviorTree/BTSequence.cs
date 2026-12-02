using System.Collections.Generic;

namespace GunFight.AI.BehaviorTree
{
    public class BTSequence : BTNode
    {
        private List<BTNode> children = new List<BTNode>();
        private BTNode runningNode = null;

        public BTSequence(string nodeName) : base(WaitType.NoWait, nodeName)
        {
        }
        //public BTSequence(WaitType waitType) : base(waitType) { }

        public void AddChildNode(BTNode node)
        {
            node.Parent = this;
            children.Add(node);
        }

        public override void Execute()
        {
            if (children == null || children.Count == 0)
            {
                throw new System.Exception("Sequence node can not be leaf.");
            }

            Status = Status.Running;
            if (runningNode != null)
            {
                if (runningNode.GetStatus == Status.Running)
                {
                    runningNode.Execute();
                    return;
                }
            }
            runningNode = null;
            foreach (BTNode child in children)
            {
                if (child.GetStatus == Status.Idle)
                {
                    runningNode = child;
                    break;
                }
            }
            if (runningNode == null)
            {
                Reset();
            }
            else
            {
                runningNode.Execute();
            }
        }

        public override void Reset()
        {
            Status = Status.Idle;
            runningNode = null;
            foreach (BTNode child in children)
            {
                child.Reset();
            }
        }
    }
}
