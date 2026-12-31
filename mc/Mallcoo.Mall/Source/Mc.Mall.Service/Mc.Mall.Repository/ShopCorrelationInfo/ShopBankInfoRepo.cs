using Mc.Mall.Entity;
using Mc.Mall.Enum;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Repository.ShopCorrelationInfo
{
    /// <summary>
    /// 商家银行信息
    /// </summary>
    public class ShopBankInfoRepo : MallSPBaseRepository_Mongo<ShopBankInfo, long>
    {
        #region 新增商家银行信息
        /// <summary>
        /// 新增商家银行信息
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        private async Task<ShopBankInfo> Insert_ShopBankInfo(ShopBankInfo entity)
        {
            await base.InsertAsync(entity: entity);
            return entity;
        }
        #endregion

        #region 修改商家银行信息
        /// <summary>
        /// 修改商家银行信息
        /// </summary>
        /// <param name="entity">商家银行信息</param>
        /// <returns></returns>
        private async Task<ShopBankInfo> Modify_ShopBankInfo(ShopBankInfo entity)
        {
            var filter = Filter.And(Filter.Eq(nameof(ShopBankInfo.MallID), entity.MallID),
                                    Filter.Eq(nameof(ShopBankInfo.ShopID), entity.ShopID),
                                    Filter.Eq(nameof(ShopBankInfo.AccountBank), entity.AccountBank),
                                    Filter.Eq(nameof(ShopBankInfo.Status), Status.Normal));

            var update = Update.Set(nameof(ShopBankInfo.BankAccountType),entity.BankAccountType)
                               .Set(nameof(ShopBankInfo.AccountName),entity.AccountName)
                               .Set(nameof(ShopBankInfo.BankAddressCode), entity.BankAddressCode)
                               .Set(nameof(ShopBankInfo.BankBranchId), entity.BankBranchId)
                               .Set(nameof(ShopBankInfo.BankName), entity.BankName)
                               .Set(nameof(ShopBankInfo.BankInfoType), entity.BankInfoType)
                               .Set(nameof(ShopBankInfo.AccountNumber), entity.AccountNumber)
                               .Set(nameof(ShopBankInfo.UpdateID), entity.UpdateID)
                               .Set(nameof(ShopBankInfo.Updator), entity.Updator)
                               .Set(nameof(ShopBankInfo.UpdateTime), DateTime.Now);
            return await base.FindOneAndUpdateAsync(filter: filter, update: update);
        }
        #endregion

        #region 查询银行信息
        /// <summary>
        /// 查询银行信息
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="shopID">商家ID</param>
        /// <returns></returns>
        public async Task<List<ShopBankInfo>> Get_ShopBankInfoList(long mallID,long shopID)
        {
            var filter= Filter.And(Filter.Eq(nameof(ShopBankInfo.MallID), mallID),
                                    Filter.Eq(nameof(ShopBankInfo.ShopID), shopID),
                                    Filter.Eq(nameof(ShopBankInfo.Status), Status.Normal)
                                    );
            var sort = Sort.Descending(nameof(ShopBankInfo.UpdateTime));
            return await base.GetListAsync(filter: filter, sort: sort);
        }
        #endregion

        #region 判断数据是否存在
        /// <summary>
        /// 判断商家银行是否存在
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="shopID">商家ID</param>
        /// <param name="accountBank">开户银行</param>
        /// <returns></returns>
        private async Task<ShopBankInfo> IsExists(long mallID,long shopID,int  accountBank)
        {
            var filter = Filter.And(Filter.Eq(nameof(ShopBankInfo.MallID), mallID),
                                    Filter.Eq(nameof(ShopBankInfo.ShopID), shopID),
                                    Filter.Eq(nameof(ShopBankInfo.Status), Status.Normal),
                                    Filter.Eq(nameof(ShopBankInfo.AccountBank), accountBank));
            return await base.GetAsync(filter: filter);
        }
        #endregion

        #region 商家银行数据新增Or修改
        /// <summary>
        /// 商家银行数据新增Or修改
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task<ShopBankInfo> SynchronizationShopQualifyInfo(ShopBankInfo entity)
        {
            // 判断数据是否存在
            var isExistsEn = await IsExists(mallID: entity.MallID, shopID: entity.ShopID, accountBank: entity.AccountBank);
            #region 如果数据存在
            if (isExistsEn != null)
            {
                return await Modify_ShopBankInfo(entity: entity);
            }
            #endregion
            #region 如果数据不存在
            else
            {
                #region 商家与银行一对多关系后去除
                //一对多关系,数据不存在时需先修改掉之前可能有的数据 改为冻结状态
                var filter = Filter.And(Filter.Eq(nameof(ShopBankInfo.MallID), entity.MallID),
                                        Filter.Eq(nameof(ShopBankInfo.ShopID), entity.ShopID),
                                        Filter.Eq(nameof(ShopBankInfo.Status), Status.Normal));
                var udpate = Update.Set(nameof(ShopBankInfo.Status),Status.Freezed);
                await base.FindOneAndUpdateAsync(filter: filter, update: udpate);
                #endregion

                return await Insert_ShopBankInfo(entity: entity);
            }
            #endregion
        }

        #endregion

    }
}
