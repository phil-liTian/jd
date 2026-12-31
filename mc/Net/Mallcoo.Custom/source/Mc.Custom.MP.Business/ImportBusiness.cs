using Mc.Custom.Entity.Import;
using Mc.Custom.MP.Repository;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Business
{
    /// <summary>
    /// 数据导入
    /// </summary>
    public class ImportBusiness<TEntity>
    {
        private static ImportTempRecordRepository<TEntity> importTempRecordRepository => RepositoryContainer.Resolve<ImportTempRecordRepository<TEntity>>();
        public static async Task SaveImportTempData(string type, IEnumerable<TEntity> entitys)
        {
            //存储到数据库
            await importTempRecordRepository.SaveNewTaskList(entitys.Select(o => new ImportTempRecord<TEntity>() { Type = type, Data = o }));
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <param name="num"></param>
        /// <param name="status">状态，0:待导入，1:已导入，2:导入失败</param>
        /// <returns></returns>
        public static async Task<IEnumerable<KeyValuePair<long, TEntity>>> GetImportTempDataList(string type, int num, int status = 0)
        {
            var list = await importTempRecordRepository.GetTaskListAsync(type, num, status);
            if (list == null)
            {
                return null;
            }
            return list.Select(o => new KeyValuePair<long, TEntity>(o.ID, o.Data));
        }

        public static async Task<IEnumerable<TEntity>> GetImportTempDataListPage(string type, int pageSize, int pageIndex, int status = 0)
        {
            var list = await importTempRecordRepository.GetTaskListPageAsync(type, pageSize, pageIndex, status);
            if (list == null)
            {
                return null;
            }
            return list.Select(o => o.Data);
        }
        public static async Task RemoveImportTempDataList(IEnumerable<long> ids)
        {
            await importTempRecordRepository.RemoveTaskList(ids);
        }

        public static async Task RemoveImportTempDataListByStatus(int status = 2)
        {
            await importTempRecordRepository.RemoveTaskList(status);
        }

        public static async Task<long> CountAsync(Expression<Func<ImportTempRecord<TEntity>, bool>> exp)
        {
            return await importTempRecordRepository.CountAsync(filterExp: exp);
        }
    }
}
