using Mc.PayCenter.Entity.ContactConfig;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.Repository
{
    /// <summary>
    /// 通知配置
    /// </summary>
    [DependencyIoc(typeof(NotifyConfigRepository))]
    public class NotifyConfigRepository : BaseRepositoryAsync<NotifyConfig, string>
    {
        /// <summary>
        /// 插入
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async System.Threading.Tasks.Task Insert_Async(List<NotifyConfig> entitys)
        {
            await base.InsertBatchAsync(entities: entitys);
        }

        /// <summary>
        /// 删除
        /// </summary>
        /// <param name="cid">联系人ID</param>
        /// <returns></returns>
        public async System.Threading.Tasks.Task Delete_Async(long cid)
        {
            var filter = Filter.Eq(nameof(NotifyConfig.ContactId), cid);
            await base.DeleteManyAsync(filter: filter);
        }

    }
}
