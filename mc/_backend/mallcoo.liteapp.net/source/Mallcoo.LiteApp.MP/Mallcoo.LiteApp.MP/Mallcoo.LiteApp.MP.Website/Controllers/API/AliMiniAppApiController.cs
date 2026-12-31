using Mallcoo.LiteApp.AlipayEntity.SourceCode;
using Mallcoo.LiteApp.Business;
using Mallcoo.LiteApp.Code;
using Mallcoo.LiteApp.Entity;
using Mallcoo.LiteApp.Entity.MiniApp;
using Mallcoo.LiteApp.Enum;
using Mallcoo.LiteApp.MP.Filters;
using Mallcoo.LiteApp.MP.Models;
using Mallcoo.LiteApp.MP.Models.Model.LiteApp;
using Mallcoo.LiteApp.MP.Models.Params;
using Mallcoo.LiteApp.MP.Models.Params.LiteApp;
using Mallcoo.LiteApp.MP.Models.Params.Template;
using Mallcoo.LiteApp.Service;
using Mallcoo.LiteApp.WechatEnity;
using Mc.Mall.Entity;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;
using Mallcoo.LiteApp.Entity.Export;
using Mallcoo.LiteApp.MP.Core;
using Mallcoo.LiteApp.MP.Website.Models.Params;

namespace Mallcoo.LiteApp.MP.Controllers.Api
{
    public class AliMiniAppApiController : BasicApiController
    {
        #region init

        private AliMiniAppService miniappService = new AliMiniAppService();
        private MallService mallService = new MallService();
        private TemplateService templateService = new TemplateService();
        private HistoryService historyService = new HistoryService();
        const string creatorName = "支付宝官方";
        private ConfigService configService = new ConfigService();
        private PluginService pluginService = new PluginService();
        private PermissionControlService permissionControlService = new PermissionControlService();
        #endregion

        /// <summary>
        /// 获取小程序列表
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckPermisssionWebApi(LiteAppPermissionList.LiteAppList)]
        public async Task<ResponseModel<GetAliMiniAppPageModel>> GetAliMiniApps(GetAliMiniAppsRequest request)
        {
            var result = new ResponseModel<GetAliMiniAppPageModel>()
            {
                Code = 1,
                Data = new GetAliMiniAppPageModel()
            };
            AliMiniApp app = new AliMiniApp()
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
            var miniapps = await miniappService.GetAliMiniApps(app, request.PageSize, request.PageIndex);
            result.Data = new GetAliMiniAppPageModel()
            {
                MiniApps = new Pager<GetAliMiniAppPageEntity>()
                {
                    Data = new List<GetAliMiniAppPageEntity>(),
                    TotalCount = miniapps.TotalCount,
                    PageIndex = request.PageIndex,
                    PageSize = request.PageSize
                }
            };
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

                result.Data.MiniApps.Data.Add(new GetAliMiniAppPageEntity()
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
                    VersionTypeString = item.VersionType.GetDesc(),
                    ReleaseTypeString = item.ReleaseType.GetDesc()
                });
            }
            return result;

        }

        [HttpPost]
        [CheckPermisssionWebApi(LiteAppPermissionList.LiteAppList)]
        public async Task<ResponseModel<ExportAliMiniAppsModel>> ExportAliMiniApps(ExportAliMiniAppsRequest request)
        {
            var result = new ResponseModel<ExportAliMiniAppsModel>()
            {
                Code = 1,
                Data = new ExportAliMiniAppsModel()
            };
            try
            {
                var app = new AliMiniApp()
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
                var downloadUrl = await miniappService.ExportAliMiniApps(app);
                ExportTask exportTask = await addExportTask(downloadUrl);
                result.Data = new ExportAliMiniAppsModel()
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
            var revertReponse = await miniappService.Revert(request.MiniAppID, await GetAlipayMiniToken(request.AppID));
            await historyService.AddAliHistory(request.MiniAppID, MiniAppEventType.VersionRollback, Identity.CMSUser.Name,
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
        public async Task<ResponseModel<AliMiniAppModel>> GetAliMiniApp(GetAliMiniAppRequest app)
        {
            ResponseModel<AliMiniAppModel> result = new ResponseModel<AliMiniAppModel>()
            {
                Code = (int)ApiReponseCode.Success,
                Message = ApiReponseCode.Success.GetDesc()
            };
            var AliMiniApp = await miniappService.GetAliMiniApp(app.MiniAppId);
            result.Data = new AliMiniAppModel()
            {
                AppID = AliMiniApp.AppID,
                ConfigID = AliMiniApp.ConfigID,
                CurrentState = AliMiniApp.CurrentState,
                IsVisibility = AliMiniApp.IsVisibility,
                Version = AliMiniApp.Version,
                CurrentVersion = AliMiniApp.CurrentVersion,
                Icon = AliMiniApp.Icon,
                ID = AliMiniApp.ID,
                IsRevert = AliMiniApp.IsRevert,
                MallID = AliMiniApp.MallID,
                MallName = AliMiniApp.MallName,
                Name = AliMiniApp.Name,
                Op_TemplateID = AliMiniApp.Op_TemplateID,
                Remark = AliMiniApp.Remark,
                TemplateID = AliMiniApp.TemplateID,
                CreateTime = AliMiniApp.CreateTime,
                Creator = AliMiniApp.Creator,
                LastUpdateTime = AliMiniApp.LastUpdateTime,
                Updator = AliMiniApp.Updator,
                Malls = AliMiniApp.Malls,
                IsCanJump = AliMiniApp.IsCanJump,
                //ConfigParams = AliMiniApp.ConfigParams,
                IsStandardTemplate = await templateService.GetIsStandardTemplate(AliMiniApp.TemplateID),
                VersionType = AliMiniApp.VersionType,
                ReleaseType = AliMiniApp.ReleaseType

            };
            if (AliMiniApp.ConfigParams != null && AliMiniApp.ConfigParams.ContainsKey("plugins"))
            {
                AliMiniApp.ConfigParams.Remove("plugins");
            }
            result.Data.ConfigParams = AliMiniApp.ConfigParams;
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

            var miniappHistories = await historyService.GetAliMiniAppHistories(request.MiniAppID, request.PageSize, request.PageIndex);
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

            AliMiniApp app = new AliMiniApp()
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
                VersionType = request.VersionType,
                ReleaseType = request.ReleaseType

            };

            await miniappService.AddAliMiniApp(app, await GetAlipayMiniToken(request.AppID));
            await historyService.AddAliHistory(app.ID, MiniAppEventType.Add, Identity.CMSUser.Name, "", request.CurrentVersion,
                string.Format(MiniAppHistoryDesc.Add.GetDesc(), request.CurrentVersion));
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
                var app = await miniappService.GetAliMiniApp(request.ID);
                if (app == null)
                {
                    //参数错误
                    throw new McException(Code.ApiReponseCode.ParameterError, "");
                }

                if (app.CurrentState == ReleaseState.SubmitAudit)
                {
                    throw new McException(Code.ApiReponseCode.MiniAppUpdateSaveFailt, Code.ApiReponseCode.MiniAppUpdateSaveFailt.GetDesc());
                }

                //如果只更改小程序名称或者绑定商场，不更改状态
                if (!miniappService.EqualDictionary(app.ConfigParams, request.ConfigParams) || app.TemplateID != request.TemplateID || app.Op_TemplateID != request.Op_TemplateID)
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
                app.VersionType = request.VersionType;
                app.ReleaseType = request.ReleaseType;
                await miniappService.UpdateMiniApp(app, await GetAlipayMiniToken(app.AppID));
                var desc = "";
                if (beforeVersion != request.CurrentVersion)
                {
                    desc = string.Format(MiniAppHistoryDesc.Edit.GetDesc(), beforeVersion, request.CurrentVersion);
                }

                await historyService.AddAliHistory(app.ID, MiniAppEventType.Edit, Identity.CMSUser.Name, beforeVersion, request.CurrentVersion, desc);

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
            var miniappList = await miniappService.GetOpAliLiteAppList(request.MallId, request.PageIndex, request.PageSize);
            result.Data.TotalCount = miniappList.Item2;
            foreach (var item in miniappList.Item1)
            {
                Op_LiteAppModel app = new Op_LiteAppModel()
                {
                    ID = item.ID,
                    Authorizer_Appid = item.AuthAppId,
                    MallIDs = item.MallInfos.Select(l => l.MallID).ToList(),
                    UpdateTime = item.UpdateTime,
                    Updator = item.Updator
                };
                result.Data.Op_LiteAppList.Add(app);
            }
            return result;
        }


        /// <summary>
        /// 提交构建
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckPermisssionWebApi(LiteAppPermissionList.LiteAppList)]
        public async Task<ResponseModel> SubmitBuild(SubmitExpRequest request)
        {
            ResponseModel result = new ResponseModel()
            {
                Code = 1
            };
            try
            {
                foreach (var item in request.AppArray)
                {
                    var version = await miniappService.SubmitBuild(item.MiniAppID, await GetAlipayMiniToken(item.AppId));
                    await historyService.AddAliHistory(item.MiniAppID, MiniAppEventType.SubmitBuild, Identity.CMSUser.Name,
                        version, version, string.Format(MiniAppHistoryDesc.SubmitBuild.GetDesc(), version));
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
        /// 获取小程序的构建状态
        /// </summary>
        /// <returns></returns>
        [CheckPermisssionWebApi(LiteAppPermissionList.LiteAppList)]
        public async Task<ResponseModel<RefreshLastStateModel>> RefreshBuildState(RefreshLastStateRequest request)
        {
            ResponseModel<RefreshLastStateModel> result = new ResponseModel<RefreshLastStateModel>()
            {
                Code = 1
            };
            foreach (var item in request.AppArray)
            {
                var resultData = await miniappService.RefreshBuildState(item.MiniAppId, await GetAlipayMiniToken(item.AppId));
                var version = resultData.Item2;
                switch (resultData.Item1)
                {
                    case "2":
                    case "6":
                        await historyService.AddAliHistory(item.MiniAppId, MiniAppEventType.BuildSuccess, creatorName, version,
                            version, string.Format(MiniAppHistoryDesc.BuildSuccess.GetDesc(), version));
                        break;
                    case "3":
                    case "5":
                        await historyService.AddAliHistory(item.MiniAppId, MiniAppEventType.BuildFail, creatorName, version,
                            version, resultData.Item3);//操作历史直接记录原因
                        break;
                }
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
                    var version = await miniappService.SubmitExp(item.MiniAppID, await GetAlipayMiniToken(item.AppId));
                    await historyService.AddAliHistory(item.MiniAppID, MiniAppEventType.SubmitCode, Identity.CMSUser.Name,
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
        /// 提交体验版
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckPermisssionWebApi(LiteAppPermissionList.LiteAppList)]
        public async Task<ResponseModel> RefreshExp(SubmitExpRequest request)
        {
            ResponseModel result = new ResponseModel()
            {
                Code = 1
            };
            try
            {
                foreach (var item in request.AppArray)
                {
                    var version = await miniappService.RefreshExp(item.MiniAppID, await GetAlipayMiniToken(item.AppId));
                    await historyService.AddAliHistory(item.MiniAppID, MiniAppEventType.SubmitExpSuccess, Identity.CMSUser.Name,
                        version, version, string.Format(MiniAppHistoryDesc.SubmitExpSuccess.GetDesc(), version));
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
                var version = await miniappService.SubmitAudit(item.MiniAppId, await GetAlipayMiniToken(item.AppId));
                await historyService.AddAliHistory(item.MiniAppId, MiniAppEventType.SumbitAudit, Identity.CMSUser.Name,
                    version, version, string.Format(MiniAppHistoryDesc.SumbitAudit.GetDesc(), version));
            }
            return result;
        }

        /// <summary>
        /// 退回开发
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckPermisssionWebApi(LiteAppPermissionList.LiteAppList)]
        public async Task<ResponseModel> AuditedCancel(AuditedCancelRequest request)
        {
            var result = new ResponseModel<UndoCodeAuditModel>()
            {
                Code = 1
            };
            foreach (var item in request.AppArray)
            {
                var version = await miniappService.AuditedCancel(item.MiniAppId, await GetAlipayMiniToken(item.AppId), item.AppVersion);
                await historyService.AddAliHistory(item.MiniAppId, MiniAppEventType.AuditedCancelSuccess, Identity.CMSUser.Name,
                   version, version, string.Format(MiniAppHistoryDesc.AuditedCancelSuccess.GetDesc(), version));
            }
            return new ResponseModel() { Code = 1 };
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
                var version = await miniappService.UndoCodeAudit(item.MiniAppId, await GetAlipayMiniToken(item.AppId));
                await historyService.AddAliHistory(item.MiniAppId, MiniAppEventType.AuditRevocation, Identity.CMSUser.Name,
                    version, version, string.Format(MiniAppHistoryDesc.AuditRevocation.GetDesc(), version));
            }
            return result;
        }


        /// <summary>
        /// 获取小程序的发布状态
        /// </summary>
        /// <returns></returns>
        [CheckPermisssionWebApi(LiteAppPermissionList.LiteAppList)]
        public async Task<ResponseModel<RefreshLastStateModel>> RefreshMiniAppAduitState(RefreshLastStateRequest request)
        {
            ResponseModel<RefreshLastStateModel> result = new ResponseModel<RefreshLastStateModel>()
            {
                Code = 1
            };
            foreach (var item in request.AppArray)
            {
                var resultData = await miniappService.RefreshMiniAppAduitState(item.MiniAppId, await GetAlipayMiniToken(item.AppId));
                var version = resultData.Item2;
                switch (resultData.Item1)
                {
                    case "WAIT_RELEASE":
                        await historyService.AddAliHistory(item.MiniAppId, MiniAppEventType.AuditPass, creatorName, version,
                            version, string.Format(MiniAppHistoryDesc.AuditPass.GetDesc(), version));
                        break;
                    case "AUDIT_REJECT":
                        await historyService.AddAliHistory(item.MiniAppId, MiniAppEventType.AuditFailed, creatorName, version,
                            version, resultData.Item3);//操作历史直接记录原因
                        break;
                }
            }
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
                if (releaseUsers != null && releaseUsers.Count > 0 && !releaseUsers.Exists(userItem => !string.IsNullOrEmpty(userItem)&&userItem == Identity.CMSUser.Name))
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
                var resultVersion = await miniappService.ReleaseLiteApp(item.MiniAppId, await GetAlipayMiniToken(item.AppId));
                if (!string.IsNullOrEmpty(resultVersion))
                    await historyService.AddAliHistory(item.MiniAppId, MiniAppEventType.Release, Identity.CMSUser.Name,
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


        [HttpPost]
        [CheckPermisssionWebApi(LiteAppPermissionList.LiteAppList)]
        public async Task<ResponseModel<List<GetAliQRCodeRuleModel>>> GetQrCodeRuleList(GetQRCodeRuleRequest request)
        {
            var dataList = new List<GetAliQRCodeRuleModel>();
            if (request != null)
            {
                foreach (var item in request.AppArray)
                {
                    var qrCodeRule = await miniappService.GetQrCodeRule(item.MiniAppID);
                    if (qrCodeRule != null)
                    {
                        dataList.Add(new GetAliQRCodeRuleModel()
                        {
                            AppID = item.AppID,
                            RuleList = qrCodeRule.QrCodeBinds?.Select(it => new GetAliQRCodeRuleEntity()
                            {
                                RedirectPage = it.RedirectPage,
                                RouteUrl = it.RouteUrl,
                                RouteGroup = it.RouteGroup
                            }).ToList(),
                        });
                    }
                }
            }
            var result = new ResponseModel<List<GetAliQRCodeRuleModel>>()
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
            List<Tuple<string, long, string>> codeArray = new List<Tuple<string, long, string>>();
            if (request.CodeArray != null)
            {
                foreach (var itemUrl in request.CodeArray)
                {
                    codeArray.Add(new Tuple<string, long, string>(
                        itemUrl.UrlParam, itemUrl.MallId, itemUrl.BusinessId)
                    );
                }
            }

            //设置普通二维码跳转小程序
            foreach (var item in request.AppArray)
            {
                await miniappService.SetQrCode(item.MiniAppId, await GetAlipayMiniToken(item.AppId), item.AppId, Identity.CMSUser.Name, codeArray);
            }
            return result;
        }


        /// <summary>
        /// 获取商场id和小程序昵称（用于下拉框）
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckPermisssionWebApi(LiteAppPermissionList.LiteAppList)]
        public async Task<ResponseModel<List<AliMiniApp>>> GetLiteAppMalls(long? mallId = 0)
        {
            var result = new ResponseModel<List<AliMiniApp>>()
            {
                Code = 1,
                Data = new List<AliMiniApp>()
            };
            List<AliMiniApp> miniapps = await miniappService.GetLiteAppMalls(mallId);
            result.Data = miniapps;
            return result;
        }

        [HttpPost]
        [CheckPermisssionWebApi(LiteAppPermissionList.LiteAppList)]
        public async Task<ResponseModel<List<AliMiniApp>>> GetMallList()
        {
            var result = new ResponseModel<List<AliMiniApp>>()
            {
                Code = 1,
                Data = new List<AliMiniApp>()
            };
            List<Mall> malls = await mallService.GetMalls();
            if (malls != null && malls.Count > 0)
            {
                result.Data = malls.Select(x => new AliMiniApp { MallID = x.ID, MallName = x.Name }).ToList();
            }
            return result;
        }

        /// <summary>
        /// 修改模板是否可以跳转小程序
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckPermisssionWebApi(LiteAppPermissionList.LiteAppList)]
        public async Task<ResponseModel<UpdateJumpAttributeModel>> UpdateJumpAttribute(UpdateMiniAppVisibilityRequest request)
        {
            var result = new ResponseModel<UpdateJumpAttributeModel>()
            {
                Code = 1
            };
            var updateResult = await miniappService.UpdateJumpAttribute(request.MiniAppId);
            await historyService.AddAliHistory(request.MiniAppId, MiniAppEventType.ModifyingJumpAttribute,
                Identity.CMSUser.Name, updateResult.Item1, updateResult.Item1, updateResult.Item2);
            return result;
        }

        /// <summary>
        /// 查询支付宝小程序基础信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermisssionWebApi(LiteAppPermissionList.LiteAppList)]
        public async Task<ResponseModel<AliMiniAppBaseInfoResponse>> GetAliMiniAppBaseInfo(AliMiniAppBaseInfoRequest request)
        {
            ResponseModel<AliMiniAppBaseInfoResponse> result = new ResponseModel<AliMiniAppBaseInfoResponse>();
            var response = await miniappService.GetMiniBaseInfoQuery(await GetAlipayMiniToken(request.AppId));
            if (!response.IsSuccess())
            {
                throw new McException(Code.ApiReponseCode.Fail, response.msg);
            }
            result.Code = 1;
            result.Data = new AliMiniAppBaseInfoResponse()
            {
                app_desc = response.app_desc,
                app_english_name = response.app_english_name,
                app_logo = response.app_logo,
                app_name = response.app_name,
                app_slogan = response.app_slogan,
                category_names = response.category_names,
                package_names = response.package_names,
                safe_domains = response.safe_domains,
                service_email = response.service_email,
                service_phone = response.service_phone
            };
            return result;
        }

        /// <summary>
        /// 获取小程序
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermisssionWebApi(LiteAppPermissionList.LiteAppList)]
        public async Task<ResponseModel<MiniAppVersionInfoModel>> GetAliAppVersionList(GetAliAppVersionListRequest request)
        {
            ResponseModel<MiniAppVersionInfoModel> result = new ResponseModel<MiniAppVersionInfoModel>()
            {
                Code = (int)ApiReponseCode.Success,
                Data = new MiniAppVersionInfoModel()
                {
                    AppId = request.AppId,
                    MiniAppId = request.miniAppId,
                    VersionList = new List<AppVersionInfoTemplateModel>()
                },
                Message = ApiReponseCode.Success.Description()
            };
            var templateList = await templateService.GetAliOPTemplateList(await GetAlipayMiniToken(request.AppId));
            result.Data.VersionList = Mc.Util.ModelConverter.ConvertObject<List<AppVersionInfo>, List<AppVersionInfoTemplateModel>>(templateList);
            return result;
        }


        /// <summary>
        /// 删除小程序版本
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckPermisssionWebApi(LiteAppPermissionList.LiteAppList)]
        public async Task<ResponseModel> VersionDelete(VersionDeleteRequest request)
        {
            var result = new ResponseModel<UndoCodeAuditModel>()
            {
                Code = 1
            };
            var version = await miniappService.VersionDelete(request.MiniAppId, await GetAlipayMiniToken(request.AppId), request.AppVersion);
            await historyService.AddAliHistory(request.MiniAppId, MiniAppEventType.AuditedCancelSuccess, Identity.CMSUser.Name,
               version, version, string.Format(MiniAppHistoryDesc.AuditedCancelSuccess.GetDesc(), version));
            return new ResponseModel() { Code = 1 };
        }
    }
}
