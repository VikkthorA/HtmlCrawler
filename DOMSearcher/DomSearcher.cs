namespace HtmlCrawler
{
    public class DomSearcher
    {
        public MyList<NodeHtml> FindByPath(NodeHtml root, string path)
        {
            if (path == null || path.Length == 0)
                throw new Exception("Empty path");

            if (path.Length == 2 && path[0] == '/' && path[1] == '/')
            {
                MyList<NodeHtml> result = new MyList<NodeHtml>();
                result.Add(root);
                return result;
            }

            if (!(path.Length >= 2 && path[0] == '/' && path[1] == '/'))
                throw new Exception("Path must start with //");

            int i = 2;
            MyList<PathSegment> segments = ParsePath(path, ref i);
            if (segments.Count == 0)
                throw new Exception("Invalid path: too many slashes or empty segments");

            MyList<NodeHtml> current = new MyList<NodeHtml>();
            current.Add(root);

            for (int s = 0; s < segments.Count; s++) // //html/body/div
            {
                PathSegment seg = segments.Get(s);

                MyList<NodeHtml> next = new MyList<NodeHtml>();
    
                NodeHtml[] snapshot = new NodeHtml[current.Count]; //thread safety
                for (int k = 0; k < current.Count; k++)
                    snapshot[k] = current.Get(k);

                Parallel.ForEach(snapshot, node => // all divs at once
                {
                    MyList<NodeHtml> localMatches = new MyList<NodeHtml>();
                    SameChildren(node, seg, localMatches);

                    lock (next) //1thread mom
                    {
                        for (int j = 0; j < localMatches.Count; j++)
                            next.Add(localMatches.Get(j));
                    }
                });

                current = next; 
                if (current.Count == 0)
                    break;
            }

            return current;
        }

        private MyList<PathSegment> ParsePath(string path, ref int i)
        {
            MyList<PathSegment> segments = new MyList<PathSegment>();

            while (i < path.Length)
            {
                if (path[i] == '/')
                {
                    i++;
                    continue;
                }

                PathSegment seg = new PathSegment();


                char[] tagBuffer = new char[32]; //html, body, div, etc
                int tagLen = 0;
                while (i < path.Length && tagLen < 32 && path[i] != '/' && path[i] != '[')
                {
                    tagBuffer[tagLen++] = HelperFuncs.ToLower(path[i]); //case insensitive
                    i++;
                }
                seg.TagName = new string(tagBuffer, 0, tagLen);

                if (i < path.Length && path[i] == '[')
                {
                    i++; // [

                    if (path[i] >= '0' && path[i] <= '9') // p[2]
                    {
                        int value = 0;
                        while (i < path.Length && path[i] >= '0' && path[i] <= '9')
                        {
                            value = value * 10 + (path[i] - '0'); // -> intparse
                            i++;
                        }
                        seg.Index = value;
                        seg.HasIndex = true;
                    }
                    else if (path[i] == '@') //atrr
                    {
                        i++; // @


                        char[] nameBuffer = new char[32]; // [@id='primer'] -> id
                        int nameLen = 0;
                        while (i < path.Length && nameLen < 32 && path[i] != '=')
                        {
                            nameBuffer[nameLen++] = path[i];
                            i++;
                        }
                        seg.AttrName = new string(nameBuffer, 0, nameLen);

                        i++; // =

                        char quote = path[i++]; // '' , " "


                        char[] valBuffer = new char[64]; // primer
                        int valLen = 0;
                        while (i < path.Length && valLen < 64 && path[i] != quote)
                        {
                            valBuffer[valLen++] = path[i];
                            i++;
                        }
                        seg.AttrValue = new string(valBuffer, 0, valLen); //[] -> string
                        i++;
                        seg.HasAttribute = true;
                    }

                    if (path[i] != ']')
                        throw new Exception("Missing ] in path");

                    i++; // ]
                }

                segments.Add(seg);
            }

            return segments;
        }

            private void SameChildren(
                NodeHtml parent,
                PathSegment seg,
                MyList<NodeHtml> result)
            {
                int matchIndex = 0;

                parent.Children.ForEach(child =>
                {
                    if (child.Type != NodeHtml.NodeType.Element) //ign 
                        return;

                    if (seg.TagName != "*" &&
                        !HelperFuncs.EqualsIgnoreCase(child.Name, seg.TagName))
                        return;

                    if (seg.HasAttribute) //[@id='p3'] -> p3
                    {
                        string val = child.GetAttribute(seg.AttrName);
                        if (val == null || val != seg.AttrValue)
                            return;
                    }

                    matchIndex++;

                    if (!seg.HasIndex || matchIndex == seg.Index)
                    {
                        result.Add(child);
                    }
                });
            }
    }
}