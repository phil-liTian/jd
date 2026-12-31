using Mc.Tuan.BaseRepository;
using Mc.Tuan.Entity;
using Mc.Tuan.Enum;
using Mc.Tuan.Util;
using MongoDB.Driver;

namespace Mc.Tuan.MP.Repository
{
    [DependencyIoc(typeof(GroupFoundRepository))]
    public class GroupFoundRepository : BaseRepository_Mongo<GroupFound, long>
    {
        // <summary>
        /// 查询条件
        /// </summary>
        private FilterDefinition<GroupFound> filter;
        /// <summary>
        /// 获取拼单中的拼团(待开团,拼团中)
        /// </summary>
        /// <returns></returns>
        public async Task<List<GroupFound>> GetSpellingGroups(long mallID, long tuanId)
        {
            List<FilterDefinition<GroupFound>> filterList = new List<FilterDefinition<GroupFound>>();
            filterList.Add(Filter.Where(x => x.MallId == mallID && x.TuanId== tuanId));
            filterList.Add(Filter.Where(x => x.GroupStatus == GroupStatus.Spelling || x.GroupStatus == GroupStatus.WaitOpen && x.CreateTime > DateTime.Now.AddMinutes(-15)));
            filter = Filter.And(filterList);
            return await base.GetListAsync(filter: filter);
        }

        /// <summary>
        /// 获取拼团列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="beginTime"></param>
        /// <param name="endTime"></param>
        /// <param name="openBeginTime"></param>
        /// <param name="openEndTime"></param>
        /// <param name="keyword"></param>
        /// <param name="id"></param>
        /// <param name="mobile"></param>
        /// <param name="masterPriceType"></param>
        /// <param name="foundGroupWay"></param>
        /// <param name="groupStatus"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<Tuple<List<GroupFound>, long>> GetGroupOrderList(long mallID, string beginTime, string endTime, string openBeginTime, string openEndTime, string keyword, string id, string mobile, string masterPriceType, string foundGroupWay, string groupStatus, int pageIndex, int pageSize)
        {
            long count = await GetFilter(mallID, beginTime, endTime, openBeginTime, openEndTime, keyword, id, mobile, masterPriceType, foundGroupWay, groupStatus);
            var list = await base.GetListAsync(filter, null, Sort.Descending(x => x.ID), pageSize, (pageIndex - 1) * pageSize);
            return new Tuple<List<GroupFound>, long>(list, count);
        }



        /// <summary>
        /// 查询条件整合
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="beginTime"></param>
        /// <param name="endTime"></param>
        /// <param name="openBeginTime"></param>
        /// <param name="openEndTime"></param>
        /// <param name="keyword"></param>
        /// <param name="id"></param>
        /// <param name="mobile"></param>
        /// <param name="masterPriceType"></param>
        /// <param name="foundGroupWay"></param>
        /// <param name="groupStatus"></param>
        /// <returns></returns>
        public async Task<long> GetFilter(long mallID, string beginTime = "", string endTime = "", string openBeginTime = "", string openEndTime = "", string keyword = "", string id = "", string mobile = "", string masterPriceType = "",string foundGroupWay = "", string groupStatus = "")
        {
            List<FilterDefinition<GroupFound>> filterList = new List<FilterDefinition<GroupFound>>();
            filterList.Add(Filter.Where(x => x.MallId == mallID));
            if (!string.IsNullOrEmpty(beginTime))
            {
                filterList.Add(Filter.Where(x => x.FormSuccessTime >= DateTime.Parse(beginTime + " 00:00:00")));
            }
            if (!string.IsNullOrEmpty(endTime))
            {
                filterList.Add(Filter.Where(x => x.FormSuccessTime <= DateTime.Parse(endTime + " 23:59:59")));
            }
            if (!string.IsNullOrEmpty(openBeginTime))
            {
                filterList.Add(Filter.Where(x => x.OpenGroupTime >= DateTime.Parse(openBeginTime + " 00:00:00")));
            }
            if (!string.IsNullOrEmpty(openEndTime))
            {
                filterList.Add(Filter.Where(x => x.OpenGroupTime <= DateTime.Parse(openEndTime + " 23:59:59")));
            }
            if (!string.IsNullOrEmpty(keyword))
            {
                filterList.Add(Filter.Where(x => x.TuanName.Contains(keyword)));
            }
            if (!string.IsNullOrEmpty(id))
            {
                filterList.Add(Filter.Where(x => x.ID == long.Parse(id)));
            }
            if (!string.IsNullOrEmpty(mobile))
            {
                filterList.Add(Filter.Where(x => x.Mobile ==mobile));
            }
            if (!string.IsNullOrEmpty(foundGroupWay))
            {
                filterList.Add(Filter.Where(x => x.FoundGroupWay == (Enum.FoundGroupWayType)int.Parse(foundGroupWay)));
            }
            if(!string.IsNullOrEmpty(masterPriceType))
            {
                filterList.Add(Filter.Where(x => x.HasMasterPriceType == (Enum.GroupMasterPriceType)int.Parse(masterPriceType)));
            }
            if (!string.IsNullOrEmpty(groupStatus))
            {
                GroupStatus gs = (GroupStatus)int.Parse(groupStatus);
                switch (gs)
                {
                    case GroupStatus.SpellSuccess:

                        filterList.Add(Filter.Where(x => x.GroupStatus == GroupStatus.SpellSuccess));
                        break;
                    case GroupStatus.SpellFailed:
                        filterList.Add(Filter.Where(x => x.GroupStatus == GroupStatus.SpellFailed));
                        break;
                    case GroupStatus.Spelling:
                        filterList.Add(Filter.Where(x => x.GroupStatus == GroupStatus.Spelling || x.GroupStatus == GroupStatus.WaitOpen));
                        break;
                    default:
                        break;
                }
            }
            filter = Filter.And(filterList);
            return await base.CountAsync(filter: filter);
        }
    }
}
