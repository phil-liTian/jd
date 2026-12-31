using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.Entity
{
    public class TuanOrderViewModel
    {
        /// <summary>
        /// 订单号(支付单号)
        /// </summary>
        public string ID { get; set; }

        #region 买家信息
        /// <summary>
        /// 商场Id
        /// </summary>
        public long MallId { get; set; }

        /// <summary>
        /// 团购Id
        /// </summary>
        public long TuanId { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }
        /// <summary>
        /// 买家手机
        /// </summary>
        public string UserMobile { get; set; }
        #endregion


        /// <summary>
        /// 购买商品数量
        /// </summary>
        public int BuyCount { get; set; }
    }
}
