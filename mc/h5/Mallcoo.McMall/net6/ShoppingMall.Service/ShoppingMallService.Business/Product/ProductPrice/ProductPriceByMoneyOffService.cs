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
    /// 满减
    /// </summary>
    public class ProductPriceByMoneyOffService : ProductPriceAbstract,IProductPriceService
    {

        #region 仓储
        private MoneyOffRepository moneyOffRep => RepositoryContainer.Resolve<MoneyOffRepository>();

        #endregion

        public override PromotionCatetory CAGETORY => PromotionCatetory.MoneyOff;

        public Tuple<PromotionCatetory, Dictionary<long, List<ProductPriceDTO>>> GetProductPrice(List<ProductRepModel> products, long mallId, List<long> productIds)
        {
            var dtos = new Dictionary<long, List<ProductPriceDTO>>();
            var moneyOffs = moneyOffRep.GetList(mallId);
            if (moneyOffs.Count == 0) return new Tuple<PromotionCatetory, Dictionary<long, List<ProductPriceDTO>>>(CAGETORY, dtos); ;
            foreach (var act in moneyOffs)
            {
                if (act.MoneyOffDiscountList == null) continue;
                foreach (var x in act.MoneyOffDiscountList)
                {
                    foreach (var item in products)
                    {
                        if (x.JoinMode == MoneyOffJoinMode.Shop && x.JoinType == MoneyOffJoinType.AllShop && !dtos.ContainsKey(item.ID))
                        {
                            if (item.ShopID == RepositoryConfig.VirtulShopID) { continue; }
                            dtos.Add(item.ID, new List<ProductPriceDTO>());
                            dtos[item.ID].Add(new ProductPriceDTO
                            {
                                Type = ShoppingMall.Enum.PromotionCatetory.MoneyOff,
                                RefId = act.ID
                            });
                        }
                        else if (x.JoinMode == MoneyOffJoinMode.Shop && x.JoinType == MoneyOffJoinType.PartShop && x.Items.Select(t => t.ShopId).Contains(item.ShopID) && !dtos.ContainsKey(item.ID))
                        {
                            if (item.ShopID == RepositoryConfig.VirtulShopID) { continue; }
                            dtos.Add(item.ID, new List<ProductPriceDTO>());
                            dtos[item.ID].Add(new ProductPriceDTO
                            {
                                Type = ShoppingMall.Enum.PromotionCatetory.MoneyOff,
                                RefId = act.ID
                            });
                        }
                        else if (x.JoinMode == MoneyOffJoinMode.Product && x.JoinType == MoneyOffJoinType.ApplyProduct && x.Items.Select(t => t.ProductId).Contains(item.ID) && !dtos.ContainsKey(item.ID))
                        {
                            //仅选择商品时支持公共商品库商品
                            dtos.Add(item.ID, new List<ProductPriceDTO>());
                            dtos[item.ID].Add(new ProductPriceDTO
                            {
                                Type = ShoppingMall.Enum.PromotionCatetory.MoneyOff,
                                RefId = act.ID
                            });
                        }
                    }

                }
            }
            return new Tuple<PromotionCatetory, Dictionary<long, List<ProductPriceDTO>>>(CAGETORY, dtos);
        }
    }
}
