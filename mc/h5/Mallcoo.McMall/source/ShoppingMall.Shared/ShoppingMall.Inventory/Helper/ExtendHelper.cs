using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web.Security;
using System.Xml;
using System.Xml.Linq;

namespace ShoppingMall.Inventory.Helper
{
    public static partial class ExtendHelper
    {


        /// <summary>
        /// 获取XML中的指定内容 异常、默认返回空
        /// </summary>
        /// <param name="content"></param>
        /// <param name="path"></param>
        /// <returns></returns>
        public static string GetXmlString(this string content, string path)
        {
            try
            {
                var resultPath = "";
                if (path.Contains("{0}"))
                {
                    var p = path.Replace("{0}", ".*?");
                    var regex = new Regex(p);
                    var match = regex.Match(content);
                    var t = match.Value.Substring(match.Value.IndexOf(">") + 1);
                    resultPath = t.Substring(0, t.IndexOf("<"));
                }
                else
                {
                    var tag = "<" + path + ">";
                    var tag1 = "</" + path + ">";
                    var regex = new Regex(tag + ".*?" + tag1);
                    var match = regex.Match(content);
                    resultPath = match.Value.Replace(tag, "").Replace(tag1, "");
                    if (string.IsNullOrWhiteSpace(resultPath))
                    {
                        regex = new Regex(tag + @"[\w\W]*" + tag1);
                        match = regex.Match(content);
                        resultPath = match.Value.Replace(tag, "").Replace(tag1, "");
                    }
                }
                return resultPath;
            }
            catch (Exception)
            {
                return "";
            }
        }


        /// <summary>
        /// 获取xml节点列表
        /// </summary>
        /// <param name="content"></param>
        /// <param name="xpath"></param>
        /// <returns></returns>
        public static XmlNodeList GetXmlNodes(this string content, string xpath)
        {
            try
            {
                var xmlNode = new XmlDocument();
                xmlNode.LoadXml(content);
                var roots = xmlNode.SelectNodes(xpath);
                return roots;
            }
            catch (Exception)
            {

            }
            return null;
        }


        /// <summary>
        /// 获取XML中的指定内容文本 
        /// 异常、默认返回空
        /// </summary>
        /// <param name="content"></param>
        /// <param name="path"></param>
        /// <returns></returns>
        public static string GetXmlXpathText(this string content, string xpath)
        {
            try
            {
                var xmlNode = new XmlDocument();
                xmlNode.LoadXml(content);
                var root = xmlNode.SelectSingleNode(xpath);
                return root.InnerText;
            }
            catch (Exception)
            {
                return "";
            }
        }

        /// <summary>
        /// 获取XML中的指定内容文本 
        /// 异常、默认返回空
        /// </summary>
        /// <param name="content"></param>
        /// <param name="path"></param>
        /// <returns></returns>
        public static string GetXmlInnerText(this string content)
        {
            try
            {
                var xmlNode = new XmlDocument();
                xmlNode.LoadXml(content);
                return xmlNode.InnerText;
            }
            catch (Exception)
            {
                return "";
            }
        }


        /// <summary>
        /// 获取XML中的指定内容xml
        /// </summary>
        /// <param name="content"></param>
        /// <param name="path"></param>
        /// <returns></returns>
        public static T GetXmlNode<T>(this string content, string path) where T : class
        {
            try
            {
                var xml = GetXmlString(content, path);
                if (!string.IsNullOrWhiteSpace(xml))
                {
                    var t = typeof(T).Name;
                    xml = "<?xml version=\"1.0\"?><" + t + ">" + xml + "</" + t + ">";
                    var entity = xml.DeSerialize<T>();
                    return entity;
                }
            }
            catch (Exception)
            {

            }
            return null;
        }


        public static string ToXml(this string content)
        {
            return "<?xml version=\"1.0\"?>" + content;
        }


        /// <summary>
        /// 获取类似XML的实体对象
        /// </summary>
        /// <param name="content"></param>
        /// <param name="path"></param>
        /// <returns></returns>
        public static T GetXmlPrefixNode<T>(this string xml, string prefix = "") where T : class
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(prefix))
                {
                    xml = "<" + prefix + ">" + xml + "</" + prefix + ">";
                }
                var t = typeof(T).Name;
                xml = "<?xml version=\"1.0\"?><" + t + ">" + xml + "</" + t + ">";
                var entity = xml.DeSerialize<T>();
                return entity;
            }
            catch (Exception)
            {

            }
            return null;
        }


        /// <summary>
        /// 获取XML中的指定内容xml
        /// </summary>
        /// <param name="content"></param>
        /// <param name="path"></param>
        /// <returns></returns>
        public static T GetXmlNodeXpath<T>(this string content, string xpath) where T : class
        {
            try
            {
                var xmlNode = new XmlDocument();
                xmlNode.LoadXml(content);
                var root = xmlNode.SelectSingleNode(xpath);
                var xml = root.InnerXml;
                if (!string.IsNullOrWhiteSpace(xml))
                {
                    var t = typeof(T).Name;
                    xml = "<?xml version=\"1.0\"?><" + t + ">" + xml + "</" + t + ">";
                    return xml.DeSerialize<T>();
                }
            }
            catch (Exception)
            {

            }
            return null;
        }

        /// <summary>
        /// 获取XML中的指定节点
        /// </summary>
        /// <param name="xmlText"></param>
        /// <param name="elementName"></param>
        /// <returns></returns>
        public static string GetXmlElementText(this string xmlText, string elementName)
        {
            try
            {
                XDocument xDoc = XDocument.Parse(xmlText);
                var element = xDoc.Descendants(elementName).FirstOrDefault();
                if (element != null)
                {
                    return element.Value;
                }
            }
            catch { }
            return string.Empty;
        }


        /// <summary>
        /// 把字符串转换为Json对象
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="content"></param>
        /// <returns></returns>
        public static T ToJsonObject<T>(this string content) where T : class
        {
            if (!string.IsNullOrWhiteSpace(content))
            {
                try
                {
                    return Newtonsoft.Json.JsonConvert.DeserializeObject<T>(content);
                }
                catch (Exception)
                {

                }
            }
            return default(T);
        }


        #region AES
        /// <summary>
        /// AES加密
        /// </summary>
        /// <param name="plainText">明文</param>
        /// <param name="key">密钥</param>
        /// <param name="key1">密钥向量</param>
        /// <returns>返回密文</returns>
        public static string AESEncrypt(this string plainText, string key, byte[] key1)
        {
            if (!string.IsNullOrEmpty(plainText))
            {
                //分组加密算法
                SymmetricAlgorithm des = Rijndael.Create();
                byte[] inputByteArray = Encoding.UTF8.GetBytes(plainText);//得到需要加密的字节数组	
                //设置密钥及密钥向量
                des.Key = Encoding.UTF8.GetBytes(key);
                des.IV = key1;
                des.BlockSize = 128;
                des.Padding = PaddingMode.Zeros;
                des.Mode = CipherMode.ECB;
                using (MemoryStream ms = new MemoryStream())
                {
                    using (CryptoStream cs = new CryptoStream(ms, des.CreateEncryptor(), CryptoStreamMode.Write))
                    {
                        cs.Write(inputByteArray, 0, inputByteArray.Length);
                        cs.FlushFinalBlock();
                    }
                    byte[] cipherBytes = ms.ToArray();
                    return Convert.ToBase64String(cipherBytes);
                }
            }
            return "";
        }

        /// <summary>
        /// AES解密
        /// </summary>
        /// <param name="cipherText">密文</param>
        /// <param name="key">密钥</param>
        /// <param name="key1">密钥向量</param>
        /// <returns>返回明文</returns>
        public static string AESDecrypt(this string cipherText, string key, byte[] key1)
        {
            if (!string.IsNullOrEmpty(cipherText))
            {
                byte[] buffer = Convert.FromBase64String(cipherText);

                SymmetricAlgorithm des = Rijndael.Create();
                des.Key = Encoding.UTF8.GetBytes(key);
                des.IV = key1;
                des.BlockSize = 128;
                des.Padding = PaddingMode.Zeros;
                des.Mode = CipherMode.ECB;
                byte[] decryptBytes = new byte[cipherText.Length];
                using (MemoryStream ms = new MemoryStream(buffer))
                {
                    using (CryptoStream cs = new CryptoStream(ms, des.CreateDecryptor(), CryptoStreamMode.Read))
                    {
                        cs.Read(decryptBytes, 0, decryptBytes.Length);
                    }
                    return Encoding.UTF8.GetString(decryptBytes).TrimEnd('\0');
                }
            }
            return "";
        }
        #endregion

        /// <summary>
        /// md5加密
        /// </summary>
        /// <param name="s">需要加密的字符串</param>
        /// <returns></returns>
        public static string ToMd532Upper(this string s)
        {
            string tt = FormsAuthentication.HashPasswordForStoringInConfigFile(s, "MD5");
            if (tt == "" || tt.Length < 30)
            {
                return string.Empty;
            }
            else
            {
                return tt;
            }
        }
    }
}
