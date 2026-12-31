using Mallcoo.LiteApp.Business;
using Mallcoo.LiteApp.Business.Ioc;
using Mallcoo.LiteApp.Code;
using Mallcoo.LiteApp.Manager.LiteApp2;
using Mallcoo.LiteApp.Service.ContractModel;
using Mallcoo.LiteApp.Service.ContractModel.DTO.Privacy.Model;
using Mallcoo.LiteApp.Service.ContractModel.DTO.Privacy.Request;
using Mallcoo.LiteApp.Wechat;
using Mallcoo.LiteApp.WechatEnity.BaseInfo.Request;

namespace Mallcoo.LiteApp.API.Service
{
    /// <summary>
    /// 隐私协议功能
    /// </summary>
    [DependencyIoc(typeof(PrivacySettingService))]
    public class PrivacySettingService : BaseService
    {
        private BaseInfoUtil baseInfoUtil = new BaseInfoUtil(new LiteLogService());

        /// <summary>
        /// 重新设置隐私协议
        /// </summary>
        /// <param name="resetPrivacyDataRequest"></param>
        /// <returns></returns>
        public async Task<APIResponse<ResetPrivacyDataResponse>> ResetPrivacyData(ResetPrivacyDataRequest resetPrivacyDataRequest)
        {
            if (resetPrivacyDataRequest == null || resetPrivacyDataRequest.MallId == 0)
            {
                throw new McException(Code.ApiReponseCode.ParameterError);
            }

            var miniToken = await GetMiniToken(resetPrivacyDataRequest.AppId);
            var privacyResponse = await LiteApp2ServiceClient.GetInstance.GetPrivacySettingDefaultAsync(new GetPrivacySettingDefaultRequest()
            {
                MiniAppType = 1,
                MallId = resetPrivacyDataRequest.MallId,
                AppId = resetPrivacyDataRequest.AppId
            });
            if (privacyResponse.Code == 1 && privacyResponse.Data != null)
            {
                SetPrivacySettingRequest settingRequest = new SetPrivacySettingRequest()
                {
                    access_token = miniToken,
                    privacy_ver = 2,
                    owner_setting = new SetPrivacySettingOwnerSetting()
                    {
                        notice_method = "小程序弹窗",
                    },
                    setting_list = new List<SetPrivacySettingSettingList>() { }
                };
                //填写联系方式
                if (privacyResponse.Data.ContractList.Any(l => l.ContractType == 1))
                {
                    settingRequest.owner_setting.contact_email = privacyResponse.Data.ContractList.First(l => l.ContractType == 1).ContractAddress;
                }

                if (privacyResponse.Data.ContractList.Any(l => l.ContractType == 2))
                {
                    settingRequest.owner_setting.contact_phone = privacyResponse.Data.ContractList.First(l => l.ContractType == 2).ContractAddress;
                }

                if (privacyResponse.Data.ContractList.Any(l => l.ContractType == 3))
                {
                    settingRequest.owner_setting.contact_qq = privacyResponse.Data.ContractList.First(l => l.ContractType == 3).ContractAddress;
                }

                if (privacyResponse.Data.ContractList.Any(l => l.ContractType == 4))
                {
                    settingRequest.owner_setting.contact_weixin = privacyResponse.Data.ContractList.First(l => l.ContractType == 4).ContractAddress;
                }

                foreach (var item in privacyResponse.Data.PrivacyFieldList)
                {
                    settingRequest.setting_list.Add(new SetPrivacySettingSettingList()
                    {
                        privacy_key = item.FieldKey,
                        privacy_text = item.FieldValue
                    });
                }
                if (privacyResponse.Data.CustomPrivacyContext.CustomPrivacyType != null && privacyResponse.Data.CustomPrivacyContext.CustomPrivacyType != 1)
                {
                    //需要上传协议
                    var uploadResult = await baseInfoUtil.Uploadprivacyextfile(new UploadprivacyextfileRequest()
                    {
                        access_token = miniToken,
                        privacyContent = privacyResponse.Data.CustomPrivacyContext.PrivacyContent
                    });
                    if (!uploadResult.IsSuccess())
                    {
                        throw new McException(Code.ApiReponseCode.UploadPrivacyFail, Code.ApiReponseCode.UploadPrivacyFail.GetDesc() + ":" + uploadResult.errmsg);
                    }
                    settingRequest.owner_setting.ext_file_media_id = uploadResult.ext_file_media_id;
                }
                await baseInfoUtil.SetPrivacySetting(settingRequest);
            }
            return APIResponse<ResetPrivacyDataResponse>.Success(new ResetPrivacyDataResponse()); ;
        }
    }
}
