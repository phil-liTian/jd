using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using Microsoft.AspNetCore.Mvc;

namespace Mc.Park.ClientApp.WebSite.Controllers
{
    public class ErrorController : BaseController
    {
        /// <summary>
        /// 错误页
        /// </summary>
        /// <returns></returns>
        public ActionResult Error(string msg)
        {
            ViewBag.msg = msg;
            return View();
        }


        /// <summary>
        /// 系统错误默认跳转页
        /// </summary>
        /// <returns></returns>
        [Mobile.WebSite.Util.Filters.GlobalConfig(ignoreMallID: true)]
        public async Task<ActionResult> Index()
        {
            //停车场列表
            var parkList = await Client.APIClient.GetInstance.GetParkListAsync(new Service.ContractModel.GetParkListRequest() { MallID = MallID });
            if (parkList.Code == 1 && parkList != null && parkList.Data.Count > 0)
            {
                ViewBag.Tel = parkList.Data[0].Tel;
            }
            return View();
        }

        #region

        [HttpPost]
        public async Task<ActionResult> GetWxConfig(Config config = null)
        {
            //var response = await Mc.Park.Client.APIClient.GetInstance.GetWxPayAccountAsync(new Mc.Park.Service.ContractModel.GetWxPayAccountRequest() { MallID = config.MallID });
            //if (response.Code != 1 || response.Data == null)
            //{
            //    return Json(new { success = false });
            //}
            //var account = response.Data;
            string tempurl = config.SigUrl;
            string appid = "wxf28e33b1196159e1";// account.AppId;wx6b9803871158b67b
            string appsecret = "22a433624fc498f4e9179fe2e6ca4977";// account.AppSecret;
            DateTime BaseTime = new DateTime(1970, 1, 1);//Unix起始时间
            long timestamp = (DateTime.Now.Ticks - BaseTime.Ticks) / 10000000 - 8 * 60 * 60;
            string nonceStr = "1OpUGAx67YMgOSjj";
            string jsapi_ticket = Util.AccessToken.GetJsAPITicket(appid, appsecret);
            string signstring = $"jsapi_ticket={jsapi_ticket}&noncestr={nonceStr}&timestamp={timestamp}&url={tempurl}";
            string signature = Encrypt(signstring, "SHA-1");
            return Json(new { success = true, appid = appid, timestamp = timestamp, noncestr = nonceStr, signature = signature });
        }

        public class Config
        {
            public long MallID { get; set; }
            public string SigUrl { get; set; }
        }

        public static String Encrypt(String strSrc, String encName)
        {
            String strDes = null;
            byte[] bt = new byte[0];
            try
            {
                bt = System.Text.Encoding.UTF8.GetBytes(strSrc);
            }
            catch (Exception)
            {
                return null;
            }
            try
            {
                if (string.IsNullOrEmpty(encName))
                {
                    encName = "SHA-256";
                }
                byte[] tmpByte;
                switch (encName)
                {
                    case "SHA-1":
                        SHA1 sha1 = new SHA1CryptoServiceProvider();
                        tmpByte = sha1.ComputeHash(bt);
                        sha1.Clear();
                        break;
                    case "MD5":
                        MD5 md5 = new MD5CryptoServiceProvider();
                        tmpByte = md5.ComputeHash(bt);
                        md5.Clear();
                        break;
                    case "SHA-256":
                    default:
                        SHA256 sha256 = new SHA256Managed();
                        tmpByte = sha256.ComputeHash(bt);
                        sha256.Clear();
                        break;
                }
                strDes = bytes2Hex(tmpByte); // to HexString
            }
            catch (Exception)
            {
                return null;
            }
            return strDes;
        }

        public static String bytes2Hex(byte[] bts)
        {
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < bts.Length; i++)
            {
                sb.Append(bts[i].ToString("x").PadLeft(2, '0'));
            }
            return sb.ToString();
        }

        #endregion
    }
}