using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Coupon.Weixin.Entity.Error;
using Mc.Coupon.Weixin.Enum.WxCoupon;
using Mc.Coupon.Weixin.WebApi.Repository.Error;

namespace Mc.Coupon.Weixin.WebApi.Service.V1
{
    public class ErrorLogService
    {
        /// <summary>
        /// 错误日志DB
        /// </summary>
        private static ErrorLogRepositoryAsync errRepo
        {
            get { return MongoDB.Repository.RepositoryContainer.Resolve<ErrorLogRepositoryAsync>(); }
        }
        /// <summary>
        /// 插入程序异常日志
        /// </summary>
        /// <returns></returns>
        public async Task InsertExceptionLogAsync(string func, string errorMessage, Exception ex, string param)
        {
            await errRepo.InsertExceptionLogAsync(func, errorMessage, ex, param);
        }
        /// <summary>
        /// 插入业务异常日志
        /// </summary>
        /// <returns></returns>
        public async Task InsertBusinessLogAsync(string func, string errorMessage, string errorcode, string param, ErrorLogBusinessType businessType)
        {
            await errRepo.InsertBusinessLogAsync(func, errorMessage, errorcode, param, businessType);
        }

    }
}