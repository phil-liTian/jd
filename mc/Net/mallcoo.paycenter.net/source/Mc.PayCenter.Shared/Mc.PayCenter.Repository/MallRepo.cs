using MallCoo.Framework.MongoDB;
using Mc.Mall.Enum;
using Mc.PayCenter.Util;
using MongoDB.Bson;
using MongoDB.Driver;
using System.Linq.Expressions;

namespace Mc.PayCenter.Repository
{
    [DependencyIoc(typeof(MallRepo))]
    public class MallRepo
    {
        //private MallRepository_Mongo mallRepo = new MallRepository_Mongo();
        private SPMallRepository_Mongo spmallRepo = new SPMallRepository_Mongo();

        private Expression<Func<Mall.GeneralEntity.Mall, object>> includeFieldExp = x => new
        {
            x.Address,
            x.City,
            x.Contacts,
            x.ENName,
            x.GroupID,
            x.ID,
            x.Logo,
            x.Name,
            x.PinYin,
            x.Status,
            x.Location,
            x.FloorList
        };

        /// <summary>
        ///
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="includeFieldExp"></param>
        /// <param name="sortExp"></param>
        /// <param name="sortType"></param>
        /// <param name="hint"></param>
        /// <param name="readPreference"></param>
        /// <returns></returns>
        public Mall.GeneralEntity.Mall Get(long mallId, Expression<Func<Mall.GeneralEntity.Mall, object>> sortExp = null, SortType sortType = SortType.Ascending, BsonValue hint = null, ReadPreference readPreference = null)
        {
            if (Common.IsSPMall(mallId))
            {
                return spmallRepo.Get(mallId, includeFieldExp, sortExp, sortType, hint, readPreference);
            }
            return null;
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="filterExp"></param>
        /// <returns></returns>
        public List<Mall.GeneralEntity.Mall> GetList(Expression<Func<Mall.GeneralEntity.Mall, bool>> filterExp = null)
        {
            return spmallRepo.GetList(filterExp, includeFieldExp);
        }

        public List<Mall.GeneralEntity.Mall> GetAll()
        {
            var projection =
                SPMallRepository_Mongo.Projection.Include(nameof(Mall.GeneralEntity.Mall.ID))
                    .Include(nameof(Mall.GeneralEntity.Mall.Name));
            var sort = SPMallRepository_Mongo.Sort.Ascending(nameof(Mall.GeneralEntity.Mall.ID));
            var Filter = SPMallRepository_Mongo.Filter;
            var filter = Filter.Where(x => x.Status == Status.Normal || x.Status == Status.Freezed);
            return spmallRepo.GetList(filter, projection, sort);
        }

        /// <summary>
        /// 通过IDList查询
        /// </summary>
        /// <param name="idList"></param>
        /// <returns></returns>
        public List<string> GetNameByIDList(List<long> idList)
        {
            var SPFilter = SPMallRepository_Mongo.Filter;
            //var CMFilter = MallRepository_Mongo.Filter;
            var filter = SPFilter.In(nameof(Mall.GeneralEntity.Mall.ID), idList);
            //var cmsfilter = CMFilter.In(nameof(Mall.GeneralEntity.Mall.ID), idList);

            var projection = SPMallRepository_Mongo.Projection.Include(x => x.Name);
            //var projectionCms = MallRepository_Mongo.Projection.Include(x => x.Name);

            var list = spmallRepo.GetList(filter, projection);

            //list.AddRange(mallRepo.GetList(cmsfilter, projectionCms));

            List<string> returnList = new List<string>();
            if (list != null && list.Count > 0)
            {
                foreach (var item in list)
                {
                    returnList.Add(item.Name);
                }
            }

            return returnList;
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="includeFieldExp"></param>
        /// <param name="sortExp"></param>
        /// <param name="sortType"></param>
        /// <param name="hint"></param>
        /// <param name="readPreference"></param>
        /// <returns></returns>
        public List<Mall.GeneralEntity.Mall> GetList(string city, string name, int pageIndex = 1, int pageSize = 10)
        {
            var Filter = SPMallRepository_Mongo.Filter;
            var filter = Filter.Where(x => x.Status == Status.Normal);
            if (!string.IsNullOrEmpty(city))
            {
                //filter = filter & Filter.Where(x => x.City.StartsWith(city));
                filter = filter & Filter.In(x => x.City, city.Split(','));
            }
            if (!string.IsNullOrEmpty(name))
            {
                string lowerName = name.ToLower();
                filter = filter & Filter.Where(x => x.Name.ToLower().Contains(lowerName) || x.ENName.ToLower().Contains(lowerName) || x.PinYin.ToLower().Contains(lowerName));
            }

            var sort = SPMallRepository_Mongo.Sort.Ascending(x => x.PinYin);
            var list = spmallRepo.GetList(filter, sort: sort, limit: pageSize, skip: (pageIndex - 1) * pageSize);

            if (list.Count < pageSize)
            {
                //list.AddRange(mallRepo.GetList(filter, sort: sort, limit: pageSize - list.Count, skip: (pageIndex - 1) * pageSize));
            }

            return list;
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        public List<Mall.GeneralEntity.Mall> GetListByIds(IEnumerable<long> ids)
        {
            List<Mall.GeneralEntity.Mall> list = null;
            var Filter = SPMallRepository_Mongo.Filter;
            var filter = Filter.Where(x => x.Status == Status.Normal && ids.Contains(x.ID));

            list = spmallRepo.GetList(filter);
            //list.AddRange(mallRepo.GetList(filter));

            return list;
        }

        /// <summary>
        /// 根据获取集团groupid获取商场列表
        /// </summary>
        /// <param name="isSPMall">是否标准版商场中查找</param>
        /// <param name="groupid"></param>
        /// <param name="city"></param>
        /// <returns></returns>
        public List<Mall.GeneralEntity.Mall> GetGroupMallByGroupIDAndCity(bool isSPMall, long groupid, string city = null)
        {
            if (isSPMall)
            {
                var Filter = SPMallRepository_Mongo.Filter;
                var filter = Filter.Where(x => x.GroupID == groupid) & Filter.Where(x => x.Status == Status.Normal);
                if (!string.IsNullOrEmpty(city))
                {
                    filter = filter & Filter.Where(x => x.City.StartsWith(city));
                }
                return spmallRepo.GetList(filter);
            }
            return null;
        }

        //private class MallRepository_Mongo : MallBaseRepository_Mongo<Mall.GeneralEntity.Mall, long>
        //{
        //}

        private class SPMallRepository_Mongo : SPMallBaseRepository_Mongo<Mall.GeneralEntity.Mall, long>
        {
        }
    }

    public static class Common
    {
        ///
        /// <summary>
        /// 是否标准版商场
        /// </summary>
        public static bool IsSPMall(long mallID)
        {
            return mallID >= 10000;
        }

        ///
        /// <summary>
        /// 是否标准版商户
        /// </summary>
        public static bool IsSPShop(long shopID)
        {
            return shopID >= 500000;
        }
    }
}