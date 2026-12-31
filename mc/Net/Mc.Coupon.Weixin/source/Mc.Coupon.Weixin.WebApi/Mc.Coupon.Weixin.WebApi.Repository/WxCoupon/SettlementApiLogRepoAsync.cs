using Mc.Coupon.Weixin.Entity.WX;
using Mc.Coupon.Weixin.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.Weixin.WebApi.Repository.WxCoupon
{
    public class SettlementApiLogRepoAsync : WxCouponBaseRepository_MongoAsync<SettlementApiLog, string>
    {
        /// <summary>
        /// 请求日志
        /// </summary>
        /// <param name="log"></param>
        /// <returns></returns>
        public async Task<SettlementApiLog> RequestLog(long mallID, string orderNo, string url, string method, string request, string des)
        {
            var log = new SettlementApiLog
            {
                MallID=mallID,
                OrderNo = orderNo,
                Url = url,
                Description = des,
                Method = method,
                Request = request,
                RequestTime = DateTime.Now
            };
            await this.InsertAsync(log);
            return log;
        }
        /// <summary>
        /// 响应日志
        /// </summary>
        /// <param name="log"></param>
        /// <param name="response"></param>
        /// <returns></returns>
        public async System.Threading.Tasks.Task ResponseLog(SettlementApiLog log)
        {
            log.ResponseTime = DateTime.Now;
            log.TimeSpan = (log.ResponseTime - log.RequestTime).Value.TotalMilliseconds;
            await this.UpdateOneAsync(Filter.Where(x => x.ID == log.ID), log);
        }
        /// <summary>
        /// 报错日志
        /// </summary>
        /// <param name="log"></param>
        /// <param name="ex"></param>
        /// <returns></returns>
        public async System.Threading.Tasks.Task ErrorLog(SettlementApiLog log)
        {
            await this.UpdateOneAsync(Filter.Where(x => x.ID == log.ID), log);
        }
    }
}
