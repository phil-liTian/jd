using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.ProviderEntity
{
    /// <summary>
    /// 停车状态消息队列实体
    /// </summary>
    public class ParkingStateMqEntity
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 车场名称
        /// </summary>
        public string ParkName { get; set; }

        /// <summary>
        /// 车牌号
        /// </summary>
        public string PlateNo { get; set; }

        /// <summary>
        /// 事件发生时间点
        /// </summary>
        public DateTime Time { get; set; }

        /// <summary>
        /// uid
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 1|入场 ，2|出场
        /// </summary>
        public int Action { get; set; }
    }
}
