using Mc.Coupon.Weixin.Entity.Config;
using Mc.Coupon.Weixin.Entity.WX;
using Mc.Coupon.Weixin.Enum.WxCoupon;
using Mc.Coupon.Weixin.Repository;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;

namespace Mc.Coupon.Weixin.API.Repository.WxCoupon
{
    public class WxApiLogRepoAsync : WxCouponBaseRepository_MongoAsync<WxApiLog, string>
    {
        /// <summary>
        /// 请求日志
        /// </summary>
        /// <param name="log"></param>
        /// <returns></returns>
        public async Task<WxApiLog> RequestLog(string url, string method, string request, string des, WxApiType apiType, long? mallId = null, string stockId = "", string couponId = "", long? userId = null, string openId = "")
        {
            var log = new WxApiLog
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
        public async Task ResponseLog(WxApiLog log, HttpResponseMessage response)
        {
            log.ResponseTime = DateTime.Now;
            log.TimeSpan = (log.ResponseTime - log.RequestTime).Value.TotalMilliseconds;
            log.IsSuccess = response.StatusCode == System.Net.HttpStatusCode.OK;
            log.StatusCode = (int)response.StatusCode;
            //只记录application/json类型的响应内容
            if (response.Content.Headers.ContentType.MediaType == "application/json")
            {
                log.Response = await response.Content.ReadAsStringAsync();
            }
            #region 取header
            log.Header = response.Headers.ToString();
            var tryValues = new List<string>() as IEnumerable<string>;
            response.Headers.TryGetValues("Request-ID", out tryValues);
            if (tryValues != null)
            {
                log.RequestId = tryValues.FirstOrDefault();
            }
            #endregion
            await this.UpdateOneAsync(Filter.Where(x => x.ID == log.ID), log);
        }

        /// <summary>
        /// 无需响应但需更新响应信息
        /// </summary>
        /// <param name="log"></param>
        /// <param name="response"></param>
        /// <returns></returns>
        public async Task SuccessLog(WxApiLog log, string response)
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
        public async Task ErrorLog(WxApiLog log, Exception ex)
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

    }
}