namespace HtmlCrawler
{
    public class SetCommandHandler   // SET //html/body/p AAA
    {
        public void HandleSet(string line, NodeHtml root, DomSearcher searcher, NodeChanger changer)
        {
            int pos = 0;
            HelperFuncs.SkipWhitespace(line, ref pos);

            // skip "SET"
            while (pos < line.Length && !HelperFuncs.IsWhitespaceChar(line[pos]))
                pos++;

            HelperFuncs.SkipWhitespace(line, ref pos);

            string path = ReadPath(line, ref pos); ////html/body/p

            HelperFuncs.SkipWhitespace(line, ref pos);

            string value = ReadValue(line, ref pos); //AAA

            var nodes = searcher.FindByPath(root, path);
            changer.SetText(nodes, value);
        }

        private string ReadPath (string s, ref int i) 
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

        private string ReadValue(string s, ref int i) 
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
