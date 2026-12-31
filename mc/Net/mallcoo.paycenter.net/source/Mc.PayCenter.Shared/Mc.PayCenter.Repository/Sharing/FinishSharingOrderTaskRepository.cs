using Mc.PayCenter.Entity;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.Repository
{
    [DependencyIoc(typeof(FinishSharingOrderTaskRepository))]
    public class FinishSharingOrderTaskRepository : BaseRepositoryAsync<FinishSharingOrderTask, String>
    {
        public async System.Threading.Tasks.Task AddTask(FinishSharingOrder sharingOrder)
        {
            await this.InsertAsync(new FinishSharingOrderTask()
            {
                ID = sharingOrder.ID,
                Channel = sharingOrder.Channel,
                Description = sharingOrder.Description,
                MchNo = sharingOrder.MchNo,
                MallId = sharingOrder.MallId,
                PayOrderId = sharingOrder.PayOrderId,
                TransactionId = sharingOrder.TransacationNo
            });

        }
    }
}
