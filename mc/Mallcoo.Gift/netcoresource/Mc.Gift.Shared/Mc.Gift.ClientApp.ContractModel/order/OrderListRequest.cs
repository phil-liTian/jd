using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Gift.ClientApp.ContractModel.order
{
    public  class OrderListRequest : RequestModel
    {
        /// <summary>
        /// 主数据Id
        /// </summary>
        public  string MainId { get; set; }
        /// <summary>
        /// 开始时间 格式：yyyy-MM-dd HH:mm:ss
        /// </summary>
        public DateTime StartTime { get; set; }
        /// <summary>
        /// 结束时间
        /// </summary>
        public DateTime EndTime { get; set; }
        /// <summary>
        /// 每页数量
        /// </summary>
        public int Count { get; set; }
        /// <summary>
        /// 分页记录ID（现在只支持”下一页“分页形式，第一页传0，获取下一页时传入上一页最后一条数据OrderId的值）
        /// </summary>
        public long PageingID { get; set; }
        /// <summary>
        /// 礼品ID
        /// </summary>
        public long? GiftID { get; set; }

        /// <summary>
        /// 礼品ID
        /// </summary>
        public long? OrderID { get; set; }
    }
}
