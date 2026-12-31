using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ClientApp.ContractModel.DTO.V1.Lapp.Coupon
{
    /// <summary>
    /// 用户指定券的使用距离校验 接口入参
    /// </summary>
    public class CheckUseDistParam : LappBaseParam
    {

        /// <summary>
        /// 券码集合【与CouponIDList二选一】（如果第三方券码且使用第三方设备或平台进行核销，则券码会查不到数据）
        /// </summary>
        public List<string> VCodeList { get; set; }

        /// <summary>
        /// 券ID集合【与VCodeList二选一】
        /// </summary>
        public List<long> CouponIDList { get; set; }

        /// <summary>
        /// 用户位置
        /// </summary>
        public Location Loc { get; set; }

        /// <summary>
        /// 用户位置坐标系类型：1=WGS84（默认，需转换为BD09），2=BD09（无需转换）；不传按WGS84处理
        /// </summary>
        public int CoordinateType { get; set; }
    }
}
