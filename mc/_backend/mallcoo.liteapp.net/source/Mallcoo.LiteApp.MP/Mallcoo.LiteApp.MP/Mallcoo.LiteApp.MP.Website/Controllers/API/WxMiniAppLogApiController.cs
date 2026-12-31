using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Net.Http;
using System.Web.Http;
using Mallcoo.LiteApp.MP.Models;
using System.Threading.Tasks;
using Mallcoo.LiteApp.Service;
using Mallcoo.LiteApp.Entity;
using Mallcoo.LiteApp.Code;
using Mallcoo.LiteApp.Enum;
using System.Net;
using System.IO;
using Mallcoo.LiteApp.MP.Core;
using Mallcoo.LiteApp.Business;
using Mallcoo.LiteApp.Code;
using Newtonsoft.Json;
using Mallcoo.LiteApp.MP.Filters;
using Microsoft.AspNetCore.Mvc;

namespace Mallcoo.LiteApp.MP.Controllers.API
{
    /// <summary>
    /// 相关小程序异常列表调用的接口
    /// </summary>
    public class WxMiniAppLogApiController : BasicApiController
    {
        #region init

        private WxMiniAppLogInfoService miniappLogService = new WxMiniAppLogInfoService();
        private WxMiniAppBehavierService miniappBehavierService = new WxMiniAppBehavierService();

        #endregion

        /// <summary>
        /// 获取小程序异常信息列表
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckPermisssionWebApi(LiteAppPermissionList.LiteAppList)]
        public async Task<ResponseModel<GetWxMiniAppLogPageModel>> GetWxMiniAppLogs(GetWxMiniAppLogsRequest request)
        {
            var result = new ResponseModel<GetWxMiniAppLogPageModel>()
            {
                Code = 1,
                Data = new GetWxMiniAppLogPageModel()
            };

            var appLog = new WxMiniAppLogInfo()
            {
                MallId = request.MallID,
                UUID = request.UUID,
                IsDel = false
            };
            var miniappLogs = await miniappLogService.GetWxMiniAppLogs(appLog, request.PageSize, request.PageIndex);
            result.Data = new GetWxMiniAppLogPageModel()
            {
                MiniAppLogs = new Pager<GetWxMiniAppLogPageEntity>()
                {
                    Data = new List<GetWxMiniAppLogPageEntity>(),
                    TotalCount = miniappLogs.TotalCount,
                    PageIndex = request.PageIndex,
                    PageSize = request.PageSize
                }
            };

            foreach (var item in miniappLogs.Data)
            {
                result.Data.MiniAppLogs.Data.Add(new GetWxMiniAppLogPageEntity()
                {
                    ID = item.ID,
                    MallId = item.MallId,
                    Version = item.Version,
                    UserId = item.UserId,
                    UUID = item.UUID,
                    PagePath = item.PagePath,
                    MainPagePath = GetMainPagePath(item.PagePath),
                    LogInfo = item.LogInfo,
                    SystemInfo = item.SystemInfo,
                    MainSystemInfo = GetMainSystemInfo(item.SystemInfo),
                    OccurrenceTime = item.OccurrenceTime
                });
            }

            return result;
        }

        private string GetMainPagePath(string pagePath)
        {
            if (string.IsNullOrEmpty(pagePath)) return pagePath;
            var paths = pagePath.Split("?".ToCharArray());
            return paths[0];
        }

        private string GetMainSystemInfo(string systemInfo)
        {
            return null;
        }

        /// <summary>
        /// 小程序行为列表
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckPermisssionWebApi(LiteAppPermissionList.LiteAppList)]
        public async Task<ResponseModel<GetWxMiniAppBehaviersModel>> WxMiniAppBehaviers(GetWxMiniAppBehaviersRequest request)
        {
            var result = new ResponseModel<GetWxMiniAppBehaviersModel>()
            {
                Code = 1,
                Data = new GetWxMiniAppBehaviersModel()
            };

            var miniappHistories = await miniappBehavierService.GetWxMiniAppBehaviers(request.UUID, request.PageSize, request.PageIndex);
            result.Data = new GetWxMiniAppBehaviersModel()
            {
                MiniAppBehaviers = new Pager<GetWxMiniAppBehavierPageEntity>()
                {
                    Data = new List<GetWxMiniAppBehavierPageEntity>(),
                    TotalCount = miniappHistories.TotalCount,
                    PageIndex = request.PageIndex,
                    PageSize = request.PageSize
                }
            };

            foreach (var item in miniappHistories.Data)
            {
                result.Data.MiniAppBehaviers.Data.Add(new GetWxMiniAppBehavierPageEntity()
                {
                    ID = item.ID,
                    MallId = item.MallId,
                    UserId = item.UserId,
                    UUID = item.UUID,
                    AppPath = item.AppPath,
                    OccurrenceTime = item.OccurrenceTime
                });
            }
            return result;
        }

        [HttpPost]
        [CheckPermisssionWebApi(LiteAppPermissionList.LiteAppList)]
        public async Task<ResponseModel<GetTimesLogsModel>> GetTimesLogs(GetTimesLogsRequest request)
        {
            var result = new ResponseModel<GetTimesLogsModel>()
            {
                Code = 1,
                Data = new GetTimesLogsModel()
            };

            try
            {
                var timeslogs = await miniappLogService.GetTimesLogs(request.Id, request.LogDate, request.BeginTime, request.EndTime,
                    request.OpenId, request.WxNumber, request.ErrorType, request.Level, request.TraceId,
                    request.FilterMsg, request.PageSize, request.PageIndex);
                result.Data = new GetTimesLogsModel()
                {
                    MiniAppTimesLogs = new Pager<GetTimesLogsPageEntity>()
                    {
                        Data = new List<GetTimesLogsPageEntity>(),
                        TotalCount = timeslogs.Item2,
                        PageIndex = request.PageIndex,
                        PageSize = request.PageSize
                    }
                };
                if (timeslogs.Item1 != null && timeslogs.Item1.Count > 0)
                {
                    foreach (var item in timeslogs.Item1)
                    {
                        result.Data.MiniAppTimesLogs.Data.Add(new GetTimesLogsPageEntity()
                        {
                            Level = ((TimesLogLevel)System.Enum.Parse(typeof(TimesLogLevel), item.level.ToString())).GetDesc(),
                            LibraryVersion = item.libraryVersion,
                            ClientVersion = item.clientVersion,
                            Id = item.id,
                            Platform = ((TimesLogPlatform)System.Enum.Parse(typeof(TimesLogPlatform), item.platform.ToString())).GetDesc(),
                            Url = item.url,
                            Msg = item.msg != null ? Newtonsoft.Json.JsonConvert.SerializeObject(item.msg) : "",
                            Traceid = item.traceid,
                            OccurrenceTime = Util.UnixtimeStampToDateTime(item.timestamp.ToString())
                        });
                    }
                }
                
            }
            catch (Exception ex)
            {
                result.Message = ex.Message;
                result.Code = -1;
            }
            return result;
        }
        
    }
}