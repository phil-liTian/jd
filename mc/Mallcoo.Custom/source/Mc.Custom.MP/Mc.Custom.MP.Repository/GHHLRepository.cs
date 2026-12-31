using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.GHHL;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Repository
{
    public class GHHLRepository : CustomBaseRepository_Mongo<MemberTypeUpModel, long>
    {

        public async Task<bool> ApproveOneAsync(long mallID, long id, Enum.GHHL.MemberTypeUpStatus status, string creator, long creatorId, string remark)
        {
            var model = await GetOneAsync(mallID, id);
            model.Approver = creator;
            model.ApproverID = creatorId;
            model.Remark = remark;
            model.Status = status;
            model.ApprovedTime = DateTime.Now;
            if (model != null)
            {
                await UpdateOneAsync(Filter.Where(o => o.MallID == mallID && o.ID == id), model);

                return true;
            }
            return false;
        }
        public async Task<MemberTypeUpModel> GetOneAsync(long mallID, long id)
        {

            return await GetAsync(Filter.Where(o => o.MallID == mallID && o.ID == id));

        }
        public async Task<MemberTypeUpModel> GetNextOneAsync(long mallID, long id)
        {

            return await GetAsync(Filter.Where(o => o.MallID == mallID && o.ID != id && o.Status == Enum.GHHL.MemberTypeUpStatus.WaitApprove));

        }

        public async Task<List<MemberTypeUpModel>> GetListAsync(long? mallID)
        {
            if (mallID.HasValue && mallID.Value > 0)
            {
                return await GetListAsync(Filter.Where(o => o.MallID == mallID.Value));
            }
            else
            {
                return await GetListAsync(Filter.Where(o => o.MallID > 0));
            }
        }

        /// <summary>
        /// 获取会员升级申请列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="keyWorld"></param>
        /// <param name="pageSize"></param>
        /// <param name="pageIndex"></param>
        /// <returns></returns>
        public async Task<Tuple<List<MemberTypeUpModel>, long>> GetListAsync(long mallID, Custom.Enum.GHHL.MemberTypeUpStatus? status, string mobile, DateTime? startTime, DateTime? endTime, int pageSize, int pageIndex)
        {
            var filter = Filter.Where(o => o.MallID == mallID);
            if (status.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(x => x.Status == status));
            }
            if (!string.IsNullOrEmpty(mobile))
            {
                filter = Filter.And(filter, Filter.Where(x => x.Mobile == mobile));
            }
            if (startTime.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(x => x.CreateTime > startTime));
            }
            if (endTime.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(x => x.CreateTime < endTime));
            }
            var count = await base.CountAsync(filter);
            var sort = Sort.Descending(x => x.UpdateTime);
            var list = await base.GetListAsync(filter, null, sort, limit: pageSize, skip: (pageIndex - 1) * pageSize);
            return new Tuple<List<MemberTypeUpModel>, long>(list, count);
        }
    }
}
