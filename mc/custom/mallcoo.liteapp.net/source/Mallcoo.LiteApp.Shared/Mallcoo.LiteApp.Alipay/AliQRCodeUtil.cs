using Aop.Api.Request;
using Mallcoo.LiteApp.AlipayEntity.Url;
using Mallcoo.LiteApp.Business;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.Alipay
{
    /// <summary>
    /// Url生成
    /// </summary>
    public class AliQRCodeUtil
    {
        private ILitelog liteLog;

        public AliQRCodeUtil(ILitelog liteLog)
        {
            this.liteLog = liteLog;
        }

        /// <summary>
        /// 生成Url scheme码
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public string SchemeGenerate(SchemeGenerateEntity entity)
        {
            const string schemeFormat = "alipays://platformapi/startapp?appId={0}&page={1}&query={2}";
            return string.Format(schemeFormat, entity.appId, "v/index/index", "q=" + System.Web.HttpUtility.UrlEncode(entity.url));
        }

        /// <summary>
        /// 关联普通二维码
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task<MiniQrcodeBindResponse> MiniQrcodeBind(MiniQrcodeBindEntity entity)
        {
            MiniQrcodeBindResponse result = new MiniQrcodeBindResponse();
            var client = NetUtil.GetAliOpenClient(entity.appId);
            AlipayOpenMiniQrcodeBindRequest request = new AlipayOpenMiniQrcodeBindRequest();
            request.BizContent = JsonConvert.SerializeObject(entity);
            var response = client.Execute(request, null, entity.authToken);
            result.code = response.Code;
            result.msg = response.Msg+":"+ JsonConvert.SerializeObject(response)+":"+ JsonConvert.SerializeObject(entity);
            result.route_group = response.RouteGroup;
            liteLog.LogInfo(new
            {
                Url = "MiniQrcodeBind",
                RequestData = JsonConvert.SerializeObject(entity),
                ResponseData = JsonConvert.SerializeObject(response),
                AppId = entity.authToken
            }, "Alipay", "MP");
            return result;
        }

        /// <summary>
        /// 删除已关联普通二维码
        /// </summary>
        /// <returns></returns>
        public async Task<MiniQrcodeUnbindResponse> MiniQrcodeUnbind(MiniQrcodeUnbindRequest entity)
        {
            MiniQrcodeUnbindResponse result = new MiniQrcodeUnbindResponse();
            var client = NetUtil.GetAliOpenClient(entity.appId);
            AlipayOpenMiniQrcodeUnbindRequest request = new AlipayOpenMiniQrcodeUnbindRequest();
            request.BizContent = JsonConvert.SerializeObject(entity);
            var response = client.Execute(request, null, entity.authToken);
            result.code = response.Code;
            result.msg = response.Msg;
            liteLog.LogInfo(new
            {
                Url = "MiniQrcodeUnbind",
                RequestData = JsonConvert.SerializeObject(entity),
                ResponseData = JsonConvert.SerializeObject(response),
                AppId = entity.authToken
            }, "Alipay", "MP");
            return result;
        }
    }
}
