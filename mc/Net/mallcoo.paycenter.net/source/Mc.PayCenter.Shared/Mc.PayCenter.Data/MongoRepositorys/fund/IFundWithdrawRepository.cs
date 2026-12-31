using Mc.PayCenter.Entity;
using Mc.PayCenter.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Data
{
    public interface IFundWithdrawRepository
    {
        /// <summary>
        /// 查询单商户的提现记录
        /// </summary>
        /// <param name="shopId"></param>
        /// <param name="mallId"></param>
        /// <param name="channel"></param>
        /// <returns></returns>
        Task<List<FundWithdraw>> GetFundWithdraws(long shopId, long mallId, int channel, int pageSize, int pageIndex);

        /// <summary>
        /// 查询提现详情
        /// </summary>
        /// <param name="shopId"></param>
        /// <param name="mallId"></param>
        /// <param name="withdrawId"></param>
        /// <returns></returns>
        Task<FundWithdraw> GetFundWithdraw(long shopId, long mallId, string withdrawId);

        /// <summary>
        /// 通过businessId获取提现信息
        /// </summary>
        /// <param name="shopId"></param>
        /// <param name="mallId"></param>
        /// <param name="bussniessId"></param>
        /// <returns></returns>
        Task<FundWithdraw> GetFundWithdrawByBussinessNo(long shopId, long mallId, string bussniessId);

        /// <summary>
        /// 获取渠道最后一次提现记录
        /// </summary>
        /// <param name="shopId"></param>
        /// <param name="mallId"></param>
        /// <returns></returns>
        Task<FundWithdraw> GetLastFundWithdraw(long shopId, long mallId, int channel);

        /// <summary>
        /// 创建提现记录
        /// </summary>
        /// <param name="withdraw"></param>
        Task<FundWithdraw> Add(FundWithdraw withdraw);

        /// <summary>
        /// 更新数据
        /// </summary>
        /// <param name="withdraw"></param>
        /// <returns></returns>
        Task UpdateFundWithdraw(FundWithdraw withdraw);
    }
}
