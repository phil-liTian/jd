using Mc.PayCenter.Entity.App;
using Mc.PayCenter.Repository.App;
using Mc.PayCenter.Util;
using Microsoft.Extensions.DependencyInjection;

namespace Mc.PayCenter.Service
{
    /// <summary>
    /// 历史记录
    /// </summary>
    [DependencyIoc(typeof(AccountVersionService))]
    public class AccountVersionService
    {
        /// <summary>
        /// 商场应用账号历史记录
        /// </summary>
        private AccountVersionRepositoryAsync _repository = GlobalAppContext.ServiceProvider.GetRequiredService<AccountVersionRepositoryAsync>();
        //private static AccountVersionService _instance = new AccountVersionService();

        //public static AccountVersionService Instance
        //{
        //    get { return _instance; }
        //}
        /// <summary>
        /// 新增
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task Add(MallAppAccount mallAppAccountEn)
        {
            AccountVersion entity = MallAppAcount2AccountVersion(mallAppAccountEn);
            await _repository.Add(entity: entity);
        }


        //修改商场应用账号增加历史记录

        #region 数据兑换
        /// <summary>
        /// 把商场应用账号数据转换为历史记录
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        private AccountVersion MallAppAcount2AccountVersion(MallAppAccount entity)
        {
            AccountVersion verionEn = new AccountVersion();
            verionEn.ID = entity.ID + "_" + entity.Version;
            verionEn.MallId = entity.MallId;
            verionEn.Name = entity.Name;
            verionEn.AppId = entity.AppId;
            verionEn.Enabled = entity.Enabled;
            verionEn.CustomPayAccount = entity.CustomPayAccount;
            verionEn.PayAccount = entity.PayAccount;
            verionEn.MallAccount = entity.MallAccount;
            verionEn.UpdateUserId = entity.UpdateUserId;
            verionEn.UpdateUserName = entity.UpdateUserName;
            verionEn.UpdateTime = entity.UpdateTime;
            verionEn.Version = entity.Version;
            return verionEn;
        }

        #endregion 


    }
}
