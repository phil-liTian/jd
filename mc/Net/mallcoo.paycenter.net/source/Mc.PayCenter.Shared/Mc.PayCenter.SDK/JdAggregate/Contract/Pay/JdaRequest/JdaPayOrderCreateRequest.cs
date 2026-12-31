using Mc.PayCenter.Util.Net;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.JdAggregate.JdaRequest
{
    /// <summary>
    /// 统一下单接口入参
    /// </summary>
    public class JdaPayOrderCreateRequest : JdaBaseRequest
    {

        /// <summary>
        /// 店铺编号
        /// </summary>
        public string shopNum { get; set; }

        ///// <summary>
        ///// 机具号
        ///// </summary>
        //public string machineNum { get; set; }

        /// <summary>
        /// 用户openID
        /// </summary>
        public string authId { get; set; }

        /// <summary>
        /// 终端号
        /// </summary>
        public deviceInfo deviceInfo { get; set; }

        /// <summary>
        /// 支付方式
        /// </summary>
        public string bankType { get; set; }

        /// <summary>
        /// 支付产品
        /// </summary>
        public string bankProduct { get; set; }

        /// <summary>
        /// 商户订单号
        /// </summary>
        public string requestNum { get; set; }

        /// <summary>
        /// 金额
        /// </summary>
        public string amount { get; set; }

        /// <summary>
        /// 回调地址
        /// </summary>
        public string callbackUrl { get; set; }

        /// <summary>
        /// 完成页面地址
        /// </summary>
        public string finishPageUrl { get; set; }



        /// <summary>
        /// 交易类型
        /// </summary>
        public string subOrderType { get; set; }

        ///// <summary>
        ///// 分账规则串
        ///// </summary>
        //public string ledgerRule { get; set; }

        ///// <summary>
        ///// 扩展字段
        ///// </summary>
        //public string extraInfo { get; set; }

        ///// <summary>
        ///// 订单优惠标记
        ///// </summary>
        //public string goodsTag { get; set; }

        /// <summary>
        /// /交易时间
        /// </summary>
        public string tradeTime { get; set; }

        /// <summary>
        /// 交易过期时间
        /// </summary>
        public string expireTime { get; set; }

        /// <summary>
        /// 商户备注
        /// </summary>
        public string remark { get; set; }

        /// <summary>
        /// 商户IP
        /// </summary>
        public string ip { get; set; }

        ///// <summary>
        ///// 商品信息/订单详情信息
        ///// </summary>
        //public string goodsInfo { get; set; }

        /// <summary>
        /// 白条分期信息
        /// </summary>
        public ExtendParams extendParams { get; set; }
    }

    public class deviceInfo
    {
        public string type { get; set; }


    }

    /// <summary>
    /// 业务扩展参数
    /// </summary>
    public class ExtendParams
    {
        /// <summary>
        /// 交易名称
        /// </summary>
        public string tradeName { get; set; }

        ///// <summary>
        ///// 交易描述
        ///// </summary>
        //public string tradeDesc { get; set; }

        /// <summary>
        /// 商品类型，0实物 1虚拟
        /// </summary>
        public string goodsType { get; set; }

        ///// <summary>
        ///// 用户账号
        ///// </summary>
        //public string merchantUserId { get; set; }

        /// <summary>
        /// 支付来源
        /// </summary>
        public string tradeSource { get; set; }

        /// <summary>
        /// 支付场景,01 线上 02线下
        /// </summary>
        public string tradeScene { get; set; }

        /// <summary>
        /// 请求端 白条分期必传 H5/PC
        /// </summary>
        public string reqPlat { get; set; }

        ///// <summary>
        ///// 收银台语言
        ///// </summary>
        //public string cashierLanguage { get; set; }

        /// <summary>
        /// 商品数量
        /// </summary>
        public string orderGoodsNum { get; set; }

        /// <summary>
        /// 锁定分期
        /// </summary>
        public string lockPlan { get; set; }

        ///// <summary>
        ///// 分账
        ///// </summary>
        //public string split { get; set; }

        /// <summary>
        /// 商户贴息
        /// </summary>
        public string merchantFee { get; set; }

        /// <summary>
        /// 风控信息
        /// </summary>
        public RiskInfo riskInfo { get; set; }
    }

    /// <summary>
    /// 风控信息
    /// </summary>
    public class RiskInfo
    {
        /// <summary>
        /// 服务商ID
        /// </summary>
        public string agentNo { get; set; }

        /// <summary>
        /// 服务商名称
        /// </summary>
        public string agentName { get; set; }

        /// <summary>
        /// 行业编码
        /// </summary>
        public string industryNo { get; set; }

        /// <summary>
        /// 行业名称
        /// </summary>
        public string industryName { get; set; }

        /// <summary>
        /// 门店ID
        /// </summary>
        public string shopId { get; set; }

        /// <summary>
        /// 名店名称
        /// </summary>
        public string shopName { get; set; }

        /// <summary>
        /// 门店所在城市的省份名称
        /// </summary>
        public string shopProvince { get; set; }

        /// <summary>
        /// 门店所在城市名称
        /// </summary>
        public string shopCity { get; set; }

        /// <summary>
        /// 门店所在区县名称
        /// </summary>
        public string shopCountry { get; set; }

        /// <summary>
        /// 门店地址
        /// </summary>
        public string shopAddress { get; set; }

        /// <summary>
        /// 项目名称
        /// </summary>
        public string subject { get; set; }

        /// <summary>
        /// 下单设备Ip
        /// </summary>
        public string orderIp { get; set; }

        /// <summary>
        /// 下单经度
        /// </summary>
        public string orderLongitude { get; set; }

        /// <summary>
        /// 下单维度
        /// </summary>
        public string orderLatitude { get; set; }

        /// <summary>
        /// 下单设备唯一标识
        /// </summary>
        public string orderEid { get; set; }
    }


    /// <summary>
    /// 收货信息
    /// </summary>
    public class ReceiverInfo
    {
        /// <summary>
        /// 收货人姓名
        /// </summary>
        public string name { get; set; }

        /// <summary>
        /// 收货地址
        /// </summary>
        public string address { get; set; }

        /// <summary>
        /// 商户收货手机号
        /// </summary>
        public string mobile { get; set; }

        /// <summary>
        /// 收货人座机
        /// </summary>
        public string phone { get; set; }

        /// <summary>
        /// 电子邮箱
        /// </summary>
        public string email { get; set; }

        /// <summary>
        /// 省份ID
        /// </summary>
        public string province { get; set; }

        /// <summary>
        /// 城市ID
        /// </summary>
        public string city { get; set; }

        /// <summary>
        /// 区县ID
        /// </summary>
        public string country { get; set; }
    }

}
