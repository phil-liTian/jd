using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ShoppingMall.Mobile.WebSite.Controllers
{
    /// <summary>
    /// 微信支付
    /// </summary>
    public class PayController : BaseController
    {
        public ActionResult WXPay(long oid, Mallcoo.Lib.Enum.PayType pt = Mallcoo.Lib.Enum.PayType.MpPay)
        {
            string openid = string.Empty;
            //var mp = MpPayBLL.GetMpPayConfig(MallID, PayTarget.MMall);
            //openid = GetMpOpenIDAttribute.GetOpenID(mp.entity, mp.entity2, false);
            openid = "oGSKHuKlcoF2sgT8HbmTPt95QmVw";
            //var ut = this.UserToken();
            ViewBag.uid = 477158;//ut.Key.Value;
            ViewBag.OpenID = openid;
            ViewBag.oid = oid;
            ViewBag.pt = pt;
            return View();
        }
    }
}