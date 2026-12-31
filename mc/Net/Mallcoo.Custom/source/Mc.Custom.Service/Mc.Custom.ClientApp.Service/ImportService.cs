using Mc.Custom.ClientApp.Repository;
using Mc.Custom.Entity.Import;
using MongoDB.Driver.Builders;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service
{
    /// <summary>
    /// 异步导入功能
    /// </summary>
    /// <typeparam name="TEntity"></typeparam>
    public static class ImportService<TEntity> where TEntity : class
    {
        private static ImportTempRecordRepo<TEntity> importTempRecordRepository => RepositoryContainer.Resolve<ImportTempRecordRepo<TEntity>>();
        public static async Task SaveImportTempData(string type, IEnumerable<TEntity> entitys)
        {
            //存储到数据库
            await importTempRecordRepository.SaveNewTaskList(entitys.Select(o => new ImportTempRecord<TEntity>() { Type = type }));
        }
        /// <summary>
        /// 更改Status  0:待导入,1:已导入,2:导入失败
        /// </summary>
        /// <param name="id"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        public static async Task ChangeStatus(long id, int status)
        {
            await importTempRecordRepository.ChangeStatus(id, status);
        }
        public static async Task<IEnumerable<KeyValuePair<long, TEntity>>> GetImportTempDataList(string type, int num)
        {
            var list = await importTempRecordRepository.GetTaskListAsync(type, num);
            if (list == null)
            {
                return null;
            }
            return list.Select(o => new KeyValuePair<long, TEntity>(o.ID, o.Data));
        }

        public static async Task<TEntity> GetImportTempData(long id)
        {
            var entity = await importTempRecordRepository.GetAsync(o => o.ID == id);
            if (entity == null)
            {
                return null;
            }
            return entity.Data;
        }
        public static async Task RemoveImportTempDataList(IEnumerable<long> ids)
        {
            await importTempRecordRepository.RemoveTaskList(ids);
        }

        public static async Task RemoveImportTempRecord(long id)
        {
            await importTempRecordRepository.RemoveTask(id);
        }
    }
}
