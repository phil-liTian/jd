using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService.Model
{
    /// <summary>
    /// 送祝福活动送券通知任务 通知Model
    /// </summary>
    public class WineBlessCouponModel
    {
        /// <summary>
        ///祝福活动送券幂等单号
        /// </summary>
        public string RefID { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 祝福活动DetailID（WineBlessActivityDetails.ID）
        /// </summary>
        public string WaBlessActDetailID { get; set; }

        /// <summary>
        /// 发券人UID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 祝福首次收下时间
        /// </summary>
        public DateTime FirstAcceptTime { get; set; }
    }
}
