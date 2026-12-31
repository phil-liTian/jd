using System;

namespace Mc.Custom.ClientApp.Service.ContractModel.ZhongDaGuoJi
{
    /// <summary>
    /// 中大国际券请求
    /// </summary>
    public class ZhongDaGuoJiCouponRequest : UserinfoRequest
    {

        /// <summary>
        /// 
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 会员卡号
        /// </summary>
        public string CardNo { get; set; }
        /// <summary>
        /// 外部编号
        /// </summary>
        public string RefID { get; set; }
        /// <summary>
        /// 页码
        /// </summary>
        public int PageIndex { get; set; }
        /// <summary>
        /// 每页条数
        /// </summary>
        public int PageSize { get; set; }
        /// <summary>
        /// 券类型
        /// </summary>
        public string CouponType { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string Point { get; set; }
        /// <summary>
        /// 搜索key
        /// </summary>
        /// <returns></returns>
        public override string GetSearchKey()
        {
            return MallID + " " + CardNo + " " + RefID;
        }
    }

    /// <summary>
    /// 券列表
    /// </summary>
    public class ZhongDaGuoJiCouponModel
    {
        public string CouponType { get; set; }
        public string CouponTypeName { get; set; }
        public string Balance { get; set; }
        public DateTime? ValidDateTime { get; set; }
        public string Detail { get; set; }
    }

    /// <summary>
    /// 
    /// </summary>
    public class CouponExchangeRuleModel
    {
        /// <summary>
        /// 兑换规则
        /// </summary>
        public string ExchangeRule { get; set; }
        /// <summary>
        /// 单次兑换积分上限
        /// </summary>
        public double ExchangeUpperLimit { get; set; }
    }
}
