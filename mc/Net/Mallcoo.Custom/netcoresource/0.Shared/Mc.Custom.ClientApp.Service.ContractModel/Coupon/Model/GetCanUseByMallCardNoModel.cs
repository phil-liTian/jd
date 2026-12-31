using Mc.Custom.ClientApp.Service.ContractModel.Coupon.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.Coupon.Model
{
    /// <summary>
    /// 通过猫酷会员卡号查询可以使用的券接口[返回结果]
    /// </summary>
    public class GetCanUseByMallCardNoModel
    {
        // <summary>
        /// 券详情集合
        /// </summary>
        public List<GetCanUse_CouponInfoWithCost> CouponInfoList { get; set; }

        /// <summary>
        /// 当前查询条件下的数据总数量
        /// </summary>
        public int Count { get; set; }
    }
}
