using MallCoo.Framework.MongoDB;
using Mc.Content.BaseRepository.Mongo;
using Mc.Mall.Enum;
using Mc.Mall.GeneralEntity;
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
    public class MallRepo
    {
        private MallRepository_Mongo mallRepo = new MallRepository_Mongo();
        private SPMallRepository_Mongo spmallRepo = new SPMallRepository_Mongo();
        private Expression<Func<GeneralEntity.Mall, object>> includeFieldExp = x => new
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
        public GeneralEntity.Mall Get(long mallId, Expression<Func<GeneralEntity.Mall, object>> sortExp = null, SortType sortType = SortType.Ascending, BsonValue hint = null, ReadPreference readPreference = null)
        {
            if (Common.IsSPMall(mallId))
            {
                return spmallRepo.Get(mallId, includeFieldExp, sortExp, sortType, hint, readPreference);
            }
            else
            {
                return mallRepo.Get(mallId, includeFieldExp, sortExp, sortType, hint, readPreference);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="filterExp"></param>
        /// <returns></returns>
        public List<GeneralEntity.Mall> GetList(Expression<Func<GeneralEntity.Mall, bool>> filterExp = null)
        {
            var list = mallRepo.GetList(filterExp, includeFieldExp);
            var list2 = spmallRepo.GetList(filterExp, includeFieldExp);

            list.AddRange(list2);

            return list;
        }

        public List<GeneralEntity.Mall> GetMallItem(long groupId, List<long> mallIdList)
        {
            var Filter = SPMallRepository_Mongo.Filter;
            var filter = Filter.Eq(x => x.GroupID, groupId);
            if (mallIdList != null && mallIdList.Count > 0)
            {
                filter = filter & Filter.In(x => x.ID, mallIdList);
            }
            var projection = SPMallRepository_Mongo.Projection.Include(x => x.ID).Include(x => x.Name).
                Include(x => x.SubGroupID).Include(x => x.SubGroupName)
                .Include(x => x.GroupID).Include(x => x.GroupName);
            return spmallRepo.GetList(filter, projection);
        }

        public List<GeneralEntity.Mall> GetSPList(List<long> idList)
        {
            return spmallRepo.GetList(t => idList.Contains(t.ID), includeFieldExp);
        }
        /// <summary>
        /// 查询用户所管理的商场
        /// </summary>
        /// <param name="idList"></param>
        /// <returns></returns>
        public List<GeneralEntity.Mall> GetMallByCmsUser(List<long> idList)
        {
            var Filter = SPMallRepository_Mongo.Filter;
            var filter = Filter.Eq(x => x.Status, Status.Normal);
            if (idList != null && idList.Count > 0)
            {
                filter = filter & Filter.Where(x => idList.Contains(x.ID));
            }
            var include = SPMallRepository_Mongo.Projection
                .Include(x => x.ID)
                .Include(x => x.Name)
                .Include(x => x.GroupID)
                .Include(x => x.ENName)
                .Include(x => x.PinYin)
                .Include(x => x.Logo);
            return spmallRepo.GetList(filter, include);
        }

        /// <summary>
        /// 通过IDList查询
        /// </summary>
        /// <param name="idList"></param>
        /// <returns></returns>
        public List<string> GetNameByIDList(List<long> idList)
        {
            var SPFilter = SPMallRepository_Mongo.Filter;
            var CMFilter = MallRepository_Mongo.Filter;
            var filter = SPFilter.In(nameof(GeneralEntity.Mall.ID), idList);
            var cmsfilter = CMFilter.In(nameof(GeneralEntity.Mall.ID), idList);

            var projection = SPMallRepository_Mongo.Projection.Include(x => x.Name);
            var projectionCms = MallRepository_Mongo.Projection.Include(x => x.Name);

            var list = spmallRepo.GetList(filter, projection);

            list.AddRange(mallRepo.GetList(cmsfilter, projectionCms));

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
        /// 根据IDList与商场名称查询
        /// </summary>
        /// <param name="idList">ID集合</param>
        /// <param name="name">商场名称</param>
        /// <param name="limit">查询记录数量</param>
        /// <returns></returns>
        public List<GeneralEntity.Mall> GetListByNameAIDList(List<long> idList, string name, int limit = 10)
        {
            var Filter = SPMallRepository_Mongo.Filter;
            var filter = Filter.Where(x => x.Status == Status.Normal) & Filter.In(nameof(GeneralEntity.Mall.ID), idList);
            if (!string.IsNullOrEmpty(name))
            {
                filter = filter & Filter.Where(x => x.Name.Contains(name));
            }
            var list = spmallRepo.GetList(filter, limit: limit);
            if (list.Count < limit)
            {
                list.AddRange(mallRepo.GetList(filter, limit: (limit - list.Count)));
            }
            return list;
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
        public List<GeneralEntity.Mall> GetList(string city, string name, int pageIndex = 1, int pageSize = 10)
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

            var sort = SPMallRepository_Mongo.Sort.Ascending(x => x.Name);
            var list = spmallRepo.GetList(filter, sort: sort, limit: pageSize, skip: (pageIndex - 1) * pageSize);

            if (list.Count < pageSize)
            {
                list.AddRange(mallRepo.GetList(filter, sort: sort, limit: pageSize - list.Count, skip: (pageIndex - 1) * pageSize));
            }

            return list;
        }

        /// <summary>
        /// 查找商场集合
        /// </summary>
        /// <param name="ids">商场ID列表</param>
        /// <returns></returns>
        public List<GeneralEntity.Mall> GetListByIds(IEnumerable<long> ids)
        {
            List<GeneralEntity.Mall> list = null;
            var Filter = SPMallRepository_Mongo.Filter;
            var filter = Filter.Where(x => x.Status == Status.Normal && ids.Contains(x.ID));

            list = spmallRepo.GetList(filter);
            list.AddRange(mallRepo.GetList(filter));

            return list;
        }
        /// <summary>
        /// 查找商场集合(关联集团子集团)
        /// </summary>
        /// <param name="mallIds">商场ID列表</param>
        /// <param name="subGroupIds">子集团ID</param>
        /// <param name="groupIds">子集团ID</param>
        /// <returns></returns>
        public List<GeneralEntity.Mall> GetMallWithGroup(List<long> mallIds = null, List<long?> subGroupIds = null, List<long?> groupIds = null)
        {
            List<GeneralEntity.Mall> list = null;
            var Filter = SPMallRepository_Mongo.Filter;
            var filter = Filter.Where(x => x.Status != Status.Deleted);
            if (mallIds != null && mallIds.Count != 0)
            {
                filter = Filter.And(filter, Filter.Where(x => mallIds.Contains(x.ID)));
            }
            if (subGroupIds != null && subGroupIds.Count != 0)
            {
                filter = Filter.And(filter, Filter.Where(x => x.SubGroupID != null && subGroupIds.Contains(x.SubGroupID)));
            }
            if (groupIds != null && groupIds.Count != 0)
            {
                filter = Filter.And(filter, Filter.Where(x => x.GroupID != null && groupIds.Contains(x.GroupID)));
            }
            var project = SPMallRepository_Mongo.Projection.Include(x => x.ID).Include(x => x.Name).Include(x => x.Logo).Include(x => x.GroupID).Include(x => x.SubGroupID);
            list = spmallRepo.GetList(filter: filter, projection: project);
            list.AddRange(mallRepo.GetList(filter: filter, projection: project));
            return list;
        }

        /// <summary>
        /// 查询非删除的商场集合
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        public List<GeneralEntity.Mall> GetMallListByIds(IEnumerable<long> ids)
        {
            List<GeneralEntity.Mall> list = null;
            var Filter = SPMallRepository_Mongo.Filter;
            var filter = Filter.Where(x => (x.Status == Status.Normal || x.Status == Status.Freezed) && ids.Contains(x.ID));

            list = spmallRepo.GetList(filter);
            list.AddRange(mallRepo.GetList(filter));

            return list;
        }
        /// <summary>
        /// 根据获取集团groupid获取商场列表
        /// </summary>
        /// <param name="isSPMall">是否标准版商场中查找</param>
        /// <param name="groupid"></param>
        /// <param name="city"></param>
        /// <returns></returns>
        public List<GeneralEntity.Mall> GetGroupMallByGroupIDAndCity(bool isSPMall, long groupid, string city = null)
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
            else
            {
                var CMFilter = MallRepository_Mongo.Filter;
                var filter = CMFilter.Where(x => x.GroupID == groupid) & CMFilter.Where(x => x.Status == Status.Normal);
                if (!string.IsNullOrEmpty(city))
                {
                    filter = filter & CMFilter.Where(x => x.City.StartsWith(city));
                }
                return mallRepo.GetList(filter);
            }
        }

        /// <summary>
        /// 查询所有非删除的商场集合
        /// </summary>
        /// <returns></returns>
        public List<GeneralEntity.Mall> GetAllMallList()
        {
            List<GeneralEntity.Mall> list = null;
            var Filter = SPMallRepository_Mongo.Filter;
            var filter = Filter.Where(x => (x.Status != Status.Deleted));

            list = spmallRepo.GetList(filter);
            list.AddRange(mallRepo.GetList(filter));

            return list;
        }

        public List<GeneralEntity.Mall> GetSpList()
        {
            var _projection = SPMallRepository_Mongo.Projection;
            var projection = _projection.Include(nameof(GeneralEntity.Mall.ID)).Include(nameof(GeneralEntity.Mall.Name));
            return spmallRepo.GetList(null, projection);
        }

        private class MallRepository_Mongo : MallcooBaseRepository_Mongo<GeneralEntity.Mall, long>
        {

        }


        private class SPMallRepository_Mongo : MallSPBaseRepository_Mongo<GeneralEntity.Mall, long>
        {

        }
    }
}
