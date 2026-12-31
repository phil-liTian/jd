using Mc.Custom.ClientApp.Repository.BI;
using Mc.Custom.Entity.BI;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.BI
{
    public class BIUserTagService
    {
        Lazy<BIUserTagGroupRepo> TagGroupRepo => new Lazy<BIUserTagGroupRepo>();

        public async Task AddTagGroupAsync(BIUserTagGroup group, IEnumerable<string> values = null)
        {
            await TagGroupRepo.Value.AddGroupAsync(group, values);
        }
        public async Task AddTagValueAsync(long mallId, long gid, string groupName, string value, string source = "")
        {
            await TagGroupRepo.Value.AddGroupValueAsync(mallId, gid, groupName, value, source);
        }
        public async Task AddTagGroupAndValueAsync(BIUserTagGroup tag, string groupName = null)
        {
            if (!string.IsNullOrWhiteSpace(groupName))
            {
                var parentGroup = await GetTagGroupAsync(tag.MallID, groupName);
                tag.PId = parentGroup.ID;
            }
            if (string.IsNullOrWhiteSpace(tag.Value))
            {
                await AddTagGroupAsync(tag);
            }
            else
            {

                await AddTagGroupAsync(tag, new[] { tag.Value });
            }
        }

        public async Task<BIUserTagGroup> GetTagGroupAsync(long mallId, string groupName, long? gid = null)
        {
            return await TagGroupRepo.Value.GetTagGroupAsync(mallId, groupName, gid);
        }
        public async Task<BIUserTagGroup> GetTagValueAsync(long mallId, string value)
        {
            return await TagGroupRepo.Value.GetTagValueAsync(mallId, value);
        }
        public async Task<List<BIUserTagGroup>> GetTagGroupListAsync(long mallId, IEnumerable<string> groupNames = null)
        {
            return await TagGroupRepo.Value.GetTagGroupListAsync(mallId, groupNames);
        }
        public async Task<List<BIUserTagGroup>> GetTagGroupAndTypeListAsync(long mallId, IEnumerable<string> groupNames = null)
        {
            return await TagGroupRepo.Value.GetTagGroupAndTypeListAsync(mallId, groupNames);
        }
        public async Task<List<BIUserTagGroup>> GetTagGroupValueListAsync(long mallId, IEnumerable<string> groupNames = null)
        {
            return await TagGroupRepo.Value.GetTagGroupValueListAsync(mallId, groupNames);
        }


        public async Task<Dictionary<string, List<BIUserTagGroup>>> GetTagGroupDicByGroupNameKeyAsync(long mallId, IEnumerable<string> groupNames = null)
        {
            var list = await TagGroupRepo.Value.GetTagGroupListAsync(mallId, groupNames);
            return list.GroupBy(o => o.Name).ToDictionary(o => o.Key, o => o.ToList());
        }
        public async Task<Dictionary<string, BIUserTagGroup>> GetTagGroupValueDicByValueKeyAsync(long mallId, IEnumerable<string> groupNames = null)
        {
            var list = await TagGroupRepo.Value.GetTagGroupValueListAsync(mallId, groupNames);
            return list.GroupBy(o => o.Value).ToDictionary(o => o.Key, o => o.First());
        }
        public async Task<Dictionary<string, BIUserTagGroup>> GetTagGroupValueDicByValueKeyAsync(IEnumerable<long> mallIds, IEnumerable<string> groupNames = null)
        {
            var list = await TagGroupRepo.Value.GetTagGroupValueListAsync(mallIds, groupNames);
            return list.GroupBy(o => o.Value).ToDictionary(o => o.Key, o => o.First());
        }

        public async Task<Dictionary<string, BIUserTagGroup>> GetTagGroupValueDicByValueKeyAsync(string source, IEnumerable<string> groupNames = null)
        {
            var list = await TagGroupRepo.Value.GetTagGroupValueListAsync(source, groupNames);
            return list.GroupBy(o => o.Value).ToDictionary(o => o.Key, o => o.First());
        }
    }
}
