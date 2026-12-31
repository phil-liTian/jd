using Mc.CardVoucher.ContractModel.DTO.MP.Config;
using Mc.CardVoucher.Entity;
using Mc.CardVoucher.MP.Repository.Log;
using Mc.CardVoucher.Repository.Mongo;
using MongoDB.Driver;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.MP.Repository
{
    /// <summary>
    /// 卡券系统配置--仓储
    /// </summary>
    public class CouponConfigRepositoryAsync : CardVoucherBaseRepositoryAsync_Mongo<CouponConfig, string>
    {
        //#region 初始化

        ///// <summary>
        ///// 表名
        ///// </summary>
        //private const string TableName = nameof(CouponConfig);

        ///// <summary>
        ///// 日志记录-异步仓储
        ///// </summary>
        //private OperatingLogRepositoryAsync olra
        //{
        //    get { return RepositoryContainer.Resolve<OperatingLogRepositoryAsync>(); }
        //}

        //#endregion

        //#region 操作卡券系统配置

        ///// <summary>
        ///// 操作卡券系统配置
        ///// </summary>
        ///// <param name="cc">卡券系统配置实体</param>
        ///// <returns></returns>
        //public async Task<bool> Operating(CouponConfig cc)
        //{
        //    var update = Update
        //        .Set(nameof(CouponConfig.IsVerifyPhone), cc.IsVerifyPhone)
        //        .Set(nameof(CouponConfig.IsWXAPN), cc.IsWXAPN)
        //        .Set(nameof(CouponConfig.IsWXCoupon), cc.IsWXCoupon)
        //        .Set(nameof(CouponConfig.TypeList), cc.TypeList)
        //        .Set(nameof(CouponConfig.IsAllowCancelRecord), cc.IsAllowCancelRecord)
        //        .Set(nameof(CouponConfig.AllowRevokeCount), cc.AllowRevokeCount)
        //        .Set(nameof(CouponConfig.AllowRevokeHours), cc.AllowRevokeHours);

        //    var filter = Filter.And(Filter.Eq(nameof(CouponConfig.MallID), cc.MallID));
        //    if (await this.UpdateOneAsync(filter: filter, update: update, isUpsert: true) == null)
        //    {
        //        return false;
        //    }
        //    return true;
        //}

        //#endregion


        /// <summary>
        /// 更改商户券配置
        /// </summary>
        /// <param name="request">商户券配置数据</param>
        /// <returns></returns>
        public async Task UpdateShopRuleAudit(SaveShopConfigRequest request)
        {
            var filter = Filter.Where(x => x.MallID == request.MallID);
            var update = Update.Set(x => x.IsAuditShopRule, request.IsAuditShopRule);
            await UpdateOneAsync(filter, update);
        }

        #region 获取商场关于卡券系统的配置信息

        /// <summary>
        /// 获取商场关于卡券系统的配置信息
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <returns></returns>
        public Task<CouponConfig> Get(long mallID)
        {
            return this.GetAsync(p => p.MallID == mallID);
        }

        ///// <summary>
        ///// 通过商场ID修改长效二维码天数
        ///// </summary>
        ///// <param name="mallID">商场ID</param>
        ///// <param name="days">长效二维码天数</param>
        ///// <returns></returns>
        //public async Task ModifyQrCodeTime(long mallID,int days)
        //{
        //    var filter = Filter.Eq(nameof(CouponConfig.MallID), mallID);
        //    var update = Update.Set(nameof(CouponConfig.LongDayQRCode), days);
        //    await base.FindOneAndUpdateAsync(filter: filter, update: update);
        //}

        ///// <summary>
        ///// 获取商场关于卡券系统的配置信息
        ///// </summary>
        ///// <param name="mallID"></param>
        ///// <returns></returns>
        //public CouponConfig GetByMallID(long mallID)
        //{
        //    return this.GetAsync(p => p.MallID == mallID, x => new { x.ID, x.IsVerifyPhone, x.IsWXAPN, x.IsWXCoupon, x.MallID, x.TypeList }).Result;
        //}

        ///// <summary>
        ///// 获取商场关于卡券系统的配置信息列表
        ///// </summary>
        ///// <param name="mallIDList">商场ID集合</param>
        ///// <returns></returns>
        //public async Task<List<CouponConfig>> GetByMallIDList(List<long> mallIDList)
        //{
        //    return await base.GetListAsync(p => mallIDList.Contains(p.MallID), x => new { x.ID, x.IsVerifyPhone, x.IsWXAPN, x.IsWXCoupon, x.MallID, x.TypeList, x.IsAllowCancelRecord, x.AllowRevokeCount, x.AllowRevokeHours });
        //}

        #endregion
    }
}
