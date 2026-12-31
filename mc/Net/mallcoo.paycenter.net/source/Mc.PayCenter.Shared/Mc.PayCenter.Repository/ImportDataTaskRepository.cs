using MallCoo.Framework.MongoDB;
using Mc.PayCenter.Entity.TaskModel;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.Repository
{
    [DependencyIoc(typeof(ImportDataTaskRepository))]
    public class ImportDataTaskRepository: BaseRepositoryAsync<ImportPayDataTask,String>
    {
        static ImportDataTaskRepository _instance;
        public new static ImportDataTaskRepository Instance
        {
            get
            {
                if (_instance == null)
                {
                    lock (typeof(ImportDataTaskRepository))
                        _instance = new ImportDataTaskRepository();
                }
                return _instance;
            }
        }
        public async Task<Tuple<List<ImportPayDataTask>, long>> GetPage(
            int pageSize, int pageIndex)
        {
            var count = await base.CountAsync(null);
            var list =
                await GetListAsync(null, null, a => a.ID, SortType.Descending, pageSize, pageSize*(pageIndex-1));
            return new Tuple<List<ImportPayDataTask>, long>(list, count);
        }
    }
}
