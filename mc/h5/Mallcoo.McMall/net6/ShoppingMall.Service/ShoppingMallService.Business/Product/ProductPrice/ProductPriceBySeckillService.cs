using ShoppingMall.Code;
using ShoppingMall.ContractModel.Product;
using ShoppingMall.Enum;
using ShoppingMall.Repository;
using ShoppingMall.Service.Repository.Model;
using ShoppingMall.Service.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMallService.Business
{
    /// <summary>
    /// 秒杀
    /// </summary>
    public  class ProductPriceBySeckillService : ProductPriceAbstract, IProductPriceService
    {
        #region 仓储
        private SeckillRepository seckillRep => RepositoryContainer.Resolve<SeckillRepository>();
        #endregion
        public override PromotionCatetory CAGETORY => PromotionCatetory.Seckill;

        public override List<ProductPriceDTO> GetPriceList(long productId, PromotionCatetory catetory, Dictionary<long, List<ProductPriceDTO>> promotionDict) {
            if (catetory != CAGETORY || !promotionDict.ContainsKey(productId))
            {
                return new List<ProductPriceDTO>();
            }
            return promotionDict[productId];
        }

        public Tuple<PromotionCatetory, Dictionary<long, List<ProductPriceDTO>>> GetProductPrice(List<ProductRepModel> products, long mallId, List<long> _productIds)
        {
            var productIds = products.Where(x => x.MallID == mallId).Select(x => x.ID).ToList();
            Dictionary<long, List<ProductPriceDTO>> dict = new Dictionary<long, List<ProductPriceDTO>>();
            var list = seckillRep.GetListByProductIds(mallId, productIds);
            foreach (var act in list)
            {
                foreach (var item in act.Items)
                {
                    if (!dict.ContainsKey(item.ProductID))
                    {
                        dict.Add(item.ProductID, new List<ProductPriceDTO>());
                    }

                    if (item.Price == 0 && item.Points == 0)
                    {
                        item.Price = item.SeckillPrice;
                    }
                    dict[item.ProductID].Add(new ProductPriceDTO
                    {
                        Type = ShoppingMall.Enum.PromotionCatetory.Seckill,
                        PropertyValueIds = item.PropertyValueIds,
                        SumPrice = item.SeckillPrice,
                        Price = item.Price,
                        Bonus = item.Points,
                        RefId = act.ID
                    });
                }
            }

            return new Tuple<PromotionCatetory, Dictionary<long, List<ProductPriceDTO>>>(PromotionCatetory.Seckill, dict);
        }
    }
}
