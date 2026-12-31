using Mc.PayCenter.Entity;
using Mc.PayCenter.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Data.MongoRepositorys
{
    /// <summary>
    /// 商户进件账号配置仓储
    /// </summary>
    public interface IApplyAccountConfigRepository : IMongoRepository<ApplyAccountConfig, long>
    {
        /// <summary>
        /// 更新进件账号支付账号配置
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        Task InsertOrUpdateApplyAccountConfig(ApplyAccountConfig config,bool isUpsert = true);
        /// <summary>
        /// 获取进件账号配置
        /// </summary>
        /// <param name="merchantNum"></param>
        /// <param name="type"></param>
        /// <returns></returns>
        Task<ApplyAccountConfig> GetApplyAccountConfig(string merchantNum, ApplyCategories type);

        /// <summary>
        /// 更新扩展信息
        /// </summary>
        /// <param name="config"></param>
        /// <returns></returns>
        Task<bool> UploadExtendInfo(ApplyAccountConfig config);

        /// <summary>
        /// 更新进件账号配置
        /// </summary>
        /// <param name="config"></param>
        /// <returns></returns>
        Task<bool> UpdateOneAsyncApplyAccountConfig(ApplyAccountConfig config);
    }
}
