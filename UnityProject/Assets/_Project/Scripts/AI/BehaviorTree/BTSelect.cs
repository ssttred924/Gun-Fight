using System.Collections.Generic;

namespace GunFight.AI.BehaviorTree
{
    public class BTSelect : BTNode
    {
        private List<BTNode> _children = new List<BTNode>();
        private BTNode _runningNode = null;

        /// <summary>
        /// 目前選中執行的子節點，供除錯顯示使用；尚未選擇時為 null。
        /// </summary>
        public BTNode RunningNode
        {
            get { return _runningNode; }
        }

        public BTSelect(string nodeName) : base(WaitType.NoWait, nodeName)
        {
        }
        //public BTSelect(WaitType waitType) : base(waitType) { }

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
                throw new System.Exception("Selector node can not be leaf.");

            // 如果沒有正在 Run 的子節點，或正在 Run 的子節點 WaitType 為 NoWait，或正在 Run 的子節點 Status 為 Finish
            if (_runningNode == null || _runningNode != null &&
                (_runningNode.GetWaitType == WaitType.NoWait || _runningNode.GetStatus == Status.Finish))
            {
                BTNode selectedNode = null;
                int selectedNodePriority = 0;

                // 尋找目前子節點中優先度最高的
                foreach (BTNode child in _children)
                {
                    if (selectedNode == null)
                    {
                        selectedNode = child;
                        selectedNodePriority = child.Priority != null ? child.Priority() : 0;
                    }
                    else
                    {
                        int checkPriority = child.Priority != null ? child.Priority() : 0;
                        if (checkPriority > selectedNodePriority)
                        {
                            selectedNode = child;
                            selectedNodePriority = checkPriority;
                        }
                    }
                }

                // 如果目前 Run 的子節點不是目前選中的就將其 Reset
                // 如果它是目前在 Run 的子節點就不動
                if (_runningNode != null)
                {
                    if (_runningNode != selectedNode)
                        _runningNode.Reset();
                }
                _runningNode = selectedNode;
            }

            // 不是 Finish 就將此節點狀態設為 Running，並執行子節點的 Execute
            if (_runningNode != null)
            {
                if (_runningNode.GetStatus == Status.Finish)
                {
                    Status = Status.Finish;
                }
                else
                {
                    Status = Status.Running;
                    _runningNode.Execute();
                }
            }
        }

        public override void Reset()
        {
            Status = Status.Idle;   // 將狀態改為 Idle
            _runningNode = null;     // 設為目前沒有執行中的子節點
            foreach (BTNode child in _children)
            {
                child.Reset();      // 將所有子節點 Reset
            }
        }
    }
}
