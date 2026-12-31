using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.JdAggregate.JdaResult
{
    /// <summary>
    /// 分期试算结果
    /// </summary>
    public class JdaPayCreditFqQueryResult
    {
        /// <summary>
        /// 请求结果 true 成功 false 失败
        /// </summary>
        public bool success { get; set; }

        /// <summary>
        /// 返回信息
        /// </summary>
        public string info { get; set; }

        /// <summary>
        /// 分期信息列表
        /// </summary>
        public List<billsInfo> billsInfo { get; set; }

        /// <summary>
        /// 默认显示营销优惠文案
        /// </summary>
        public string itemInfo { get; set; }

        /// <summary>
        /// 扩展信息
        /// </summary>
        public string extMap { get; set; }

        /// <summary>
        /// 白条优惠券可用数量
        /// </summary>
        public string canUseCount { get; set; }

        /// <summary>
        /// 白条优惠券不可用数量
        /// </summary>
        public string cantUseCount { get; set; }
    }

    /// <summary>
    /// 分期信息
    /// </summary>
    public class billsInfo
    {
        /// <summary>
        /// 期数 3、6、12、24（不包含不分期信息）
        /// </summary>
        public int plan { get; set; }

        /// <summary>
        /// 费率
        /// </summary>
        public string rate { get; set; }

        /// <summary>
        /// 营销信息
        /// </summary>
        public List<marketingInfos> marketingInfos { get; set; }

        /// <summary>
        /// 总手续费
        /// </summary>
        public string fee { get; set; }

        /// <summary>
        /// 每期手续费
        /// </summary>
        public string planFee { get; set; }

        /// <summary>
        /// 首期付款
        /// </summary>
        public string firstPay { get; set; }

        /// <summary>
        /// 非首期付款
        /// </summary>
        public string laterPay { get; set; }

        /// <summary>
        /// 付款总额(总本金+总手续费)
        /// </summary>
        public string total { get; set; }

        /// <summary>
        /// 当前期是否可选（优惠后） 金额小于10元，不允许分期 空默认可选0不可选 1可选
        /// </summary>
        public string isUse { get; set; }

        /// <summary>
        /// 当前期是否可选（优惠前）
        /// </summary>
        public string isUseOrder { get; set; }

    }



    public class marketingInfos
    {
        /// <summary>
        /// 活动号
        /// </summary>
        public string activityCode { get; set; }

        /// <summary>
        /// 优惠券编号
        /// </summary>
        public string couponCode { get; set; }

        /// <summary>
        /// 白条优惠本金
        /// </summary>
        public string discountAmount { get; set; }

        /// <summary>
        /// 优惠类型1：免息；2：本金
        /// </summary>
        public string activityType { get; set; }

        /// <summary>
        /// 提示文案
        /// </summary>
        public string couponInfo { get; set; }

        /// <summary>
        /// 无营销信息时提示文案
        /// </summary>
        public string totalCouponInfo { get; set; }

        /// <summary>
        /// 优惠形式：PER、百分比；DE、固定额度
        /// </summary>
        public string discountType { get; set; }

        /// <summary>
        /// 优惠量（7折、直减金额等） 根据couponType，discountType的不同意义不同
        /// </summary>
        public string discount { get; set; }

        /// <summary>
        /// 该优惠券支持的分期数
        /// </summary>
        public int[] plans { get; set; }

        /// <summary>
        /// MJ:满减 MX:免息 ZJ:直减 支付营销:S:满减 D:折扣减 R:随机减 P:概率减
        /// </summary>
        public string couponType { get; set; }

        /// <summary>
        /// 开始时间
        /// </summary>
        public string startTime { get; set; }

        /// <summary>
        /// 结束时间
        /// </summary>
        public string endTime { get; set; }


    }
}
