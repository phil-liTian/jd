using Mc.PayCenter.Entity;
using Mc.PayCenter.Util;
using MongoDB.Driver;

namespace Mc.PayCenter.Repository
{
    /// <summary>
    /// 运营管理商场
    /// </summary>
    [DependencyIoc(typeof(OperateAccountRepositoryAsync))]
    public class OperateAccountRepositoryAsync : BaseRepositoryAsync<OperateAccount, long>
    {
        /// <summary>
        /// 新增数据
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task<bool> Add_Async(OperateAccount entity)
        {
            await base.InsertAsync(entity: entity);
            if (entity.ID > 0)
                return true;
            else
                return false;
        }

        /// <summary>
        /// 修改
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task<bool> Update_Async(OperateAccount entity)
        {
            var filter = Filter.Eq(nameof(OperateAccount.ID), entity.ID);
            var update = Update.Set(nameof(OperateAccount.MallID), entity.MallID).Set(nameof(OperateAccount.MallName), entity.MallName).Set(nameof(OperateAccount.NickName), entity.NickName).Set(nameof(OperateAccount.Mobile), entity.Mobile).Set(nameof(OperateAccount.Email), entity.Email).Set(nameof(OperateAccount.LastUserID), entity.LastUserID).Set(nameof(OperateAccount.LastUpdateTime), entity.LastUpdateTime).Set(nameof(OperateAccount.LastUserName), entity.LastUserName);

            return (await base.FindOneAndUpdateAsync(filter: filter, update: update)) != null;
        }

        //public async Task<bool> GetByMallIDList(List)

    }
}
