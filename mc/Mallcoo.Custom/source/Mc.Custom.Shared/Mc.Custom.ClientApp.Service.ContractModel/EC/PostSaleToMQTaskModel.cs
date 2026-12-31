using Mc.Custom.ClientApp.Service.ContractModel.MQ;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.EC
{
    /// <summary>
    /// 订单信息推送到MQ的模板
    /// </summary>
    public class PostSaleToMQTaskModel : IMQMessageModel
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
        /// 订单ID
        /// </summary>
        public long OrderID { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 支付时间（事件发生时间）
        /// </summary>
        public DateTime? PayTime { get; set; }

        /// <summary>
        /// 商品详情
        /// </summary>
        public List<ProductDTO> ProductDTOList { get; set; }

        /// <summary>
        /// 物流方式（自提、快递）
        /// </summary>
        public DeliverType DeliverType { get; set; }

        /// <summary>
        /// 支付方式
        /// </summary>
        public ECPayType PayType { get; set; }

        /// <summary>
        /// 支付积分（订单总金额积分部分）
        /// </summary>
        public decimal? TotalPoints { get; set; }

        /// <summary>
        /// 支付金额（订单总金额现金部分，含运费）
        /// </summary>
        public decimal TotalPrice { get; set; }

        public long GetMallID()
        {
            return MallID;
        }

        public long GetUID()
        {
            return UserID;
        }
    }

    public class ProductDTO
    {
        /// <summary>
        /// 商品ID
        /// </summary>
        public long ProductID { get; set; }

        /// <summary>
        /// 商品名称
        /// </summary>
        public string ProductName { get; set; }

        /// <summary>
        /// 商品数量
        /// </summary>
        public int Quantity { get; set; }
    }
}
