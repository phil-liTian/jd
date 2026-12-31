using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ContractModel.Message.Custom
{
    /// <summary>
    /// 转库成功
    /// </summary>
   public  class TransferSuccessMessageMv
    {
        /// <summary>
        /// 商场id
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 转库单订单ID
        /// </summary>
        public long TransferOrderID { get; set; }

        /// <summary>
        /// 订单编号
        /// </summary>
        public string OrderNo { get; set; }
        /// <summary>
        /// 商品名称
        /// </summary>
        public string ProductName { get; set; }

        /// <summary>
        /// 储存方式
        /// </summary>
        public string DepositName { get; set; }

        /// <summary>
        /// 储存时间
        /// </summary>
        public DateTime TransferDate { get; set; }


        /// <summary>
        /// 用户id
        /// </summary>
        public long UID { get; set; }
    }
}
