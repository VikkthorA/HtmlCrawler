namespace HtmlCrawler
{
    public class CopyCommandHandler //   COPY //html/body/img //html/body/table[1]/tr[1]/td
    {
        public void HandleCopy(string line, NodeHtml root, DomSearcher searcher, CopyManager copier)
        {
            int pos = 0;
            HelperFuncs.SkipWhitespace(line, ref pos);

            // skip copy 
            while (pos < line.Length && !HelperFuncs.IsWhitespaceChar(line[pos]))
                pos++;

            HelperFuncs.SkipWhitespace(line, ref pos);

            
            string sourcePath = ReadPath(line, ref pos); //html/body/img
            HelperFuncs.SkipWhitespace(line, ref pos);

            string targetPath = ReadRest(line, ref pos); //html/body/table[1]/tr[1]/td

            var sourceNodes = searcher.FindByPath(root, sourcePath); // <img>   
            var targetNodes = searcher.FindByPath(root, targetPath); //cell - td

            copier.ShallowCopy(sourceNodes.Get(0), targetNodes.Get(0));
        }

        private string ReadPath(string s, ref int i) 
        {
            char[] buf = new char[256];
            int len = 0;
            while (i < s.Length && !HelperFuncs.IsWhitespaceChar(s[i]) && len < 256)
            {
                buf[len++] = s[i];
                i++;
            }
            return new string(buf, 0, len);
        }

        private string ReadRest(string s, ref int i) 
        {
            char[] buf = new char[512];
            int len = 0;
            while (i < s.Length && len < 512)
            {
                buf[len++] = s[i];
                i++;
            }
            return new string(buf, 0, len);
        }
    }
}
    