namespace HtmlCrawler
{
    public class MyList<T>
    {
        private T[] items;

        private int count; // actual elements
        public int Count => count;

        private const int InitialCapacity = 4;
        public MyList()
        {
            items = new T[InitialCapacity];   //arr 4 cap 
            count = 0;      // actual elements                  
        }

        private void Resize()
        {
            T[] newItems = new T[items.Length * 2]; //items.length = capacity

            for(int i = 0; i < count; i++)
                newItems[i] = items[i];
            items = newItems;

        }
        public void Add(T item)
        {
            if (count == items.Length)
                Resize();

            items[count] = item;
            count++;
        }

        public T Get(int index) 
        {
            if(index < 0 || index >= count) // valid index in between 
            {
                throw new IndexOutOfRangeException();
            }
            return items[index];
        }
        public void RemoveAt(int index)
        {
            if (index < 0 || index >= count) // valid index in between 
            {
                throw new IndexOutOfRangeException();
            }
            for(int i = index; i < count - 1; i++) 
                items[i] = items[i + 1];
            count--;
        }
    }
}
