using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.Entity.Market
{
    public class MarketOrderRecord: IAutoIncr<long>
    {
        /// <summary>
        /// 主键
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 订单Id
        /// </summary>
        public string OrderNo { get; set; }
    }
}
