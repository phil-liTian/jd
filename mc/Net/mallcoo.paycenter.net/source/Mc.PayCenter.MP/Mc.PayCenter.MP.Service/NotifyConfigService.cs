using Mc.PayCenter.Entity.ContactConfig;
using Mc.PayCenter.Repository;

namespace Mc.PayCenter.Service
{
    /// <summary>
    /// 配置类型
    /// </summary>
    public class NotifyConfigService
    {
        /// <summary>
        /// 仓储
        /// </summary>
        private NotifyConfigRepository notifyCRep = new NotifyConfigRepository();

        /// <summary>
        /// 插入
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task Insert_Async(List<NotifyConfig> entitys)
        {
            await notifyCRep.Insert_Async(entitys: entitys);
        }

        /// <summary>
        /// 删除
        /// </summary>
        /// <param name="cid">联系人ID</param>
        /// <returns></returns>
        public async Task Delete_Async(long cid)
        {
            await notifyCRep.Delete_Async(cid: cid);
        }

        /// <summary>
        /// 通过联系人ID查询配置(查询一条)
        /// </summary>
        /// <param name="cid"></param>
        /// <returns></returns>
        public async Task<NotifyConfig> GetByContactID(long cid)
        {
            return await notifyCRep.GetAsync(x => x.ContactId == cid);
        }

    }
}
