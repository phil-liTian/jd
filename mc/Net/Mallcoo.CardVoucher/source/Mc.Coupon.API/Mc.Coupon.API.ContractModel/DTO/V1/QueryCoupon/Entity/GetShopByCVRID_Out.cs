using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon
{
    /// <summary>
    /// 根据券模板ID获取其对应商户以及业态基本信息 实体
    /// </summary>
    public class GetShopByCVRID_Out
    {
        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 商户名
        /// </summary>
        public string ShopName { get; set; }
    }
}
