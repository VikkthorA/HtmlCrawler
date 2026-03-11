namespace HtmlCrawler
{
    public class MyLinkedList<T>
    {
        public class Node
        {
            public T Value;
            public Node Next;
            public Node(T value) { Value = value; Next = null; }
        }

        internal Node head;
        internal int count;

        public MyLinkedList()
        {
            head = null;
            count = 0;
        }

        public int Count => count;

        public void AddFirst(T value)
        {
            Node n = new Node(value);
            n.Next = head;
            head = n;
            count++;
        }

        public void ForEach(System.Action<T> action)
        {
            Node cur = head;
            while (cur != null)
            {
                action(cur.Value);
                cur = cur.Next;
            }
        }

        
        public Node Find(System.Predicate<T> pred)
        {
            Node cur = head;
            while (cur != null)
            {
                if (pred(cur.Value)) return cur;
                cur = cur.Next;
            }
            return null;
        }

        public bool Remove(System.Predicate<T> pred)
        {
            Node cur = head;
            Node prev = null;
            while (cur != null)
            {
                if (pred(cur.Value))
                {
                    if (prev == null) head = cur.Next;
                    else prev.Next = cur.Next;
                    count--;
                    return true;
                }
                prev = cur;
                cur = cur.Next;
            }
            return false;
        }
        public void Clear()
        {
            head = null;
            count = 0;
        }

    }
}
