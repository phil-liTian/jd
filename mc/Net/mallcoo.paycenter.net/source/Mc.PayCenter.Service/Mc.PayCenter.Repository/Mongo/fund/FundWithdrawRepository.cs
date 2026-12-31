using Mc.PayCenter.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Util;
using Mc.PayCenter.BaseRepository.Mongo;
using MongoDB.Driver;

namespace Mc.PayCenter.Repository.Mongo.fund
{
    [DependencyIoc(typeof(IFundWithdrawRepository))]
    public class FundWithdrawRepository : PayCenterBaseRepository<FundWithdraw, string>, IFundWithdrawRepository
    {
        /// <summary>
        /// 新增提现记录
        /// </summary>
        /// <param name="withdraw"></param>
        /// <returns></returns>
        public async Task<FundWithdraw> Add(FundWithdraw withdraw)
        {
            await this.InsertAsync(withdraw);
            return withdraw;
        }



        /// <summary>
        /// 查询单商户的提现记录
        /// </summary>
        /// <param name="shopId"></param>
        /// <param name="mallId"></param>
        /// <param name="withdrawId"></param>
        /// <returns></returns>
        public async Task<FundWithdraw> GetFundWithdraw(long shopId, long mallId, string withdrawId)
        {
            var filter = Filter.Eq(nameof(FundWithdraw.ShopId), shopId)
                    & Filter.Eq(nameof(FundWithdraw.MallId), mallId)
                    & Filter.Eq(nameof(FundWithdraw.ID), withdrawId);

            return await this.GetAsync(filter);
        }

        /// <summary>
        /// 获取渠道最后一次提现记录
        /// </summary>
        /// <param name="shopId"></param>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public async Task<FundWithdraw> GetLastFundWithdraw(long shopId, long mallId, int channel)
        {
            var filter = Filter.Eq(nameof(FundWithdraw.ShopId), shopId)
                  & Filter.Eq(nameof(FundWithdraw.MallId), mallId)
                  & Filter.Eq(nameof(FundWithdraw.Channel), channel);
            var sort = Sort.Descending(nameof(FundWithdraw.WithdrawDate));
            return await this.GetAsync(filter, sort: sort, readPreference: ReadPreference.Primary);
        }

        /// <summary>
        /// 通过businessId获取提现信息
        /// </summary>
        /// <param name="shopId"></param>
        /// <param name="mallId"></param>
        /// <param name="bussniessId"></param>
        /// <returns></returns>
        public async Task<FundWithdraw> GetFundWithdrawByBussinessNo(long shopId, long mallId, string bussniessId)
        {
            var filter = Filter.Eq(nameof(FundWithdraw.ShopId), shopId)
                    & Filter.Eq(nameof(FundWithdraw.MallId), mallId)
                    & Filter.Eq(nameof(FundWithdraw.BussinessNo), bussniessId);
            return await this.GetAsync(filter);
        }

        /// <summary>
        /// 查询提现详情
        /// </summary>
        /// <param name="shopId"></param>
        /// <param name="mallId"></param>
        /// <param name="channel"></param>
        /// <param name="pageSize"></param>
        /// <param name="pageIndex"></param>
        /// <returns></returns>
        public async Task<List<FundWithdraw>> GetFundWithdraws(long shopId, long mallId, int channel, int pageSize, int pageIndex)
        {
            var filter = Filter.Eq(nameof(FundWithdraw.ShopId), shopId)
                    & Filter.Eq(nameof(FundWithdraw.MallId), mallId)
                    & Filter.Eq(nameof(FundWithdraw.Channel), channel);
            var sort = Sort.Descending(nameof(FundWithdraw.WithdrawDate));
            return await this.GetListAsync(filter, null, sort, pageSize, (pageIndex - 1) * pageSize);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="withdraw"></param>
        /// <returns></returns>
        public async Task UpdateFundWithdraw(FundWithdraw withdraw)
        {
            var filter = Filter.Eq(nameof(FundWithdraw.ID), withdraw.ID);
            var update = Update.Set(nameof(FundWithdraw.FailDescription), withdraw.FailDescription)
                .Set(nameof(FundWithdraw.State), withdraw.State)
                .Set(nameof(FundWithdraw.UpdateTime), withdraw.UpdateTime);
            await this.FindOneAndUpdateAsync(filter, update);

        }
    }
}
