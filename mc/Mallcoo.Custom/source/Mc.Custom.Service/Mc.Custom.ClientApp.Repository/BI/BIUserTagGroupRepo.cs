using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.BI;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Repository.BI
{
    public class BIUserTagGroupRepo : CustomBaseRepository_Mongo<BIUserTagGroup, long>
    {
        public async Task<BIUserTagGroup> GetTagGroupAsync(long mallId, string groupName, long? id)
        {
            var filter = Filter.Where(o => o.MallID == mallId && o.Name == groupName && !o.IsValue);
            if (id.HasValue)
            {
                filter = Filter.And(filter, Filter.Eq(o => o.ID, id.Value));
            }
            return await GetAsync(filter);
        }
        public async Task<BIUserTagGroup> GetTagValueAsync(long mallId, string value)
        {
            return await GetAsync(o => o.MallID == mallId && o.IsValue && o.Value == value);
        }
        public async Task<List<BIUserTagGroup>> GetTagGroupListAsync(long mallId, IEnumerable<string> groupNames = null)
        {
            var filter = Filter.Where(o => o.MallID == mallId && !o.IsValue && o.IsTagGroup);
            if (groupNames != null)
            {
                filter = Filter.And(filter, Filter.In(o => o.Name, groupNames));
            }
            return await GetListAsync(filter);
        }
        public async Task<List<BIUserTagGroup>> GetTagGroupAndTypeListAsync(long mallId, IEnumerable<string> groupNames = null)
        {
            var filter = Filter.Where(o => o.MallID == mallId && !o.IsValue);
            if (groupNames != null)
            {
                filter = Filter.And(filter, Filter.In(o => o.Name, groupNames));
            }
            return await GetListAsync(filter);
        }
        public async Task<List<BIUserTagGroup>> GetTagGroupValueListAsync(long mallId, IEnumerable<string> groupNames = null)
        {
            var filter = Filter.Where(o => o.MallID == mallId && o.IsValue);
            if (groupNames != null)
            {
                filter = Filter.And(filter, Filter.In(o => o.Name, groupNames));
            }
            return await GetListAsync(filter);
        }
        public async Task<List<BIUserTagGroup>> GetTagGroupValueListAsync(IEnumerable<long> mallIds, IEnumerable<string> groupNames = null)
        {
            var filter = Filter.Where(o => mallIds.Contains(o.MallID) && o.IsValue);
            if (groupNames != null)
            {
                filter = Filter.And(filter, Filter.In(o => o.Name, groupNames));
            }
            return await GetListAsync(filter);
        }
        public async Task<List<BIUserTagGroup>> GetTagGroupValueListAsync(string source, IEnumerable<string> groupNames = null)
        {
            var filter = Filter.Where(o => o.Source == source && o.IsValue);
            if (groupNames != null)
            {
                filter = Filter.And(filter, Filter.In(o => o.Name, groupNames));
            }
            return await GetListAsync(filter);
        }


        public async Task AddGroupAsync(BIUserTagGroup entity, IEnumerable<string> values)
        {
            //标签组没有值信息
            entity.Value = "";
            entity.IsValue = false;
            if (entity.ID == 0)
            {
                if (values != null && values.Count() > 0)
                {
                    entity.IsTagGroup = true;
                }
                var filter = Filter.Where(o => o.MallID == entity.MallID && o.Name == entity.Name && !o.IsValue);
                var _e = await FindOneAndUpdateAsync(filter, entity, isUpsert: true);
                entity.ID = _e.ID;
            }
            if (values != null)
            {
                foreach (var item in values)
                {
                    if (!string.IsNullOrWhiteSpace(item))
                    {
                        var a = await GetAsync(o => o.MallID == entity.MallID && o.PId == entity.ID && o.Name == entity.Name && o.IsValue && o.Value == item);
                        await FindOneAndUpdateAsync(o => o.MallID == entity.MallID && o.PId == entity.ID && o.Name == entity.Name && o.IsValue && o.Value == item, new BIUserTagGroup()
                        {
                            PId = entity.ID,
                            MallID = entity.MallID,
                            MallName = entity.MallName,
                            Name = entity.Name,
                            Name_En = entity.Name_En,
                            Value = item,
                            Source = entity.Source,
                            IsValue = true,
                        }, isUpsert: true);
                    }
                }
            }
        }

        public async Task AddGroupValueAsync(long mallId, long gId, string groupName, string value, string source)
        {
            var group = await GetTagGroupAsync(mallId, groupName, gId);
            var entity = new BIUserTagGroup()
            {
                PId = gId,
                MallID = group.MallID,
                MallName = group.MallName,
                Name = group.Name,
                Name_En = group.Name_En,
                Value = value,
            };
            if (!string.IsNullOrWhiteSpace(source))
            {
                entity.Source = source;
            }
            if (group != null)
            {
                await UpdateOneAsync(o => o.MallID == mallId && o.Name == group.Name && o.Value == value, entity);
            }
        }

        public async Task UpdateGroupAsync(BIUserTagGroup oldEntity, BIUserTagGroup entity)
        {
            var filter = Filter.Where(o => o.MallID == oldEntity.MallID && o.ID == oldEntity.ID);
            var updater = Update
                .Set(o => o.MallID, entity.MallID)
                .Set(o => o.PId, entity.PId)
                .Set(o => o.Name, entity.Name)
                .Set(o => o.Name_En, entity.Name_En)
                .Set(o => o.Source, entity.Source);
            await UpdateManyAsync(filter, updater, isUpsert: false);
        }
    }
}
