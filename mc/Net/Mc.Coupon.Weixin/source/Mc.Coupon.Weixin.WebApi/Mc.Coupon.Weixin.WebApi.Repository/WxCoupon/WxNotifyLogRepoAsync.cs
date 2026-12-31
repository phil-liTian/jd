using Mc.Coupon.Weixin.Entity.Config;
using Mc.Coupon.Weixin.Entity.WX;
using Mc.Coupon.Weixin.Enum.WxCoupon;
using Mc.Coupon.Weixin.Repository;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;

namespace Mc.Coupon.Weixin.API.Repository.WxCoupon
{
    public class WxNotifyLogRepoAsync : WxCouponBaseRepository_MongoAsync<WxNotifyLog, string>
    {
        /// <summary>
        /// 请求日志
        /// </summary>
        /// <param name="log"></param>
        /// <returns></returns>
        public async Task<WxNotifyLog> RequestLog(string url, string method, string request, string des, WxApiType apiType, long? mallId = null, string stockId = "", string couponId = "", long? userId = null, string openId = "")
        {
            var log = new WxNotifyLog
            {
                Url = url,
                Description = des,
                Method = method,
                Request = request,
                RequestTime = DateTime.Now,
                APIType = apiType,
                MallID = mallId,
                StockID = stockId,
                CouponID = couponId,
                UserID = userId,
                OpenID = openId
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
        public async Task ResponseLog(WxNotifyLog log, HttpResponseMessage response)
        {
            log.ResponseTime = DateTime.Now;
            log.TimeSpan = (log.ResponseTime - log.RequestTime).Value.TotalMilliseconds;
            log.IsSuccess = response.StatusCode == System.Net.HttpStatusCode.OK;
            log.StatusCode = (int)response.StatusCode;
            log.Response = await response.Content.ReadAsStringAsync();
            await this.UpdateOneAsync(Filter.Where(x => x.ID == log.ID), log);
        }

        /// <summary>
        /// 无需响应但需更新响应信息
        /// </summary>
        /// <param name="log"></param>
        /// <param name="response"></param>
        /// <returns></returns>
        public async Task SuccessLog(WxNotifyLog log, string response)
        {
            log.ResponseTime = DateTime.Now;
            log.TimeSpan = (log.ResponseTime - log.RequestTime).Value.TotalMilliseconds;
            log.IsSuccess = true;
            log.StatusCode = 200;
            log.Response = response;
            await this.UpdateOneAsync(Filter.Where(x => x.ID == log.ID), log);
        }
        /// <summary>
        /// 报错日志
        /// </summary>
        /// <param name="log"></param>
        /// <param name="ex"></param>
        /// <returns></returns>
        public async Task ErrorLog(WxNotifyLog log, Exception ex)
        {
            try
            {
                log.ExceptionInfo = JsonConvert.SerializeObject(ex);
                log.IsSuccess = false;
                await this.UpdateOneAsync(Filter.Where(x => x.ID == log.ID), log);
            }
            catch
            {
            }

        }

        public async Task<List<WxNotifyLog>> GetRepairData(DateTime startTime, DateTime endTime)
        {
            var filter = Filter.Gte(x => x.RequestTime, startTime);
            filter &= Filter.Lte(x => x.RequestTime, endTime);
            filter &= Filter.Eq(x => x.IsSuccess, true);
            var sort = Sort.Ascending(x => x.RequestTime);
            return await GetListAsync(filter);
        }

        /// <summary>
        /// 获取指定时段的通知日志
        /// </summary>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <returns></returns>
        public async Task<List<WxNotifyLog>> GetNotifyData(DateTime startTime, DateTime endTime)
        {
            var filter = Filter.Gte(x => x.RequestTime, startTime);
            filter &= Filter.Lte(x => x.RequestTime, endTime);
            filter &= Filter.Eq(x => x.APIType, WxApiType.Notify);
            var sort = Sort.Ascending(x => x.RequestTime);
            return await GetListAsync(filter);
        }
    }
}