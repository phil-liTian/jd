using Mc.PayCenter.Entity.TaskModel;
using Mc.PayCenter.Repository.Task;
using Mc.PayCenter.Util;
using Microsoft.Extensions.DependencyInjection;

namespace Mc.PayCenter.Service.WxBusiness
{

    [DependencyIoc(typeof(CreateApplyMentOrderTaskService))]
    public class CreateApplyMentOrderTaskService
    {
        static readonly CreateApplyMentOrderTaskRepository _repository =
          GlobalAppContext.ServiceProvider.GetRequiredService<CreateApplyMentOrderTaskRepository>();

        //static CreateApplyMentOrderTaskService _instance;
        //public static CreateApplyMentOrderTaskService Instance
        //{
        //    get
        //    {
        //        if (_instance == null)
        //        {
        //            lock (typeof(CreateApplyMentOrderTaskService))
        //                _instance = new CreateApplyMentOrderTaskService();
        //        }
        //        return _instance;
        //    }
        //}
        /// <summary>
        /// 插入Task
        /// </summary>
        /// <param name="extTask"></param>
        /// <returns></returns>
        public async Task InsertTask(CreateApplyMentOrderTask extTask)
        {
            await _repository.InsertAsync(extTask);
        }

    }
}