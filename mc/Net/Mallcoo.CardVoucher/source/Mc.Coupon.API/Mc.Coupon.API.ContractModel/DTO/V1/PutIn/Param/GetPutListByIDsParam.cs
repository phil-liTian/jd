using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.ContractModel.DTO.V1.PutIn
{
    /// <summary>
    /// 根据投放ID集合，获取对应的投放信息集合 入参
    /// </summary>
    public class GetPutListByIDsParam : BaseParam
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 投放ID集合
        /// </summary>
        public List<long> PICMIDList { get; set; }
    }
}
