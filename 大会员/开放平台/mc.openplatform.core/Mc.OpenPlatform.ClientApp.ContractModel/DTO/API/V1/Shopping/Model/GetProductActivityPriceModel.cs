using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Shopping.Model
{
    /// <summary>
    /// 获取商品营销活动价格接口出参
    /// </summary>
    public class GetProductActivityPriceModel
    {
        /// <summary>
        /// 商品Id
        /// </summary>
        public long ProductId { get; set; }

        /// <summary>
        /// 商品活动价格集合
        /// </summary>
        public List<ProductPriceDTO> PriceList { get; set; }

        /// <summary>
        /// 商品参与营销活动类型
        /// </summary>
        public List<int> JoinTypeList { get; set; }

        public GetProductActivityPriceModel() {
            PriceList = new List<ProductPriceDTO>();
            JoinTypeList = new List<int>();
        }
    }


    /// <summary>
    /// 商品 属性值Ids 商品价格
    /// </summary>
    public class ProductPriceDTO
    {
        /// <summary>
        /// 活动类型
        /// </summary>
        public int Type { get; set; }
        /// <summary>
        /// 商品 属性值Ids
        /// </summary>
        public string PropertyValueIds { get; set; }

        /// <summary>
        /// 需支付价格
        /// </summary>
        public decimal Price { get; set; }

        /// <summary>
        /// 需支付积分
        /// </summary>
        public decimal Bonus { get; set; }

        /// <summary>
        /// 活动销售价
        /// </summary>
        public decimal SumPrice { get; set; }

        /// <summary>
        /// 原销售价
        /// </summary>
        public decimal OrlSumPrice { get; set; }

    }
}
