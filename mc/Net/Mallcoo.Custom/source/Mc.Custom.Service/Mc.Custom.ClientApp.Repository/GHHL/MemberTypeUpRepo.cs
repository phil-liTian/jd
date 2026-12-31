using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.GHHL;
using Mc.Custom.ClientApp.Service.ContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Repository.GHHL
{
    public class MemberTypeUpRepo : CustomBaseRepository_Mongo<MemberTypeUpModel, long>
    {
        public async Task<MemberTypeUpModel> GetOneAsync(long mallID, long? id = null, long? uid = null, Enum.GHHL.MemberTypeUpStatus? status = null)
        {
            var filter = Filter.Where(o => o.MallID == mallID);
            if (id.HasValue && id > 0)
            {
                filter = Filter.And(filter, Filter.Where(o => o.ID == id.Value));
            }
            if (uid.HasValue && uid > 0)
            {
                filter = Filter.And(filter, Filter.Where(o => o.UID == uid.Value));
            }
            if (status.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(o => o.Status == status.Value));
            }
            return await GetAsync(filter, null, Sort.Descending(o => o.CreateTime));
        }
        public async Task AddAsync(MemberTypeUpModel model)
        {
            model.UpdateTime = model.CreateTime = DateTime.Now;
            await InsertAsync(model);
        }
        public async Task<MongoDB.Driver.UpdateResult> UpdateAsync(MemberTypeUpModel model)
        {
            model.UpdateTime = DateTime.Now;
            return await UpdateOneAsync(Filter.Where(o => o.ID == model.ID), model);
        }
        public async Task<List<MemberTypeUpModel>> GetListAsync(long mallID, Enum.GHHL.MemberTypeUpStatus? status, string mobile, int pageIndex, int pageSize)
        {
            var filter = Filter.Where(o => o.MallID == mallID);
            if (status.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(o => o.Status == status));
            }
            if (string.IsNullOrEmpty(mobile))
            {
                filter = Filter.And(filter, Filter.Where(o => o.Mobile == mobile));
            }
            var sort = Sort.Descending(x => x.ID);
            return await GetListAsync(filter, null, sort, pageSize, pageIndex * pageSize);
        }
    }
}
