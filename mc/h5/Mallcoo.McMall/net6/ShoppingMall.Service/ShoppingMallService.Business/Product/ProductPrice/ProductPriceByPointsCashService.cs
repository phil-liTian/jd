using ShoppingMall.ContractModel.Product;
using ShoppingMall.Enum;
using ShoppingMall.Repository;
using ShoppingMall.Service.Repository;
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
    /// 积分抵现
    /// </summary>
    public class ProductPriceByPointsCashService : ProductPriceAbstract, IProductPriceService
    {

        #region 仓储
        private PointsCashActivityRepository pointsCashActivityRepo => RepositoryContainer.Resolve<PointsCashActivityRepository>();
        #endregion

        public override PromotionCatetory CAGETORY => PromotionCatetory.PointsCash;

        public Tuple<PromotionCatetory, Dictionary<long, List<ProductPriceDTO>>> GetProductPrice(List<ProductRepModel> productList, long mallId, List<long> productIds)
        {
            List<ProductRepModel> products = productList.Where(x =>x.MallID==mallId).ToList();
            var dtos = new Dictionary<long, List<ProductPriceDTO>>();
            if (products.Count == 0)
            {
                return new Tuple<PromotionCatetory, Dictionary<long, List<ProductPriceDTO>>>(CAGETORY, dtos);
            }
            var shopIds = products.Select(x => x.ShopID).ToList();
            var activityList = pointsCashActivityRepo.GetList(x => x.IsOnline && x.Status == Mc.Mall.Enum.Status.Normal
             && x.MallID == mallId && x.EndTime > DateTime.Now && x.StartTime < DateTime.Now
             && (!x.OpenBudget || (x.OpenBudget && x.RemainBudget > 0))
             && (x.JoinType == PointsCashJoinType.AllShop || (x.ShopIDList != null && x.ShopIDList.Any(t => shopIds.Contains(t)))));
            foreach (var act in activityList)
            {
                foreach (var product in products)
                {
                    if (dtos.ContainsKey(product.ID)) { continue; }
                    if (act.JoinType == PointsCashJoinType.AllShop || (act.ShopIDList?.Contains(product.ShopID) ?? false))
                    {
                        dtos.Add(product.ID, new List<ProductPriceDTO>());
                        dtos[product.ID].Add(new ProductPriceDTO
                        {
                            Type = CAGETORY,
                            RefId = act.ID
                        });
                    }
                }
            }
            return new Tuple<PromotionCatetory, Dictionary<long, List<ProductPriceDTO>>>(CAGETORY, dtos);
        }
    }
}
