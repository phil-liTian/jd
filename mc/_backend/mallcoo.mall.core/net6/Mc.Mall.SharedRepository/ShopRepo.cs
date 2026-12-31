using MallCoo.Framework.MongoDB;
using Mc.Mall.Enum;
using MongoDB.Bson;
using MongoDB.Driver;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.SharedRepository
{
    public class ShopRepo
    {

        private class ShopRepository_Mongo : MallBaseRepository_Mongo<GeneralEntity.Shop, long>
        {

        }

        private class SPShopRepository_Mongo : SPMallBaseRepository_Mongo<GeneralEntity.Shop, long>
        {

        }

        private ShopRepository_Mongo shopRepo = new ShopRepository_Mongo();
        private SPShopRepository_Mongo spshopRepo = new SPShopRepository_Mongo();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="shopId"></param>
        /// <param name="includeFieldExp"></param>
        /// <param name="sortExp"></param>
        /// <param name="sortType"></param>
        /// <param name="hint"></param>
        /// <param name="readPreference"></param>
        /// <returns></returns>
        public GeneralEntity.Shop Get(long shopId, Expression<Func<GeneralEntity.Shop, object>> includeFieldExp = null, Expression<Func<GeneralEntity.Shop, object>> sortExp = null, SortType sortType = SortType.Ascending, BsonValue hint = null, ReadPreference readPreference = null)
        {
            if (Common.IsSPShop(shopId))
            {
                return spshopRepo.Get(shopId, includeFieldExp, sortExp, sortType, hint, readPreference);
            }
            else
            {
                return shopRepo.Get(shopId, includeFieldExp, sortExp, sortType, hint, readPreference);
            }
        }

        /// <summary>
        /// 根据商场ID获取商户列表
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="fields"></param>
        /// <param name="status">status</param>
        /// <returns></returns>
        public List<GeneralEntity.Shop> GetSuggestList(long mallId, string name, int pageIndex = 1, int pageSize = 10, string sortBy = "Name", SortType sortType = SortType.Ascending, List<long> exIds = null, List<long> shopIDList = null, bool isAllStatus = false)
        {
            List<GeneralEntity.Shop> list = null;
            var Filter = SPShopRepository_Mongo.Filter;
            var filter = Filter.Empty;
            if (!isAllStatus) {
                filter = filter & Filter.Eq(x => x.Status, Status.Normal);
            }
            
            MongoDB.Driver.SortDefinition<GeneralEntity.Shop> sort = null;
            switch (sortBy)
            {
                case nameof(GeneralEntity.Shop.ID):
                    sort = sortType == SortType.Ascending ? SPShopRepository_Mongo.Sort.Ascending(x => x.ID) : SPShopRepository_Mongo.Sort.Descending(x => x.ID);
                    break;
                default:
                    sort = sortType == SortType.Ascending ? SPShopRepository_Mongo.Sort.Ascending(x => x.Name) : SPShopRepository_Mongo.Sort.Descending(x => x.Name);
                    break;
            }
            if (mallId > 0)
            {
                filter = filter & Filter.Eq(x => x.MallID, mallId);
            }
            if (!string.IsNullOrEmpty(name))
            {
                filter = filter & Filter.Where(x => x.Name.Contains(name) || x.PinYin.Contains(name) || x.Address.Contains(name));
            }
            if (exIds != null && exIds.Count > 0)
            {
                filter = filter & Filter.Where(x => !exIds.Contains(x.ID));
            }
            if (shopIDList!=null && shopIDList.Count>0)
            {
                filter = filter & Filter.Where(x => shopIDList.Contains(x.ID));
            }

            //if (mallId.HasValue)
            //{
            //    filterList.Add(Filter.Eq(x => x.MallID, mallId.Value));
            //}
            //if (!string.IsNullOrEmpty(city))
            //{
            //    filterList.Add(Filter.Where(x => x.City.StartsWith(city)));
            //}
            //if (!string.IsNullOrEmpty(name))
            //{
            //    filterList.Add(Filter.Where(x => x.Name.Contains(name) || x.ENName.Contains(name) || x.PinYin.Contains(name) || x.Address.Contains(name)));
            //}
            //var filter = Filter.And(filterList);

            if (mallId > 0)
            {
                if (Common.IsSPMall(mallId))
                {
                    list = spshopRepo.GetList(filter, null, sort, pageSize, (pageIndex - 1) * pageSize);
                }
                else
                {
                    list = shopRepo.GetList(filter, null, sort, pageSize, (pageIndex - 1) * pageSize);
                }
            }
            else
            {
                list = spshopRepo.GetList(filter, null, sort, pageSize, (pageIndex - 1) * pageSize);
                if (list.Count < pageSize)
                {
                    list.AddRange(shopRepo.GetList(filter, sort: sort, limit: pageSize - list.Count, skip: (pageIndex - 1) * pageSize));
                }
            }

            return list;
        }

        public long GetCount(long mallId, string name, List<long> exIds = null, List<long> shopIDList = null)
        {
            var Filter = SPShopRepository_Mongo.Filter;
            var filter = Filter.Eq(x => x.Status, Status.Normal);
            //var 
            var sort = SPShopRepository_Mongo.Sort.Ascending(x => x.Name);
            if (mallId > 0)
            {
                filter = filter & Filter.Eq(x => x.MallID, mallId);
            }
            if (!string.IsNullOrEmpty(name))
            {
                filter = filter & Filter.Where(x => x.Name.Contains(name) || x.PinYin.Contains(name) || x.Address.Contains(name));
            }
            if (exIds != null && exIds.Count > 0)
            {
                filter = filter & Filter.Where(x => !exIds.Contains(x.ID));
            }
            if (shopIDList != null && shopIDList.Count > 0)
            {
                filter = filter & Filter.Where(x => shopIDList.Contains(x.ID));
            }
            long count = spshopRepo.Count(filter);
            return count;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        public List<GeneralEntity.Shop> GetListByIds(IEnumerable<long> ids)
        {
            List<GeneralEntity.Shop> list = null;

            list = spshopRepo.GetList(x => ids.Contains(x.ID));
            list.AddRange(shopRepo.GetList(x => ids.Contains(x.ID)));

            return list;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        public List<GeneralEntity.Shop> GetListByIds(long mallID, IEnumerable<long> ids, ShopType? shopType = null, Status? status = null)
        {
            List<GeneralEntity.Shop> list = new List<GeneralEntity.Shop>();
            if (Common.IsSPMall(mallID))//标准版商场
            {
                var Filter = SPShopRepository_Mongo.Filter;
                var filter = Filter.Where(x => ids.Contains(x.ID));
                if (shopType.HasValue)
                {
                    filter = filter & Filter.Where(x => x.ShopType == shopType.Value);
                }
                if (status.HasValue)
                {
                    filter = filter & Filter.Where(x => x.Status == status.Value);
                }
                else
                {
                    //默认查询不包含删除的
                    filter = filter & Filter.Ne(x => x.Status, Status.Deleted);
                }

                list = spshopRepo.GetList(filter);
            }
            else if (mallID > 0)//项目版商场
            {
                var Filter = ShopRepository_Mongo.Filter;
                var filter = Filter.Where(x => ids.Contains(x.ID));
                if (shopType.HasValue)
                {
                    filter = filter & Filter.Where(x => x.ShopType == shopType.Value);
                }
                if (status.HasValue)
                {
                    filter = filter & Filter.Where(x => x.Status == status.Value);
                }
                else
                {
                    //默认查询不包含删除的
                    filter = filter & Filter.Ne(x => x.Status, Status.Deleted);
                }
                list = shopRepo.GetList(filter);
            }
            else if (mallID == 0 && ids != null && ids.Count() > 0)//无商场
            {
                //标准版商户
                {
                    var spShopList = ids.Where(t => Common.IsSPShop(t)).ToList();
                    var Filter = SPShopRepository_Mongo.Filter;
                    var filter = Filter.Where(x => spShopList.Contains(x.ID));
                    if (shopType.HasValue)
                    {
                        filter = filter & Filter.Where(x => x.ShopType == shopType.Value);
                    }
                    if (status.HasValue)
                    {
                        filter = filter & Filter.Where(x => x.Status == status.Value);
                    }
                    else
                    {
                        //默认查询不包含删除的
                        filter = filter & Filter.Ne(x => x.Status, Status.Deleted);
                    }

                    list = spshopRepo.GetList(filter);
                }

                //项目版商户
                {
                    var ppShopList = ids.Where(t => Common.IsSPShop(t) == false).ToList();
                    var Filter = ShopRepository_Mongo.Filter;
                    var filter = Filter.Where(x => ppShopList.Contains(x.ID));
                    if (shopType.HasValue)
                    {
                        filter = filter & Filter.Where(x => x.ShopType == shopType.Value);
                    }
                    if (status.HasValue)
                    {
                        filter = filter & Filter.Where(x => x.Status == status.Value);
                    }
                    else
                    {
                        //默认查询不包含删除的
                        filter = filter & Filter.Ne(x => x.Status, Status.Deleted);
                    }
                    list.AddRange(shopRepo.GetList(filter));
                }
            }
            return list;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public List<GeneralEntity.Shop> GetList(long mallId, ShopType? shopType = null, Status? status = null)
        {
            List<GeneralEntity.Shop> list = null;
            if (Common.IsSPMall(mallId))
            {
                var Filter = SPShopRepository_Mongo.Filter;
                var filter = Filter.Where(x => x.MallID == mallId);
                if (shopType.HasValue)
                {
                    filter = filter & Filter.Where(x => x.ShopType == shopType.Value);
                }
                if (status.HasValue)
                {
                    filter = filter & Filter.Where(x => x.Status == status.Value);
                }
                else
                {
                    //默认查询不包含删除的
                    filter = filter & Filter.Ne(x => x.Status, Status.Deleted);
                }
                list = spshopRepo.GetList(filter);
            }
            else
            {
                var Filter = ShopRepository_Mongo.Filter;
                var filter = Filter.Where(x => x.MallID == mallId);
                if (shopType.HasValue)
                {
                    filter = filter & Filter.Where(x => x.ShopType == shopType.Value);
                }
                if (status.HasValue)
                {
                    filter = filter & Filter.Where(x => x.Status == status.Value);
                }
                else
                {
                    //默认查询不包含删除的
                    filter = filter & Filter.Ne(x => x.Status, Status.Deleted);
                }
                list = shopRepo.GetList(filter);
            }
            return list;
        }

        /// <summary>
        /// 获取商场商铺列表
        /// </summary>
        /// <param name="mallId">商场编号</param>
        /// <param name="status">商铺状态</param>
        /// <returns>商铺列表</returns>
        public List<GeneralEntity.Shop> GetList(long mallId, Status status)
        {
            List<GeneralEntity.Shop> list = null;
            if (Common.IsSPMall(mallId))
            {
                list = spshopRepo.GetList(x => x.MallID == mallId && x.Status == status);
            }
            else
            {
                list = shopRepo.GetList(x => x.MallID == mallId && x.Status == status);
            }
            return list;
        }

        /// <summary>
        /// 获取商场商铺列表
        /// </summary>
        /// <param name="mallId">商场编号</param>
        /// <param name="status">商铺状态</param>
        /// <returns>商铺列表</returns>
        public List<GeneralEntity.Shop> GetShopListByMallId(long mallId)
        {
            List<GeneralEntity.Shop> list = null;
            if (Common.IsSPMall(mallId))
            {
                var filter = SPShopRepository_Mongo.Filter.Where(x => x.MallID == mallId && x.Status == Status.Normal);
                var projection = SPShopRepository_Mongo.Projection.Include(x => x.ID).Include(x => x.Name).Include(x => x.CommercialTypeID).Include(x => x.CommercialTypeName).Include(x => x.Logo);
                //.Include(x=>x.HasPasswordForVerify);
                list = spshopRepo.GetList(filter: filter, projection: projection);
            }
            else
            {
                var filter = ShopRepository_Mongo.Filter.Where(x => x.MallID == mallId && x.Status == Status.Normal);
                var projection = ShopRepository_Mongo.Projection.Include(x => x.ID).Include(x => x.Name).Include(x => x.CommercialTypeID).Include(x => x.CommercialTypeName).Include(x => x.Logo);
                list = shopRepo.GetList(filter: filter, projection: projection);
            }
            return list;
        }

        /// <summary>
        /// 获取商场商铺数
        /// </summary>
        /// <param name="mallId">商场编号</param>
        /// <param name="status">商铺状态</param>
        /// <returns>商铺列表</returns>
        public long GetCount(long mallId, Status status)
        {
            if (Common.IsSPMall(mallId))
            {
                return spshopRepo.Count(x => x.MallID == mallId && x.Status == status);
            }
            else
            {
                return shopRepo.Count(x => x.MallID == mallId && x.Status == status);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        public GeneralEntity.Shop Get(long shopId)
        {
            //shopid=29159 为切库前和posbox绑定好的演示商户，后期作废
            if (Common.IsSPShop(shopId) || shopId == 29159)
            {
                return spshopRepo.Get(x => x.ID == shopId);
            }
            else
            {
                return shopRepo.Get(x => x.ID == shopId);
            }
        }

        /// <summary>
        /// GetMallIDByShopID
        /// </summary>
        /// <param name="ids"></param>zheli 
        /// <returns></returns>
        public long GetMallIDByShopID(long shopId)
        {
            GeneralEntity.Shop shop = null;
            if (Common.IsSPShop(shopId))
            {
                shop = spshopRepo.Get(x => x.ID == shopId, includeFieldExp: x => new { x.MallID });
            }
            else
            {
                shop = shopRepo.Get(x => x.ID == shopId, includeFieldExp: x => new { x.MallID });
            }

            if (shop != null)
                return shop.MallID;
            return 0;
        }

        /// <summary>
        /// 获取商场商铺名称
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public List<GeneralEntity.Shop> GetListByFields(long mallId)
        {
            List<GeneralEntity.Shop> list = null;
            if (Common.IsSPMall(mallId))
            {
                list = spshopRepo.GetList(x => x.MallID == mallId && x.Status == Status.Normal, fs => new { fs.Name });
            }
            else
            {
                list = shopRepo.GetList(x => x.MallID == mallId && x.Status == Status.Normal, fs => new { fs.Name });
            }
            return list;
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        public GeneralEntity.Shop GetShopByName(long mallId, string shopName)
        {
            if (Common.IsSPMall(mallId))
            {
                return spshopRepo.Get(x => x.MallID == mallId && x.Name == shopName);
            }
            else
            {
                return shopRepo.Get(x => x.MallID == mallId && x.Name == shopName);
            }
        }

        /// <summary>
        /// 获取商场商铺列表
        /// </summary>
        /// <param name="mallId">商场编号</param>
        /// <param name="status">商铺状态</param>
        /// <param name="keyWord">关键字</param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns>商铺列表</returns>
        public List<GeneralEntity.Shop> GetList(long mallId, Status status, string keyWord = null, int pageIndex = 1, int pageSize = 10)
        {
            List<GeneralEntity.Shop> list = null;
            var filter = Builders<GeneralEntity.Shop>.Filter.Where(x => x.MallID == mallId && x.Status == status);

            if (!string.IsNullOrWhiteSpace(keyWord))
            {
                filter = Builders<GeneralEntity.Shop>.Filter.Where(x => x.MallID == mallId && x.Status == status && (x.Name.Contains(keyWord) || x.PinYin.Contains(keyWord)));
            }

            if (Common.IsSPMall(mallId))
            {
                list = spshopRepo.GetList(filter, limit: pageSize, skip: pageSize * (pageIndex - 1));
            }
            else
            {
                list = shopRepo.GetList(filter, limit: pageSize, skip: pageSize * (pageIndex - 1));
            }
            return list;
        }

        /// <summary>
        /// 根据商场ID获取商户列表[查询正常与冻结]
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="fields"></param>
        /// <param name="status">status</param>
        /// <returns></returns>
        public List<GeneralEntity.Shop> GetSuggestListV2(long mallId, string name, int pageIndex = 1, int pageSize = 10, string sortBy = "Name", SortType sortType = SortType.Ascending, List<long> exIds = null, List<long> shopIDList = null, bool isAllStatus = false)
        {
            List<GeneralEntity.Shop> list = null;
            var Filter = SPShopRepository_Mongo.Filter;
            var filter = Filter.Empty;
            if (!isAllStatus)
            {
                //filter = filter & Filter.Eq(x => x.Status, Status.Normal);
                filter = Filter.And(
                                filter,
                                Filter.Or(
                                       Filter.Eq(x => x.Status , Status.Normal),
                                       Filter.Eq(x => x.Status , Status.Freezed)
                                    )
                    );
            }

            MongoDB.Driver.SortDefinition<GeneralEntity.Shop> sort = null;
            switch (sortBy)
            {
                case nameof(GeneralEntity.Shop.ID):
                    sort = sortType == SortType.Ascending ? SPShopRepository_Mongo.Sort.Ascending(x => x.ID) : SPShopRepository_Mongo.Sort.Descending(x => x.ID);
                    break;
                default:
                    sort = sortType == SortType.Ascending ? SPShopRepository_Mongo.Sort.Ascending(x => x.Name) : SPShopRepository_Mongo.Sort.Descending(x => x.Name);
                    break;
            }
            if (mallId > 0)
            {
                filter = filter & Filter.Eq(x => x.MallID, mallId);
            }
            if (!string.IsNullOrEmpty(name))
            {
                filter = filter & Filter.Where(x => x.Name.Contains(name) || x.PinYin.Contains(name) || x.Address.Contains(name));
            }
            if (exIds != null && exIds.Count > 0)
            {
                filter = filter & Filter.Where(x => !exIds.Contains(x.ID));
            }
            if (shopIDList != null && shopIDList.Count > 0)
            {
                filter = filter & Filter.Where(x => shopIDList.Contains(x.ID));
            }

            if (mallId > 0)
            {
                if (Common.IsSPMall(mallId))
                {
                    list = spshopRepo.GetList(filter, null, sort, pageSize, (pageIndex - 1) * pageSize);
                }
                else
                {
                    list = shopRepo.GetList(filter, null, sort, pageSize, (pageIndex - 1) * pageSize);
                }
            }
            else
            {
                list = spshopRepo.GetList(filter, null, sort, pageSize, (pageIndex - 1) * pageSize);
                if (list.Count < pageSize)
                {
                    list.AddRange(shopRepo.GetList(filter, sort: sort, limit: pageSize - list.Count, skip: (pageIndex - 1) * pageSize));
                }
            }

            return list;
        }
    }
}
