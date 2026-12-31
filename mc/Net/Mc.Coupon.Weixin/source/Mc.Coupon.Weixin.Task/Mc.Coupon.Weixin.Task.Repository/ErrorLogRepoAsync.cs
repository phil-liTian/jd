using Mc.Coupon.Weixin.Entity.Error;
using Mc.Coupon.Weixin.Enum.WxCoupon;
using Mc.Coupon.Weixin.Repository;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace Mc.Coupon.Weixin.Task.Repository
{
    public class ErrorLogRepoAsync : WxCouponBaseRepository_MongoAsync<ErrorLog, string>
    {
        /// <summary>
        /// 插入程序异常日志
        /// </summary>
        /// <returns></returns>
        public async System.Threading.Tasks.Task InsertExceptionLogAsync(string func, string errorMessage, Exception ex, string param)
        {
            await InsertAsync(new ErrorLog
            {
                ErrMessage = errorMessage,
                ErrorFunc = func,
                Exception = JsonConvert.SerializeObject(ex),
                Params = param,
                LogType = ErrorLogType.Exception,
            });
        }
        /// <summary>
        /// 插入业务异常日志
        /// </summary>
        /// <returns></returns>
        public async System.Threading.Tasks.Task InsertBusinessLogAsync(string func, string errorMessage, string errorcode, string param, ErrorLogBusinessType businessType)
        {
            await InsertAsync(new ErrorLog
            {
                ErrMessage = errorMessage,
                ErrorFunc = func,
                ErrorCode = errorcode,
                Params = param,
                LogType = ErrorLogType.BusinessError,
                BusinessType = businessType.ToString()
            });
        }
    }
}