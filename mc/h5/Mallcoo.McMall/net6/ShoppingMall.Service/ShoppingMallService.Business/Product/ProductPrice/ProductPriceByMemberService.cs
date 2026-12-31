using ShoppingMall.ContractModel.Product;
using ShoppingMall.Enum;
using ShoppingMall.Repository;
using ShoppingMall.Service.Repository.Model;
using ShoppingMall.Service.Repository;
using ShoppingMall.Service.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMallService.Business
{
    /// <summary>
    /// 会员权益
    /// </summary>
    public class ProductPriceByMemberService : ProductPriceAbstract, IProductPriceService
    {

        #region 仓储
        private MemberActivityRepository memberActivityRep => RepositoryContainer.Resolve<MemberActivityRepository>();
        #endregion

        public override PromotionCatetory CAGETORY => PromotionCatetory.MemberPromoton;

        public Tuple<PromotionCatetory, Dictionary<long, List<ProductPriceDTO>>> GetProductPrice(List<ProductRepModel> productList, long mallId, List<long> productIds)
        {
            List<ProductRepModel> products = productList.Where(x => x.ShopID != RepositoryConfig.VirtulShopID).ToList();
            var dtos = new Dictionary<long, List<ProductPriceDTO>>();
            var shopIds = products.Select(x => x.ShopID).ToList();
            var memberAvtivities = memberActivityRep.GetList(x => x.Status != Mc.Mall.Enum.Status.Deleted
              && (!x.OpenBudget || (x.OpenBudget && x.RemainBudget > 0))
              && x.MallID == mallId && x.ActivityType == MemberActivityType.Member && x.EndTime > DateTime.Now && x.IsOnline && x.BeginTime < DateTime.Now);
            foreach (var act in memberAvtivities)
            {
                foreach (var product in products)
                {
                    if (dtos.ContainsKey(product.ID)) { continue; }
                    if (act.JoinType == MedalJoinType.Shop && act.JoinItems.FirstOrDefault(x => x.ShopId == product.ShopID) != null)
                    {
                        dtos.Add(product.ID, new List<ProductPriceDTO>());
                        dtos[product.ID].Add(new ProductPriceDTO
                        {
                            Type = PromotionCatetory.MemberPromoton,
                            RefId = act.ID
                        });
                    }
                    else if (act.JoinType == MedalJoinType.Product && act.JoinItems.FirstOrDefault(x => x.ProductId == product.ID) != null)
                    {
                        dtos.Add(product.ID, new List<ProductPriceDTO>());
                        dtos[product.ID].Add(new ProductPriceDTO
                        {
                            Type = PromotionCatetory.MemberPromoton,
                            RefId = act.ID
                        });
                    }

                }
            }
            return new Tuple<PromotionCatetory, Dictionary<long, List<ProductPriceDTO>>>(CAGETORY, dtos);
        }

    }
}
