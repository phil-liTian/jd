using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.Deposit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Repository.Deposit
{
    public class DepositMemberRepo : CustomBaseRepository_Mongo<DepositMember, long>
    {
        public async Task<DepositMember> GetMemberInfoByID(long mallID, long uid)
        {
            return await base.GetAsync(Filter.Where(x => x.MallID == mallID && x.UID == uid));
        }

        public async Task<DepositMember> GetMemberInfoByTableID(long mallID, long id)
        {
            return await base.GetAsync(Filter.Where(x => x.MallID == mallID && x.ID == id));
        }

        public async Task UpdateDepositInfo(DepositMember model)
        {
            model.UpdateTime = DateTime.Now;
            await UpdateOneAsync(Filter.Where(o => o.ID == model.ID), model);
        }
        public async Task InsertDepositInfo(DepositMember model)
        {
            model.OpenCardTime = DateTime.Now;
            await InsertAsync(model);
        }
    }
}
