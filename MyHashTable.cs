namespace HtmlCrawler
{
    public class NodePair
    {
        public string Key;
        public string Value;
        public NodePair(string k, string v) { Key = k; Value = v; }
    }

    public class HashTable
    {
        private MyLinkedList<NodePair>[] buckets;
        private int size;

        public HashTable(int capacity)
        {
            size = capacity > 0 ? capacity : 16;
            buckets = new MyLinkedList<NodePair>[size];
            for (int i = 0; i < size; i++) buckets[i] = new MyLinkedList<NodePair>();
        }

        private int Hash(string key)
        {
            int h = 0;
            for (int i = 0; i < key.Length; i++)
            {
                h = (h * 31 + key[i]) % size;
            }
            return h;
        }

        private bool AreStringsEqual(string a, string b)
        {
            if (a == null || b == null) return a == b;
            if (a.Length != b.Length) return false;
            for (int i = 0; i < a.Length; i++) if (a[i] != b[i]) return false;
            return true;
        }

        public void Put(string key, string value)
        {
            int idx = Hash(key);
            var list = buckets[idx];
            var node = list.Find(p => AreStringsEqual(p.Key, key));
            if (node != null)
            {
                node.Value.Value = value; // update
                return;
            }
            list.AddFirst(new NodePair(key, value)); // insert
        }

        public string Get(string key)
        {
            int idx = Hash(key);
            var node = buckets[idx].Find(p => AreStringsEqual(p.Key, key));
            return node != null ? node.Value.Value : null;
        }

        public bool Remove(string key)
        {
            int idx = Hash(key);
            return buckets[idx].Remove(p => AreStringsEqual(p.Key, key));
        }

        public void ForEach(System.Action<string, string> action)
        {
            for (int i = 0; i < size; i++)
            {
                buckets[i].ForEach(p => action(p.Key, p.Value));
            }
        }
        public void Clear()
        {
            for (int i = 0; i < buckets.Length; i++)
            {
                buckets[i].Clear();  //  MyLinkedList.Clear()
            }
        }

    }
}
    