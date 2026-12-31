using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.ContractModel.DTO.V1.Rule
{
    /// <summary>
    /// 获取指定集团券模板下分配到商场的券模板基础信息 接口回参
    /// </summary>
    public class GetDistributionForGroupRuleModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商场券模板编号
        /// </summary>
        public string MallRuleNo { get; set; }

        /// <summary>
        /// 库存总数
        /// </summary>
        public int StoreCount { get; set; }

        /// <summary>
        /// 剩余库存
        /// </summary>
        public int StoreOverCount { get; set; }
    }
}
