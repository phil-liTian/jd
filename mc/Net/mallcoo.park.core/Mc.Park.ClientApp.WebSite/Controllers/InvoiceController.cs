using Mc.Park.ClientApp.WebSite.Filters;
using Mc.Park.ClientApp.WebSite.Util;
using Microsoft.AspNetCore.Mvc;
using System.Web;

namespace Mc.Park.ClientApp.WebSite.Controllers
{
    public class InvoiceController : BaseController
    {

        public async Task<ActionResult> ApplyInvoice()
        {
            ViewBag.UID = await GetUID();
            ViewBag.IsParkInvoice = 0;
            var IsParkInvoice = await Client.APIClient.GetInstance.GetInvoiceSetAsync(new Service.ContractModel.GetInvoiceSetRequest() { MallID = MallID });
            if (IsParkInvoice.Code == 1)
            {
                ViewBag.IsParkInvoice = IsParkInvoice.Data.IsParkInvoice;
            }
            return View();
        }

        #region 2.0发票

        /// <summary>
        /// 申领页面
        /// </summary>
        /// <returns></returns>
        [IsLogin(Order = 2)]
        [WXOCheck(Order = 1)]
        public async Task<ActionResult> Apply()
        {
            long uidItem = await GetUID();

            ViewBag.UID = uidItem;
            return View();
        }

        /// <summary>
        /// 记录页面
        /// </summary>
        /// <returns></returns>
        [IsLogin(Order = 2)]
        [WXOCheck(Order = 1)]
        public async Task<ActionResult> List()
        {
            long uidItem = await GetUID();
            if (uidItem == 0)
            {
                string LoginUrl = string.Empty;
                if ((MallID == 10070 || MallID == 10570 || MallID == 10571) && WebConfig.SiteDomain_Park_WebSite.IndexOf("m-t") < 0)
                {
                    LoginUrl = $"{WebConfig.SiteDomain_Park_WebSite}{MallID}/data/index?act={HttpUtility.UrlEncode(WebConfig.SiteDomain_Park_WebSite + Request.GetRawUrl())}";
                }
                if (!string.IsNullOrWhiteSpace(LoginUrl))
                {
                    Response.Redirect(LoginUrl);
                    return View();
                }
            }

            ViewBag.UID = uidItem;
            return View();
        }

        /// <summary>
        /// 详情页面
        /// </summary>
        /// <returns></returns>
        public ActionResult Details()
        {
            return View();
        }

        #endregion

        #region 大宁音乐广场 定制开票 参数加密
        /// <summary>
        /// 
        /// </summary>
        /// <param name="url">url地址</param>
        /// <param name="bm">url编码</param>
        /// <param name="t">税号</param>
        /// <param name="bpc">开票点</param>
        /// <param name="s">3des加密秘钥</param>
        /// <param name="cc">商品编码</param>
        /// <param name="m">金额</param>
        /// <param name="p">车牌</param>
        /// <param name="oid">订单id</param>
        /// <param name="et">入场时间</param>
        /// <returns></returns>
        [HttpGet]
        public ActionResult GetKPUrl(string url, string bm, string t, string bpc, string s, string cc, string m, string p, string oid, string et)
        {
            if (string.IsNullOrEmpty(m) || string.IsNullOrEmpty(p) || string.IsNullOrEmpty(oid))
                return JsonResult(new { m = 1, d = "#" });
            string urlbm = bm;
            string tax = t;
            string billingPointCode = bpc;
            TimeSpan ts = DateTime.UtcNow - new DateTime(1970, 1, 1, 0, 0, 0, 0, 0);
            string time = Convert.ToInt64(ts.TotalMilliseconds).ToString() + "0000";  //开票点
            string desSecret = s; //3des
            string now = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

            string orderID = oid.PadRight(20,'0');
            string CommodityCode = cc;//商品编码
            string money = Math.Round(double.Parse(m) / 100.0, 2).ToString();//金额
            string licensePlate = string.Format("【{0} 进场时间：{1}】", p, et);//车牌
            //string mw = tax + ";" + billingPointCode + ";" + billingPointCode + time + ";" + billingPointCode + time + ";" + now + ";" + CommodityCode + "," + "1" + "," + money + ";" + licensePlate;
            string mw = tax + ";" + billingPointCode + ";" + orderID + ";" + billingPointCode + time + ";" + now + ";" + CommodityCode + "," + "1" + "," + money + ";" + licensePlate;
            string mwEncrypt = Encrypt3DES(mw, desSecret);
            string urlAddr = url + "?bm=" + urlbm + "&mw=" + mwEncrypt;
            return JsonResult(new { m = 1, d = urlAddr,mw = mw });
        }

        public string Encrypt3DES(string a_strString, string a_strKey)
        {
            System.Security.Cryptography.TripleDESCryptoServiceProvider DES = new System.Security.Cryptography.TripleDESCryptoServiceProvider();
            DES.Key = System.Text.ASCIIEncoding.UTF8.GetBytes(a_strKey);
            DES.Mode = System.Security.Cryptography.CipherMode.ECB;
            System.Security.Cryptography.ICryptoTransform DESEncrypt = DES.CreateEncryptor();
            byte[] Buffer = System.Text.ASCIIEncoding.UTF8.GetBytes(a_strString);

            return Convert.ToBase64String(DESEncrypt.TransformFinalBlock(Buffer, 0, Buffer.Length));
        }

        #endregion
    }
}