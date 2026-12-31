using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Template
{
    public class Facade
    {
        private static ConcurrentDictionary<string, IHtmlParse> operators = new ConcurrentDictionary<string, IHtmlParse>();

        public static void Load()
        {
            if (operators == null || operators.Count == 0)
            {
                var path = Path.Combine(AppDomain.CurrentDomain.SetupInformation.ApplicationBase, "bin");
                DirectoryInfo folder = new DirectoryInfo(path);
                var files = folder.GetFiles().Where(r => r.Name.EndsWith("TemplateParse.dll")).ToList();
                foreach (FileInfo file in files)
                {
                    var assemblies = Assembly.LoadFile(file.FullName).GetTypes()
                                            .Where(t => t.GetInterfaces().Contains(typeof(IHtmlParse))).ToArray();
                    foreach (var assemblie in assemblies)
                    {
                        var i = (IHtmlParse)Activator.CreateInstance(assemblie);
                        if (!operators.ContainsKey(i.Name))
                        {
                            operators.TryAdd(i.Name, i);
                        }
                    }
                }
            }
        }

        public static IHtmlParse GetOperatorByHtml(string html)
        {
            var name = "";
            var doc = new HtmlAgilityPack.HtmlDocument();
            doc.LoadHtml(html);
            //name = doc.ToNodeByAttr("div", "templatename").GetAttributeValue("templatename", "");
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new Exception("模板异常,请添加唯一解析标识templateName");
            }

            doc.LoadHtml(html);

            // Find the node with the specific attribute
            var node = doc.DocumentNode.SelectSingleNode("//div[@templatename]");

            if (node != null)
            {
                name = node.GetAttributeValue("templatename", "");
            }

            if (string.IsNullOrWhiteSpace(name))
            {
                throw new Exception("模板异常,请添加唯一解析标识templateName");
            }

            Load();
            IHtmlParse value;
            if (operators.TryGetValue(name, out value))
            {
                return value;
            }
            else
            {
                return null;
            }
        }

        public static IHtmlParse GetOperatorByName(string name)
        {
            Load();
            IHtmlParse value;
            if (operators.TryGetValue(name, out value))
            {
                return value;
            }
            else
            {
                return null;
            }
        }
    }
}
