using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.MPAPI.ContractModel.Response_Model.Model
{
    /// <summary>
    /// 活动券实体
    /// </summary>
    public class ActCouponModel
    {
        /// <summary>
        /// 券规则ID
        /// </summary>
        public long RuleID { get; set; }
        /// <summary>
        /// 券模板编号
        /// </summary>
        public string RuleNo { get; set; }
        /// <summary>
        /// 券规则名称
        /// </summary>
        public string RuleName { get; set; }
        /// <summary>
        /// 投放ID
        /// </summary>
        public long PutID { get; set; }
        /// <summary>
        /// 卡券类型ID
        /// </summary>
        public int CVTypeID { get; set; }
        /// <summary>
        /// 卡券类型名称
        /// </summary>
        public string CVTypeName { get; set; }
        /// <summary>
        /// 总库存数量
        /// </summary>
        public long TotalQuantity { get; set; }
        /// <summary>
        /// 总剩余数量
        /// </summary>
        public long TotalRemaindQuantity { get; set; }
        /// <summary>
        /// 总投放数量
        /// </summary>
        public long PutCount { get; set; }
        /// <summary>
        /// 剩余数量
        /// </summary>
        public long RemaindCount { get; set; }
    }
}
