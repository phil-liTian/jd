using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Mall.Param
{
    /// <summary>
    /// 商场申请工单入参
    /// </summary>
    public class MallApplicationParam
    {
        /// <summary>
        /// 商场名称
        /// </summary>
        public string MallName { get; set; }
        /// <summary>
        /// 私有化CRM商场id
        /// </summary>
        public long? PrivateCRMMallID { get; set; }
        /// <summary>
        /// 主数据系统项目id
        /// </summary>
        public string MainMallID { get; set; }
    }
}
