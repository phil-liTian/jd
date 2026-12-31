using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.ContractModel.DTO.V1.Rule
{
    /// <summary>
    /// 获取指定集团券模板下分配到商场的券模板基础信息 接口入参
    /// </summary>
    public class GetDistributionForGroupRuleRequest : BaseParam
    {
        /// <summary>
        /// 集团券模板编号【必填】
        /// </summary>
        public string GroupRuleNo { get; set; }

        /// <summary>
        /// 商场ID【选填，传了表示查该商场的，不传表示查所有商场的】
        /// </summary>
        public long MallID { get; set; }
    }
}
