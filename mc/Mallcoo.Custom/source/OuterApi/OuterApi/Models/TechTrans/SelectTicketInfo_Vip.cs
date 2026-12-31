using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace OuterApi.Models.TechTrans
{
    /// <summary>
    /// 查询会员拥有的电子券信息
    /// </summary>
    public class SelectTicketInfoVipRequest
    {
        /// <summary>
        /// 会员号
        /// </summary>
        public string VipCode { get; set; }
        /// <summary>
        /// 商场号
        /// </summary>
        public string MallId { get; set; }
        /// <summary>
        /// 是否包含过期的电子券
        /// </summary>
        public bool IsContainExpired { get; set; }
    }
    public class SelectTicketInfoVipResponseItem
    {
        /// <summary>
        /// 电子券ID
        /// </summary>
        public string TicketId { get; set; }
        /// <summary>
        /// 电子券描述
        /// </summary>
        public string TicketDesci { get; set; }
        /// <summary>
        /// 兑换码
        /// </summary>
        public string SerialId { get; set; }
        /// <summary>
        /// 电子券种类（0：现金券  1：折扣券  3：核销券  4：时效券）
        /// </summary>
        public string TicketType { get; set; }
        /// <summary>
        /// 最小能抵多少金额
        /// </summary>
        public decimal MinAmt { get; set; }
        /// <summary>
        /// 增加多少钱能用这张券
        /// </summary>
        public decimal IncreaseAmt { get; set; }
        /// <summary>
        /// 最多能抵多少金额
        /// </summary>
        public decimal MaxAmt { get; set; }
        /// <summary>
        /// 折扣比例
        /// </summary>
        public decimal Discount { get; set; }
        /// <summary>
        /// 生效日期
        /// </summary>
        public string EffectDate { get; set; }
        /// <summary>
        /// 过期日期
        /// </summary>
        public string ExpiryDate { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        public string Remark { get; set; }
    }
}