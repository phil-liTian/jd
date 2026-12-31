using Mc.PayCenter.Entity.PayChannels;
using Mc.PayCenter.Enum;
using Mc.PayCenter.MP.Filters;
using Mc.PayCenter.MP.Models;
using Mc.PayCenter.MP.Models.Api.Model;
using Mc.PayCenter.MP.Models.Api.Params;
using Mc.PayCenter.Protocol;
using Mc.PayCenter.Service;
using Mc.PayCenter.Util;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace Mc.PayCenter.MP.Controllers.Api
{
    /// <summary>
    /// 支付渠道功能相关api接口
    /// </summary>
    [CheckPermission(PayCenterPermissionList.PayChannelEdit)]
    public class PayChannelApiController : BasicApiController
    {
        private static PayChannelService payChannelService = SingleInstance<PayChannelService>.Instance;

        /// <summary>
        /// 查询支付渠道列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckPermission(PayCenterPermissionList.PayChannelEdit)]
        [HttpPost]
        public async Task<PayResponse<Pager<GetChannelInfoListResponse>>> GetChannelInfoList(GetChannelInfoListRequest request)
        {
            //支付渠道不会很多，所以这边是全部取出来
            var allChannelList = (await payChannelService.GetAllChannelInfos()).OrderByDescending(l => l.ID);
            var resultChannelList = allChannelList.Skip((request.PageIndex - 1) * request.PageSize).Take(request.PageSize).ToList();
            var resultData = JsonConvert.DeserializeObject<List<GetChannelInfoListResponse>>(JsonConvert.SerializeObject(resultChannelList));
            return PayResponse<Pager<GetChannelInfoListResponse>>.Success(new Pager<GetChannelInfoListResponse>()
            {
                PageIndex = request.PageIndex,
                PageSize = request.PageSize,
                TotalCount = allChannelList.Count(),
                Data = resultData
            });
        }

        /// <summary>
        /// 获取url路由
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PayCenterPermissionList.PayChannelEdit)]
        public async Task<PayResponse<GetUrlRouteResponse>> GetUrlRoute(GetUrlRouteRequest request)
        {
            GetUrlRouteResponse result = new GetUrlRouteResponse();
            var channelInfo = await payChannelService.GetChannelInfo(request.ChannelId);
            var urlRoute = await payChannelService.GetUrlRouteConfig(channelInfo.ChannelLabel);
            result.ChannelDesc = channelInfo.DetailName + "（" + channelInfo.ChannelLabel + "）";
            result.Channel = channelInfo.ChannelLabel;
            result.UrlSettingList = new List<GetUrlRouteResponse.UrlRouteSetting>();
            if (urlRoute != null)
            {
                result.Host = urlRoute.Host;
                result.UseUrlRoute = urlRoute.UseUrlRoute;
                result.UrlRouteId = urlRoute.ID;
            }

            result.ChannelEnum = channelInfo.EnumValue;

            System.Enum.GetValues(typeof(AccountRouteEventType)).Cast<AccountRouteEventType>().ToList().ForEach(l =>
            {
                var item = new GetUrlRouteResponse.UrlRouteSetting();
                item.UrlRouteType = (int)l;
                item.UrlRouteTypeDesc = l.Description();
                if (urlRoute != null)
                {
                    var urlRouteSetting = urlRoute.AccountUrlList.FirstOrDefault(k => k.AccountRouteUrlType == l);
                    if (urlRouteSetting != null)
                    {
                        item.Url = urlRouteSetting.Url;
                    }
                }
                result.UrlSettingList.Add(item);
            });

            return PayResponse<GetUrlRouteResponse>.Success(result);
        }


        /// <summary>
        /// 保存urlroute的配置
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PayCenterPermissionList.PayChannelEdit)]
        public async Task<PayResponse<SaveUrlRouteResponse>> SaveUrlRoute(SaveUrlRouteRequest request)
        {
            UrlRouteConfig urlRouteConfig = new UrlRouteConfig()
            {
                AccountUrlList = new List<AccountUrl>(),
                Channel = request.Channel,
                Host = request.Host,
                Status = Entity.SettingStatus.Normal,
                UpdateTime = DateTime.Now,
                UseUrlRoute = request.UseUrlRoute,
                Updator = Identity.CMSUser.Name,
                ID = request.UrlRouteId,
                ChannelEnum=request.ChannelEnum
            };

            request.AccountUrlList.ForEach(l =>
            {
                urlRouteConfig.AccountUrlList.Add(new AccountUrl()
                {
                    AccountRouteUrlType = (AccountRouteEventType)l.EventType,
                    Url = l.Url
                });
            });

            //新增
            if (request.UrlRouteId == 0)
            {
                urlRouteConfig.CreateTime = DateTime.Now;
                urlRouteConfig.Creator = Identity.CMSUser.Name;
            }
            await payChannelService.SaveUrlRouteConfig(urlRouteConfig);
            return PayResponse<SaveUrlRouteResponse>.Success(new SaveUrlRouteResponse());
        }

        /// <summary>
        /// 获取渠道的账号参数配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PayCenterPermissionList.PayChannelEdit)]
        public async Task<PayResponse<GetChannelParamsResponse>> GetChannelParams(GetChannelParamsRequest request)
        {

            //验证参数
            if (request == null || request.ChannelId <= 0)
            {
                return PayResponse<GetChannelParamsResponse>.Error((int)ResponseCode.ParameterError, ResponseCode.ParameterError.Description());
            }
            var channelInfo = await payChannelService.GetChannelInfo(request.ChannelId);

            if (channelInfo == null)
            {
                return PayResponse<GetChannelParamsResponse>.Error((int)ResponseCode.PayChannelInavailable, ResponseCode.PayChannelInavailable.Description());
            }
            var channelParams = await payChannelService.GetChannelParamsConfig(channelInfo.ChannelLabel);
            var result = PayResponse<GetChannelParamsResponse>.Success(new GetChannelParamsResponse()
            {
                Channel = channelInfo.ChannelLabel,
                ChannelEnum=channelInfo.EnumValue,
                ChannelDesc = channelInfo.DetailName + "（" + channelInfo.ChannelLabel + "）",
                ParamsList = new List<GetChannelParamsResponse.ParamsItem>(),
                ParamsSourceTypeList = new List<GetChannelParamsResponse.ComboBoxInfo>(),
                ClientExecuteTypeList = new List<GetChannelParamsResponse.ComboBoxInfo>(),
                ParamsUseTypeList = new List<GetChannelParamsResponse.ComboBoxInfo>(),
            });

            //参数类型列表
            var paramsSourceTypeEnumList = System.Enum.GetValues(typeof(ParamsSourceType));
            foreach (ParamsSourceType item in paramsSourceTypeEnumList)
            {
                if (item == ParamsSourceType.None)
                {
                    continue;
                }
                result.Data.ParamsSourceTypeList.Add(new GetChannelParamsResponse.ComboBoxInfo
                {
                    Code = (int)item,
                    Desc = item.Description()
                });
            }

            //参数使用类型列表
            var paramsUseTypeEnumList = System.Enum.GetValues(typeof(ParamsUseType));
            foreach (ParamsUseType item in paramsUseTypeEnumList)
            {
                if (item == ParamsUseType.None)
                {
                    continue;
                }
                result.Data.ParamsUseTypeList.Add(new GetChannelParamsResponse.ComboBoxInfo
                {
                    Code = (int)item,
                    Desc = item.Description()
                });
            }
            //前端处理数据的方式列表
            var clientExecuteTypeList = System.Enum.GetValues(typeof(ClientParamsExecuteType));
            foreach (ClientParamsExecuteType item in clientExecuteTypeList)
            {
                if (item == ClientParamsExecuteType.None)
                {
                    continue;
                }

                result.Data.ClientExecuteTypeList.Add(new GetChannelParamsResponse.ComboBoxInfo
                {
                    Code = (int)item,
                    Desc = item.Description()
                });
            }

            if (channelParams != null)
            {
                result.Data.ExcuteType = (int)channelParams.ClientParamsExecuteType;
                result.Data.ParamsConfigId = channelParams.ID;
                channelParams.AccountParamsItems.ForEach(l =>
                {
                    result.Data.ParamsList.Add(new GetChannelParamsResponse.ParamsItem()
                    {
                        ParamsDesc = l.ParamsDesc,
                        ParamsLabel = l.ParamsLabel,
                        ParamsName = l.ParamsName,
                        ParamsUseType = (int)l.ParamsUseType,
                        ParamsSourceType = (int)l.ParamsSourceType
                    });
                });
            }
            return result;
        }

        /// <summary>
        /// 保存支付参数
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PayCenterPermissionList.PayChannelEdit)]
        public async Task<PayResponse<SaveChannelParamsResponse>> SaveChannelParams(SaveChannelParamsRequest request)
        {
            ChannelParamsConfig channelParamsConfig = new ChannelParamsConfig()
            {
                AccountParamsItems = new List<ChannelParamsItem>(),
                Channel = request.Channel,
                ChannelEnum=request.ChannelEnum,
                ClientParamsExecuteType = (ClientParamsExecuteType)request.ExcuteType,
                ID = request.Id,
                Status = Entity.SettingStatus.Normal,
                UpdateTime = DateTime.Now,
                Updator = Identity.CMSUser.Name,
            };

            if (request.AccountParamsItems != null)
            {
                request.AccountParamsItems.ForEach(l =>
                {
                    channelParamsConfig.AccountParamsItems.Add(new ChannelParamsItem()
                    {
                        ParamsDesc = l.ParamsDesc ?? "",
                        ParamsLabel = l.ParamsLabel ?? "",
                        ParamsName = l.ParamsName ?? "",
                        ParamsUseType = (ParamsUseType)l.ParamsUseType,
                        ParamsSourceType = (ParamsSourceType)l.ParamsSourceType
                    });
                });
            }
            if (request.Id == 0)
            {
                channelParamsConfig.CreateTime = DateTime.Now;
                channelParamsConfig.Creator = Identity.CMSUser.Name;
            }
            await payChannelService.SaveChannelParamsConfig(channelParamsConfig);
            return PayResponse<SaveChannelParamsResponse>.Success(new SaveChannelParamsResponse());

        }


        /// <summary>
        /// 查询支付渠道列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckPermission(PayCenterPermissionList.PayChannelEdit)]
        [HttpPost]
        public async Task<PayResponse<GetChannelCertListResponse>> GetChannelCertList()
        {
            var result = PayResponse<GetChannelCertListResponse>.Success(new GetChannelCertListResponse()
            {
                ChannelCertlist = new List<GetChannelCertFieldModel>()
            });

            //支付渠道不会很多，所以这边是全部取出来
            var allChannelList = await payChannelService.GetAllChannelParamsConfig();
            if (allChannelList != null && allChannelList.Count > 0)
            {
                foreach (var item in allChannelList)
                {
                    if (item.AccountParamsItems == null || item.AccountParamsItems.Count <= 0 || item.AccountParamsItems.Any(p => p.ParamsSourceType == ParamsSourceType.Cert) == false)
                    {
                        continue;
                    }
                    var certFieldList = item.AccountParamsItems.Where(p => p.ParamsSourceType == ParamsSourceType.Cert).ToList();
                    foreach (var certField in certFieldList)
                    {
                        result.Data.ChannelCertlist.Add(new GetChannelCertFieldModel()
                        {
                            ParamsLabel = certField.ParamsLabel,
                            Channel = item.Channel,
                            CommonCharacter = item.Channel + "_" + certField.ParamsLabel,
                            SpaceChar = "_"
                        });
                    }
                }
            }
            return result;
        }
    }
}