using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace ShoppingMall.Inventory.Helper
{
    public static class XMLSerializer
    {
        #region DeSerialize

        public static T DeSerialize<T>(this string xml) where T : class
        {
            return DeSerialize(xml, typeof(T), Encoding.UTF8) as T;
        }

        public static object DeSerialize(string xml, Type type)
        {
            return DeSerialize(xml, type, Encoding.UTF8);
        }

        public static object DeSerialize(string xml, Type type, Encoding encode)
        {
            return DeSerialize(xml, type, encode, false);
        }

        public static object DeSerialize(string xml, Type type, Encoding encode, bool needException)
        {
            try
            {
                XmlSerializer serializer = new XmlSerializer(type);
                MemoryStream stream = new MemoryStream(encode.GetBytes(xml));
                object obj2 = serializer.Deserialize(stream);
                stream.Close();
                stream.Dispose();
                return obj2;
            }
            catch (Exception exception)
            {
                if (needException)
                {
                    throw exception;
                }
                return null;
            }
        }
        #endregion


        #region Serialize
        public static string Serialize(this object ob)
        {
            string ret = Serialize(ob, ob.GetType(), Encoding.UTF8);
            return ret;
        }

        public static string Serialize(object ob, Type type)
        {
            string ret = Serialize(ob, type, Encoding.UTF8);
            return ret;
        }

        public static string Serialize(object ob, Type type, Encoding encode)
        {
            try
            {
                XmlSerializer serializer = new XmlSerializer(type);
                MemoryStream stream = new MemoryStream();
                XmlSerializerNamespaces namespaces = new XmlSerializerNamespaces();
                namespaces.Add(string.Empty, string.Empty);
                serializer.Serialize(stream, ob, namespaces);
                string str2 = encode.GetString(stream.GetBuffer());
                stream.Close();
                stream.Dispose();
                return str2.TrimEnd(new char[1]);
            }
            catch (Exception)
            {
                return "";
            }
        }
        #endregion
    }
}
