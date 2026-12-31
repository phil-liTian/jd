using Mc.OpenPlatform.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Event
{
    /// <summary>
    /// [获取活动优惠列表接口]参数
    /// </summary>
    public class GetEventListParam : BaseParam
    {
        //public long MallID { get; set; }

        ///// <summary>
        ///// 事件用途
        ///// </summary>
        //public EventType? EventType { get; set; }
        
        public int PageIndex { get; set; } = 1;

        public int PageSize { get; set; } = 10;
    }
}
