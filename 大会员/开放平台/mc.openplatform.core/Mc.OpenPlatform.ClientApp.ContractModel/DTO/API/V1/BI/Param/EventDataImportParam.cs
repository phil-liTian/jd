using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.BI.Param
{
    /// <summary>
    /// 
    /// </summary>
    public class EventDataImportParam : BaseParam
    {
        /// <summary>
        /// 事件类型
        /// </summary>
        public int EventType { get; set; }

        /// <summary>
        /// 事件数据（Json结构数据）
        /// </summary>
        public string EventData { get; set; }

    }
}
