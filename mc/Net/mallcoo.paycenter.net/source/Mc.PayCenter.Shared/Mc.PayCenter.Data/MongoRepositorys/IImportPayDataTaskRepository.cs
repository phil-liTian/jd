using System.Threading.Tasks;
using Mc.PayCenter.Entity.TaskModel;

namespace Mc.PayCenter.Data.MongoRepositorys
{
    public interface IImportPayDataTaskRepository:IMongoRepository<ImportPayDataTask,string>
    {
        /// <summary>
        /// 取一条任务
        /// </summary>
        /// <returns></returns>
        Task<ImportPayDataTask> GetOneTask();
    }
}
