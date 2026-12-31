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

namespace Mallcoo.LiteApp.MP.Controllers.Api
{
    public class YunshanfuMiniAppApiController : BasicApiController
    {
        #region init

        private YunshanfuMiniAppService miniappService = new YunshanfuMiniAppService();
        private MallService mallService = new MallService();
        private HistoryService historyService = new HistoryService();

        #endregion

        /// <summary>
        /// 获取小程序列表
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel<GetYunshanfuMiniAppPageModel>> GetYunshanfuMiniApps(GetYunshanfuMiniAppsRequest request)
        {
            var result = new ResponseModel<GetYunshanfuMiniAppPageModel>()
            {
                Code = 1,
                Data = new GetYunshanfuMiniAppPageModel()
            };
            YunshanfuMiniApp app = new YunshanfuMiniApp()
            {
                Name = request.Name,
                IsDel = false,
                ID = request.ID,
                VersionType = request.VersionType,
                ReleaseType = request.ReleaseType
            };
            var miniapps = await miniappService.GetYunshanfuMiniApps(app, request.PageSize, request.PageIndex);
            result.Data = new GetYunshanfuMiniAppPageModel()
            {
                MiniApps = new Pager<GetYunshanfuMiniAppPageEntity>()
                {
                    Data = new List<GetYunshanfuMiniAppPageEntity>(),
                    TotalCount = miniapps.TotalCount,
                    PageIndex = request.PageIndex,
                    PageSize = request.PageSize
                }
            };
            foreach (var item in miniapps.Data)
            {
                var visibilityString = "";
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

                result.Data.MiniApps.Data.Add(new GetYunshanfuMiniAppPageEntity()
                {
                    AppID = item.AppID,
                    CurrentState = (int)item.CurrentState,
                    Icon = item.Icon,
                    ID = item.ID,
                    MallID = item.MallID,
                    MallName = item.MallName,
                    Name = item.Name,
                    CreateTime = item.CreateTime,
                    Creator = item.Creator,
                    LastUpdateTime = item.LastUpdateTime,
                    Updator = item.Updator,
                    Malls = item.Malls,
                    CurrentStateString = item.CurrentState.GetDesc(),
                    VersionTypeString = item.VersionType.GetDesc(),
                    ReleaseTypeString = item.ReleaseType.GetDesc()
                });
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
        public async Task<ResponseModel<ExportYunshanfuMiniAppsModel>> ExportYunshanfuMiniApps(ExportYunshanfuMiniAppsRequest request)
        {
            var result = new ResponseModel<ExportYunshanfuMiniAppsModel>()
            {
                Code = 1,
                Data = new ExportYunshanfuMiniAppsModel()
            };
            try
            {
                var app = new YunshanfuMiniApp()
                {
                    Name = request.Name,
                    IsDel = false,
                    ID = request.ID,
                    ReleaseType = request.ReleaseType
                };
                var downloadUrl = await miniappService.ExportYunshanfuMiniApps(app);
                ExportTask exportTask = await addExportTask(downloadUrl);
                result.Data = new ExportYunshanfuMiniAppsModel()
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
        /// 获取小程序的数据
        /// </summary>
        /// <param name="app"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel<YunshanfuMiniAppModel>> GetYunshanfuMiniApp(GetYunshanfuMiniAppRequest app)
        {
            ResponseModel<YunshanfuMiniAppModel> result = new ResponseModel<YunshanfuMiniAppModel>()
            {
                Code = (int)ApiReponseCode.Success,
                Message = ApiReponseCode.Success.GetDesc()
            };
            var YunshanfuMiniApp = await miniappService.GetYunshanfuMiniApp(app.MiniAppId);
            result.Data = new YunshanfuMiniAppModel()
            {
                AppID = YunshanfuMiniApp.AppID,
                ConfigID = YunshanfuMiniApp.ConfigID,
                CurrentState = YunshanfuMiniApp.CurrentState,
                Icon = YunshanfuMiniApp.Icon,
                ID = YunshanfuMiniApp.ID,
                MallID = YunshanfuMiniApp.MallID,
                MallName = YunshanfuMiniApp.MallName,
                Name = YunshanfuMiniApp.Name,
                CreateTime = YunshanfuMiniApp.CreateTime,
                Creator = YunshanfuMiniApp.Creator,
                LastUpdateTime = YunshanfuMiniApp.LastUpdateTime,
                Updator = YunshanfuMiniApp.Updator,
                Malls = YunshanfuMiniApp.Malls,
                IsStandardTemplate = true,
                VersionType = YunshanfuMiniApp.VersionType,
                ReleaseType = YunshanfuMiniApp.ReleaseType

            };
            return result;
        }

        /// <summary>
        /// 小程序操作历史
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel<OperatingHistoryModel>> OperatingHistory(OperatingHistoryRequest request)
        {
            var result = new ResponseModel<OperatingHistoryModel>()
            {
                Code = 1,
                Data = new OperatingHistoryModel()
            };

            var miniappHistories = await historyService.GetYunshanfuMiniAppHistories(request.MiniAppID, request.PageSize, request.PageIndex);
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
        public async Task<ResponseModel<LiteAppAddModel>> AddLiteApp(LiteAppAddRequest request)
        {
            ResponseModel<LiteAppAddModel> result = new ResponseModel<LiteAppAddModel>()
            {
                Code = 1,
                Data = new LiteAppAddModel()
            };

            YunshanfuMiniApp app = new YunshanfuMiniApp()
            {
                AppID = request.AppID,
                ConfigID = request.ConfigID,
                CurrentState = ReleaseState.Offline,
                Icon = string.Empty,
                IsDel = false,
                CreateTime = DateTime.Now,
                Creator = Identity.CMSUser.Name,
                LastUpdateTime = DateTime.Now,
                MallID = request.MallID,
                MallName = request.MallName,
                Name = request.Name,
                Updator = Identity.CMSUser.Name,
                Malls = request.MallIs,
                VersionType = request.VersionType,
                ReleaseType = request.ReleaseType
            };

            await miniappService.AddYunshanfuMiniApp(app);
            await historyService.AddYunshanfuHistory(app.ID, MiniAppEventType.Add, Identity.CMSUser.Name, "", request.CurrentVersion,
                string.Format(MiniAppHistoryDesc.Add.GetDesc(), request.CurrentVersion));
            return result;
        }

        /// <summary>
        /// 小程序修改
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel<UpdateMiniAppModel>> UpdateMiniApp(UpdateMiniAppRequest request)
        {
            ResponseModel<UpdateMiniAppModel> result = new ResponseModel<UpdateMiniAppModel>()
            {
                Code = 1
            };

            try
            {
                var app = await miniappService.GetYunshanfuMiniApp(request.ID);
                if (app == null)
                {
                    //参数错误
                    throw new McException(Code.ApiReponseCode.ParameterError, "");
                }

                if (app.CurrentState == ReleaseState.SubmitAudit)
                {
                    throw new McException(Code.ApiReponseCode.MiniAppUpdateSaveFailt, Code.ApiReponseCode.MiniAppUpdateSaveFailt.GetDesc());
                }

                //对一些需要修改的变量进行赋值
                app.Name = request.Name;
                app.ConfigID = request.ConfigID;
                app.LastUpdateTime = DateTime.Now;
                app.Updator = Identity.CMSUser.Name;
                app.Malls = request.MallIs;
                app.VersionType = request.VersionType;
                app.ReleaseType = request.ReleaseType;
                await miniappService.UpdateMiniApp(app);
                var desc = "";
                await historyService.AddYunshanfuHistory(app.ID, MiniAppEventType.Edit, Identity.CMSUser.Name, "", request.CurrentVersion, desc);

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
        /// 手动更新数据的状态
        /// </summary>
        /// <param name="miniAppId"></param>
        /// <param name="releaseState"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel<string>> UpdateMiniAppState(UpdateMiniAppStateRequest updateMiniAppStateRequest)
        {
            await miniappService.UpdateMiniState(updateMiniAppStateRequest.MiniAppId, updateMiniAppStateRequest.oldState);
            return new ResponseModel<string>() { Data = "成功！" };
        }

        /// <summary>
        /// 开放平台授权小程序列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel<Op_LiteAppListModel>> Op_LiteAppList(Op_LiteAppListRequest request)
        {
            ResponseModel<Op_LiteAppListModel> result = new ResponseModel<Op_LiteAppListModel>()
            {
                Code = 1,
                Data = new Op_LiteAppListModel() { Op_LiteAppList = new List<Op_LiteAppModel>() }
            };
            //这个接口暂时先不实现，等表哥那边具体的数据出来之后再实现这块的具体的逻辑

            var miniappList = await miniappService.GetOpYunshanfuLiteAppList(request.MallId, request.PageIndex, request.PageSize);
            result.Data.TotalCount = miniappList.Item2;
            foreach (var item in miniappList.Item1)
            {
                Op_LiteAppModel app = new Op_LiteAppModel()
                {
                    ID = item.ID,
                    Authorizer_Appid = item.MiniApplicationID,
                    MallIDs = new List<long>() { item.MallID },
                    UpdateTime = item.UpdateTime,
                    Updator = item.Updator
                };
                result.Data.Op_LiteAppList.Add(app);
            }
            return result;
        }

        /// <summary>
        /// 获取商场id和小程序昵称（用于下拉框）
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel<List<YunshanfuMiniApp>>> GetLiteAppMalls(long? mallId = 0)
        {
            var result = new ResponseModel<List<YunshanfuMiniApp>>()
            {
                Code = 1,
                Data = new List<YunshanfuMiniApp>()
            };
            List<YunshanfuMiniApp> miniapps = await miniappService.GetLiteAppMalls(mallId);
            result.Data = miniapps;
            return result;
        }

        [HttpPost]
        public async Task<ResponseModel<List<YunshanfuMiniApp>>> GetMallList()
        {
            var result = new ResponseModel<List<YunshanfuMiniApp>>()
            {
                Code = 1,
                Data = new List<YunshanfuMiniApp>()
            };
            List<Mall> malls = await mallService.GetMalls();
            if (malls != null && malls.Count > 0)
            {
                result.Data = malls.Select(x => new YunshanfuMiniApp { MallID = x.ID, MallName = x.Name }).ToList();
            }
            return result;
        }
    }
}
