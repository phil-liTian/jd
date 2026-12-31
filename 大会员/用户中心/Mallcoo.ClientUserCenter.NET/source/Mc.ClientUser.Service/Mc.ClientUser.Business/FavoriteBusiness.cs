
using Mc.ClientUser.Repository;
using Mc.Mall.Entity;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Repository;
using MongoDB.Bson;
using Mc.Mall.Enum;

namespace Mc.ClientUser.Business
{
    public class FavoriteBusiness
    {
        private static FavoriteRep favoriteRep
        {
            get
            {
                return RepositoryContainer.Resolve<FavoriteRep>();
            }
        }

        private static ShopRepo shopRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ShopRepo>();
            }
        }
        /// <summary>
        /// 根据用收藏的品牌获取某商场内含这些品牌的商户
        /// </summary>
        /// <param name="uid">UID</param>
        /// <param name="mallID">商场id</param>
        /// <param name="shopType">商户类型</param>
        /// <returns></returns>
        public static async Task<List<long>> GetFavoriteShopIDSByMallID(long uid, long mallID)
        {
            var favList = await favoriteRep.GetListAsync(t =>t.MallID==mallID&& t.UID == uid && t.Type == FavoriteType.Shop);
            if (favList.Count() > 0)
            {
                return favList.Select(t => t.RID).Distinct().ToList();
            //    List<FilterDefinition<Shop>> filterList = new List<FilterDefinition<Shop>>();
            //    filterList.Add(ShopRepo.Filter.Eq("MallID", mallID));
            //    filterList.Add(ShopRepo.Filter.Eq("Status", Status.Normal));

                //    var rids = favList.Select(p => p.RID).ToList();
                //    filterList.Add(ShopRepo.Filter.ElemMatch("BrandInfoList",(new FilterDefinitionBuilder<BrandInfo>()).In("ID", new BsonArray(rids))));
                //    var filter = ShopRepo.Filter.And(filterList);
                //    var shoplist = await shopRepo.GetListAsync(filter);
                //    if (shoplist.Count() > 0)
                //    {
                //        return shoplist.Select(p => p.ID).Distinct().ToList();
                //    }
            }
            return null;
        }
    }
}
