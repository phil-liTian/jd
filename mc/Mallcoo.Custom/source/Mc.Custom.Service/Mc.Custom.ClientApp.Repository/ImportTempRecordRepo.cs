using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.Import;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Repository
{
    public class ImportTempRecordRepo<TEntity> : CustomBaseRepository_Mongo<ImportTempRecord<TEntity>, long>
    {
        public ImportTempRecordRepo() : base(collectionName: "ImportTempRecord")
        {
        }
        public async Task<List<ImportTempRecord<TEntity>>> GetTaskListAsync(string type, int num)
        {
            var list = await GetListAsync(sortExp: o => o.Type == type, limit: num);
            if (list != null)
            {
                return list;

            }
            return null;
        }

        public async Task ChangeStatus(long id, int status)
        {
            await UpdateOneAsync(o => o.ID == id, Update.Set(o => o.Status, status));
        }
        public async Task RemoveTask(long id)
        {
            await DeleteManyAsync(o => o.ID == id);
        }

        public async Task RemoveTaskList(IEnumerable<long> ids)
        {
            await DeleteManyAsync(o => ids.Contains(o.ID));
        }

        public async Task SaveNewTask(ImportTempRecord<TEntity> entity)
        {
            await InsertAsync(entity);
        }
        public async Task SaveNewTaskList(IEnumerable<ImportTempRecord<TEntity>> entitys)
        {
            //await InsertBatchAsync(entitys);
            foreach (var item in entitys)
            {
                await InsertAsync(item);
            }
        }

        public async Task SaveNewTaskList<T>(IEnumerable<ImportTempRecord<TEntity>> entitys)
        {
            //await InsertBatchAsync(entitys);
            foreach (var item in entitys)
            {
                await InsertAsync(item);
            }
        }
    }
}
