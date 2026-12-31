using ShoppingMall.ContractModel.Product;
using ShoppingMall.Enum;
using ShoppingMall.Service.Repository.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMallService.Business
{
    /// <summary>
    /// 分销
    /// </summary>
    public class ProductPriceByDistributeService : ProductPriceAbstract, IProductPriceService
    {

        #region 仓储

        #endregion

        public override PromotionCatetory CAGETORY => PromotionCatetory.Distribution;

        public Tuple<PromotionCatetory, Dictionary<long, List<ProductPriceDTO>>> GetProductPrice(List<ProductRepModel> products, long mallId, List<long> _productIds)
        {
            var productIds = products.Where(x => x.MallID == mallId).Select(x => x.ID).ToList();
            var dtos = new Dictionary<long, List<ProductPriceDTO>>();
            var disItems = DistributionBusiness.GetInstance.GetValidDisItemsByPIDs(productIds);
            if (disItems == null || disItems.Count == 0)
                return new Tuple<PromotionCatetory, Dictionary<long, List<ProductPriceDTO>>>(CAGETORY,new Dictionary<long, List<ProductPriceDTO>>());

            var disItemDic = disItems.GroupBy(x => x.ProductID).ToDictionary(x => x.Key);

            foreach (var item in disItemDic)
            {
                if (dtos.ContainsKey(item.Key)) continue;
                if (productIds.Contains(item.Key))
                {
                    dtos.Add(item.Key, new List<ProductPriceDTO>());
                    dtos[item.Key].Add(new ProductPriceDTO
                    {
                        Type = PromotionCatetory.Distribution,
                        RefId = item.Value.FirstOrDefault().DAID,

                    });
                }
            }
            return new Tuple<PromotionCatetory, Dictionary<long, List<ProductPriceDTO>>>(CAGETORY, dtos);
        }
    }
}
