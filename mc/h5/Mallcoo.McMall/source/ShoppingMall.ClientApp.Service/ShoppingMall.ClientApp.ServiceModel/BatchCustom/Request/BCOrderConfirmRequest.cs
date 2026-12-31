using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.BatchCustom
{
    /// <summary>
    /// 定制单 批量定制确认接口
    /// </summary>
    public class BCOrderConfirmRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }


        /// <summary>
        /// 选择的sku集合
        /// </summary>
        public List<BCOrderConfirmSkuModel> SkuList { get; set; }


    }

    public class BCOrderConfirmSkuModel
    {
        /// 商品ID
        /// </summary>
        public long ProductID { get; set; }

        /// <summary>
        /// 属性值Ids | 2,3
        /// </summary>
        public string PropertyValueIds { get; set; }

        /// <summary>
        /// 数量
        /// </summary>
        public int Quantity { get; set; }
    }
}
