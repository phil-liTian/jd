using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.AppStore.MP.Repository;
using Mc.AppStore.Entity;
using MongoDB.Driver;
using Mc.AppStore.Enum;

namespace Mc.AppStore.MP.Business
{
    /// <summary>
    /// 操作日志
    /// </summary>
    public class AppStoreOpLogBusiness
    {
        // DAO
        private static AppStoreOpLogRepository appStoreOpLogRepo = MongoDB.Repository.RepositoryContainer.Resolve<AppStoreOpLogRepository>();

        /// <summary>
        /// 增加操作日志
        /// </summary>
        /// <param name="log"></param>
        /// <returns></returns>
        public static async Task AddModel(AppStoreOpLog log)
        {
            
            await appStoreOpLogRepo.InsertAsync(log);
        }

        /// <summary>
        /// 批量添加
        /// </summary>
        /// <param name="logs"></param>
        /// <returns></returns>
        public static async Task AddBatchAsync(List<AppStoreOpLog> logs)
        {
            await appStoreOpLogRepo.InsertBatchAsync(logs);
        }

        /// <summary>
        /// 获取最后更新信息
        /// </summary>
        /// <param name="modual"></param>
        /// <param name="refId"></param>
        /// <param name="field"></param>
        /// <returns></returns>
        public static async Task<AppStoreOpLog> GetLastOne(AppStoreOperatorModule modual,long refId,string field)
        {
            var filter = AppStoreOpLogRepository.Filter.Where(e=>e.Module == modual&&e.RefID==refId&&e.Field == field);
            return await appStoreOpLogRepo.GetAsync(filter,sort: AppStoreOpLogRepository.Sort.Descending(e=>e.OperateTime));
        }
    }
}
