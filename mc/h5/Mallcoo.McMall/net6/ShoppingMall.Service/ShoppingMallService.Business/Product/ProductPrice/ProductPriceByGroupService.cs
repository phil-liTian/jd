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
    public class ProductPriceByGroupService : ProductPriceAbstract, IProductPriceService
    {
        #region 仓储
        private GroupActivityRepository groupActivityRep => RepositoryContainer.Resolve<GroupActivityRepository>();
        private GroupLadderRepository groupLadderRep => RepositoryContainer.Resolve<GroupLadderRepository>();
        private GroupItemsRepository groupItemsRep => RepositoryContainer.Resolve<GroupItemsRepository>();
        private GroupLadderItemsRepository groupLadderItemsRep => RepositoryContainer.Resolve<GroupLadderItemsRepository>();

        #endregion
        public override PromotionCatetory CAGETORY => PromotionCatetory.Group;

        public override List<ProductPriceDTO> GetPriceList(long productId, PromotionCatetory catetory, Dictionary<long, List<ProductPriceDTO>> promotionDict)
        {
            if (catetory != CAGETORY || !promotionDict.ContainsKey(productId))
            {
                return new List<ProductPriceDTO>();
            }
            return promotionDict[productId];
        }


        public Tuple<PromotionCatetory, Dictionary<long, List<ProductPriceDTO>>> GetProductPrice(List<ProductRepModel> products, long mallId, List<long> _productIds)
        {
            var productIds = products.Where(x => x.MallID == mallId).Select(x => x.ID).ToList();
            var dtos = new Dictionary<long, List<ProductPriceDTO>>();
            var Ids = groupActivityRep.GetList(mallId).Select(x => x.ID).ToList();
            var ladders = groupLadderRep.GetList(Ids);
            var items = groupItemsRep.GetList(Ids);
            var ladderItems = groupLadderItemsRep.GetList(items.Select(x => x.ID).ToList());
            foreach (var id in productIds)
            {
                var groupItems = items.Where(x => x.ItemID == id).ToList();
                foreach (var item in groupItems)
                {
                    var _ladderItems = ladderItems.Where(x => x.GItemID == item.ID && x.GLItemType == GLItemType.GroupPrice).OrderBy(x => x.GroupPrice).ToList();
                    var gLadderIds = _ladderItems.Select(x => x.GLadderID).ToList();
                    var ladder = ladders.Where(x => gLadderIds.Contains(x.ID)).OrderBy(x => x.Size).FirstOrDefault();
                    if (ladder == null) continue;
                    var ladderItem = _ladderItems.FirstOrDefault(x => x.GLadderID == ladder.ID);
                    if (ladderItem == null) continue;
                    if (!dtos.ContainsKey(id))
                    {
                        dtos.Add(id, new List<ProductPriceDTO>());
                    }
                    dtos[id].Add(new ProductPriceDTO
                    {
                        Type = ShoppingMall.Enum.PromotionCatetory.Group,
                        PropertyValueIds = item.PropertyValueIds,
                        SumPrice = ladderItem.GroupPrice,
                        Bonus = ladderItem.Points,
                        Price = ladderItem.Price,
                        RefId = item.GAID
                    });
                }
            }

            return new Tuple<PromotionCatetory, Dictionary<long, List<ProductPriceDTO>>>(CAGETORY, dtos);
        }
    }
}
