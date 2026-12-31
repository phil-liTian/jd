using Mc.Mall.Entity;
using Mc.Mall.Enum;
using MongoDB.Driver;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.MP.Repository
{
    public class MallTagRepo : MallSPBaseRepository_Mongo<MallTag, long>
    {
        /// <summary>
        /// 获取列表
        /// </summary>
        /// <returns></returns>
        public async Task<List<MallTag>> GetList(long? mallId, long? groupId, string keyword, int? tagType, int? businessType, bool hasCommon, int pageIndex = 1, int pageSize = 10)
        {
            var filter = GetFilter(mallId, groupId, keyword, tagType, businessType, hasCommon, pageIndex, pageSize);
            var count = await CountAsync(filter);
            var list = await GetListAsync(filter, null, Sort.Descending(t => t.TagType).Descending(x => x.CreateTime), pageSize, (pageIndex - 1) * pageSize);
            return list;
        }

        /// <summary>
        /// 获取数量
        /// </summary>
        /// <returns></returns>
        public async Task<long> GetCount(long? mallId, long? groupId, string keyword, int? tagType, int? businessType, bool hasCommon, int pageIndex = 1, int pageSize = 10)
        {
            var filter = GetFilter(mallId, groupId, keyword, tagType, businessType, hasCommon, pageIndex, pageSize);
            var totalCount = await CountAsync(filter);
            return totalCount;
        }
        /// <summary>
        /// 组装查询条件
        /// </summary>
        /// <returns></returns>
        public FilterDefinition<MallTag> GetFilter(long? mallId, long? groupId, string keyword, int? tagType, int? businessType, bool hasCommon, int pageIndex, int pageSize)
        {
            List<FilterDefinition<MallTag>> filterList = new List<FilterDefinition<MallTag>>();

            filterList.Add(Filter.Eq(x => x.Status, Status.Normal));

            if (mallId.HasValue)
            {
                if (hasCommon)
                {
                    filterList.Add(Filter.In(x => x.MallID, new long?[] { mallId, 0 }));
                }
                else
                {
                    filterList.Add(Filter.Eq(x => x.MallID, mallId.Value));
                }
            }
            if (groupId.HasValue)
            {
                if (hasCommon)
                {
                    filterList.Add(Filter.In(x => x.GroupID, new long?[] { groupId, 0 }));
                }
                else
                {
                    filterList.Add(Filter.Eq(x => x.GroupID, groupId.Value));
                }

            }
            if (!string.IsNullOrEmpty(keyword))
            {
                keyword.Replace("+", "\\+");
                filterList.Add(Filter.Where(x => x.TagName.Contains(keyword)));
            }
            if (tagType.HasValue)
            {
                if (hasCommon)
                {
                    filterList.Add(Filter.In(x => x.TagType, new int[] { 1, tagType.Value }));
                }
                else
                {
                    filterList.Add(Filter.Gte(x => x.TagType, tagType.Value));
                }
            }
            if (businessType.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.BusinessType, businessType.Value));
            }
            var filter = Filter.And(filterList);
            return filter;
        }

        /// <summary>
        /// 校验重名
        /// </summary>
        /// <param name="tag"></param>
        /// <returns></returns>
        public async Task<bool> CheckNameExist(long? id, string name, long mallId)
        {
            var filter = Filter.Eq(x => x.MallID, mallId);
            filter &= Filter.Eq(x => x.TagName, name);
            filter &= Filter.Eq(x => x.Status, Status.Normal);
            if (id.HasValue)
            {
                filter &= Filter.Ne(x => x.ID, id.Value);
            }
            var tag = await GetAsync(filter);
            return tag != null;
        }
        /// <summary>
        /// 保存标签
        /// </summary>
        /// <param name="id">标签ID</param>
        /// <param name="标签名称"></param>
        /// <param name="mallID">商场ID</param>
        /// <param name="userID">用户ID</param>
        /// <param name="userName">用户名称</param>
        /// <returns></returns>
        public async Task<Tuple<int, string>> Save(long? id, string name, long mallId, long userID, string userName)
        {
            var exists = await CheckNameExist(id, name, mallId);
            if (exists)
            {
                return new Tuple<int, string>(2, "标签名重复");
            }

            if (id.HasValue && id > 0)
            {
                await FindOneAndUpdateAsync(x => x.ID == id,
                   Update
                   .Set(x => x.TagName, name)
                   .Set(x => x.UpdateTime, DateTime.Now)
                   .Set(x => x.UpdatorID, userID)
                   .Set(x => x.Updator, userName));
            }
            else
            {
                var tag = new MallTag
                {
                    MallID = mallId,
                    TagName = name,
                    Status = Status.Normal,
                    TagType = 3,
                    BusinessType = 1,
                    Creator = userName,
                    CreatorID = userID,
                    CreateTime = DateTime.Now,
                    Updator = userName,
                    UpdatorID = userID,
                    UpdateTime = DateTime.Now
                };
                await InsertAsync(tag);
            }
            return new Tuple<int, string>(1, string.Empty);
        }

        /// <summary>
        /// 删除标签
        /// </summary>
        /// <param name="id">标签ID</param>
        /// <param name="userID">用户ID</param>
        /// <param name="userName">用户名称</param>
        /// <returns></returns>
        public async Task<bool> Delete(long? id, long userID, string userName)
        {
            if (!id.HasValue)
            {
                return false;
            }

            await UpdateOneAsync(x => x.ID == id.Value,
                   Update
                   .Set(x => x.Status, Status.Deleted)
                   .Set(x => x.UpdateTime, DateTime.Now)
                   .Set(x => x.UpdatorID, userID)
                   .Set(x => x.Updator, userName));

            return true;
        }
    }
}
