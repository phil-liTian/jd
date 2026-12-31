using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ClientApp.ContractModel.DTO.V1.Lapp.Coupon
{
    /// <summary>
    /// 根据券码获取指定券明细信息 接口入参
    /// </summary>
    public class GetDetailByCodeAndMpUserRequest : LappBaseParam
    {
        /// <summary>
        /// 券码
        /// </summary>
        public string VCode { get; set; }
    }
}
