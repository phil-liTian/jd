using Mc.OpenPlatform.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Event
{
    /// <summary>
    /// [获取活动优惠详情接口]参数
    /// </summary>
    public class GetEventParam : BaseParam
    {
        /// <summary>
        /// 活动优惠id
        /// </summary>
        public long ID { get; set; }

        ///// <summary>
        ///// 商场id
        ///// </summary>
        //public long MallID { get; set; }

        ///// <summary>
        ///// 活动用途
        ///// </summary>
        //public EventType? EventType { get; set; }
    }
}
