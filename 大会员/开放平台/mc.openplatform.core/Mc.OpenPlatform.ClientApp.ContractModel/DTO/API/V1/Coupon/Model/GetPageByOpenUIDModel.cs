using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Coupon
{
    /// <summary>
    /// 通过OpenUserID查询用户所有券列表 出参
    /// </summary>
    public class GetPageByOpenUIDModel
    {
        /// <summary>
        /// 券信息集合
        /// </summary>
        public List<GetPageBy_Out> CouponInfoList { get; set; }

        /// <summary>
        /// 当前查询条件下的数据总数量
        /// </summary>
        public long Count { get; set; }
    }
}
