using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon
{
    /// <summary>
    /// 根据券模板ID获取其对应商户以及业态基本信息 入参
    /// </summary>
    public class GetShopByCVRIDParam : BaseParam
    {
        /// <summary>
        /// 券模板ID
        /// </summary>
        public long CVRID { get; set; }
    }
}
