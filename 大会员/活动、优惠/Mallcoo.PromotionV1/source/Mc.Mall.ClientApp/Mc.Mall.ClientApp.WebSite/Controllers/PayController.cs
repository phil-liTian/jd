using Mc.Mall.Enum;
using Mc.Mobile.WebSite.Util;
using Mc.Mobile.WebSite.Util.Filters;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;

namespace Mc.Mall.ClientApp.WebSite.Controllers
{
    public class PayController : BaseController
    {
        /// GET: Pay
        /// <summary>
        /// 微信网页支付
        /// </summary>
        /// <param name="_mid"></param>
        /// <param name="oid"></param>
        /// <param name="orderNo"></param>
        /// <param name="price"></param>
        /// <param name="api">获取PayToken地址</param>
        /// <param name="murl">成功回调地址</param>
        /// <param name="pt"></param>
        /// <param name="ptr"></param>
        /// <param name="createTime">订单创建时间</param>
        /// <param name="md5Str">签名校验</param>
        /// <returns></returns>
        [CheckLogin]
        public ActionResult WXPay(long _mid, long oid, string orderNo, double price, string api, string murl, Enum.PayType pt = Enum.PayType.MpPay, Enum.PayTarget ptr = Enum.PayTarget.MMall, string md5Str = "", DateTime? createTime = null)
        {
            #region 获取用户支付用的微信公众账号的openID
            ActionResult aResult = null;
            var openID = GetOpenID_WxPay(ptr, ref aResult);
            if (aResult != null)
            {
                return aResult;
            }
            ViewBag.OpenID = openID;
            #endregion

            ViewBag.oid = oid;
            ViewBag.pt = pt;
            ViewBag.OrderNo = orderNo;
            ViewBag.Price = price;
            ViewBag.api = api;
            ViewBag.murl = murl;
            ViewBag.md5Str = md5Str;
            ViewBag.mid = _mid;
            if (createTime.HasValue)
            {
                ViewBag.createTime = createTime;
            }
            else
            {
                ViewBag.createTime = DateTime.Now;
            }
            return View();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="uid">用户ID</param>
        /// <param name="plate">车牌号</param>
        /// <param name="pid">车场ID（此处当作ShopID来取支付配置）</param>
        /// <param name="barcode">小票</param>
        /// <param name="couponId">优惠券</param>
        /// <param name="isUseBonus">是否使用积分</param>
        /// <param name="isUseMallAllowance">是否有商场补贴</param>
        /// <param name="poid">线下券ID</param>
        /// <param name="t2">用户token（测试用）</param>
        /// <param name="openid">openid（测试用）</param>
        /// <param name="chooseBonus">选择的积分</param>
        /// <returns></returns>
        public ActionResult ParkPay(long uid, string plate, long pid, string barcode = "", string couponId = "", bool isUseBonus = false
            , bool isUseMallAllowance = false, long poid = 0, string t2 = "", string openid = "", double chooseBonus = 0
            ,bool isUseVipRights = false)
        {
            if (!string.IsNullOrWhiteSpace(openid))
            {
                ViewBag.OpenID = openid;
            }
            else
            {
                #region 获取用户支付用的微信公众账号的openID
                ActionResult aResult = null;
                //写死为Enum.PayTarget.ParkFee是因为此页面没有传PayTarget，又只有车厂在用
                //车厂不是根据商户来的，所以用pid当作shopid（后台也对应的需要刷数据（配成商户，然后把商户ID刷成pid））
                var openID = GetOpenID_WxPay(Enum.PayTarget.ParkFee, ref aResult,pid);
                if (aResult != null)
                {
                    return aResult;
                }
                ViewBag.OpenID = openID;
                #endregion
            }
            ViewBag.MallID = MallID;
            ViewBag.UserID = uid;
            ViewBag.PID = pid;
            ViewBag.PT = PayType.MpPay;
            ViewBag.CPH = plate;
            ViewBag.BarCode = barcode;
            ViewBag.CouponID = couponId;
            ViewBag.IsUseBonus = isUseBonus;
            ViewBag.IsUseMallAllowance = isUseMallAllowance;
            ViewBag.Poid = poid;
            ViewBag.chooseBonus = chooseBonus;
            ViewBag.isUseVipRights = isUseVipRights;
            ViewBag.T2 = !string.IsNullOrWhiteSpace(t2) ? t2 : SiteCommon.GetCookie(SiteCommon.Cookie_TokenName);

            return View();
        }

        /// <summary>
        /// 微信公众平台支付，获取OpenID
        /// </summary>
        /// <param name="ptr">支付对象（车厂|团购 等）</param>
        /// <param name="aResult">需要跳转的页面地址结果（ref传出）</param>
        /// <param name="shopID">商户ID</param>
        /// <returns></returns>
        private string GetOpenID_WxPay(Enum.PayTarget ptr, ref ActionResult aResult,long shopID = 0)
        {
            if (!Request.IsFromWeiXin())//微信
            {
                //LogInfo("不在微信里面，就别支付了");
                return null;
            }
            //LogInfo("当前是从微信中来的");
            /*
             * 因为一个商场可能使用的是一个公众号，但支付用的是另外一个公众号，所以用户openID不能用当前cookie中的openID，
             * 所以此处支付用的用户OpenID单独用以下流程去获取
             * 1. 根据当前支付对象类型和MallID获取对应的AppID
             * 2. 根据AppID获取对应的code
             * 3. 根据code加MallID去获取OpenID
             */
            if (!string.IsNullOrWhiteSpace(Request["code"]))
            {
                //LogInfo(string.Format("code的值是：{0}", Request["code"]));
                var openID = Util.CurrentSiteCommon.WXGetOpenID(Request["code"], ptr,shopID);
                if (string.IsNullOrEmpty(openID))
                {
                    aResult = new RedirectResult(BasicWebConfig.SiteDomain_Home + "error.html?msg=获取支付信息出错(OpenID)");
                    return null;
                }
                else
                {
                    return openID;
                }
            }
            else
            {
                //LogInfo("开始拼接微信授权回调地址");
                //此处回调地址必须与公帐平台内OAuth2.0网页授权的地址相同，否则会失败
                //var redirect_uri = Mobile.WebSite.Util.SiteCommon.ProtocolFormat(BasicWebConfig.SiteDomain_Home).TrimEnd('/') + Request.RawUrl;
                var redirect_uri = SiteCommon.GetAbsoluteUri(Request);
                //LogInfo(string.Format("redirect_uri的值是：{0}", redirect_uri));
                var url = string.Format(Util.CurrentSiteCommon.WeiXinGetCodeOpenIDUrl(ptr,shopID), HttpUtility.UrlEncode(redirect_uri));
                //LogInfo(string.Format("生成的微信授权回调地址是：{0}", url));
                aResult = new RedirectResult(url);
                return null;
            }
        }

        //private void LogInfo(string msg)
        //{
        //    var fileName = string.Format("WxPay_{0}.txt", DateTime.Now.ToString("yyyyMMdd"));
        //    var path = System.AppDomain.CurrentDomain.BaseDirectory + fileName;
        //    msg = string.Format("DateTime：{0}，MallID：{1}，提示信息是：{2} \r\n", DateTime.Now, MallID, msg);
        //    System.IO.File.AppendAllText(path, msg, System.Text.Encoding.UTF8);
        //}
    }
}