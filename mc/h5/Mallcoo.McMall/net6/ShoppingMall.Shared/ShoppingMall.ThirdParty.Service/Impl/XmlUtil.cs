using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Serialization;

namespace ShoppingMall.ThirdParty.Service.Impl
{
    /// <summary>
    /// xml帮助类
    /// </summary>
    public static class XmlUtil
    {
        /// <summary>
        /// 将入参对象转换为xml格式字符串
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static string GetXmlStr<TRequest>(TRequest request) where TRequest : class
        {
            string requestStr = "";
            using (MemoryStream stream = new MemoryStream())
            {
                XmlSerializer xml = new XmlSerializer(request.GetType());
                XmlWriterSettings settings = new XmlWriterSettings();
                settings.Indent = true;
                settings.IndentChars = " ";
                settings.NewLineChars = "\r\n";
                settings.Encoding = Encoding.UTF8;
                settings.OmitXmlDeclaration = true;
                using (XmlWriter xmlWriter = XmlWriter.Create(stream, settings))
                {
                    // 强制指定命名空间，覆盖默认的命名空间
                    XmlSerializerNamespaces namespaces = new XmlSerializerNamespaces();
                    namespaces.Add(string.Empty, string.Empty);
                    xml.Serialize(xmlWriter, request, namespaces);
                    xmlWriter.Close();
                }
                stream.Position = 0;
                StreamReader sr = new StreamReader(stream);
                requestStr = sr.ReadToEnd();
            }

            return requestStr;
        }

        /// <summary>
        /// 将xml格式字符串转换为指定的对象
        /// </summary>
        /// <param name="resStr"></param>
        /// <returns></returns>
        public static TResponse XmlToResponse<TResponse>(string resStr) where TResponse : class
        {
            //反序列化
            using (StringReader sr = new StringReader(resStr))
            {
                XmlSerializer xz = new XmlSerializer(typeof(TResponse));
                return xz.Deserialize((sr)) as TResponse;
            }
        }
    }
}
