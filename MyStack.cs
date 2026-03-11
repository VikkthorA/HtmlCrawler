namespace HtmlCrawler
{
    public class MyStack<T>
    {
        private MyList<T> items;  //implemanting stack list based
        public MyStack()
        {
            items = new MyList<T>();
        }

        public int Count => items.Count;

        public void Push(T item)
        {
            items.Add(item);  
        }
        public T Pop()
        {
            if(items.Count == 0)
                throw new InvalidOperationException("Stack is empty");

            T item = items.Get(items.Count - 1);
            items.RemoveAt(items.Count - 1);
            return item;
        }
        public T Peek()  
        {
            if (items.Count == 0)
                throw new InvalidOperationException("Stack is empty");

            return items.Get(items.Count - 1); 
        }
        public bool IsEmpty => items.Count == 0;

    }
}