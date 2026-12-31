using Mc.Mall.Enum;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json.Linq;
using ShoppingMall.ClientApp.Code;
using ShoppingMall.ClientApp.Service.HostWeb.Filters;
using ShoppingMall.ClientApp.ServiceModel;
using ShoppingMall.Enum;
using ShoppingMall.Web.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Http;

namespace ShoppingMall.ClientApp.Service.HostWeb.Controllers
{
    /// <summary>
    /// 支付
    /// </summary>
    [Route("[controller]/[action]")]
    public class PayController : BaseApiController
    {
        private PayService payService;
        private OrderService orderService;

        public PayController()
        {
            payService = new PayService();
            orderService = new OrderService();
        }

        /// <summary>
        /// 获取支付签名
        /// </summary>
        /// <param name="oid"></param>
        /// <param name="pt"></param>
        /// <param name="curl"></param>
        /// <param name="murl"></param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        [Obsolete]
        public JObject GetPayToken(long oid, Mc.Mall.Enum.PayType pt = Mc.Mall.Enum.PayType.AliPay, string openid = "", int _at = 1,
            Mc.Mall.Enum.DataSource _s = Mc.Mall.Enum.DataSource.Android, string _pm = "", string _pv = "", string _c = "", string _i = "", string _av = "",
            string _mc = "", string curl = null, string murl = null, string resultURL = "",string md5Str = "")
        {
            return payService.GetPayToken(UID, MallID, oid, pt, openid, _at, _s, _pm, _pv, _c, _i, _av, _mc, curl, murl, resultURL, md5Str);
        }

        #region 获取支付方式
        /// <summary>
        /// 获取支付方式
        /// </summary>
        /// <param name="mid">商场id</param>
        /// <param name="sid">商户id</param>
        /// <param name="datasource"></param>
        /// <returns>m|接口访问结果,d|支付方式列表[{pt|支付方式(2:支付宝,5:银联,8:微信公众平台,9:微信开放平台,10:支付宝wap,11:银联控件,99:会员积分),pn|支付方式名称}]</returns>
        [HttpPost]
        [Obsolete]
        public ResponseModel<List<PayTypeSModel>> GetPayType(long sid = 0,DataSource datasource = Mc.Mall.Enum.DataSource.Web)
        {
            return payService.GetPayType(MallID, sid,datasource);
        }
        #endregion
    }
}