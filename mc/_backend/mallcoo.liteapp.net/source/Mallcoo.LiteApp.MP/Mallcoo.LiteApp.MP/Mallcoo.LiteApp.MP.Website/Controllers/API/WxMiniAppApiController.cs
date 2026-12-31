using Mallcoo.LiteApp.Business;
using Mallcoo.LiteApp.Code;
using Mallcoo.LiteApp.Entity;
using Mallcoo.LiteApp.Entity.Export;
using Mallcoo.LiteApp.Enum;
using Mallcoo.LiteApp.MP.Core;
using Mallcoo.LiteApp.MP.Filters;
using Mallcoo.LiteApp.MP.Models;
using Mallcoo.LiteApp.MP.Models.Params.LiteApp;
using Mallcoo.LiteApp.Service;
using Mallcoo.LiteApp.WechatEnity;
using Mc.Mall.Entity;
using Microsoft.AspNetCore.Mvc;

namespace Mallcoo.LiteApp.MP.Controllers.API
{
    /// <summary>
    /// 相关小程序调用的接口
    /// </summary>
    //[CrossDomainApi]
    public class WxMiniAppApiController : BasicApiController
    {
        #region init

        private WxMiniAppService miniappService = new WxMiniAppService();
        private MallService mallService = new MallService();
        private TemplateService templateService = new TemplateService();
        private HistoryService historyService = new HistoryService();
        const string creatorName = "微信官方";
        private ConfigService configService = new ConfigService();
        private WxMiniAppAutoUpgradeService autoUpgradeService = new WxMiniAppAutoUpgradeService();
        private WxMiniAppCommonDomainService commonDomainService = new WxMiniAppCommonDomainService();

        private WxMiniAppDomainService appDomainService = new WxMiniAppDomainService();
        private PluginService pluginService = new PluginService();
        private ExportTaskService exportTaskService = new ExportTaskService();
        private readonly IHttpContextAccessor contextAccessor;
        private PermissionControlService permissionControlService = new PermissionControlService();
        #endregion

        public WxMiniAppApiController(IHttpContextAccessor _contextAccessor)
        {
            contextAccessor = _contextAccessor;
        }


        /// <summary>
        /// 获取小程序列表
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckPermisssionWebApi(LiteAppPermissionList.LiteAppList)]
        public async Task<ResponseModel<GetWxMiniAppPageModel>> GetWxMiniApps(GetWxMiniAppsRequest request)
        {
            var result = new ResponseModel<GetWxMiniAppPageModel>()
            {
                Code = 1,
                Data = new GetWxMiniAppPageModel()
            };

            WxMiniApp app = new WxMiniApp()
            {
                //MallID = request.MallID,
                Name = request.Name,
                Version = request.Version,
                IsDel = false,
                ID = request.ID,
                CurrentVersion = request.CurrentVersion,
                CurrentState = request.CurrentState,
                VersionType = request.VersionType,
                ReleaseType = request.ReleaseType,
                AppID = request.AppId
            };
            var miniapps = await miniappService.GetWxMiniApps(app, request.PageSize, request.PageIndex);
            result.Data = new GetWxMiniAppPageModel()
            {
                MiniApps = new Pager<GetWxMiniAppPageEntity>()
                {
                    Data = new List<GetWxMiniAppPageEntity>(),
                    TotalCount = miniapps.TotalCount,
                    PageIndex = request.PageIndex,
                    PageSize = request.PageSize
                }
            };
            var allCommonDomaines = await commonDomainService.GetAllCommonDomaines();
            foreach (var item in miniapps.Data)
            {
                var visibilityString = "";
                if (item.IsVisibility.HasValue && !item.IsVisibility.Value)
                {
                    visibilityString = MiniAppVisibility.Invisible.GetDesc();
                }
                else
                {
                    visibilityString = MiniAppVisibility.Visible.GetDesc();
                }

                if (item.Malls == null)
                {
                    item.Malls = new List<MallData>();
                }

                var existMall = item.Malls.FirstOrDefault(x => x.MallId == item.MallID);
                if (existMall == null)
                {
                    item.Malls.Add(new MallData()
                    {
                        MallId = Convert.ToInt32(item.MallID),
                        MallName = item.MallName
                    });
                }

                var domainState = DomainState.Updating.GetDesc();
                var appDomain = await appDomainService.GetWxMiniAppDomain(item.ID);
                if (appDomain != null && allCommonDomaines != null) //没有数据，直接是更新中
                {
                    var isUpdatedRequestDomain =
                        IsUpdatedDomain(DomainType.Request, appDomain.RequestDomaines, allCommonDomaines);
                    var isUpdatedWsRequestDomain = IsUpdatedDomain(DomainType.WsRequest, appDomain.WsRequestDomaines,
                        allCommonDomaines);
                    var isUpdatedUploadDomain =
                        IsUpdatedDomain(DomainType.Upload, appDomain.UploadDomaines, allCommonDomaines);
                    var isUpdatedDownloadDomain =
                        IsUpdatedDomain(DomainType.Download, appDomain.DownloadDomains, allCommonDomaines);
                    var isUpdatedWebviewDomain =
                        IsUpdatedDomain(DomainType.Webview, appDomain.WebviewDomaines, allCommonDomaines);
                    if (isUpdatedRequestDomain && isUpdatedWsRequestDomain && isUpdatedUploadDomain &&
                        isUpdatedDownloadDomain && isUpdatedWebviewDomain)
                    {
                        //每个都更新了，就算正常
                        domainState = DomainState.Normal.GetDesc();
                    }
                }

                result.Data.MiniApps.Data.Add(new GetWxMiniAppPageEntity()
                {
                    AppID = item.AppID,
                    ConfigID = item.ConfigID,
                    CurrentStateString = item.CurrentState.GetDesc(),
                    CurrentState = (int)item.CurrentState,
                    VisibilityString = visibilityString,
                    Version = item.Version,
                    CurrentVersion = item.CurrentVersion,
                    Icon = item.Icon,
                    ID = item.ID,
                    IsRevert = item.IsRevert,
                    MallID = item.MallID,
                    MallName = item.MallName,
                    Name = item.Name,
                    Op_TemplateID = item.Op_TemplateID,
                    Remark = item.Remark,
                    TemplateID = item.TemplateID,
                    CreateTime = item.CreateTime,
                    Creator = item.Creator,
                    LastUpdateTime = item.LastUpdateTime,
                    Updator = item.Updator,
                    Malls = item.Malls,
                    IsCanJump = item.IsCanJump == true ? true : false,
                    DomainState = domainState,
                    IsAppliedLiveText = item.IsAppliedLive ? "是" : "否",
                    VersionTypeString = item.VersionType.GetDesc(),
                    ReleaseTypeString = item.ReleaseType.GetDesc(),
                    PrivacyInterfaceApplySuccess = item.PrivacyInterfaceApplySuccess ? "开通成功" : "开通失败或未申请",
                    ExceptPluginList = item.ExceptPluginList,
                });
            }

            return result;
        }

        private bool IsUpdatedDomain(DomainType domainType, List<string> updatedDomaines,
            List<WxMiniAppCommonDomain> needDomaines)
        {
            var needTypeDomaines = needDomaines.Where(x => x.DomainType == domainType).ToList();
            if (!needTypeDomaines.IsEmptyList() && updatedDomaines.IsEmptyList()) return false;
            foreach (var needTypeDomain in needTypeDomaines)
            {
                var domain = updatedDomaines.FirstOrDefault(x => x == needTypeDomain.DomainName);
                if (domain == null) return false;
            }

            return true;
        }

        [HttpPost]
        [CheckPermisssionWebApi(LiteAppPermissionList.LiteAppList)]
        public async Task<ResponseModel<ExportWxMiniAppsModel>> ExportWxMiniApps(ExportWxMiniAppsRequest request)
        {
            Mc.MultiMedia.Upload.Client.Core.PubUtil.AddHttpContextAccessor(contextAccessor);
            var result = new ResponseModel<ExportWxMiniAppsModel>()
            {
                Code = 1,
                Data = new ExportWxMiniAppsModel()
            };
            try
            {
                var app = new WxMiniApp()
                {
                    Name = request.Name,
                    Version = request.Version,
                    IsDel = false,
                    ID = request.ID,
                    CurrentVersion = request.CurrentVersion,
                    CurrentState = request.CurrentState,
                    VersionType = request.VersionType,
                    ReleaseType = request.ReleaseType,
                    AppID = request.AppId
                };
                var path = await miniappService.ExportWxMiniApps(app);
                ExportTask exportTask = await addExportTask(path);
                result.Data = new ExportWxMiniAppsModel()
                {
                    DownloadUrl = WebConfig.Site_LiteApp + "export/ExcelExport?id=" + exportTask.ID.ToString()
                };
            }
            catch (Exception ex)
            {
                result.Code = -1;
                result.Message = ex.Message;
            }

            return result;
        }


        [HttpPost]
        [CheckPermisssionWebApi(LiteAppPermissionList.LiteAppList)]
        public async Task<ResponseModel<List<GetLiteAppCustomListModel>>> GetLiteAppCustomList(
            GetLiteAppCustomListRequest request)
        {
            var result = new ResponseModel<List<GetLiteAppCustomListModel>>()
            {
                Code = 1,
                Data = new List<GetLiteAppCustomListModel>()
            };
            try
            {
                var pageList = await miniappService.GetLiteAppCustomList(request.AppId);
                if (pageList != null)
                {
                    result.Data = pageList.Select(x => new GetLiteAppCustomListModel() { Page = x }).ToList();
                }
            }
            catch (Exception ex)
            {
                result.Code = -1;
                result.Message = ex.Message;
            }

            return result;
        }

        /// <summary>
        /// 插件列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermisssionWebApi(LiteAppPermissionList.LiteAppList)]
        public async Task<ResponseModel<List<PluginListModel>>> PluginList(PluginListRequest request)
        {
            var result = new ResponseModel<List<PluginListModel>>()
            {
                Code = 1,
                Data = new List<PluginListModel>()
            };
            try
            {
                //获取系统支持的插件的列表
                var pluginList = await pluginService.GetAllPlugines();
                //获取小程序已经申请的插件列表
                var appPluginList = await miniappService.GetPluginList(request.AppId);
                Func<string, List<PluginData>, PluginApplyState> funcGetPluginApplyState = (appId, appPlugines) =>
                {
                    if (appPlugines == null || appPlugines.Count == 0) return PluginApplyState.NotApply;
                    var appPlugin = appPlugines.FirstOrDefault(x => x.appid == appId);
                    if (appPlugin == null) return PluginApplyState.NotApply;
                    return (PluginApplyState)System.Enum.Parse(typeof(PluginState), appPlugin.status.ToString());
                };
                bool isAppliedLive = false;
                //先构建系统支持的插件的列表，并计算每个插件的申请状态
                foreach (var plugin in pluginList)
                {
                    var pluginApplyState = funcGetPluginApplyState(plugin.PluginAppId, appPluginList);
                    var pluginModel = new PluginListModel()
                    {
                        PluginName = plugin.PluginName,
                        Tag = plugin.Tag,
                        PluginAppId = plugin.PluginAppId,
                        Version = plugin.Version,
                        Export=plugin.Export,
                        PluginApplyState = (int)pluginApplyState,
                        IsInternal = plugin.IsInternal,
                        CanUpgrade = pluginApplyState == PluginApplyState.ApplyPass, //申请通过才可以升级
                        CurrentVersion =
                            appPluginList.FirstOrDefault(l => l.appid == plugin.PluginAppId)?.version, //当前版本
                        Reason = appPluginList.FirstOrDefault(l => l.appid == plugin.PluginAppId)?.reason,
                        PluginApplyStateText = pluginApplyState.GetDesc()
                    };
                    result.Data.Add(pluginModel);
                    if (pluginModel.PluginAppId == "wx2b03c6e691cd7370" &&
                        pluginModel.PluginApplyState == (int)PluginApplyState.ApplyPass) //小程序直播组件已经审核通过
                    {
                        isAppliedLive = true;
                    }
                }

                if (isAppliedLive) //更新小程序是否开通直播状态
                {
                    await miniappService.UpdateAppliedLive(request.WxMiniAppId);
                }

                //如果已经申请的插件不在支持列表里也要添加进返回列表
                if (appPluginList != null)
                {
                    Func<string, PluginApplyState> funcGetEnum = stateValue =>
                    {
                        return (PluginApplyState)System.Enum.Parse(typeof(PluginState), stateValue);
                    };
                    var appIds = pluginList.Select(x => x.PluginAppId).ToList();
                    var additionalPluginList = appPluginList.Where(x => !appIds.Contains(x.appid)).ToList();
                    if (additionalPluginList != null && additionalPluginList.Count > 0)
                    {
                        result.Data.AddRange(additionalPluginList.Select(x => new PluginListModel()
                        {
                            PluginName = x.nickname,
                            PluginAppId = x.appid,
                            Version = "",
                            Tag = "",
                            IsInternal = false,
                            CanUpgrade = false, //不在插件列表里的都不能升级
                            PluginApplyState = (int)funcGetEnum(x.status.ToString()),
                            PluginApplyStateText = funcGetEnum(x.status.ToString()).GetDesc()
                        }).ToList());
                    }
                }
            }
            catch (Exception ex)
            {
                result.Code = -1;
                result.Message = ex.Message;
            }

            return result;
        }

        /// <summary>
        /// 小程序增加过滤插件的能力，如果需要过滤插件请使用小程序id过滤
        /// </summary>
        /// <param name="miniAppId"></param>
        /// <returns></returns>
        private async Task<List<PluginListModel>> GetAppliedPluginListByMiniAppId(long miniAppId)
        {
            WxMiniApp miniApp = await miniappService.GetWxMiniApp(miniAppId);
            var pluginList = await GetAppliedPluginList(miniApp.AppID);
            foreach (var plugin in pluginList)
            {
                plugin.IsExcept = false;
                //这边过滤所有需要过滤的插件
                if (miniApp.ExceptPluginList != null && miniApp.ExceptPluginList.Contains(plugin.PluginAppId))
                {
                    plugin.IsExcept = true;
                }
            }

            return pluginList;
        }

        /// <summary>
        /// 从接口获取申请通过的插件，并要存在于支持插件列表里,通过appid从支持插件里找到每条数据的具体内容
        /// </summary>
        /// <param name="appId"></param>
        /// <returns></returns>
        private async Task<List<PluginListModel>> GetAppliedPluginList(string appId)
        {
            //获取小程序数据
            var resultPluginList = new List<PluginListModel>();
            //获取系统支持的插件的列表
            var pluginList = await pluginService.GetAllPlugines();
            //获取小程序已经申请的插件列表
            var appPluginList = await miniappService.GetPluginList(appId);
            if (appPluginList == null || appPluginList.Count == 0) return resultPluginList;
            appPluginList = appPluginList.Where(x => x.status == (int)PluginApplyState.ApplyPass).ToList();
            if (appPluginList == null || appPluginList.Count == 0) return resultPluginList;
            foreach (var appPlugin in appPluginList)
            {
                var plugin = pluginList.FirstOrDefault(x => x.PluginAppId == appPlugin.appid);
                var pluginModel = new PluginListModel();
                if (plugin == null) continue;
                pluginModel.PluginName = plugin.PluginName;
                pluginModel.Tag = plugin.Tag;
                pluginModel.PluginAppId = plugin.PluginAppId;
                pluginModel.Version = plugin.Version;
                pluginModel.Export = plugin.Export;
                resultPluginList.Add(pluginModel);
            }

            return resultPluginList;
        }

        [HttpPost]
        [CheckPermisssionWebApi(LiteAppPermissionList.LiteAppList)]
        public async Task<ResponseModel<List<PluginListModel>>> GetAppliedPluginList(PluginListRequest request)
        {
            var result = new ResponseModel<List<PluginListModel>>()
            {
                Code = 1,
                Data = new List<PluginListModel>()
            };
            try
            {
                result.Data = await GetAppliedPluginList(request.AppId);
            }
            catch (Exception ex)
            {
                result.Code = -1;
                result.Message = ex.Message;
            }

            return result;
        }

        /// <summary>
        /// 申请插件
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermisssionWebApi(LiteAppPermissionList.LiteAppList)]
        public async Task<ResponseModel<ApplyPluginModel>> ApplyPlugin(ApplyPluginRequest request)
        {
            var result = new ResponseModel<ApplyPluginModel>()
            {
                Code = 1
            };
            var applyReponse = await miniappService.ApplyPlugin(request.PluginAppId, request.AppId);
            result.Code = applyReponse.Item1 ? 1 : 0;
            result.Message = applyReponse.Item2;
            return result;
        }

        /// <summary>
        /// 升级插件
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermisssionWebApi(LiteAppPermissionList.LiteAppList)]
        public async Task<ResponseModel<UpgradePluginModel>> UpgradePlugin(UpgradePluginRequest request)
        {
            var result = new ResponseModel<UpgradePluginModel>()
            {
                Code = 1
            };
            var applyReponse =
                await miniappService.UpgradePluginModel(request.PluginAppId, request.AppId, request.Version);
            result.Code = applyReponse.Item1 ? 1 : 0;
            result.Message = applyReponse.Item2;
            return result;
        }


        /// <summary>
        /// 小程序回滚操作
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckPermisssionWebApi(LiteAppPermissionList.LiteAppList)]
        public async Task<ResponseModel<RevertModel>> Revert(RevertRequest request)
        {
            var result = new ResponseModel<RevertModel>()
            {
                Code = 1
            };
            var revertReponse = await miniappService.Revert(request.MiniAppID, await GetMiniToken(request.AppID));
            await historyService.AddHistory(request.MiniAppID, MiniAppEventType.VersionRollback, Identity.CMSUser.Name,
                revertReponse.Item1, revertReponse.Item2,
                string.IsNullOrEmpty(revertReponse.Item2)
                    ? ""
                    : string.Format(MiniAppHistoryDesc.VersionRollback.GetDesc(), revertReponse.Item1,
                        revertReponse.Item2));
            return result;
        }

        /// <summary>
        /// 获取小程序的数据
        /// </summary>
        /// <param name="app"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermisssionWebApi(LiteAppPermissionList.LiteAppList)]
        public async Task<ResponseModel<WxMiniAppModel>> GetWxMiniApp(GetWxMiniAppRequest app)
        {
            ResponseModel<WxMiniAppModel> result = new ResponseModel<WxMiniAppModel>()
            {
                Code = (int)ApiReponseCode.Success,
                Message = ApiReponseCode.Success.GetDesc()
            };
            var wxMiniApp = await miniappService.GetWxMiniApp(app.MiniAppId);
            result.Data = new WxMiniAppModel()
            {
                AppID = wxMiniApp.AppID,
                ConfigID = wxMiniApp.ConfigID,
                CurrentState = wxMiniApp.CurrentState,
                IsVisibility = wxMiniApp.IsVisibility,
                Version = wxMiniApp.Version,
                CurrentVersion = wxMiniApp.CurrentVersion,
                Icon = wxMiniApp.Icon,
                ID = wxMiniApp.ID,
                IsRevert = wxMiniApp.IsRevert,
                MallID = wxMiniApp.MallID,
                MallName = wxMiniApp.MallName,
                Name = wxMiniApp.Name,
                Op_TemplateID = wxMiniApp.Op_TemplateID,
                Remark = wxMiniApp.Remark,
                TemplateID = wxMiniApp.TemplateID,
                CreateTime = wxMiniApp.CreateTime,
                Creator = wxMiniApp.Creator,
                LastUpdateTime = wxMiniApp.LastUpdateTime,
                Updator = wxMiniApp.Updator,
                Malls = wxMiniApp.Malls,
                IsCanJump = wxMiniApp.IsCanJump,
                //ConfigParams = wxMiniApp.ConfigParams,
                IsJoinAutoUpgrade = wxMiniApp.IsJoinAutoUpgrade,
                AutoUpgradeBatch = wxMiniApp.AutoUpgradeBatch,
                IsStandardTemplate = await templateService.GetIsStandardTemplate(wxMiniApp.TemplateID),
                PluginList = await GetAppliedPluginListByMiniAppId(wxMiniApp.ID),
                VersionType = wxMiniApp.VersionType,
                ReleaseType = wxMiniApp.ReleaseType,
                OrderCenterPage = wxMiniApp.OrderCenterPage,
                ExceptPluginList = wxMiniApp.ExceptPluginList ?? new List<string>()
            };
            if (wxMiniApp.ConfigParams != null && wxMiniApp.ConfigParams.ContainsKey("plugins"))
            {
                wxMiniApp.ConfigParams.Remove("plugins");
            }

            result.Data.ConfigParams = wxMiniApp.ConfigParams;

            return result;
        }

        /// <summary>
        /// 小程序操作历史
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckPermisssionWebApi(LiteAppPermissionList.LiteAppList)]
        public async Task<ResponseModel<OperatingHistoryModel>> OperatingHistory(OperatingHistoryRequest request)
        {
            var result = new ResponseModel<OperatingHistoryModel>()
            {
                Code = 1,
                Data = new OperatingHistoryModel()
            };

            var miniappHistories =
                await historyService.GetWxMiniAppHistories(request.MiniAppID, request.PageSize, request.PageIndex);
            result.Data = new OperatingHistoryModel()
            {
                MiniAppHistories = new Pager<GetMiniAppHistoryPageEntity>()
                {
                    Data = new List<GetMiniAppHistoryPageEntity>(),
                    TotalCount = miniappHistories.TotalCount,
                    PageIndex = request.PageIndex,
                    PageSize = request.PageSize
                }
            };

            foreach (var item in miniappHistories.Data)
            {
                result.Data.MiniAppHistories.Data.Add(new GetMiniAppHistoryPageEntity()
                {
                    Id = item.ID,
                    EventType = item.EventType.GetDesc(),
                    EventTypeValue = (int)item.EventType,
                    Desc = item.Desc,
                    CreateTime = item.CreateTime,
                    Creator = item.Creator
                });
            }

            return result;
        }

        /// <summary>
        /// 小程序添加和修改
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermisssionWebApi(LiteAppPermissionList.LiteAppList)]
        public async Task<ResponseModel<LiteAppAddModel>> AddLiteApp(LiteAppAddRequest request)
        {
            ResponseModel<LiteAppAddModel> result = new ResponseModel<LiteAppAddModel>()
            {
                Code = 1,
                Data = new LiteAppAddModel()
            };

            WxMiniApp app = new WxMiniApp()
            {
                AppID = request.AppID,
                ConfigID = request.ConfigID,
                ConfigParams = request.ConfigParams,
                CurrentState = ReleaseState.NotSubmitExp,
                Version = "系统中暂无此版本",
                CurrentVersion = request.CurrentVersion,
                Icon = string.Empty,
                IsDel = false,
                IsRevert = false,
                CreateTime = DateTime.Now,
                Creator = Identity.CMSUser.Name,
                LastUpdateTime = DateTime.Now,
                MallID = request.MallID,
                MallName = request.MallName,
                Name = request.Name,
                Op_TemplateID = request.Op_TemplateID,
                TemplateID = request.TemplateID,
                Updator = Identity.CMSUser.Name,
                Malls = request.MallIs,
                IsJoinAutoUpgrade = request.IsJoinAutoUpgrade,
                AutoUpgradeBatch = request.AutoUpgradeBatch,
                IsAppliedLive = request.IsAppliedLivePlugin,
                VersionType = request.VersionType,
                ReleaseType = request.ReleaseType,
                OrderCenterPage = request.OrderCenterPage,
                ExceptPluginList = request.ExceptPlugins
            };

            await miniappService.AddWxMiniApp(app, await GetMiniToken(request.AppID));
            await historyService.AddHistory(app.ID, MiniAppEventType.Add, Identity.CMSUser.Name, "",
                request.CurrentVersion,
                string.Format(MiniAppHistoryDesc.Add.GetDesc(), request.CurrentVersion));
            return result;
        }

        private string GetPlugins(List<PluginListModel> pluginList)
        {
            Dictionary<string, PluginExtData> pluginDic = new Dictionary<string, PluginExtData>();
            foreach (var plugin in pluginList)
            {
                pluginDic.Add(plugin.Tag,
                    new PluginExtData() { Version = plugin.Version, Provider = plugin.PluginAppId });
            }

            var result = Newtonsoft.Json.JsonConvert.SerializeObject(pluginDic);
            return result;
        }

        /// <summary>
        /// 小程序修改
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermisssionWebApi(LiteAppPermissionList.LiteAppList)]
        public async Task<ResponseModel<UpdateMiniAppModel>> UpdateMiniApp(UpdateMiniAppRequest request)
        {
            ResponseModel<UpdateMiniAppModel> result = new ResponseModel<UpdateMiniAppModel>()
            {
                Code = 1
            };

            try
            {
                var app = await miniappService.GetWxMiniApp(request.ID);
                if (app == null)
                {
                    //参数错误
                    throw new McException(Code.ApiReponseCode.ParameterError, "");
                }

                if (app.CurrentState == ReleaseState.SubmitAudit)
                {
                    throw new McException(Code.ApiReponseCode.MiniAppUpdateSaveFailt,
                        Code.ApiReponseCode.MiniAppUpdateSaveFailt.GetDesc());
                }

                //如果只更改小程序名称或者绑定商场，不更改状态
                if (!miniappService.EqualDictionary(app.ConfigParams, request.ConfigParams) ||
                    app.TemplateID != request.TemplateID || app.Op_TemplateID != request.Op_TemplateID)
                {
                    app.CurrentState = ReleaseState.NotSubmitExp;
                }

                var beforeVersion = app.CurrentVersion;
                //对一些需要修改的变量进行赋值
                app.Name = request.Name;
                app.ConfigID = request.ConfigID;
                app.ConfigParams = request.ConfigParams;
                app.CurrentVersion = request.CurrentVersion;
                app.LastUpdateTime = DateTime.Now;
                app.Op_TemplateID = request.Op_TemplateID;
                app.Remark = "";
                app.TemplateID = request.TemplateID;
                app.Updator = Identity.CMSUser.Name;
                app.Malls = request.MallIs;
                app.IsJoinAutoUpgrade = request.IsJoinAutoUpgrade;
                app.AutoUpgradeBatch = request.AutoUpgradeBatch;
                app.IsAppliedLive = request.IsAppliedLivePlugin;
                app.VersionType = request.VersionType;
                app.ReleaseType = request.ReleaseType;
                app.OrderCenterPage = request.OrderCenterPage;
                app.ExceptPluginList = request.ExceptPlugins;
                await miniappService.UpdateMiniApp(app, await GetMiniToken(app.AppID));
                await autoUpgradeService.CancelAutoUpgradeTask(app.ID);
                var desc = "";
                if (beforeVersion != request.CurrentVersion)
                {
                    desc = string.Format(MiniAppHistoryDesc.Edit.GetDesc(), beforeVersion, request.CurrentVersion);
                }

                await historyService.AddHistory(app.ID, MiniAppEventType.Edit, Identity.CMSUser.Name, beforeVersion,
                    request.CurrentVersion, desc);
            }
            catch (Exception ex)
            {
                return new ResponseModel<UpdateMiniAppModel>()
                {
                    Code = -1,
                    Message = ex.Message
                };
            }

            return result;
        }

        [HttpPost]
        [CheckPermisssionWebApi(LiteAppPermissionList.LiteAppList)]
        public async Task<ResponseModel<OneClickUpgradeMiniAppModel>> OneClickUpgradeMiniApp(
            OneClickUpgradeMiniAppRequest request)
        {
            var result = new ResponseModel<OneClickUpgradeMiniAppModel>()
            {
                Code = 1
            };
            if (request.AppArray == null || request.AppArray.Count <= 0)
            {
                throw new McException(Code.ApiReponseCode.ParameterError, "");
            }

            //获取最新稳定版本的标准版模板
            var lastestTemplate = await templateService.GetNewestStabilityTemplate();
            if (lastestTemplate == null)
            {
                throw new McException(Code.ApiReponseCode.OneClickUpgradeMiniAppFail, "未设置稳定版模板");
            }

            foreach (var appItem in request.AppArray)
            {
                var app = await miniappService.GetWxMiniApp(appItem.MiniAppID);

                if (app == null)
                {
                    throw new McException(Code.ApiReponseCode.GetLiteAppFail, "小程序未找到");
                }


                if (app.ConfigParams != null && app.ConfigParams.Count > 0)
                {
                    //获取配置文件
                    var config = await configService.GetConfig(app.ConfigID);
                    if (config == null || string.IsNullOrEmpty(config.ExtJson))
                    {
                        //参数错误
                        throw new McException(Code.ApiReponseCode.GetConfigError, "");
                    }

                    //获取默认配置参数
                    List<Tuple<string, string, int>> analysisResult = MiniAppBuilder.AnalysisConfig(config.ExtJson);
                    var textFieldList = analysisResult.Select(it => it.Item1).ToList();
                    //添加之前的参数
                    Dictionary<string, string> configParams = new Dictionary<string, string>();

                    foreach (var item in app.ConfigParams)
                    {
                        if (textFieldList.Contains(item.Key))
                        {
                            configParams.Add(item.Key, item.Value);
                        }
                    }

                    app.ConfigParams = new Dictionary<string, string>();
                    app.ConfigParams = configParams;
                }

                var beforeVersion = app.CurrentVersion;
                //对一些需要修改的变量进行赋值
                app.ConfigID = lastestTemplate.ConfigID;
                app.CurrentState = ReleaseState.NotSubmitExp;
                app.CurrentVersion = lastestTemplate.Version;
                app.LastUpdateTime = DateTime.Now;
                app.Op_TemplateID = lastestTemplate.OP_TemplateID;
                app.Remark = "";
                app.TemplateID = lastestTemplate.ID;
                app.Updator = Identity.CMSUser.Name;
                await miniappService.UpdateMiniApp(app, await GetMiniToken(app.AppID));
                var desc = string.Format(MiniAppHistoryDesc.OnClickUpgrade.GetDesc(), beforeVersion,
                    lastestTemplate.Version);
                await historyService.AddHistory(app.ID, MiniAppEventType.OnClickUpgrade, Identity.CMSUser.Name,
                    beforeVersion, lastestTemplate.Version, desc);
            }

            return result;
        }

        /// <summary>
        /// 开放平台授权小程序列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermisssionWebApi(LiteAppPermissionList.LiteAppList)]
        public async Task<ResponseModel<Op_LiteAppListModel>> Op_LiteAppList(Op_LiteAppListRequest request)
        {
            ResponseModel<Op_LiteAppListModel> result = new ResponseModel<Op_LiteAppListModel>()
            {
                Code = 1,
                Data = new Op_LiteAppListModel() { Op_LiteAppList = new List<Op_LiteAppModel>() }
            };
            var miniappList =
                await miniappService.GetOpLiteAppList(request.MallId, request.PageIndex, request.PageSize);
            result.Data.TotalCount = miniappList.Item2;
            foreach (var item in miniappList.Item1)
            {
                Op_LiteAppModel app = new Op_LiteAppModel()
                {
                    ID = item.ID,
                    Authorizer_Appid = item.Authorizer_Appid,
                    MallIDs = item.MallIDs,
                    UpdateTime = item.UpdateTime,
                    Updator = item.Updator
                };
                result.Data.Op_LiteAppList.Add(app);
            }

            return result;
        }

        /// <summary>
        /// 提交体验版
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckPermisssionWebApi(LiteAppPermissionList.LiteAppList)]
        public async Task<ResponseModel> SubmitExp(SubmitExpRequest request)
        {
            ResponseModel result = new ResponseModel()
            {
                Code = 1
            };
            try
            {
                foreach (var item in request.AppArray)
                {
                    var appliedPluginList = await GetAppliedPluginListByMiniAppId(item.MiniAppID);
                    Dictionary<string, object> pluginDic = new Dictionary<string, object>();
                    foreach (var plugin in appliedPluginList)
                    {
                        if (plugin.IsExcept)
                        {
                            continue;
                        }
                        if (string.IsNullOrEmpty(plugin.Export))
                        {
                            pluginDic.Add(plugin.Tag,
                            new { version = plugin.Version, provider = plugin.PluginAppId});
                        }
                        else {
                            pluginDic.Add(plugin.Tag,
                               new { version = plugin.Version, provider = plugin.PluginAppId, export = plugin.Export });
                        }
                    }

                    var version =
                        await miniappService.SubmitExp(item.MiniAppID, await GetMiniToken(item.AppId), pluginDic);
                    await historyService.AddHistory(item.MiniAppID, MiniAppEventType.SubmitCode, Identity.CMSUser.Name,
                        version, version, string.Format(MiniAppHistoryDesc.SubmitCode.GetDesc(), version));
                }
            }
            catch (Exception ex)
            {
                result.Code = -1;
                result.Message = ex.Message;
            }

            return result;
        }

        /// <summary>
        /// 小程序提交审核
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckPermisssionWebApi(LiteAppPermissionList.LiteAppList)]
        public async Task<ResponseModel<SubmitAuditModel>> SubmitAudit(SubmitAuditRequest request)
        {
            ResponseModel<SubmitAuditModel> result = new ResponseModel<SubmitAuditModel>()
            {
                Code = 1
            };
            foreach (var item in request.AppArray)
            {
                var version = await miniappService.SubmitAudit(item.MiniAppId, await GetMiniToken(item.AppId));
                await historyService.AddHistory(item.MiniAppId, MiniAppEventType.SumbitAudit, Identity.CMSUser.Name,
                    version, version, string.Format(MiniAppHistoryDesc.SumbitAudit.GetDesc(), version));
            }

            return result;
        }

        /// <summary>
        /// 撤销小程序审核
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckPermisssionWebApi(LiteAppPermissionList.LiteAppList)]
        public async Task<ResponseModel<UndoCodeAuditModel>> UndoCodeAudit(UndoCodeAuditReuqest request)
        {
            var result = new ResponseModel<UndoCodeAuditModel>()
            {
                Code = 1
            };
            foreach (var item in request.AppArray)
            {
                var version = await miniappService.UndoCodeAudit(item.MiniAppId, await GetMiniToken(item.AppId));
                await historyService.AddHistory(item.MiniAppId, MiniAppEventType.AuditRevocation, Identity.CMSUser.Name,
                    version, version, string.Format(MiniAppHistoryDesc.AuditRevocation.GetDesc(), version));
            }

            return result;
        }


        /// <summary>
        /// 获取小程序的发布状态
        /// </summary>
        /// <returns></returns>
        [CheckPermisssionWebApi(LiteAppPermissionList.LiteAppList)]
        public async Task<ResponseModel<RefreshLastStateModel>> RefreshLastState(RefreshLastStateRequest request)
        {
            ResponseModel<RefreshLastStateModel> result = new ResponseModel<RefreshLastStateModel>()
            {
                Code = 1
            };
            foreach (var item in request.AppArray)
            {
                var resultData =
                    await miniappService.RefreshMiniAppState(item.MiniAppId, await GetMiniToken(item.AppId));
                var version = resultData.Item2;
                switch (resultData.Item1)
                {
                    case 0:
                        await historyService.AddHistory(item.MiniAppId, MiniAppEventType.AuditPass, creatorName,
                            version,
                            version, string.Format(MiniAppHistoryDesc.AuditPass.GetDesc(), version));
                        break;
                    case 1:
                        await historyService.AddHistory(item.MiniAppId, MiniAppEventType.AuditFailed, creatorName,
                            version,
                            version, resultData.Item4); //操作历史直接记录原因
                        break;
                }
            }

            return result;
        }

        /// <summary>
        /// 加急审核时，更新小程序的发布状态
        /// </summary>
        /// <returns></returns>
        [CheckPermisssionWebApi(LiteAppPermissionList.LiteAppList)]
        public async Task<ResponseModel<SpeedupRefreshLastStateModel>> SpeedupRefreshLastState(
            SpeedupRefreshLastStateRequest request)
        {
            ResponseModel<SpeedupRefreshLastStateModel> result = new ResponseModel<SpeedupRefreshLastStateModel>()
            {
                Code = 1
            };
            var data = new SpeedupRefreshLastStateModel();
            var resultData =
                await miniappService.RefreshMiniAppState(request.MiniAppId, await GetMiniToken(request.AppId));
            var version = resultData.Item2;
            switch (resultData.Item1)
            {
                case 0:
                    await historyService.AddHistory(request.MiniAppId, MiniAppEventType.AuditPass, creatorName, version,
                        version, string.Format(MiniAppHistoryDesc.AuditPass.GetDesc(), version));
                    break;
                case 1:
                    await historyService.AddHistory(request.MiniAppId, MiniAppEventType.AuditFailed, creatorName,
                        version,
                        version, string.Format(MiniAppHistoryDesc.AuditFailed.GetDesc(), version));
                    break;
                case 2:
                    data.IsAuditing = true;
                    data.AuditId = resultData.Item3;
                    break;
            }

            result.Data = data;
            return result;
        }

        /// <summary>
        /// 手动更新数据的状态
        /// </summary>
        /// <param name="miniAppId"></param>
        /// <param name="releaseState"></param>
        /// <returns></returns>
        [HttpGet]
        [CheckPermisssionWebApi(LiteAppPermissionList.LiteAppList)]
        public async Task<ResponseModel<string>> UpdateMiniAppState(long miniAppId, ReleaseState releaseState)
        {
            await miniappService.UpdateMiniState(miniAppId, releaseState);
            return new ResponseModel<string>() { Data = "成功！" };
        }

        /// <summary>
        /// 加急审核
        /// </summary>
        /// <returns></returns>
        [CheckPermisssionWebApi(LiteAppPermissionList.LiteAppList)]
        public async Task<ResponseModel<SpeedupAuditModel>> SpeedupAudit(SpeedupAuditRequest request)
        {
            ResponseModel<SpeedupAuditModel> result = new ResponseModel<SpeedupAuditModel>()
            {
                Code = 1
            };
            try
            {
                await miniappService.SpeedupAudit(request.MiniAppId, await GetMiniToken(request.AppId), request.AuditId,
                    Identity.CMSUser.ID, Identity.CMSUser.Name);
            }
            catch (Exception ex)
            {
                result.Message = ex.Message;
                result.Code = 0;
            }

            return result;
        }

        /// <summary>
        /// 发布小程序
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckPermisssionWebApi(LiteAppPermissionList.LiteAppList)]
        public async Task<ResponseModel<ReleaseLiteAppModel>> ReleaseLiteApp(ReleaseLiteppRequest request)
        {
            ResponseModel<ReleaseLiteAppModel> result = new ResponseModel<ReleaseLiteAppModel>()
            {
                Code = 1
            };
            foreach (var item in request.AppArray)
            {
                var releaseUsers = await permissionControlService.getReleasePermission(item.MiniAppId, 1);
                if (releaseUsers != null && releaseUsers.Count > 0 && !releaseUsers.Exists(userItem =>!string.IsNullOrEmpty(userItem) &&userItem == Identity.CMSUser.Name))
                {
                    var message = item.AppName;
                    if (!string.IsNullOrEmpty(item.AppId))
                    {
                        message += "【" + item.AppId + "】";
                    }
                    message += "小程序只支持以下用户发布：" + string.Join(',', releaseUsers);
                    return new ResponseModel<ReleaseLiteAppModel>()
                    {
                        Code = 0,
                        Message = message
                    };
                }
            }
            foreach (var item in request.AppArray)
            {
                var resultVersion = await miniappService.ReleaseLiteApp(item.MiniAppId, await GetMiniToken(item.AppId));
                if (!string.IsNullOrEmpty(resultVersion))
                    await historyService.AddHistory(item.MiniAppId, MiniAppEventType.Release, Identity.CMSUser.Name,
                        resultVersion, resultVersion,
                        string.Format(MiniAppHistoryDesc.Release.GetDesc(), resultVersion));
            }

            return result;
        }

        /// <summary>
        /// 移除小程序
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckPermisssionWebApi(LiteAppPermissionList.LiteAppList)]
        public async Task<ResponseModel<DeleteMiniAppModel>> DeleteMiniApp(DeleteMiniAppRequest request)
        {
            ResponseModel<DeleteMiniAppModel> result = new ResponseModel<DeleteMiniAppModel>()
            {
                Code = 1
            };
            await miniappService.DeleteLiteApp(request.MiniAppId);
            return result;
        }

        /// <summary>
        /// 修改可见性
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckPermisssionWebApi(LiteAppPermissionList.LiteAppList)]
        public async Task<ResponseModel<UpdateMiniAppVisibilityModel>> UpdateMiniAppVisibility(
            UpdateMiniAppVisibilityRequest request)
        {
            var result = new ResponseModel<UpdateMiniAppVisibilityModel>()
            {
                Code = 1
            };
            var updateResult =
                await miniappService.UpdateMiniAppVisibility(request.MiniAppId, await GetMiniToken(request.AppID));
            await historyService.AddHistory(request.MiniAppId, MiniAppEventType.ModifyingVisibility,
                Identity.CMSUser.Name, updateResult.Item1, updateResult.Item1, updateResult.Item2);
            return result;
        }


        [HttpPost]
        [CheckPermisssionWebApi(LiteAppPermissionList.LiteAppList)]
        public async Task<ResponseModel<List<GetQRCodeRuleModel>>> GetQrCodeRuleList(GetQRCodeRuleRequest request)
        {
            var dataList = new List<GetQRCodeRuleModel>();
            if (request != null)
            {
                foreach (var item in request.AppArray)
                {
                    var qrCodeRule = await miniappService.GetQrCodeRule(await GetMiniToken(item.AppID));
                    if (qrCodeRule != null)
                    {
                        dataList.Add(new GetQRCodeRuleModel()
                        {
                            AppID = item.AppID,
                            JumpPubQuota = string.IsNullOrEmpty(qrCodeRule.qrcodejump_pub_quota)
                                ? "0"
                                : qrCodeRule.qrcodejump_pub_quota,
                            RuleList =
                                qrCodeRule.Rule_List?.Where(x => x.state == "2").Select(it => it.prefix).ToList(),
                        });
                    }
                }
            }

            var result = new ResponseModel<List<GetQRCodeRuleModel>>()
            {
                Code = 1,
                Data = dataList
            };
            return result;
        }

        /// <summary>
        /// 设置小程序二维码
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermisssionWebApi(LiteAppPermissionList.LiteAppList)]
        public async Task<ResponseModel<QrCodeModel>> SetQrCode(SetQrCodeRequest request)
        {
            ResponseModel<QrCodeModel> result = new ResponseModel<QrCodeModel>()
            {
                Code = 1
            };

            //获取要设置的二维码规则
            List<Tuple<string, long>> codeArray = new List<Tuple<string, long>>();
            if (request.CodeArray != null)
            {
                foreach (var itemUrl in request.CodeArray)
                {
                    codeArray.Add(new Tuple<string, long>(
                        itemUrl.UrlParam, itemUrl.MallId)
                    );
                }
            }

            //设置普通二维码跳转小程序
            foreach (var item in request.AppArray)
            {
                await miniappService.SetQrCode(item.MiniAppId, await GetMiniToken(item.AppId), item.AppId,
                    Identity.CMSUser.Name, codeArray);
            }

            return result;
        }


        /// <summary>
        /// 获取商场id和小程序昵称（用于下拉框）
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel<List<WxMiniApp>>> GetLiteAppMalls(long? mallId = 0)
        {
            var result = new ResponseModel<List<WxMiniApp>>()
            {
                Code = 1,
                Data = new List<WxMiniApp>()
            };
            List<WxMiniApp> miniapps = await miniappService.GetLiteAppMalls(mallId);
            result.Data = miniapps;
            return result;
        }

        [HttpPost]
        [CheckPermisssionWebApi(LiteAppPermissionList.LiteAppList)]
        public async Task<ResponseModel<List<WxMiniApp>>> GetMallList()
        {
            var result = new ResponseModel<List<WxMiniApp>>()
            {
                Code = 1,
                Data = new List<WxMiniApp>()
            };
            List<Mall> malls = await mallService.GetMalls();
            if (malls != null && malls.Count > 0)
            {
                result.Data = malls.Select(x => new WxMiniApp { MallID = x.ID, MallName = x.Name }).ToList();
            }

            return result;
        }


        /// <summary>
        /// 修改模板是否可以跳转小程序
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckPermisssionWebApi(LiteAppPermissionList.LiteAppList)]
        public async Task<ResponseModel<UpdateJumpAttributeModel>> UpdateJumpAttribute(
            UpdateMiniAppVisibilityRequest request)
        {
            var result = new ResponseModel<UpdateJumpAttributeModel>()
            {
                Code = 1
            };
            var updateResult = await miniappService.UpdateJumpAttribute(request.MiniAppId);
            await historyService.AddHistory(request.MiniAppId, MiniAppEventType.ModifyingJumpAttribute,
                Identity.CMSUser.Name, updateResult.Item1, updateResult.Item1, updateResult.Item2);
            return result;
        }

        /// <summary>
        /// 查询服务商的当月提审限额（quota）和加急次数
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckPermisssionWebApi(LiteAppPermissionList.LiteAppList)]
        public async Task<ResponseModel<MonthStatisticDataModel>> GetMonthStatisticData()
        {
            var result = new ResponseModel<MonthStatisticDataModel>()
            {
                Code = 1
            };
            try
            {
                var monthStatisticData = await miniappService.GetMonthStatisticData();
                if (monthStatisticData != null)
                {
                    result.Data = new MonthStatisticDataModel()
                    {
                        MonthAuditTimes = monthStatisticData.limit,
                        MonthRestAuditTimes = monthStatisticData.rest,
                        MonthSpeedupAuditTimes = monthStatisticData.speedup_limit,
                        MonthRestSpeedupAuditTimes = monthStatisticData.speedup_rest
                    };
                }

                return result;
            }
            catch (Exception ex)
            {
                result.Message = ex.Message;
                result.Code = -1;
                return result;
            }
        }

        /// <summary>
        /// 手动重新设置用户隐私保护指引
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermisssionWebApi(LiteAppPermissionList.LiteAppList)]
        public async Task<ResponseModel> ResetUserPrivacy(ResetUserPrivacyRequest request)
        {
            foreach (var item in request.AppArray)
            {
                var miniApp = await miniappService.GetWxMiniApp(item.MiniAppId);
                if (miniApp.Malls.Any())
                {
                    long mallId = miniApp.Malls.First().MallId;
                    //手动设置协议，默认当前协议是-1，保证一定会设置上
                    await miniappService.ResetUserPrivacy(await GetMiniToken(item.AppId), mallId, item.AppId, -1);
                }
            }

            return new ResponseModel()
            {
                Code = 1,
                Message = "成功"
            };
        }

        /// <summary>
        /// 查询支付宝小程序基础信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermisssionWebApi(LiteAppPermissionList.LiteAppList)]
        public async Task<ResponseModel<WxMiniAppBaseInfoResponse>> GetWxMiniAppBaseInfo(
            WxMiniAppBaseInfoRequest request)
        {
            ResponseModel<WxMiniAppBaseInfoResponse> result = new ResponseModel<WxMiniAppBaseInfoResponse>();
            var response = await miniappService.GetAccountBasicInfo(await GetMiniToken(request.AppId));
            if (!response.IsSuccess())
            {
                throw new McException(Code.ApiReponseCode.Fail, response.errmsg);
            }

            result.Code = 1;
            result.Data = new WxMiniAppBaseInfoResponse()
            {
                head_image_info =
                    new HeadImageInfoEntity() { head_image_url = response.head_image_info.head_image_url },
                nickname = response.nickname,
                principal_name = response.principal_name,
                wx_verify_info = new WxVerifyInfoEntity()
                    { qualification_verify = response.wx_verify_info.qualification_verify }
            };
            return result;
        }
    }
}