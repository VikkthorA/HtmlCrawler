namespace HtmlCrawler
{
    public class CopyManager
    {
        public void ShallowCopy(NodeHtml source, NodeHtml target)
        {
            target.Children.Clear();
            target.Text = null;
            source.IsCopyOnWrite = true; // safety 
            target.Children.AddFirst(source);
            target.Attributes.Clear();
            source.Attributes.ForEach((k, v) => // <img src="primer.[png" alt="primer">
            {
                target.Attributes.Put(k, v);
            });
             
            source.Children.ForEach(child => //2par
            {
                child.IsCopyOnWrite = true;  
                child.Parent = target;
                target.Children.AddFirst(child);
            });
        }
    }
}
