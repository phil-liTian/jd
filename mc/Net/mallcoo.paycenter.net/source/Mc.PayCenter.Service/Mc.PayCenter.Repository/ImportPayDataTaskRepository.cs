using System.Threading.Tasks;
using Mc.PayCenter.BaseRepository.Mongo;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity.TaskModel;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.Repository
{
    [DependencyIoc(typeof(IImportPayDataTaskRepository))]
    public class ImportPayDataTaskRepository:PayCenterBaseRepository<ImportPayDataTask,string>,IImportPayDataTaskRepository
    {
        /// <summary>
        /// 取一个任务
        /// </summary>
        /// <returns></returns>
        public async Task<ImportPayDataTask> GetOneTask()
        {
            return await base.GetAsync(a => a.State == ImportDataState.PreProcess);
        }
    }
}
