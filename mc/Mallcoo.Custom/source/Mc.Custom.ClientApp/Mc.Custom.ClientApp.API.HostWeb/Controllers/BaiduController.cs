using Mc.Custom.ClientApp.Service;
using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel.Baidu;
using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;

namespace Mc.Custom.ClientApp.API.HostCore.Controllers
{
    public class BaiduController : BaseApiController
    {
        #region 配置信息
        /// <summary>
        /// 百度接口Secret
        /// </summary>
        const string BaiduParkingOrderSecretConfigKey = "Baidu_Secret_ParkSyncPay";
        /// <summary>
        /// 开放平台app信息
        /// </summary>
        const string BaiduParkingOrderOpenPlatformAppConfigKey = "Baidu_ParkingOrder_Openplatform";
        #endregion
        /// <summary>
        /// 百度停车缴费-开卡跳转车场缴费
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel<string>> Parking(BaiduParkingRequest request)
        {
            if (string.IsNullOrEmpty(request.Mobile))
            {
                return new ResponseModel<string>() { Code = -1, Message = "参数错误" };
            }
            string mobile = HttpUtility.UrlDecode(request.Mobile);
            var config = await MallExtentionConfigService.GetMallExtentionConfig(new Service.ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
            {
                MallID = request.MallID,
                ConfigKey = BaiduParkingOrderSecretConfigKey
            });
            if (config.Code != 1)
            {
                return new ResponseModel<string>() { Code = 0, Message = "功能配置不正确" };
            }
            //mobile解密
            try
            {
                mobile = Mc.Custom.Code.EncryptHelper.AES128ECBDecryptBase64(request.Mobile, config.Data.ConfigValue);
            }
            catch
            {
                return new ResponseModel<string>() { Code = 0, Message = "手机号解密失败" };
            }

            //获取开放平台配置
            var appInfo = await OpenPlatformService.GetExConfigAppInfo(request.MallID, BaiduParkingOrderOpenPlatformAppConfigKey);
            if (appInfo == null)
            {
                return new ResponseModel<string>() { Code = 0, Message = "功能配置不正确" };
            }

            #region 跳转登录-自动开卡

            //MC-开卡
            var openMallCardResult = await WeiXin.McOpenApi.GetInstance.OpenUserMallCardByMallCardTypeIDV2<WeiXin.ContractModel.WeiXinOpenAPIOpenCardResponse>(mobile, null, appInfo.AppID, appInfo.PublicKey, appInfo.PrivateKey, DataSource: Enum.MallcooOpenPlatform.OpenUserMallCardDataSource.Web);
            //成功或已为会员
            if (openMallCardResult.Code == 1 || openMallCardResult.Code == 307)
            {
                //string parkingUrl = $"{Util.Config.Mallcoo_SiteDomain}a/parking/{request.MallID}/home/index";
                string loginUrl = $"{Util.Config.Mallcoo_SiteDomain}a/user/{request.MallID}/identity/verifytoken?ticket={openMallCardResult.Data.Ticket}&callbackurl1={HttpUtility.UrlEncode(request.RedirectUrl)}&callbackurl2=";
                return new ResponseModel<string>() { Code = 1, Data = loginUrl };
            }
            else
            {
                return new ResponseModel<string>() { Code = 0, Message = "失败" };
            }

            #endregion
        }

    }
}