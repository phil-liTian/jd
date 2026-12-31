using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.Test
{
    public class ReInitSyncDateRequest : BaseRequest
    {
        /// <summary>
        /// mallid
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 表名称
        /// </summary>
        public string Table { get; set; }

        /// <summary>
        /// 同步开始时间
        /// </summary>
        public DateTime Time { get; set; }
    }

    public class ReSyncRecordRequest: BaseRequest
    {
        /// <summary>
        /// mallid
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 模块
        /// </summary>
        public int Module { get; set; }

        /// <summary>
        /// 同步开始时间
        /// </summary>
        public DateTime Time { get; set; }
    }
}
