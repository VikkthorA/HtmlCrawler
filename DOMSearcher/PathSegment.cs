namespace HtmlCrawler
{
    public class PathSegment
    {
        public string TagName;          
        public int Index;               
        public bool HasIndex;           
        public string AttrName;         
        public string AttrValue;        
        public bool HasAttribute;       

        public PathSegment()
        {
            TagName = "";
            Index = 0;
            HasIndex = false;
            AttrName = null;
            AttrValue = null;
            HasAttribute = false;
        }
    }
}
