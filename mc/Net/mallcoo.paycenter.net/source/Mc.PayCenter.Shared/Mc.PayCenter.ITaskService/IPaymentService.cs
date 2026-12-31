using Mc.PayCenter.Protocol;

namespace Mc.PayCenter.ITaskService
{
    public interface IPaymentService
    {

        /// <summary>
        /// 支付通知任务批量推送TSP
        /// </summary>
        /// <param name="batchLimit"></param>
        /// <returns></returns>
        Task<PayResponse<string>> PayNotifyEnqueue(int batchLimit = 200);
        /// <summary>
        /// 支付通知出队列
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        Task<PayResponse<int>> PayNotifyDequeue(string id);
    }
}
