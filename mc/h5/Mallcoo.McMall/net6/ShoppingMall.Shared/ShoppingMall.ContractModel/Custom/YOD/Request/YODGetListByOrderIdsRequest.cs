using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ContractModel.Custom.YOD.Request
{
    /// <summary>
    /// 根据订单ID集合获取定制单列表
    /// </summary>
   public  class YODGetListByOrderIdsRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 订单ID
        /// </summary>
        public List<long> OrderIDList { get; set; }
    }
}
