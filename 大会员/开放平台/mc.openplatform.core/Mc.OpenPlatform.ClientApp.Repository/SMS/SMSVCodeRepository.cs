using Mc.OpenPlatform.Entity;
using Mc.OpenPlatform.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.Repository
{
    /// <summary>
    /// 短信验证仓储
    /// </summary>
    public class SMSVCodeRepositoryAsync : Ext_OpenPlatformBaseRepositoryAsync_Mongo<SMSVCode, string>
    {
        public async Task Insert(SMSVCode entity)
        {
            await base.InsertAsync(entity);
        }
        /// <summary>
        /// 检验验证码
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task<SMSVCode> CheckSMSCode(SMSVCode entity)
        {
            var filter = Filter.And(
                Filter.Eq(nameof(SMSVCode.AppID), entity.AppID),
                Filter.Eq(nameof(SMSVCode.MallID), entity.MallID),
                Filter.Eq(nameof(SMSVCode.Mobile), entity.Mobile),
                Filter.Eq(nameof(SMSVCode.VCode), entity.VCode),
                Filter.Eq(nameof(SMSVCode.SMSType), entity.SMSType),
                Filter.Gt(nameof(SMSVCode.ExpiredTime), DateTime.Now));
            var sort = Sort.Descending(nameof(SMSVCode.CreateTime));
            return await base.GetAsync(filter, null, sort);
        }
    }
}
