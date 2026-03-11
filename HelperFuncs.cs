namespace HtmlCrawler
{
    public class HelperFuncs
    {
        public static char ToLower(char c)
        {
            if (c >= 'A' && c <= 'Z')
                return (char)(c + 32);
            return c;
        }

        public static char ToUpper(char c)
        {
            if (c >= 'a' && c <= 'z')
                return (char)(c - 32);
            return c;
        }

        public static bool EqualsIgnoreCase(string a, string b)
        {
            if (a == null || b == null)
                return a == b;
            if (a.Length != b.Length)
                return false;
            for (int i = 0; i < a.Length; i++)
            {
                if (ToLower(a[i]) != ToLower(b[i]))
                    return false;
            }
            return true;
        }

        public static bool IsWhitespaceChar(char c)
        {
            return c == ' ' || c == '\t' || c == '\n' || c == '\r';
        }

        public static void SkipWhitespace(string s, ref int i)
        {
            while (i < s.Length && IsWhitespaceChar(s[i]))
                i++;
        }

        public static string ReadTagName(string s, ref int i)
        {
            char[] buffer = new char[32];
            int len = 0;
            while (i < s.Length && len < 32 && !IsWhitespaceChar(s[i]) && s[i] != '>' && s[i] != '/')
            {
                buffer[len++] = ToLower(s[i]);
                i++;
            }
            return new string(buffer, 0, len);
        }

        public static string ReadAttributeName(string s, ref int i) // id, class, href, etc 
        {
            char[] buffer = new char[64];
            int len = 0;
            while (i < s.Length && len < 64 && s[i] != '=' && s[i] != '>' && s[i] != '/' && !IsWhitespaceChar(s[i]))
            {
                buffer[len++] = s[i];
                i++;
            }
            return new string(buffer, 0, len);
        }

        public static string ReadAttributeValue(string s, ref int i)
        {
            char quote = s[i];
            if (quote != '\'' && quote != '"')
            {
                // Handle unquoted attribute values
                char[] buf = new char[128];
                int length = 0;
                while (i < s.Length && length < 128
                    && !IsWhitespaceChar(s[i])
                    && s[i] != '>' && s[i] != '/')
                {
                    buf[length++] = s[i];
                    i++;
                }
                return new string(buf, 0, length);
            }

            i++;
            char[] buffer = new char[128];
            int len = 0;
            while (i < s.Length && len < 128 && s[i] != quote)
            {
                buffer[len++] = s[i];
                i++;
            }
            i++; // closing quote
            return new string(buffer, 0, len);
        }

        public static string ReadText(string s, ref int i)
        {
            char[] buffer = new char[1024];
            int len = 0;
            while (i < s.Length && len < 1024 && s[i] != '<')
            {
                buffer[len++] = s[i];
                i++;
            }
            return new string(buffer, 0, len);
        }
    }
}