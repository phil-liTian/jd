using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.BI.Param
{
    /// <summary>
    /// 项目标签人数查询入参
    /// </summary>
    public class SegmentParam : BaseParam
    {
        /// <summary>
        /// 标签ID
        /// </summary>
        public long SegmentID { get; set; }

    }
}
