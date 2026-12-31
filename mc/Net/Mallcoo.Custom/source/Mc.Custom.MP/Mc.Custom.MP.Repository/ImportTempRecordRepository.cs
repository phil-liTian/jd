using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.Import;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Repository
{
    public class ImportTempRecordRepository<TEntity> : CustomBaseRepository_Mongo<ImportTempRecord<TEntity>, long>
    //        where TEntity : class
    {
        public ImportTempRecordRepository() : base(collectionName: "ImportTempRecord")
        {
        }
        public async Task<List<ImportTempRecord<TEntity>>> GetTaskListAsync(string type, int num, int status = 0)
        {
            if (await CountAsync(o => o.Type == type && o.Status == status) > 0)
            {
                var list = await GetListAsync(filterExp: o => o.Type == type && o.Status == status, limit: num);
                if (list != null)
                {
                    return list;

                }
            }
            return null;
        }
        public async Task<List<ImportTempRecord<TEntity>>> GetTaskListPageAsync(string type, int pageSize, int pageIndex = 1, int status = 0)
        {
            if (await CountAsync(o => o.Type == type && o.Status == status) > 0)
            {
                var list = await GetListAsync(filterExp: o => o.Type == type && o.Status == status, skip: (pageIndex - 1) * pageSize, limit: pageSize);
                if (list != null)
                {
                    return list;

                }
            }
            return null;
        }

        public async Task RemoveTaskList(IEnumerable<long> ids)
        {
            await DeleteManyAsync(o => ids.Contains(o.ID));
        }
        public async Task RemoveTaskList(int status)
        {
            await DeleteManyAsync(o => o.Status == status);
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
                item.Status = 0;
                await InsertAsync(item);
            }
        }

        public async Task SaveNewTaskList<T>(IEnumerable<ImportTempRecord<TEntity>> entitys)
        {
            //await InsertBatchAsync(entitys);
            foreach (var item in entitys)
            {
                item.Status = 0;
                await InsertAsync(item);
            }
        }
    }
}
