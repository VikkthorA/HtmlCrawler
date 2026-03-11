using HtmlCrawler;

string html = @"<!DOCTYPE html>
<html>
<head>
  <title>Test Page</title>
</head>
<body>
  <p id='p1'>Paragraph 1</p>
  <p id='p2'>Paragraph 2</p>
  <p id='p3'>Paragraph 3</p>

  <div id='container'>
    <div><b>Text1</b></div>
    <div><b>Text2</b></div>
    <div><b>Text3</b></div>
  </div>

  <table id='table1'>
    <tr><td>Cell 1.1</td><td>Cell 1.2</td></tr>
    <tr><td><img src=img1.png alt=Image1 /></td><td><a href=#link>Link</a></td></tr>
  </table>

  <table id='table2'>
    <tr><td>Cell 2.1</td><td>Cell 2.2</td></tr>
    <tr><td>Cell 2.3</td><td>Cell 2.4</td></tr>
  </table>
</body>
</html>";

DomBuilder builder = new DomBuilder();
NodeHtml root = builder.Parse(html);

DomSearcher searcher = new DomSearcher();
NodeChanger changer = new NodeChanger();
SetCommandHandler setHandler = new SetCommandHandler();
CopyCommandHandler copyHandler = new CopyCommandHandler();
CopyManager copyManager = new CopyManager();

Console.WriteLine("DOM loaded. Type commands (// -> TO Print, SET, EXIT)");
Console.WriteLine(
@"Commands:

  PRINT via typing path starting with ""//""
    //                      -> whole HTML document
    //html/body/p           -> all <p> under body
    //html/body/p[2]        -> second <p> under body
    //html/body/div/*       -> all children of <div> under body
    //html/body/p[@id='p3'] -> <p> with id='p3'

  SET <path> <value>
    SET //html/body/p AAA   -> all <p> become AAA
    SET //html/body/div/div <b>Text4</b>

    COPY <path> < value>
       COPY //html/body/div/div //html/body/table[@id='table2']/tr[2]/td
       COPY //html/body/p[1] //html/body/table[1]/tr[1]/td

");

while (true)
{
    Console.Write("> ");
    string cmd = Console.ReadLine();
    if (cmd == null) break;

    string trimmed = cmd.Trim();

    if (trimmed.ToUpper() == "EXIT")
        break;

    if (trimmed.ToUpper().StartsWith("SET "))
    {
        setHandler.HandleSet(trimmed, root, searcher, changer);
        continue;
    }

    if (trimmed.StartsWith("//"))
    {
        var nodes = searcher.FindByPath(root, trimmed);
        for (int i = 0; i < nodes.Count; i++)
            PrintTree(nodes.Get(i), 0);
        continue;
    }
    if (trimmed.ToUpper().StartsWith("COPY "))
    {
        copyHandler.HandleCopy(cmd, root, searcher, copyManager);
        continue;
    }


    Console.WriteLine("Unknown command");
}

static void PrintTree(NodeHtml node, int indent)
{
    for (int i = 0; i < indent; i++)
        Console.Write("  ");

    if (node.IsText)
    {
        Console.WriteLine("#text: " + node.Text);
    }
    else
    {
        Console.Write("<" + node.Name);
        node.Attributes.ForEach((k, v) =>
        {
            Console.Write(" " + k + "=\"" + v + "\"");
        });

        Console.WriteLine(">");

        node.Children.ForEach(child =>
        {
            PrintTree(child, indent + 1);
        });

        for (int i = 0; i < indent; i++)
            Console.Write("  ");
        Console.WriteLine("</" + node.Name + ">");
    }
}
