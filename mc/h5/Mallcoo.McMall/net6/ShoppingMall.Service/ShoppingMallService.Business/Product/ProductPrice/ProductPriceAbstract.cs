using ShoppingMall.Code;
using ShoppingMall.ContractModel.Product;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMallService.Business
{
    public abstract class ProductPriceAbstract
    {
        /// <summary>
        /// 优惠类型
        /// </summary>
        public abstract PromotionCatetory CAGETORY { get; }

        public virtual List<ProductPriceDTO> GetPriceList(long productId, PromotionCatetory catetory, Dictionary<long, List<ProductPriceDTO>> promotionDict)
        {
            return new List<ProductPriceDTO>();

        }


        public virtual PromotionDTO GetPrmotionCategory(long productId, PromotionCatetory catetory, Dictionary<long, List<ProductPriceDTO>> promotionDict)
        {
            if (catetory != CAGETORY || !promotionDict.ContainsKey(productId))
            {
                return null;
            }
            return new PromotionDTO
            {
                PromotionName = CAGETORY.GetDesc(),
                PromotionType = CAGETORY,
                RefId = promotionDict[productId]?.FirstOrDefault()?.RefId ?? 0
            };

        }
    }
}
