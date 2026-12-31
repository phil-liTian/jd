using Mc.PayCenter.Entity.App;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.Repository.App
{
    /// <summary>
    /// 商场应用账号历史记录
    /// </summary>
    [DependencyIoc(typeof(AccountVersionRepositoryAsync))]
    public class AccountVersionRepositoryAsync : BaseRepositoryAsync<AccountVersion, string>
    {
        /// <summary>
        /// 新增
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async System.Threading.Tasks.Task Add(AccountVersion entity)
        {
            await this.InsertAsync(entity);
        }
    }
}
