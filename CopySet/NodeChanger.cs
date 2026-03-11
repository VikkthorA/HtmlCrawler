namespace HtmlCrawler
{
    public class NodeChanger
    {
        public void SetText(MyList<NodeHtml> nodes, string newText)
        {
            for (int i = 0; i < nodes.Count; i++)
            {
                NodeHtml node = nodes.Get(i);


                if (node.IsCopyOnWrite)
                {
                    node = DeepCopyNode(node);  // Deep copy
                }

                node.Children.Clear();

                NodeHtml textNode = new NodeHtml
                {
                    Type = NodeHtml.NodeType.Text,
                    IsText = true,
                    Text = newText,
                    Parent = node
                };
                node.Children.AddFirst(textNode);
            }
        }

        private NodeHtml DeepCopyNode(NodeHtml original)
        {
            NodeHtml copy = new NodeHtml
            {
                Name = original.Name,
                Text = original.Text,
                IsText = original.IsText,
                IsVoid = original.IsVoid,
                Type = original.Type,
                IsCopyOnWrite = false  
            };

  
            original.Attributes.ForEach((k, v) =>
            {
                copy.SetAttribute(k, v); //id="primer" alt="primer"
            });

            original.Children.ForEach(child =>
            {
                NodeHtml childCopy = DeepCopyNode(child); //rec
                childCopy.Parent = copy;
                copy.Children.AddFirst(childCopy);
            });

            if (original.Parent != null)
            {
                // old -> new
                var listNode = original.Parent.Children.Find(n => n == original);
                if (listNode != null)
                {
                    listNode.Value = copy;
                }
            }

            return copy;
        }
    }
}
