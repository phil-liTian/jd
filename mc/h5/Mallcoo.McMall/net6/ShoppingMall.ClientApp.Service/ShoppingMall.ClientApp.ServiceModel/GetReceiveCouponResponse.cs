using Raven.Rpc.IContractModel;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel
{
    public class GetReceiveCouponResponse
    {
        /// <summary>
        /// id
        /// </summary>
        public long Id { get; set; }
        /// <summary>
        /// 券名称
        /// </summary>
        public string CouponName { get; set; }

        /// <summary>
        /// 券有效期
        /// </summary>
        public string CouponExp { get; set; }

        // <summary>
        ///  券类型
        /// </summary>
        public CouponType CouponType { get; set; }

        /// <summary>
        /// 是否已领
        /// </summary>
        public bool IsReceived { get; set; }

        /// <summary>
        /// 券的面值
        /// </summary>
        public decimal Price { get; set; }

        /// <summary>
        /// 抵扣条件
        /// </summary>
        public decimal Deductible { get; set; }

        /// <summary>
        /// 是否有库存
        /// </summary>
        public bool NonStock { get; set; }


    }

    public class ReceiveCouponRequest: RequestModel
    {
        /// <summary>
        /// 商品ID集合
        /// </summary>
        public List<long> shopIds { get; set; }

        /// <summary>
        /// 商品ID 集合
        /// </summary>
        public List<long> productIds { get; set; }
    }

    public class GetPromotionResponse {
        public List<GetReceiveCouponResponse> CouponList { get; set; }

        public List<MoneyOffInfo> MoneyOffList { get; set; }
    }

    public class MoneyOffInfo {
        public string MoneyOff { get; set; }

        public List<long> ShopIds { get; set; }
    }


}
