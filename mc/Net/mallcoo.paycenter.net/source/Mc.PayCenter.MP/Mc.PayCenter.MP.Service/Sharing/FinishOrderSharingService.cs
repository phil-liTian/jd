using Mc.PayCenter.Entity;
using Mc.PayCenter.Repository;
using Mc.PayCenter.Util;
using Microsoft.Extensions.DependencyInjection;

namespace Mc.PayCenter.Service
{

    [DependencyIoc(typeof(FinishOrderSharingService))]
    public class FinishOrderSharingService
    {
        private FinishOrderSharingRepository finishOrderSharingRepository = GlobalAppContext.ServiceProvider.GetRequiredService<FinishOrderSharingRepository>();
        private FinishSharingOrderTaskRepository finishSharingOrderTaskRepository = GlobalAppContext.ServiceProvider.GetRequiredService<FinishSharingOrderTaskRepository>();

        /// <summary>
        /// 获取完结订单状态
        /// </summary>
        /// <param name="payOrderIds"></param>
        /// <returns></returns>
        public async Task<List<FinishSharingOrder>> GetFinishSharingOrders(List<string> payOrderIds)
        {
            return await finishOrderSharingRepository.GetFinishSharingOrders(payOrderIds);
        }


        /// <summary>
        /// 获取可以进行重试的订单
        /// </summary>
        /// <returns></returns>
        public async Task<List<FinishSharingOrder>> GetCanRetryOrders()
        {
            return await finishOrderSharingRepository.GetCanRetryOrders();
        }

        /// <summary>
        /// 重试订单
        /// </summary>
        /// <param name="sharingOrder"></param>
        /// <returns></returns>
        public async Task<bool> RetrySharingOrder(FinishSharingOrder sharingOrder)
        {
            await finishSharingOrderTaskRepository.AddTask(sharingOrder);
            return true;
        }
    }
}
