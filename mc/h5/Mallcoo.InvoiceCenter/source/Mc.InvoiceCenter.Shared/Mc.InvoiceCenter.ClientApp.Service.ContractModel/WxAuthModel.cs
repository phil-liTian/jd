using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.InvoiceCenter.ClientApp.Service.ContractModel
{
    public class UserWxAuthRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 发票中心订单号
        /// </summary>
        public string InvoiceOrderNo { get; set; }

        /// <summary>
        /// 授权成功回调地址
        /// </summary>
        public string ReturnUrl { get; set; }

        /// <summary>
        /// app：app开票，web：微信h5开票，wxa：小程序开发票，wap：普通网页开票
        /// </summary>
        public string Source { get; set; } = "web";
    }


    #region 微信平台授权相关实体类
    public class WxBaseResponse
    {
        public int errcode { get; set; }
        public string errmsg { get; set; }
    }

    public class S_pappidRes : WxBaseResponse
    {
        public string invoice_url { get; set; }
    }

    public class Wx_AuthRes : WxBaseResponse
    {
        public string auth_url { get; set; }
        public string appid { get; set; }
    }
    #endregion
}
