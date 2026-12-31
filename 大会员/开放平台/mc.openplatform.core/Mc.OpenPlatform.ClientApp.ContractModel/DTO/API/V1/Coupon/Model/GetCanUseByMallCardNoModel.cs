using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Coupon
{
    /// <summary>
    /// 通过猫酷会员卡号查询可以使用的券接口[返回结果]
    /// </summary>
    public class GetCanUseByMallCardNoModel
    {
        // <summary>
        /// 券详情集合
        /// </summary>
        public List<GetCanUse_CouponInfo> CouponInfoList { get; set; }

        /// <summary>
        /// 当前查询条件下的数据总数量
        /// </summary>
        public int Count { get; set; }
    }
}
