using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.Deposit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Repository.Deposit
{
    public class DepositPayListRepo : CustomBaseRepository_Mongo<DepositPay, long>
    {
        public async Task<DepositPay> GetCustomMemberRightsByID(long mallID, long articleId)
        {
            return await base.GetAsync(Filter.Where(x => x.MallID == mallID && x.ID == articleId));
        }


        public async Task<List<DepositPay>> GetPayList(long mallID, long uid, int pageIndex, int pageSize)
        {
            var list = await base.GetListAsync(x => x.MallID == mallID && x.UID == uid, null, x => x.CreateTime, MongoDB.Repository.SortType.Descending, pageSize, (pageIndex - 1) * pageSize);
            return list;
        }

        public async Task<List<DepositPay>> GetWaitPayList(long mallID, string cardNo)
        {
            var list = await base.GetListAsync(x => x.MallID == mallID && x.CardNo == cardNo && x.Status == Enum.Deposit.DepositPayStatus.WaitPay, null, x => x.PayTime, MongoDB.Repository.SortType.Descending);
            return list;
        }

    }

}
