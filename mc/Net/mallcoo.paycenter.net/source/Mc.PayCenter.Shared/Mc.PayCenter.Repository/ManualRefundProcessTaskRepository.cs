using Mc.PayCenter.Entity.TaskModel;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.Repository
{
    [DependencyIoc(typeof(ManualRefundProcessTaskRepository))]
    public class ManualRefundProcessTaskRepository: BaseRepositoryAsync<ManualRefundProcessTask, long>
    {
        static ManualRefundProcessTaskRepository _instance;
        public new static ManualRefundProcessTaskRepository Instance
        {
            get
            {
                if (_instance == null)
                {
                    lock (typeof(ManualRefundProcessTaskRepository))
                        _instance = new ManualRefundProcessTaskRepository();
                }
                return _instance;
            }
        }
    }
}
