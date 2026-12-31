using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.Parking
{
    public class CarModifyRecordRequest
    {
        public long MallID { get; set; }
        /// <summary>
        /// 位置
        /// </summary>
        public int Position { get; set; }
        /// <summary>
        /// 改前
        /// </summary>
        public string CarNoBefore { get; set; }
        /// <summary>
        /// 改后
        /// </summary>
        public string CarNoAfter { get; set; }
        /// <summary>
        /// 进场时间
        /// </summary>
        public DateTime EnterTime { get; set; }
        /// <summary>
        /// 修改时间
        /// </summary>
        public DateTime UpdateTime { get; set; }
        /// <summary>
        /// 是否临停
        /// </summary>
        public bool IsTemporary { get; set; }
        /// <summary>
        /// 修改原因
        /// </summary>
        public string Update { get; set; }
        /// <summary>
        /// 修改人
        /// </summary>
        public string Updater { get; set; }
    }
}
