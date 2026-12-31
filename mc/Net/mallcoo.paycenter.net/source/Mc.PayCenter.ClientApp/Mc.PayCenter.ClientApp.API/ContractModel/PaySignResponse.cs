using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.ClientApp.API.ContractModel
{
    /// <summary>
    /// 支付签名响应
    /// </summary>
    public class PaySignResponse : ResponseModel<PaySignResponseModel> { }

    public class PaySignResponseModel
    {
        #region 支付宝App返回值
        /// <summary>
        /// 签名
        /// </summary>
        public string sn { get; set; }
        /// <summary>
        /// 订单号
        /// </summary>
        public long oid { get; set; }

        public string no { get; set; }
        /// <summary>
        /// 时间
        /// </summary>
        public string ct { get; set; }
        #endregion
        #region 微信开放平台返回值
        /// <summary>
        /// appid
        /// </summary>
        public string appId { get; set; }

        /// <summary>
        /// appkey
        /// </summary>
        public string appKey { get; set; }

        /// <summary>
        /// partnerid
        /// </summary>
        public string partnerId { get; set; }

        /// <summary>
        /// 预支付订单号
        /// </summary>
        public string prepayId { get; set; }

        /// <summary>
        /// noncestr
        /// </summary>
        public string nonceStr { get; set; }

        /// <summary>
        /// 时间戳
        /// </summary>
        public string timeStamp { get; set; }

        /// <summary>
        /// package md5摘要
        /// </summary>
        public string packageValue { get; set; }

        /// <summary>
        /// 签名
        /// </summary>
        public string sign { get; set; }
        /// <summary>
        /// 签名类型
        /// </summary>
        public string signType { get; set; }
        #endregion

        #region 四方支付

        /// <summary>
        /// 跳转地址
        /// </summary>
        public string JdaPayUrl { get; set; }

        #endregion
        /// <summary>
        /// 跳转链接
        /// </summary>
        public string OrderResultUrl { get; set; }

        public string PayRedirectUrl { get; set; }

        public int ExecuteType { get; set; }
        /// <summary>
        /// 支付单流水号
        /// </summary>
        public string PayOrderFlowId { get; set; }
    }
}
