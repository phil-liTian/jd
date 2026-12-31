using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ContractModel.Custom.YOD.VO
{
    /// <summary>
    /// 获取批量订单
    /// </summary>
    public class GetBatchOrdersVO
    {
        /// <summary>
        /// 是否是团单
        /// </summary>
        public bool IsBatchOrder { get; set; }
        
        /// <summary>
        /// 团单ID
        /// </summary>
        public long BatchOrderID { get; set; }

        /// <summary>
        /// 团单对应的子订单
        /// </summary>
        public List<long> OrderIDs { get; set; }

        /// <summary>
        /// 团单实付金额
        /// </summary>
        public decimal BatchOrderAmount { get; set; }

        /// <summary>
        /// 下单时间 格式“yyyy-MM-dd”
        /// </summary>
        public string OrderTime { get; set; }
    }
}
