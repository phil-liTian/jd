using Mc.Mall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ViewModel
{
    public class PQRTSubscribeModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set;}
        /// <summary>
        /// 场景名称
        /// </summary>
        public string Scene { get; set; }
        /// <summary>
        /// 投放点类型
        /// </summary>
        public PQRTPutInType BusinessType { get; set; }
        /// <summary>
        /// 投放点名称
        /// </summary>
        public string Location { get; set; }

        /// <summary>
        /// 事件发生时间
        /// </summary>
        public DateTime EventStartTime { get; set; }

        /// <summary>
        /// 失效时间
        /// </summary>
        public DateTime FailureTime { get; set; }
    }
}
