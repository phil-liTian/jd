using Mc.CardVoucher.Entity.Info;
using Mc.CardVoucher.Repository.Mongo;
using Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.Repository.Record
{
    /// <summary>
    /// 券信息【冷表】-异步仓储
    /// </summary>
    public class CardVoucherInfo_historyRepositoryAsync : Ext_CardVoucherBaseRepositoryAsync_Mongo<CardVoucherInfo_history, long>
    {
        #region 【券合并接口专用（Merge）】
        /// <summary>
        /// 获取老用户的所有券的基本信息集合
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<List<CardVoucherInfo_history>> GetListByOldUserID(MergeParam request)
        {
            //设置需要返回的字段
            var projection = Projection.Include(nameof(CardVoucherInfo_history.ID)).Include(nameof(CardVoucherInfo_history.CardVoucherRuleID));
            //设置查询条件
            var cviFilter_Get = Filter.And(Filter.Eq(nameof(CardVoucherInfo_history.MallID), request.MallID), Filter.Eq(nameof(CardVoucherInfo_history.UserID), request.OldUserID));
            //获取当前用户的券
            return await GetListAsync(cviFilter_Get, projection, limit: 9999);
        }

        /// <summary>
        /// 合并当前用户所有的券
        /// </summary>
        /// <param name="request"></param>
        /// <param name="couponIds"></param>
        /// <returns></returns>
        public async Task Merge(MergeParam request, IEnumerable<long> couponIds)
        {
            //设置修改数据
            var update = Update
                .Set(nameof(CardVoucherInfo_history.UserID), request.NewUserID)
                //.Set(nameof(CardVoucherInfo.UserName), request.UserName)
                //.Set(nameof(CardVoucherInfo.NickName), request.NickName)
                //.Set(nameof(CardVoucherInfo.CardNo), request.CardNo)
                //.Set(nameof(CardVoucherInfo.Mobile), request.Mobile)
                .Set(nameof(CardVoucherInfo_history.OriginalUID), request.OldUserID)
                .Set(nameof(CardVoucherInfo_history.UpdateTime), DateTime.Now);
            if (!string.IsNullOrEmpty(request.UserName))
            {
                update = update.Set(nameof(CardVoucherInfo_history.UserName), request.UserName);
            }
            if (!string.IsNullOrEmpty(request.NickName))
            {
                update = update.Set(nameof(CardVoucherInfo_history.NickName), request.NickName);
            }
            if (!string.IsNullOrEmpty(request.CardNo))
            {
                update = update.Set(nameof(CardVoucherInfo_history.CardNo), request.CardNo);
            }
            if (!string.IsNullOrEmpty(request.Mobile))
            {
                update = update.Set(nameof(CardVoucherInfo_history.Mobile), request.Mobile);
            }
            //设置查询条件
            var filter = Filter.And(Filter.Eq(nameof(CardVoucherInfo_history.MallID), request.MallID), Filter.In(nameof(CardVoucherInfo_history.ID), couponIds));
            //合并当前用户的券
            await UpdateManyAsync(filter, update);
        }
        #endregion
    }
}
