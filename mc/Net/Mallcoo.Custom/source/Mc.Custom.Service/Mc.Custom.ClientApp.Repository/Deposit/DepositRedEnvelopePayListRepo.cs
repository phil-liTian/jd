using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.Deposit;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Repository.Deposit
{
    public class DepositRedEnvelopePayListRepo : CustomBaseRepository_Mongo<DepositRedEnvelopePay, long>
    {
        public async Task<DepositRedEnvelopePay> GetCustomMemberRightsByID(long mallID, long articleId)
        {
            return await base.GetAsync(Filter.Where(x => x.MallID == mallID && x.ID == articleId));
        }


        public async Task<List<DepositRedEnvelopePay>> GetPayList(long mallID, long uid, int pageIndex, int pageSize)
        {
            var list = await base.GetListAsync(x => x.MallID == mallID && x.UID == uid, null, x => x.CreateTime, MongoDB.Repository.SortType.Descending, pageSize, (pageIndex - 1) * pageSize);
            return list;
        }

        public async Task<List<DepositRedEnvelopePay>> GetWaitPayList(long mallID, string cardNo)
        {
            var list = await base.GetListAsync(x => x.MallID == mallID && x.CardNo == cardNo && x.Status == Enum.Deposit.DepositRedEnvelopePayStatus.WaitPay, null, x => x.CreateTime, MongoDB.Repository.SortType.Descending);
            return list;
        }


        public async Task ChangeStatusByOrderNoAsync(DepositRedEnvelopePay entity)
        {
                 await base.UpdateOneAsync(Filter.Where(o => o.MallID == entity.MallID && o.OrderNo == entity.OrderNo), Update
                .Set(o => o.Status, entity.Status)
                .Set(o => o.UpdateTime, DateTime.Now)
                .Set(o => o.Logs, entity.Logs)
                );
        }

    }

}
