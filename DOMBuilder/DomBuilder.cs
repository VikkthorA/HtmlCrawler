using HtmlCrawler;

namespace HtmlCrawler
{
    public class DomBuilder
    {
        public NodeHtml Parse(string html)
        {
            NodeHtml root = new NodeHtml 
            {
                Name = "#document",
                Type = NodeHtml.NodeType.Element
            };

            MyStack<NodeHtml> stack = new MyStack<NodeHtml>();
            stack.Push(root);

            int i = 0;

            while (i < html.Length)
            {
                if (html[i] == '<')
                {
                    if (i + 1 < html.Length && html[i + 1] == '!')
                    {
                        // Skip <!DOCTYPE ...> or <!-- comments -->
                        while (i < html.Length && html[i] != '>')
                            i++;
                        if (i < html.Length) i++; // skip '>'
                    }
                    else if (i + 1 < html.Length && html[i + 1] == '/')
                    {
                        HandleCloseTag(html, ref i, stack);
                    }
                    else
                    {
                        HandleOpenTag(html, ref i, stack);
                    }
                }
                else
                {
                    HandleTextNode(html, ref i, stack);
                }
            }

            if (stack.Count != 1)
                throw new Exception("Unclosed tags in document");

            return root;
        }

        private void HandleCloseTag(string html, ref int i, MyStack<NodeHtml> stack)
        {
            i += 2; // </

            string tagName = HelperFuncs.ReadTagName(html, ref i); // p -> <p>

            NodeHtml opened = stack.Pop();
            if (opened == null || !HelperFuncs.EqualsIgnoreCase(opened.Name, tagName)) //<div> </p> 
                throw new Exception("Mismatched closing tag </" + tagName + ">");

            i++; // >
        }

        private void HandleOpenTag(string html, ref int i, MyStack<NodeHtml> stack)
        {
            i++;  
            NodeHtml elem = new NodeHtml();
            elem.Type = NodeHtml.NodeType.Element;

            elem.Name = HelperFuncs.ReadTagName(html, ref i);

            while (i < html.Length && html[i] != '>' && html[i] != '/')
            {
                ParseAttributes(html, ref i, elem); // id ,href, class 
            }

            if (i < html.Length && html[i] == '/') //
            {
                elem.IsVoid = true;
            }
            else if (i < html.Length && html[i] == '>')
            {
                i++; 
            }

            NodeHtml parent = stack.Peek();  
            elem.Parent = parent; 
            parent.Children.AddFirst(elem);

            if (!elem.IsVoid) // not </> -> parent f ll other elems
            {
                stack.Push(elem);
            }
        }

            private void ParseAttributes(string html, ref int i, NodeHtml elem)
            {
                HelperFuncs.SkipWhitespace(html, ref i);
                if (html[i] == '>' || html[i] == '/') return; // izlizame ot taga

                string attrName = HelperFuncs.ReadAttributeName(html, ref i);// 
                HelperFuncs.SkipWhitespace(html, ref i);

                if (html[i] != '=') //
                    throw new Exception($"Invalid attribute syntax near: {attrName}");

                i++; 
                HelperFuncs.SkipWhitespace(html, ref i);

                string attrValue = HelperFuncs.ReadAttributeValue(html, ref i);
                elem.SetAttribute(attrName, attrValue);
            }

            private void HandleTextNode(string html, ref int i, MyStack<NodeHtml> stack)
            {
                string text = HelperFuncs.ReadText(html, ref i);

                bool hasContent = false;
                for (int j = 0; j < text.Length; j++)  
                {
                    if (!HelperFuncs.IsWhitespaceChar(text[j])) 
                    {
                        hasContent = true;
                        break;
                    }
                }

                if (text.Length > 0 && hasContent) 
                {
                    NodeHtml textNode = new NodeHtml
                    {
                        Type = NodeHtml.NodeType.Text,
                        IsText = true,
                        Text = text,
                        Parent = stack.Peek()
                    };

                    stack.Peek().Children.AddFirst(textNode); 
                }
            }
        }
    }


