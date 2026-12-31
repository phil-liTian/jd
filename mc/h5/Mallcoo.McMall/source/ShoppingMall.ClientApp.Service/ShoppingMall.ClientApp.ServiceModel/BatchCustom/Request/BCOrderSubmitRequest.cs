using Raven.Rpc.IContractModel;
using System.Collections.Generic;

namespace ShoppingMall.ClientApp.ServiceModel.BatchCustom
{
    /// <summary>
    /// 批量定制订单 提交接口入参
    /// </summary>
    public class BCOrderSubmitRequest : RequestModel
    {
        /// <summary>
        /// 商品信息集合
        /// </summary>
        public List<BCOrderProductSModel> ProductModelList { get; set; }

        /// <summary>
        /// 优惠组件信息
        /// </summary>
        public string PromotionData { get; set; }

        /// <summary>
        /// 用户发票信息Id
        /// </summary>
        public long UserInvoiceId { get; set; }

        /// <summary>
        /// 使用积分抵现 积分数
        /// </summary>
        public decimal UseBonus { get; set; }

    }

    /// <summary>
    /// 下单商品信息
    /// </summary>
    public class BCOrderProductSModel
    {
        /// <summary>
        /// 商品Id
        /// </summary>
        public long ProductID { get; set; }

        /// <summary>
        /// 属性值Ids | 2,3
        /// </summary>
        public string PropertyValueIds { get; set; }

        /// <summary>
        /// 购买数量
        /// </summary>
        public int Quantity { get; set; }
      
    }

}
