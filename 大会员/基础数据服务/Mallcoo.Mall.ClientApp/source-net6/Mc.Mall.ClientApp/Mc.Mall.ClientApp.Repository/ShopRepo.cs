using Mc.Mall.Entity;
using Mc.Mall.ClientApp.BaseRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;
using MongoDB.Bson;
using Mc.Mall.Enum;

namespace Mc.Mall.ClientApp.Repository
{
    /// <summary>
    /// 商户
    /// </summary>
    public class ShopRepo : MallSPBaseRepository_Mongo<Shop, long>
    {
        /// <summary>
        /// 获取商户列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="key">商户名称、别名、拼音、二级业态</param>
        /// <param name="floorID">楼层</param>
        /// <param name="commercialTypeID">业态</param>
        /// <param name="orderField">排序字段,1:默认排序; 2：点赞最多; 3：优惠优先; 4：团购优先; 5：活动优先; 6:名称A-Z; 7：名称Z-A</param>
        /// <param name="orderDirect">排序方向，1：升序，-1：降序</param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <param name="isFoodDefaultOrder">是否是美食的默认排序</param>
        /// <returns></returns>
        public async Task<List<Shop>> GetList(long mallID, string key = null, int? blockID = null, int? floorID = null, long? commercialTypeID = 0, int? orderField = 1, int? orderDirect = 1, int pageIndex = 1, int pageSize = 10, long? subCommercialTypeID = 0, List<long> SubCommercialTypeIDList = null, ShopMode? shopMode = ShopMode.RealityShop, bool isFoodDefaultOrder = false,string tag="")
        {
            var filter = GetFilter(mallID, key, blockID, floorID, commercialTypeID, orderDirect, subCommercialTypeID, SubCommercialTypeIDList, shopMode,tag);
            //this.Render(filter)

            //排序
            SortDefinition<Shop> sortBy = null;// Sort.Descending(x => x.Rank).Ascending(x => x.PinYin);

            switch (orderField)
            {
                case 1://默认排序按权重
                    if (!isFoodDefaultOrder)
                        sortBy = Sort.Descending(x => x.Rank).Ascending(x => x.PinYin).Descending(x => x.UpdateTime);
                    else
                    {
                        sortBy = null;
                    }
                    break;
                case 2://点赞最多
                    sortBy = Sort.Descending(x => x.PraiseSum).Descending(x => x.Rank).Ascending(x => x.PinYin).Descending(x => x.UpdateTime);
                    break;
                case 3://优惠
                    sortBy = Sort.Descending(x => x.HasPromotion).Descending(x => x.Rank).Ascending(x => x.PinYin).Descending(x => x.UpdateTime);
                    break;
                case 4: //团购
                    sortBy = Sort.Descending(x => x.HasGroupon).Descending(x => x.Rank).Ascending(x => x.PinYin).Descending(x => x.UpdateTime);
                    break;
                case 5:// 活动优先
                    sortBy = Sort.Descending(x => x.HasActivity).Descending(x => x.Rank).Ascending(x => x.PinYin).Descending(x => x.UpdateTime);
                    break;
                case 6:// 名称A-Z
                    sortBy = Sort.Ascending(x => x.PinYin).Descending(x => x.UpdateTime);
                    break;
                case 7:// 名称Z-A
                    sortBy = Sort.Descending(x => x.PinYin).Descending(x => x.UpdateTime);
                    break;
            }

            var projection = Projection.Exclude(nameof(Shop.Desc));

            var list = await GetListAsync(filter, projection, sortBy, pageSize, (pageIndex - 1) * pageSize);
            return list;
        }

        /// <summary>
        /// 获取商户列表总条数
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="key"></param>
        /// <param name="floorID"></param>
        /// <param name="commercialTypeID"></param>
        /// <param name="orderField"></param>
        /// <param name="orderDirect"></param>
        /// <returns></returns>
        public async Task<long> GetCount(long mallID, string key = null, int? blockID = null, int? floorID = null, long? commercialTypeID = 0, int? orderField = 1, int? orderDirect = 1)
        {
            var filter = GetFilter(mallID, key, blockID, floorID, commercialTypeID, orderDirect);
            long count = await CountAsync(filter);
            return count;
        }

        public FilterDefinition<Shop> GetFilter(long mallID, string key = null, int? blockID = null, int? floorID = null, long? commercialTypeID = 0, int? orderDirect = 1, long? subCommercialTypeID = 0, List<long> SubCommercialTypeIDList = null, ShopMode? shopMode = ShopMode.RealityShop,string tag="")
        {
            List<FilterDefinition<Shop>> filterList = new List<FilterDefinition<Shop>>();
            filterList.Add(Filter.Eq(nameof(Shop.MallID), mallID));
            filterList.Add(Filter.Eq(nameof(Shop.Status), Status.Normal));
            filterList.Add(Filter.Ne(nameof(Shop.ShelfOff), true));
            if (!string.IsNullOrWhiteSpace(key))
            {
                filterList.Add(Filter.Or(
                    Filter.Where(t => t.Name.ToLower().Contains(key.ToLower())),
                    Filter.Where(t => t.SecondaryName.ToLower().Contains(key.ToLower())),
                    Filter.Where(t => t.PinYin.ToLower().Contains(key.ToLower())),
                    Filter.Where(t => t.SubCommercialTypeName.ToLower().Contains(key.ToLower())),
                    Filter.Where(t => t.TagList.Any(x => x.ToLower().Contains(key.ToLower())))
                    ));
            }
            if (blockID.HasValue)
            {
                filterList.Add(Filter.Eq(t => t.BlockID, blockID.Value));
            }
            if (floorID.HasValue)
            {
                filterList.Add(Filter.ElemMatch(t => t.ShopFloorList, v => v.FloorID == floorID.Value));
                //filterList.Add(Filter.ElemMatch("ShopFloorList", (new FilterDefinitionBuilder<Shop>()).In("FloorID", new BsonArray(new List<int> { floorID.Value }))));
            }
            if (commercialTypeID.HasValue && commercialTypeID.Value != 0)
            {
                filterList.Add(Filter.Eq(nameof(Shop.CommercialTypeID), commercialTypeID.Value));
            }
            if (subCommercialTypeID.HasValue && subCommercialTypeID.Value != 0)
            {
                filterList.Add(Filter.Eq(nameof(Shop.SubCommercialTypeID), subCommercialTypeID.Value));
            }
            if (SubCommercialTypeIDList != null && SubCommercialTypeIDList.Count > 0)
            {
                filterList.Add(Filter.In(nameof(Shop.SubCommercialTypeID), SubCommercialTypeIDList));
            }
            if (shopMode.HasValue)
            {
                filterList.Add(Filter.Eq(nameof(Shop.ShopMode), shopMode));
            }
            if (!string.IsNullOrEmpty(tag))
            {
                filterList.Add(Filter.Where(t => t.TagList.Any(x => x.ToLower().Contains(tag.ToLower()))));
            }

            var filter = Filter.And(filterList);
            return filter;
        }

        #region 修改商户被赞数量
        /// <summary>
        /// 修改商户被赞数量(点赞+1)
        /// </summary>
        /// <param name="shopId"></param>
        /// <param name="plusOrMinus"></param>
        /// <returns></returns>
        public async Task<long> ModifyPraiseSum(long shopId, int plusOrMinus)
        {
            var returnModel = await FindOneAndUpdateAsync(x => x.ID == shopId, u => u.Inc(x => x.PraiseSum, plusOrMinus));
            if (returnModel != null)
            {
                return returnModel.PraiseSum;
            }
            else
            {
                return 0;
            }
        }
        #endregion 

        /// <summary>
        /// 获取该商户的点赞总数
        /// </summary>
        /// <param name="shopId"></param>
        /// <returns></returns>
        public async Task<long> GetPraiseSum(long shopId)
        {
            var result = await GetAsync(x => x.ID == shopId);
            if (result != null)
            {
                return result.PraiseSum;
            }
            else
            {
                return 0;
            }
        }

        /// <summary>
        /// 通过商场的id和指定类型，获取商户列表
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="shopType">商户类型</param>
        /// <returns></returns>
        public async Task<List<Shop>> GetListByMallIDAndShopType(long mallID, ShopType shopType)
        {
            var filter = Filter.And(Filter.Where(x => x.MallID == mallID && x.ShopType == shopType && x.Status == Status.Normal));
            return await base.GetListAsync(filter, null, Sort.Ascending(s => s.Name));
        }

        /// <summary>
        /// 根据mallid和shopid获取商户详情
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="shopID"></param>
        /// <returns></returns>
        public async Task<Shop> GetByMallIDAndShopID(long mallID, long shopID)
        {
            List<FilterDefinition<Shop>> filterList = new List<FilterDefinition<Shop>>();
            filterList.Add(Filter.Eq(nameof(Shop.MallID), mallID));
            filterList.Add(Filter.Eq(nameof(Shop.ID), shopID));
            filterList.Add(Filter.Ne(nameof(Shop.ShelfOff), true));

            return await base.GetAsync(Filter.And(filterList));
        }
         
        /// <summary>
        /// 获取收藏的商户列表信息
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="favIDList"></param>
        /// <returns></returns>
        public async Task<List<Shop>> GetListByFavorite(long mallID, IEnumerable<long> favIDList)
        {
            var filter = Filter.Where(x => favIDList.Contains(x.ID) && x.MallID == mallID);
            var projection = Projection.Exclude(nameof(Shop.Desc));
            return await GetListAsync(filter, projection);
        }

        /// <summary>
        /// 通过shopIdList获取商户信息
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="shopIDList"></param>
        /// <returns></returns>
        public async Task<List<Shop>> GetListByShopIdList(long mallID,List<long> shopIDList) {
            var filter = Filter.Where(x => shopIDList.Contains(x.ID) && x.MallID == mallID);
            return await GetListAsync(filter);
        }
    }
}
