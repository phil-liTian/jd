using Mc.PayCenter.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.PayCenter.MP.Models
{
    /// <summary>
    /// 查询已完结商户返回参数
    /// </summary>
    public class QueryFinishedMerchantResponse
    {
        /// <summary>
        /// 交易账单获取记录
        /// </summary>
        public List<FinishedMerchantDetailModel> FinishedMerchantList { get; set; }
    }
    /// <summary>
    /// 成功进件详情实体
    /// </summary>
    public class FinishedMerchantDetailModel
    {
        /// <summary>
        /// 营业执照商户名称
        /// </summary>
        public string MerchantName { get; set; }
        /// <summary>
        /// 商户账号Id
        /// </summary>
        public long SAccountId { get; set; }
        /// <summary>
        /// 商户简称
        /// </summary>
        public string ShortName { get; set; }
        /// <summary>
        /// 商户类型
        /// </summary>
        public JdACustomerType CustomerType { get; set; }
    }
}