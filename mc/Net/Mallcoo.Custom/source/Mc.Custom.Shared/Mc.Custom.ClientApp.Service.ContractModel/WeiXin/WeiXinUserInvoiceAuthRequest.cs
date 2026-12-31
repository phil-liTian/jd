using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.WeiXin
{
    public class WeiXinUserInvoiceAuthRequest : RequestModel
    {
        /// <summary>
        /// mallid
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 开发者微信号
        /// </summary>
        public string ToUserName { get; set; }
        /// <summary>
        /// 发送方帐号（一个OpenID）
        /// </summary>
        public string FromUserName { get; set; }

        /// <summary>
        /// 消息创建时间
        /// </summary>
        public string CreateTime { get; set; }

        /// <summary>
        /// 消息类型，event
        /// </summary>
        public int MsgType { get; set; }

        /// <summary>
        /// 事件类型，user_authorize_invoice
        /// </summary>
        public string Event { get; set; }

        /// <summary>
        /// 授权失败的订单号，与成功订单号两者必显示其一
        /// </summary>
        public string FailOrderId { get; set; }
        
        /// <summary>
        /// 授权成功的订单号，与失败订单号两者必显示其一
        /// </summary>
        public string SuccOrderId { get; set; }

        /// <summary>
        /// 获取授权页链接的AppId
        /// </summary>
        public string AuthorizeAppId { get; set; }

        /// <summary>
        /// 授权来源，web：公众号开票，app：app开票，wxa：小程序开票，wap：h5开票
        /// </summary>
        public string Source { get; set; }
    }
}
