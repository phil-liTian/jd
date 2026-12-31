using Mc.PayCenter.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Data.MongoRepositorys
{
    /// <summary>
    /// 商户附件记录仓储
    /// </summary>
    public interface IJdaShopAttachRecordRepository : IMongoRepository<JdaShopAttachRecord, String>
    {
        /// <summary>
        /// 根据账号Id获取商户所有附件
        /// </summary>
        /// <param name="accountId"></param>
        /// <returns></returns>
        Task<List<JdaShopAttachRecord>> GetAttachRecordsByAccountId(long accountId);

        /// <summary>
        /// 获取待上传的附件
        /// </summary>
        /// <param name="accountId"></param>
        /// <returns></returns>
        Task<List<JdaShopAttachRecord>> GetWaitUploadAttachsByAccountId(long accountId);

        /// <summary>
        /// 获取待上传的附件
        /// </summary>
        /// <param name="shopId"></param>
        /// <returns></returns>
        Task<List<JdaShopAttachRecord>> GetWaitUploadAttachsByShopId(long shopId);
        /// <summary>
        /// 上传附件成功处理
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        Task<bool> UploadAttachRecordSuccess(JdaShopAttachRecord model);

        /// <summary>
        /// 插入或更新附件
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        Task<bool> InsertOrUpdateAttachRecord(JdaShopAttachRecord model);
    }
}
