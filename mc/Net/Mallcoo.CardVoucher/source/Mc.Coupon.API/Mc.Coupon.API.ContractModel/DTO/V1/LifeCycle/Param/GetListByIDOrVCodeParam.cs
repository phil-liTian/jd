using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.ContractModel.DTO.V1.LifeCycle
{
    /// <summary>
    /// 根据券ID或VCode获取其对应的所有生命周期的列表 入参
    /// </summary>
    public class GetListByIDOrVCodeParam : BaseParam
    {
        /// <summary>
        /// 商场ID【必填】
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 券ID【与VCode二选一】（建议用此列）
        /// </summary>
        public long CVIID { get; set; }

        /// <summary>
        /// 券VCode【与CVIID二选一】
        /// </summary>
        public string VCode { get; set; }
    }
}
