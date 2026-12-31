using Mc.Custom.ClientApp.Service.ContractModel.MQ;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.EC
{
    /// <summary>
    /// 退款推送MQ模板
    /// </summary>
    public class PostReturnSaleToMQTaskModel : IMQMessageModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 订单ID
        /// </summary>
        public long OrderID { get; set; }

        /// <summary>
        /// 退单号
        /// </summary>
        public long ReturnOrderID { get; set; }

        /// <summary>
        /// 退款完成时间（事件发生时间）
        /// </summary>
        public DateTime? ReturnedTime { get; set; }

        /// <summary>
        /// 退款编码
        /// </summary>
        public long ProductID { get; set; }

        /// <summary>
        /// 商品名称
        /// </summary>
        public string ProductName { get; set; }

        /// <summary>
        ///  退款金额
        /// </summary>
        public double BackPrice { get; set; }

        /// <summary>
        /// 退还积分
        /// </summary>
        public double BackPoints { get; set; }

        /// <summary>
        /// 退款数量
        /// </summary>
        public int BackQuantity { get; set; }

        public long GetMallID()
        {
            return MallID;
        }

        public long GetUID()
        {
            return UserID;
        }
    }
}
