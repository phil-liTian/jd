using Mc.Park.BaseRepository;
using Mc.Park.BaseRepository.Model;
using Mc.Park.Entity;
using Mc.Park.Enum;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Service.Repository
{
    /// <summary>
    /// 定制会员权益使用信息
    /// </summary>
    public class DZMemberRightUseInfoRepo : BaseRepository<DZMemberRightUseInfo, string>
    {
        public DZMemberRightUseInfoRepo(IRepositoryModel rModel, OperationLogRepo operationLogRepo) : base(rModel, operationLogRepo)
        {
        }
        /// <summary>
        ///  每日积分抵扣上限
        /// 长沙金茂览秀城
        /// </summary>
        /// <returns></returns>
        public async Task<List<DZMemberRightUseInfo>> JmlxcGetListByDate(long mallID, DateTime startTime, DateTime endTime, long uid)
        {
            var filter = Filter.Where(x => x.MallID == mallID && x.CreateTime >= startTime && x.CreateTime <= endTime && x.UID == uid);
            var list = await GetListAsync(filter: filter);
            return list;
        }

        /// <summary>
        /// 获取指定记录
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="uid"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        public async Task<DZMemberRightUseInfo> GetModel(long mallID, DateTime startTime, DateTime endTime, long uid, string CardNo, string Mobile, Status status = Status.Normal)
        {
            List<FilterDefinition<DZMemberRightUseInfo>> filterList = new List<FilterDefinition<DZMemberRightUseInfo>>();

            filterList.Add(Filter.Where(x => x.MallID == mallID && x.CreateTime >= startTime && x.CreateTime <= endTime && x.UID == uid && x.Status == status));
            if (!string.IsNullOrWhiteSpace(CardNo))
            {
                filterList.Add(Filter.Where(x => x.CardNo == CardNo));
            }
            else if (!string.IsNullOrWhiteSpace(Mobile))
            {
                filterList.Add(Filter.Where(x => x.Mobile == Mobile));
            }
            var filter = Filter.And(filterList);
            var list = await GetAsync(filter: filter);
            return list;
        }

        /// <summary>
        /// 获取使用次数
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="uid"></param>
        /// <param name="plateNo"></param>
        /// <returns></returns>
        public async Task<long> GetCount(long mallID, DateTime startTime, DateTime endTime, long uid, string plateNo, Status status = Status.Normal)
        {
            List<FilterDefinition<DZMemberRightUseInfo>> filterList = new List<FilterDefinition<DZMemberRightUseInfo>>();

            filterList.Add(Filter.Where(x => x.MallID == mallID && x.CreateTime >= startTime && x.CreateTime <= endTime && x.Status == status));
            if (!string.IsNullOrWhiteSpace(plateNo))
            {
                filterList.Add(Filter.Where(x => x.PlateNo == plateNo));
            }
            else if (uid > 0)
            {
                filterList.Add(Filter.Where(x => x.UID == uid));
            }
            var filter = Filter.And(filterList);
            var list = await CountAsync(filter: filter);
            return list;
        }

        /// <summary>
        /// 获取指定记录
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="uid"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        public async Task<DZMemberRightUseInfo> GetModelPark(long mallID, long parkID, DateTime startTime, DateTime endTime, long uid, string CardNo, string Mobile, Status status = Status.Normal)
        {
            List<FilterDefinition<DZMemberRightUseInfo>> filterList = new List<FilterDefinition<DZMemberRightUseInfo>>();

            filterList.Add(Filter.Where(x => x.MallID == mallID && x.ParkID == parkID && x.CreateTime >= startTime && x.CreateTime <= endTime && x.UID == uid && x.Status == status));
            if (!string.IsNullOrWhiteSpace(CardNo))
            {
                filterList.Add(Filter.Where(x => x.CardNo == CardNo));
            }
            else if (!string.IsNullOrWhiteSpace(Mobile))
            {
                filterList.Add(Filter.Where(x => x.Mobile == Mobile));
            }
            var filter = Filter.And(filterList);
            var list = await GetAsync(filter: filter);
            return list;
        }

        /// <summary>
        /// 获取使用次数
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="uid"></param>
        /// <param name="plateNo"></param>
        /// <returns></returns>
        public async Task<long> GetCountPark(long mallID, long parkID, DateTime startTime, DateTime endTime, long uid, string plateNo, Status status = Status.Normal)
        {
            List<FilterDefinition<DZMemberRightUseInfo>> filterList = new List<FilterDefinition<DZMemberRightUseInfo>>();

            filterList.Add(Filter.Where(x => x.MallID == mallID && x.ParkID == parkID && x.CreateTime >= startTime && x.CreateTime <= endTime && x.Status == status));
            if (!string.IsNullOrWhiteSpace(plateNo))
            {
                filterList.Add(Filter.Where(x => x.PlateNo == plateNo));
            }
            else if (uid > 0)
            {
                filterList.Add(Filter.Where(x => x.UID == uid));
            }
            var filter = Filter.And(filterList);
            var list = await CountAsync(filter: filter);
            return list;
        }
    }
}
