using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.HT
{
    public class BonusListRequest : RequestModel
    {
        /// <summary>
        /// mallid
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 页码
        /// </summary>
        public int PageIndex { get; set; } = 1;

        /// <summary>
        /// 每页数量
        /// </summary>
        public int PageSize { get; set; } = 10;
    }

    public class BonusRecordModel
    {
        /// <summary>
        /// 积分操作类型
        /// </summary>
        public string BonusType { get; set; }

        /// <summary>
        /// 时间
        /// </summary>
        public DateTime? BonusTime { get; set; }

        /// <summary>
        /// 积分值
        /// </summary>
        public double Amount { get; set; }
    }
}
