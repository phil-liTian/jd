using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using System.Web.Mvc;

namespace Mc.Custom.ClientApp.WebSite.Controllers
{
    public class InvoiceOverController : Controller
    {
        // GET: InvoiceOver
        public ActionResult Invoice()
        {
            try
            {
                string environment = WebConfig.EnvironmentType;
                environment = "2";
                string key = _dicKey[environment], taxpayer = _dicTaxpayer[environment];
                string uaturl = _invoiceUrl[environment], id = _dicID[environment];
                string shopcode = "0000", ordernumber = Request.QueryString["ordernumber"], amount = Request.QueryString["amount"], tickettime = Request.QueryString["tickettime"];
                string order = ordernumber;
                if (!string.IsNullOrEmpty(ordernumber) && ordernumber.Length > 20)
                {
                    order = ordernumber.Substring(ordernumber.Length - 20, 20);
                }
                string qrcode = Encrypt((shopcode + "," + order + "," + amount + "," + tickettime + "," + taxpayer), key);
                string url = string.Format(uaturl, HttpUtility.UrlEncode(qrcode), id);
                return Redirect(url);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        /// <summary>
        /// Key
        /// </summary>
        private static Dictionary<string, string> _dicKey = new Dictionary<string, string>()
        {
            { "0","PX9izCWM"},
            { "2","GwZW9dAh"}
        };
        /// <summary>
        /// 税号
        /// </summary>
        private static Dictionary<string, string> _dicTaxpayer = new Dictionary<string, string>()
        {
            { "0","110109500321655"},
            { "2","91440300058978028C"}
        };
        /// <summary>
        /// ID
        /// </summary>
        private static Dictionary<string, string> _dicID = new Dictionary<string, string>()
        {
            { "0","05qx"},
            { "2","1dGo"}
        };
        /// <summary>
        /// 请求地址
        /// </summary>
        private static Dictionary<string, string> _invoiceUrl = new Dictionary<string, string>()
        {
            { "0","http://testwx.fapiao.com/fpt-wechat/wxscan/wxkp.do?t=v3&r={0}&id={1}"},
            { "2","https://www.fapiao.com/fpt-wechat/wxscan/wxkp.do?t=v3&r={0}&id={1}"}
        };
        public static string Encrypt(string pToEncrypt, string sKey)
        {
            using (DESCryptoServiceProvider des =
            new DESCryptoServiceProvider())
            {

                byte[] inputByteArray = Encoding.UTF8.GetBytes(pToEncrypt);

                des.Key = Encoding.UTF8.GetBytes(sKey);
                des.IV = Encoding.UTF8.GetBytes(sKey);
                des.Mode = CipherMode.ECB;
                MemoryStream ms = new MemoryStream();
                using (CryptoStream cs = new CryptoStream(ms,
                des.CreateEncryptor(), CryptoStreamMode.Write))
                {
                    cs.Write(inputByteArray, 0, inputByteArray.Length);
                    cs.FlushFinalBlock();
                    cs.Close();
                }

                string base64 = Convert.ToBase64String(ms.ToArray());
                ms.Close();
                return base64;
            }
        }
    }

}
