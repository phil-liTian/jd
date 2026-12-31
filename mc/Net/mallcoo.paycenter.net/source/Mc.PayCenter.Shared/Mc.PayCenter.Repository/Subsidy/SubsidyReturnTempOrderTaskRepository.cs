using Mc.PayCenter.Entity;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.Repository
{
    [DependencyIoc(typeof(SubsidyReturnTempOrderTaskRepository))]
    public class SubsidyReturnTempOrderTaskRepository : BaseRepositoryAsync<SubsidyReturnTempOrderTask, String>
    {
        /// <summary>
        /// 重试补差退回
        /// </summary>
        /// <returns></returns>
        public async Task<bool> RertySubsidyReturn(string refundOrderId, long mallId, int payTarget)
        {
            //插入退款补差退回任务
            await this.InsertAsync(new SubsidyReturnTempOrderTask()
            {
                ID = refundOrderId,
                MallId = mallId,
                PayTarget = payTarget,
            });
            return true;
        }
    }
}
