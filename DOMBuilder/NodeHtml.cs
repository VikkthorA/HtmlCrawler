namespace HtmlCrawler
{
    public class NodeHtml
    {
        public string Name; // Elementi - div, p, etc
        public string Text; //txxet 1, text 2, etc
        public bool IsText; // true - node = text, false - element
        public bool IsVoid; // true - <>, false - <> </>
        public NodeHtml Parent; 
        public MyLinkedList<NodeHtml> Children;      
        public HashTable Attributes;                 //  (id, class, href
        public NodeType Type;
        public bool IsCopyOnWrite = false;
        public NodeHtml()
        {
            Children = new MyLinkedList<NodeHtml>();
            Attributes = new HashTable(8);  // kapacitet nachalen
        }

        public string GetAttribute(string key)
        {
            return Attributes.Get(key);
        }

        public void SetAttribute(string key, string value)
        {
            Attributes.Put(key, value);
        }
        public enum NodeType
        {
            Element,
            Text
        }
    }
}

