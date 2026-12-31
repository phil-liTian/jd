using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Repository.MongoHidden;
using MongoDB.Driver;
using MongoDB.Driver.Core;
using MongoDB.Driver.Builders;
using MongoDB.Driver.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Bson.Serialization.Serializers;
using MongoDB.Bson.Serialization;

namespace Mc.CardVoucher.MP.Repository.Info
{
    /// <summary>
    /// 卡券信息-异步仓储 【隐藏节点】
    /// </summary>
    public class CardVoucherInfoRepositoryAsync_Hidden : Ext_CardVoucherBaseRepositoryAsync_Mongo_Hidden<CardVoucherInfo, long>
    {
        /// <summary>
        /// 根据查询字符串获取一批数据【分页】
        /// </summary>
        /// <param name="queryString">filter字符串</param>
        /// <param name="pageIndex">当前页数</param>
        /// <param name="pageSize">每页条数</param>
        /// <returns></returns>
        public async Task<List<CardVoucherInfo>> GetPage(string queryString, int pageIndex, int pageSize)
        {
            var filter = QueryParse(queryString);

            int skipCount = (pageIndex - 1) * pageSize;
            List<CardVoucherInfo> couponList = await GetListAsync(filter: filter, limit: pageSize, skip: skipCount).ConfigureAwait(false);
            return HandleCouponHelper.HandleCouponList(couponList);
        }

        /// <summary>
        /// 根据查询字符串获取其能查询到的数据总量
        /// </summary>
        /// <param name="queryString">filter字符串</param>
        /// <returns></returns>
        public async Task<long> GetCount(string queryString)
        {
            var filter = QueryParse(queryString);
            return await CountAsync(filter).ConfigureAwait(false);
        }

        /// <summary>
        /// 将查询字符串转换为Filter对象
        /// </summary>
        /// <param name="queryString">filter字符串</param>
        /// <returns></returns>
        private FilterDefinition<CardVoucherInfo> QueryParse(string queryString)
        {
            FilterDefinition<CardVoucherInfo> filter = Filter.Empty;
            if (string.IsNullOrWhiteSpace(queryString))
            {
                return filter;
            }
            return QueryDocument.Parse(queryString);
        }
    }
}
