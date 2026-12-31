using Mc.Custom.ClientApp.Repository.WeiXin;
using Mc.Custom.ClientApp.Service.ContractModel.WeiXin;
using Mc.Custom.Entity.WeiXin;
using Mc.Mall.Code;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service
{
    public class WeiXinService : WeiXin.Interface.IGetWeiXinMemberCardActivateConfig
    {
        private WeiXinMemberCardConfigRepo weixinMemberCardConfigRepo => RepositoryContainer.Resolve<WeiXinMemberCardConfigRepo>();

        private WeiXinMemberCardActivateConfigRepo weixinMemberCardActivateConfigRepo => RepositoryContainer.Resolve<WeiXinMemberCardActivateConfigRepo>();

        private static TemplateMessageConfigRepo templateMessageConfigRepo => RepositoryContainer.Resolve<TemplateMessageConfigRepo>();

        public async Task<WeiXinMemberCardConfigModel> GetWeiXinMemberCardConfigAsync(long mallID, string card_id = null)
        {
            var config = await weixinMemberCardConfigRepo.GetOneAsync(mallID, card_id);
            if (config != null)
            {
                return new WeiXinMemberCardConfigModel()
                {
                    MallID = mallID,
                    card_id = config.card_id,
                    url = config == null ? "" : config.ActivateUrl,
                    background_pic_url = config.background_pic_url,
                    supply_bonus = config.supply_bonus,
                    custom_field_level = config.custom_field_level,
                    background_pic_urls = config.background_pic_urls == null ? null : config.background_pic_urls.ToDictionary(o => o.CardTypeID, p => p.Photo)

                };
            }
            return null;
        }

        /// <summary>
        /// 获取全部已配置微信会员卡的商场 MallID 列表（去重）
        /// <para>对齐旧 Job WeiXinUserViewCardAllMallJob 的订阅源：WeiXinBusiness.GetAllAsync().Select(o=>o.MallID).Distinct()。</para>
        /// <para>供 WeiXin/UpdateWeiXinMemberCardInfoV2 判存使用，仅处理已配置微信卡的商场消息。</para>
        /// </summary>
        public async Task<List<long>> GetAllConfiguredMallIDsAsync()
        {
            var configs = await weixinMemberCardConfigRepo.GetListAsync();
            if (configs == null)
            {
                return new List<long>();
            }
            return configs.Select(o => o.MallID).Distinct().ToList();
        }

        //public async Task<string> GetWeiXinName(long mallID)
        //{
        //    var weixinConfig = await weixinConfigRepo.GetByMallID(mallID);
        //    return weixinConfig.Name;
        //}

        public static async Task<TemplateMessageConfig> GetTemplateMessageConfig(long mallId, string module)
        {
            return await templateMessageConfigRepo.GetAsync(o => o.MallID == mallId && o.Module == module);
        }

        public static async Task<WeiXin.ContractModels.MessageTemplate.MessageTemplateSendResponse> SendTemplateMessage(long mallId, WeiXin.ContractModels.MessageTemplate.MessageTemplateSendRequest request, string accessToken = "")
        {
            if (string.IsNullOrEmpty(accessToken))
            {
                accessToken = Mc.Custom.WeiXin.WeiXinCommon.GetAccessToken(mallId);
            }
            return await Mc.Custom.WeiXin.WeiXinCommon.SendTemplateMessage(request, accessToken);
        }

        /// <summary>
        /// 发送模板消息
        /// </summary>
        /// <param name="config"></param>
        /// <param name="replaceParams"></param>
        /// <param name="openId"></param>
        /// <param name="accountToken"></param>
        /// <returns></returns>
        public static async Task<ContractModel.ResponseModel> SendCustomTemplateMessage(Entity.WeiXin.TemplateMessageConfig config, List<ContractModel.Common.WeChatTemplateMessageParamReplaceItemModel> replaceParams, string openId, string accountToken = "")
        {
            var sendRequest = new WeiXin.ContractModels.MessageTemplate.MessageTemplateSendRequest()
            {
                touser = openId,
                template_id = config.TemplateID,
                url = config.Url,
                miniprogram = new WeiXin.ContractModels.MessageTemplate.Miniprogram()
                {
                    appid = config.AppID,
                    pagepath = config.PagePath,
                }
            };
            if (!string.IsNullOrWhiteSpace(config.Url))
            {
                sendRequest.url = config.Url;
            }
            if (!string.IsNullOrWhiteSpace(config.AppID))
            {
                sendRequest.miniprogram = new WeiXin.ContractModels.MessageTemplate.Miniprogram()
                {
                    appid = config.AppID
                };
                if (config.PagePath.StartsWith("http"))
                {
                    sendRequest.miniprogram.pagepath = System.Web.HttpUtility.UrlEncode(config.PagePath);
                }
                else
                {
                    sendRequest.miniprogram.pagepath = config.PagePath;
                }
            }
            Func<string, string> replaceParamFunc = (string value) =>
             {
                 if (string.IsNullOrWhiteSpace(value))
                 {
                     return value;
                 }
                 foreach (var item in replaceParams)
                 {
                     value = value.Replace(item.Key, item.Value);
                 }
                 return value;
             };
            foreach (var item in config.ContentParams)
            {
                sendRequest.AddContantParam(item.Key, replaceParamFunc(item.Value), item.Color);
            }
            var wxResult = await SendTemplateMessage(config.MallID, sendRequest, accountToken);
            return new ContractModel.ResponseModel()
            {
                Code = wxResult.errcode == 0 ? 1 : 0,
                Message = wxResult.errmsg
            };
        }

        /// <summary>
        /// 获取微信会员卡开卡字段配置
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public async Task<WeiXinMemberCardActivateConfig> GetWeiXinMemberCardActivateConfigAsync(long mallId)
        {
            return await weixinMemberCardActivateConfigRepo.GetOneAsync(mallId);
        }

        /// <summary>
        /// 微信会员卡开卡字段映射转换
        /// </summary>
        /// <param name="element"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public async Task<string> WeiXinMemberCardActivateElementMappingConvert(WeiXin.WeiXinEnumMemberCard_CommonField_NameType element, string value)
        {
            switch (element)
            {
                case WeiXin.WeiXinEnumMemberCard_CommonField_NameType.USER_FORM_INFO_FLAG_SEX:
                    switch (value)
                    {
                        case "男":
                            return Mc.Mall.Enum.GenderType.Male.GetValue() + "";
                        case "女":
                            return Mc.Mall.Enum.GenderType.Female.GetValue() + "";
                        default:
                            return value;
                    }
                default: return value;
            }
        }
    }
}
