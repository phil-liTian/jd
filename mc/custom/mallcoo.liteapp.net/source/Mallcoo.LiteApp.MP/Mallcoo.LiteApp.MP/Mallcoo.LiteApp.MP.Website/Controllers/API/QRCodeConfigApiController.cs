using Mallcoo.LiteApp.Business;
using Mallcoo.LiteApp.Entity;
using Mallcoo.LiteApp.Enum;
using Mallcoo.LiteApp.MP.Filters;
using Mallcoo.LiteApp.MP.Models;
using Mallcoo.LiteApp.MP.Models.Model;
using Mallcoo.LiteApp.MP.Models.Model.Code;
using Mallcoo.LiteApp.MP.Models.Params.Code;
using Mallcoo.LiteApp.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;
using Mallcoo.LiteApp.MP.Core;
using Mallcoo.LiteApp.Entity.MiniApp;
using Microsoft.AspNetCore.Mvc;
using Mallcoo.LiteApp.DataAccess;
using Mallcoo.LiteApp.MP.Website.Models.Params.Code;
using Mallcoo.LiteApp.DataAccess.lite;
using Mallcoo.LiteApp.Entity.ShortCode;

namespace Mallcoo.LiteApp.MP.Controllers.Api
{
    public class QRCodeConfigApiController : BasicApiController
    {
        private static QRCodeBusinessConfigService configService = new QRCodeBusinessConfigService();
        private static WxMiniAppService wxMiniAppService = new WxMiniAppService();
        private static AliMiniAppService aliMiniAppService = new AliMiniAppService();
        private static YunshanfuMiniAppService yunshanfuMiniService = new YunshanfuMiniAppService();

        /// <summary>
        /// 获取二维码配置列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermisssionWebApi(LiteAppPermissionList.LiteAppList)]
        public async Task<ResponseModel<QRCodeConfigPageModel>> GetQrCodeConfigList(QRCodeConfigListRequest request)
        {
            var result = new ResponseModel<QRCodeConfigPageModel>()
            {
                Code = 1,
                Data = new QRCodeConfigPageModel()
            };

            var configTuple = await configService.GetQrCodeConfigList(request.PageIndex, request.PageSize);
            result.Data.QRCodeConfigs = new Pager<QRCodeConfigPageEntity>()
            {
                Data = new List<QRCodeConfigPageEntity>(),
                TotalCount = configTuple.Item2,
                PageIndex = request.PageIndex,
                PageSize = request.PageSize
            };
            foreach (var item in configTuple.Item1)
            {
                result.Data.QRCodeConfigs.Data.Add(new QRCodeConfigPageEntity()
                {
                    Name = item.Name,
                    UrlParam = item.UrlParam,
                    IsAppLevel = item.IsAppLevel,
                    BusinessId = item.ID
                });
            }
            return result;
        }

        /// <summary>
        /// 获取二维码配置列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermisssionWebApi(LiteAppPermissionList.LiteAppList)]
        public async Task<ResponseModel<YunshanfuQrCodeUrlResponse>> GetQrCode2ConfigList(YunshanfuQrCodeUrlRequest request)
        {
            var result = new ResponseModel<YunshanfuQrCodeUrlResponse>()
            {
                Code = 1,
                Data = new YunshanfuQrCodeUrlResponse()
                {
                    OriginUrlList = new List<string>(),
                    CommonCodeEntityList = new List<CommonCodeEntity>(),
                    CommonCode2EntityList = new List<CommonCode2Entity>()
                }
            };

            YunshanfuMiniApp yunshanfuMiniApp = await yunshanfuMiniService.GetYunshanfuMiniApp(request.MiniAppId);
            if (yunshanfuMiniApp == null || yunshanfuMiniApp.Malls == null || yunshanfuMiniApp.Malls.Count() < 1)
            {
                throw new McException(Code.ApiReponseCode.GetLiteAppFail);
            }
            long mallId = yunshanfuMiniApp.Malls.First().MallId;

            var qrCodeTuple = await configService.GetQRCodeList(0, 100);
            List<QRCodeBusinessConfig> qrRuleList = qrCodeTuple.Item1;
            var originQrList = qrRuleList.Where(l => l.IsAppLevel == false).ToList();
            foreach (var originQrUrl in originQrList)
            {
                result.Data.OriginUrlList.Add(originQrUrl.UrlParam.Replace("{mallid}", mallId.ToString()));
            }

            List<WxMiniApp> wxMiniAppList = await wxMiniAppService.GetLiteAppMalls(mallId);
            List<string> envList = EnvUtil.getEnvList(3);
            foreach (var wxMiniApp in wxMiniAppList)
            {
                List<string> commonUrlList = EnvUtil.getEnvList(3).Select(l => $"https://m.mallcoo.cn/a/code2/{l}/{wxMiniApp.ID}/{mallId}/").ToList();
                SelectWxMiniApp selectWxMiniApp = new SelectWxMiniApp()
                {
                    MiniAppName = wxMiniApp.Name,
                    AppId = wxMiniApp.AppID,
                    WxMiniId = wxMiniApp.ID
                };
                result.Data.CommonCodeEntityList.Add(new CommonCodeEntity()
                {
                    SelectWxMiniApp = selectWxMiniApp,
                    Url = $"https://m.mallcoo.cn/a/code/{wxMiniApp.ID}/"
                });

                result.Data.CommonCode2EntityList.Add(new CommonCode2Entity()
                {
                    SelectWxMiniApp = selectWxMiniApp,
                    UrlList = commonUrlList
                });
            }
            return result;
        }

        /// <summary>
        /// 获取二维码域名页面列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermisssionWebApi(LiteAppPermissionList.LiteAppList)]
        public async Task<GetQRCodeConfigListResponse> GetQRCodeList(QRCodeConfigListRequest request)
        {
            GetQRCodeConfigListResponse response = new GetQRCodeConfigListResponse();

            var qrCodeTuple = await configService.GetQRCodeList(request.PageIndex, request.PageSize);
            response.Data = Mc.Util.ModelConverter.ConvertObject<List<QRCodeBusinessConfig>, List<QRCodeBusinessConfigModel>>(qrCodeTuple.Item1);
            response.Count = qrCodeTuple.Item2;

            return response;
        }


        /// <summary>
        ///新增二维码域名规则
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermisssionWebApi(LiteAppPermissionList.LiteAppList)]
        public async Task<ResponseModel> AddOrUpdateQRCodeConfig(UpdateQRCodeConfigRequest request)
        {
            ResponseModel result = new ResponseModel() { Code = 1 };
            QRCodeBusinessConfig _template = new QRCodeBusinessConfig()
            {
                ID = request.ID,
                Name = request.Name,
                Creator = Identity.CMSUser.Name,
                UrlParam = request.UrlParam,
                IsDel = false,
                LastUpdateTime = DateTime.Now,
                Updator = Identity.CMSUser.Name,
                IsAppLevel = request.IsAppLevel
            };
            await configService.AddOrUpdateQRCodeConfig(_template);

            return result;
        }

        /// <summary>
        /// 移除数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermisssionWebApi(LiteAppPermissionList.LiteAppList)]
        public async Task<ResponseModel> DeleteQRCodeConfig(DeleteQRCodeConfigReqest request)
        {
            ResponseModel result = new ResponseModel() { Code = 1 };

            var txt = Identity.CMSUser.UserAddPassword;
            await configService.DelQRCodeConfig(request.ID, Identity.CMSUser.Name);
            return result;
        }


        /// <summary>
        /// 获取二维码域名规则
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermisssionWebApi(LiteAppPermissionList.LiteAppList)]
        public async Task<GetQRCodeConfigResponse> GetQRCodeConfig(GetQRCodeConfigRequest request)
        {
            GetQRCodeConfigResponse response = new GetQRCodeConfigResponse();
            var qrcodeConfig = await configService.GetQRCodeConfig(request.ID);
            response.Data = Mc.Util.ModelConverter.ConvertObject<QRCodeBusinessConfig, QRCodeBusinessConfigModel>(qrcodeConfig);
            return response;
        }

        /// <summary>
        /// 设置平台通用码
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckPermisssionWebApi(LiteAppPermissionList.LiteAppList)]
        public async Task<ResponseModel<SetCommonCodeResponse>> SetCommonCode(SetCommonCodeRequest request)
        {
            var miniapp = await wxMiniAppService.GetWxMiniApp(request.MiniAppId);
            if (string.IsNullOrEmpty(miniapp.Version) && miniapp.Version == "系统中暂无此版本")
            {
                throw new McException(Code.ApiReponseCode.GetLiteAppFail);
            }

            //获取当前的平台码，确认是否包含设置了平台码
            var minitoken = await GetMiniToken(miniapp.AppID);
            var qrCodeRule = await wxMiniAppService.GetQrCodeRule(minitoken);
            string commonCodeUrl = WebConfig.DomainUrl + "a/code/" + miniapp.ID + "/";
            if (qrCodeRule != null)
            {
                var ruleList = qrCodeRule.Rule_List?.Where(x => x.state == "2").Select(it => it.prefix).ToList() ?? new List<string>();
                if (!ruleList.Any(l => l.Contains("a/code/")))//没有配置平台码
                {
                    await wxMiniAppService.AddSimpleQRCode(miniapp, minitoken, commonCodeUrl, "系统");
                }
            }
            ResponseModel<SetCommonCodeResponse> result = new ResponseModel<SetCommonCodeResponse>()
            {
                Code = 1,
                Data = new SetCommonCodeResponse(),
                Message = "成功"
            };
            return result;
        }



        /// <summary>
        /// 设置平台通用码2.0
        /// https://m.mallcoo.cn/a/code2/176/18/10008/1/tuan/tuan/index
        /// https://m.mallcoo.cn/a/tuan/10008/tuan/index
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckPermisssionWebApi(LiteAppPermissionList.LiteAppList)]
        public async Task<ResponseModel<SetCommonCodeResponse>> SetCommonCode2(SetCommonCodeRequest request)
        {
            var miniapp = await wxMiniAppService.GetWxMiniApp(request.MiniAppId);
            if (string.IsNullOrEmpty(miniapp.Version) && miniapp.Version == "系统中暂无此版本")
            {
                throw new McException(Code.ApiReponseCode.GetLiteAppFail);
            }

            //获取当前的平台码，确认是否包含设置了平台码
            var minitoken = await GetMiniToken(miniapp.AppID);
            var qrCodeRule = await wxMiniAppService.GetQrCodeRule(minitoken);
            string commonCodeUrl1 = WebConfig.DomainUrl + "a/code/" + miniapp.ID + "/";
            if (qrCodeRule != null)
            {
                var ruleList = qrCodeRule.Rule_List?.Where(x => x.state == "2").Select(it => it.prefix).ToList() ?? new List<string>();
                if (!ruleList.Any(l => l.Contains("a/code/")))//没有配置平台码
                {
                    await wxMiniAppService.AddSimpleQRCode(miniapp, minitoken, commonCodeUrl1, "系统");
                }

                //if (!ruleList.Any(l => l.Contains("a/code2/")))//没有配置平台码
                //{

                //    List<string> envList = EnvUtil.getEnvList(1);
                //    foreach (var env in envList)
                //    {
                //        string commonCodeUrl2 = "https://m.mallcoo.cn/a/code2/" + env + "/" + miniapp.ID + "/";
                //        await wxMiniAppService.AddSimpleQRCode(miniapp, minitoken, commonCodeUrl2, "系统");
                //    }
                //}
            }
            ResponseModel<SetCommonCodeResponse> result = new ResponseModel<SetCommonCodeResponse>()
            {
                Code = 1,
                Data = new SetCommonCodeResponse(),
                Message = "成功"
            };
            return result;
        }

        /// <summary>
        /// 设置平台通用码
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckPermisssionWebApi(LiteAppPermissionList.LiteAppList)]
        public async Task<ResponseModel<SetAliCommonCodeResponse>> SetAliCommonCode(SetAliCommonCodeRequest request)
        {
            var aliApp = await aliMiniAppService.GetAliMiniApp(request.MiniAppId);
            if (string.IsNullOrEmpty(aliApp.Version) && aliApp.Version == "系统中暂无此版本")
            {
                throw new McException(Code.ApiReponseCode.GetLiteAppFail);
            }

            //获取当前的平台码，确认是否包含设置了平台码
            var minitoken = await GetAlipayMiniToken(aliApp.AppID);
            await aliMiniAppService.SetAliCommonQrCode(request.MiniAppId, minitoken, request.WxMiniAppId, Identity.CMSUser.Name);

            //List<int> mallIds = aliApp.Malls.Select(l => l.MallId).ToList();
            //foreach (var mallId in mallIds)
            //{
            //    List<string> commonUrlList = EnvUtil.getEnvList(2).Select(l => $"https://m.mallcoo.cn/a/code2/{l}/{request.WxMiniAppId}/{mallId}/").ToList();
            //    await aliMiniAppService.SetAliCommonQrCode2(request.MiniAppId, minitoken, Identity.CMSUser.Name, commonUrlList);
            //}

            ResponseModel<SetAliCommonCodeResponse> result = new ResponseModel<SetAliCommonCodeResponse>()
            {
                Code = 1,
                Data = new SetAliCommonCodeResponse(),
                Message = "成功"
            };
            return result;
        }


        #region 通用普通二维码
        /// <summary>
        /// 根据MallID获取
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermisssionWebApi(LiteAppPermissionList.LiteAppList)]
        public async Task<ResponseModel<MiniAppModel>> GetMiniApps(MallIDRequest request)
        {
            var WxMiniAppsRes = await wxMiniAppService.GetLiteAppMalls(request.MallID);
            var WxMiniApps = new List<MiniAppItemModel>();
            foreach (var item in WxMiniAppsRes)
            {
                WxMiniApps.Add(new MiniAppItemModel()
                {
                    Id=item.ID,
                    AppID=item.AppID,
                    Name=item.Name
                });
            }
            List<AliMiniApp> AliMiniappsRes = await aliMiniAppService.GetLiteAppMalls(request.MallID);
            var AliMiniApps = new List<MiniAppItemModel>();
            foreach (var item in AliMiniappsRes)
            {
                AliMiniApps.Add(new MiniAppItemModel()
                {
                    Id = item.ID,
                    AppID = item.AppID,
                    Name = item.Name
                });
            }

            return new ResponseModel<MiniAppModel>()
            {
                Code = 1,
                Data = new MiniAppModel() { 
                   WxMiniApps= WxMiniApps,
                   AliMiniApps=AliMiniApps
                },
                Message = "成功"
            };
        }

        /// <summary>
        /// 添加通用码
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>

        [HttpPost]
        [CheckPermisssionWebApi(LiteAppPermissionList.LiteAppList)]
        public async Task<ResponseModel> UpdateMiniAppCode(UpdateMiniAppCodeRequest request) {
            ResponseModel result = new ResponseModel()
            {
                Code = 1,
            };

            UniversalCode app = new UniversalCode()
            {
                MallID = request.MallID,
                WxMiniAppId = request.WxMiniAppId,
                AliMiniAppId = request.AliMiniAppId,
                CreateTime = DateTime.Now,
                Creator = Identity.CMSUser.Name,
                Updator = Identity.CMSUser.Name,
                LastUpdateTime=DateTime.Now,
                MallName = request.MallName,
                IsDel=false
            };
            var alipayMinitoken = "";
            if (!string.IsNullOrEmpty(request.AliMiniAppId)) {
                 alipayMinitoken = await GetAlipayMiniToken(request.AliMiniAppId);
            }
            var wxMinitoken = "";
            if (!string.IsNullOrEmpty(request.WxMiniAppId))
            {
                wxMinitoken = await GetMiniToken(request.WxMiniAppId);
            }
            await configService.AddUniversalCode(app, alipayMinitoken, wxMinitoken, WebConfig.DomainUrl + "a/code/v2/");
            return result;
        }
        /// <summary>
        /// 分页获取通用码
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckPermisssionWebApi(LiteAppPermissionList.LiteAppList)]
        public async Task<ResponseModel<Pager<UniversalCodeModel>>> GetUniversalCodeList(UniversalCodeListRequest request)
        {
            var miniapps = await configService.GetUniversalCodeList(request.MallID, request.PageSize, request.PageIndex);
            var result = new ResponseModel<Pager<UniversalCodeModel>>()
            {

                Code = 1,
                Data = new Pager<UniversalCodeModel>()
                {
                    Data = new List<UniversalCodeModel>(),
                    TotalCount = miniapps.TotalCount,
                    PageIndex = request.PageIndex,
                    PageSize = request.PageSize
                }
            };
            foreach (var item in miniapps.Data)
            {
                result.Data.Data.Add(new UniversalCodeModel()
                {
                    ID=item.ID,
                    MallID=item.MallID,
                    MallName=item.MallName,
                    RouteUrl=item.RouteUrl,
                    WxMiniAppId=item.WxMiniAppId,
                    AliMiniAppId=item.AliMiniAppId,
                    AliRouteGroup=item.AliRouteGroup
                });
            }
            return result;
        }
        /// <summary>
        /// 删除
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermisssionWebApi(LiteAppPermissionList.LiteAppList)]
        public async Task<ResponseModel> DelUniversalCode(DelUniversalCodeRequest request)
        {
            var universalCode = await configService.GetUniversalCode(request.Id);
            if (universalCode == null)
            {
                //参数错误
                throw new McException(Code.ApiReponseCode.ParameterError, "");
            }
            var alipayMinitoken = "";
            if (!string.IsNullOrEmpty(universalCode.AliMiniAppId))
            {
                alipayMinitoken = await GetAlipayMiniToken(universalCode.AliMiniAppId);
            }
            var wxMinitoken = "";
            if (!string.IsNullOrEmpty(universalCode.WxMiniAppId))
            {
                wxMinitoken = await GetMiniToken(universalCode.WxMiniAppId);
            }
            await configService.DelUniversalCode(request.Id, alipayMinitoken, wxMinitoken, WebConfig.DomainUrl + "a/code/v2/");
            return new ResponseModel() { Code = 1, };
        }
        #endregion
    }
}
