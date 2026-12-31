using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.YXCMEGA;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Repository.YXCMEGA
{
    public class YXCOwnerMemberRepository : MLong_CustomRepostory<YXCOwnerMember>
    {

        public async Task<Tuple<List<YXCOwnerMember>, long>> GetTupleOwnerMember(long MallID, string Mobile, string FullName, string CompanyName, string TagName, string CRMTagName, int pageIndex, int pageSize
            , DateTime? StartTime, DateTime? EndTime)
        {

            var filter = Filter.Where(x => x.MallID == MallID && !x.IsDel);
            if (!string.IsNullOrEmpty(Mobile))
            {
                filter = Filter.And(filter, Filter.Where(x => x.Mobile == Mobile));
            }
            if (!string.IsNullOrEmpty(FullName))
            {
                filter = Filter.And(filter, Filter.Where(x => x.FullName.Contains(FullName)));
            }
            if (!string.IsNullOrEmpty(CompanyName))
            {
                filter = Filter.And(filter, Filter.Where(x => x.CompanyName.Contains(CompanyName)));
            }
            if (!string.IsNullOrEmpty(TagName))
            {
                try
                {
                    var tagID = long.Parse(TagName);
                    filter = Filter.And(filter, Filter.Where(x => x.TagName.Contains(TagName) || x.TagID == tagID));
                }
                catch (Exception ex)
                {
                    filter = Filter.And(filter, Filter.Where(x => x.TagName.Contains(TagName)));
                }
            }
            if (!string.IsNullOrEmpty(CRMTagName))
            {
                filter = Filter.And(filter, Filter.Where(x => x.CRMTagName.Contains(CRMTagName) || x.CRMTagID == CRMTagName));
            }
            if (StartTime.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(x => x.CreateTime >= StartTime));
            }
            if (EndTime.HasValue)
            {
                EndTime = EndTime.Value.AddDays(1);
                filter = Filter.And(filter, Filter.Where(x => x.CreateTime < EndTime));
            }
            var sort = Builders<YXCOwnerMember>.Sort.Descending(x => x.CreateTime);
            return await TupleList(filter, sort, pageIndex, pageSize);
        }
        /// <summary>
        /// 获取业主会员列表
        /// </summary>
        /// <param name="MallID"></param>
        /// <param name="Mobile"></param>
        /// <param name="FullName"></param>
        /// <param name="CompanyName"></param>
        /// <param name="TagName"></param>
        /// <param name="CRMTagName"></param>
        /// <param name="StartTime"></param>
        /// <param name="EndTime"></param>
        /// <returns></returns>
        public async Task<List<YXCOwnerMember>> GetOwnerMemberList(long MallID, string Mobile, string FullName, string CompanyName, string TagName, string CRMTagName , DateTime? StartTime, DateTime? EndTime)
        {
            var filter = Filter.Where(x => x.MallID == MallID && !x.IsDel);
            if (!string.IsNullOrEmpty(Mobile))
            {
                filter = Filter.And(filter, Filter.Where(x => x.Mobile == Mobile));
            }
            if (!string.IsNullOrEmpty(FullName))
            {
                filter = Filter.And(filter, Filter.Where(x => x.FullName.Contains(FullName)));
            }
            if (!string.IsNullOrEmpty(CompanyName))
            {
                filter = Filter.And(filter, Filter.Where(x => x.CompanyName.Contains(CompanyName)));
            }
            if (!string.IsNullOrEmpty(TagName))
            {
                try
                {
                    var tagID = long.Parse(TagName);
                    filter = Filter.And(filter, Filter.Where(x => x.TagName.Contains(TagName) || x.TagID == tagID));
                }
                catch (Exception ex)
                {
                    filter = Filter.And(filter, Filter.Where(x => x.TagName.Contains(TagName)));
                }
            }
            if (!string.IsNullOrEmpty(CRMTagName))
            {
                filter = Filter.And(filter, Filter.Where(x => x.CRMTagName.Contains(CRMTagName) || x.CRMTagID == CRMTagName));
            }
            if (StartTime.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(x => x.CreateTime >= StartTime));
            }
            if (EndTime.HasValue)
            {
                EndTime = EndTime.Value.AddDays(1);
                filter = Filter.And(filter, Filter.Where(x => x.CreateTime < EndTime));
            }
            var sort = Builders<YXCOwnerMember>.Sort.Descending(x => x.CreateTime);
            return await GetListAsync(filter,null, sort);
        }
    }
}
