using Raven.Rpc.IContractModel;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel
{
    public class ProductBrowseRequest : RequestModel
    {
        /// <summary>
        /// 商场Id
        /// </summary>
        public long MallId { get; set; }

        /// <summary>
        /// 商户Id
        /// </summary>
        public long ShopId { get; set; }

        /// <summary>
        /// 商品Id
        /// </summary>
        public long ProductId { get; set; }

        /// <summary>
        /// 商品SKU Id
        /// </summary>
        public string PropertyValueIds { get; set; }

        /// <summary>
        /// 分享人 编号
        /// </summary>
        public string ShareUserNo { get; set; }


        /// <summary>
        /// 分享来源 1普通分享 2海报分享
        /// </summary>
        public ShareSourceType ShareSource { get; set; }
    }
}
