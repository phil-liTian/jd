using Aop.Api.Request;
using Mallcoo.LiteApp.AlipayEntity.BaseInfo;
using Mallcoo.LiteApp.Business;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.Alipay
{
    public class AliBaseInfoUtil
    {
        private ILitelog liteLog;

        public AliBaseInfoUtil(ILitelog liteLog)
        {
            this.liteLog = liteLog;
        }

        /// <summary>
        /// 小程序查询版本构建状态
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task<MiniBaseInfoQueryResponse> MiniBaseInfoQuery(MiniBaseInfoQueryEntity entity)
        {
            MiniBaseInfoQueryResponse result = new MiniBaseInfoQueryResponse();
            var client = NetUtil.GetAliOpenClient(entity.appId);
            AlipayOpenMiniBaseinfoQueryRequest request = new AlipayOpenMiniBaseinfoQueryRequest();
            var response = client.Execute(request, null, entity.authToken);
            result.code = response.Code;
            result.msg = response.Msg + ":" + response.SubMsg; ;
            result.app_desc = response.AppDesc;
            result.app_english_name = response.AppEnglishName;
            result.app_logo = response.AppLogo;
            result.app_name = response.AppName;
            result.app_slogan = response.AppSlogan;
            result.category_names = response.CategoryNames;
            result.package_names = response.PackageNames;
            result.safe_domains = response.SafeDomains;
            result.service_email = response.ServiceEmail;
            result.service_phone = response.ServicePhone;
            return result;
        }

    }
}
