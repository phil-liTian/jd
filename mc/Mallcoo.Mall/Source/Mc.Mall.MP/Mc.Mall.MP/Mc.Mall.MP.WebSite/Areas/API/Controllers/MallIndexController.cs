using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Mc.Mall.Enum;
using Mc.Mall.MP.Business;
using Mc.Mall.ViewModel;
using Mc.Mall.MP.WebSite.Models;
using Mc.Mall.MP.Repository;
using MongoDB.Repository;
using Mc.Mall.MP.WebSite.Areas.API.Model.DTO;
using Mc.Mall.MP.WebSite.Util;
using Mc.Mall.Entity;
using Mc.Mall.MP.WebSite.Areas.API.Model;
using Mc.Tuan.API.ContractModel.Dto;
using Newtonsoft.Json;
using Mc.Mall.Service.ContractModel;
using System.Web.Http;
using Mc.Mall.MP.WebSite.Areas.API.Filters;
using Mc.Mall.Code;
using Mc.BI.Library.Model;
using Newtonsoft.Json.Linq;
using Mallcoo.LiteApp.Service.ContractModel.DTO;
using Mallcoo.LiteApp.Code;
using Mc.OPService.ContractModel;
using Mc.Web.Util;
using Mc.BI.Library.Service;
using Mc.BI.Library.Repository;

namespace Mc.Mall.MP.WebSite.Areas.API.Controllers
{
    [TracingLog]
    public class MallIndexController : ApiController
    {
        /// <summary>
        /// 待处理事项数据
        /// </summary>
        private TodoViewBusiness todoViewBiz = new TodoViewBusiness();

        private NewsRepo newsRepo
        {
            get
            {
                return RepositoryContainer.Resolve<NewsRepo>();
            }
        }
        private MallRepo mallRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallRepo>();
            }
        }

        private ProjectConfigRepo projectConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ProjectConfigRepo>();
            }
        }

        private AppUserRegisterDailyCountRepository appUserRegisterDailyCountRepository
        {
            get
            {
                return RepositoryContainer.Resolve<AppUserRegisterDailyCountRepository>();
            }
        }

        /// <summary>
        /// 维保信息
        /// </summary>
        private MaintenanceBusiness maintenanceBiz = new MaintenanceBusiness();
        /// <summary>
        /// 获取数量
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [System.Web.Http.HttpPost]
        public async Task<APIResponse<long>> GetCount(IndexDataRequest param)
        {
            long result = 0;
            Raven.Rpc.HttpProtocol.RpcHttpClient client = new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.SiteDomain_BIService);
            try
            {

                #region 微信粉丝数取DB
                if (param.Type == 1)
                {
                    return await GetAppUserCount(param);
                }
                #endregion

                var apiid = "";
                var url = "/v2/mall/analysis/behavior";
                switch (param.Type)
                {
                    case 1:
                        apiid = WebConfig.IndexDataDic["wxCount"];
                        url = "/v2/mall/analysis/attribute";
                        break;
                    case 2:
                        apiid = WebConfig.IndexDataDic["bonusCount"];
                        break;
                    case 3:
                        apiid = WebConfig.IndexDataDic["couponCount"];
                        break;
                    case 4:
                        apiid = WebConfig.IndexDataDic["memberCount"];
                        url = "/v2/mall/analysis/attribute";
                        break;
                    case 5:
                        apiid = WebConfig.IndexDataDic["parkMoneyCount"];
                        break;
                    case 6:
                        apiid = WebConfig.IndexDataDic["tuanOrderCount"];
                        break;
                }
                BIRequestModel request = new BIRequestModel()
                {
                    mallID = param.MallID,
                    apiID = apiid
                };
                var res = await client.InvokeAsync<BIRequestModel, string>(url, request);
                var jObj = JsonConvert.DeserializeObject(res) as JObject;
                var code = jObj["code"].ToString();
                if (code == "200")
                {
                    var data = jObj["data"].ToObject<BIResponseModel>();
                    result = data.rows != null ? data.rows[0].m0 : 0;
                }
            }
            catch (Exception e)
            {
                // return ResponseBuilder.Fail<long>(result, e.Message);
            }

            return ResponseBuilder.Success<long>(result);
        }

        /// <summary>
        /// 以appUserRegisterDailyCount统计微信粉丝数
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        private async Task<APIResponse<long>> GetAppUserCount(IndexDataRequest param)
        {
            long result = 0;
            //数据库查出来过去三天的，昨天的有值用昨天的，昨天的无值往前推
            var yesterDay = DateTime.Today.AddDays(-1);
            var startTime = yesterDay.AddDays(-2);
            var list = await appUserRegisterDailyCountRepository.GetListByDate(param.MallID, startTime, yesterDay);
            if (list != null && list.Count > 0)
            {
                list = list.OrderByDescending(x => x.Date).ToList();
                foreach (var d in list)
                {
                    if (d.WXCount != null && d.WXCount > 0)
                    {
                        result = d.WXCount.Value;
                        break;
                    }
                }
            }
            return ResponseBuilder.Success(result);
        }

        /// <summary>
        /// 获取分组
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [System.Web.Http.HttpPost]
        public async Task<APIResponse<BIResponseModel>> GetCountGroup(IndexDataRequest param)
        {
            BIResponseModel result = new BIResponseModel { columns = new List<Columns>(), rows = new List<Rows>() };
            Raven.Rpc.HttpProtocol.RpcHttpClient client = new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.SiteDomain_BIService);
            try
            {

                #region 微信粉丝数取DB
                if (param.Type == 1)
                {
                    return await GetAppUserCountGroup(param, result);
                }
                #endregion

                var apiid = "";
                var url = "/v2/mall/analysis/behavior";
                switch (param.Type)
                {
                    case 1:
                        apiid = WebConfig.IndexDataDic["wxGroup"];
                        break;
                    case 2:
                        apiid = WebConfig.IndexDataDic["bonusGroup"];
                        break;
                    case 3:
                        apiid = WebConfig.IndexDataDic["couponGroup"];
                        break;
                    case 4:
                        apiid = WebConfig.IndexDataDic["memberGroup"];
                        break;
                    case 5:
                        apiid = WebConfig.IndexDataDic["parkMoneyGroup"];
                        break;
                    case 6:
                        apiid = WebConfig.IndexDataDic["tuanPayOrderGroup"];
                        break;
                }
                BIRequestModel request = new BIRequestModel()
                {
                    mallID = param.MallID,
                    apiID = apiid
                };
                var res = await client.InvokeAsync<BIRequestModel, string>(url, request);
                var jObj = JsonConvert.DeserializeObject(res) as JObject;
                var code = jObj["code"].ToString();
                if (code == "200")
                {
                    var data = jObj["data"].ToObject<BIResponseModel>();
                    result = data;
                }
            }
            catch (Exception e)
            {
                // return ResponseBuilder.Fail<BIResponseModel>(result, e.Message);
            }

            return ResponseBuilder.Success<BIResponseModel>(result);
        }

        /// <summary>
        /// 以appUserRegisterDailyCount统计微信粉丝数
        /// </summary>
        /// <param name="param"></param>
        /// <param name="result"></param>
        /// <returns></returns>
        private async Task<APIResponse<BIResponseModel>> GetAppUserCountGroup(IndexDataRequest param, BIResponseModel result)
        {
            result.columns = new List<Columns>();
            result.columns.Add(new Columns { alias = "g0", fullAlias = "event_time_dim", title = "事件发生时间" });
            result.columns.Add(new Columns { alias = "m0", fullAlias = "13002_user_fixed_user_mid_distinct", title = "关注/取消关注微信的总人数" });
            result.rows = new List<Rows>();
            var yesterDay = DateTime.Today.AddDays(-1);
            //var yesterDay = new DateTime(2017,3,31);
            var start = yesterDay.AddYears(-1);
            var yearMonthArr = new string[13];
            for (int i = 0; i < yearMonthArr.Length; i++)
            {
                yearMonthArr[i] = start.AddMonths(i).ToString("yyyy-MM");
            }
            var list = await appUserRegisterDailyCountRepository.GetListByDate(param.MallID, start, yesterDay);
            if (list != null && list.Count > 0)
            {
                for (int i = 0; i < yearMonthArr.Length; i++)
                {
                    var date = DateTime.Parse(yearMonthArr[i]);
                    var rows = new Rows { g0 = yearMonthArr[i] };

                    var thisMonthList = list.FindAll(x => x.Date.Year == date.Year && x.Date.Month == date.Month && x.FollowCount.HasValue);

                    var count = thisMonthList.Sum(x => x.FollowCount.Value);

                    rows.m0 = count;

                    result.rows.Add(rows);
                }
            }
            return ResponseBuilder.Success(result);
        }

        /// <summary>
        /// 根据时间获取分组
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [System.Web.Http.HttpPost]
        public async Task<APIResponse<BIResponseModel>> GetCountGroupByDate(IndexDataByDateRequest param)
        {
            BIResponseModel result = new BIResponseModel { columns = new List<Columns>(), rows = new List<Rows>() };
            Raven.Rpc.HttpProtocol.RpcHttpClient client = new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.SiteDomain_BIService);
            try
            {
                var apiid = "";
                var url = "/v2/mall/analysis/behavior";
                switch (param.Type)
                {
                    case 1:
                        apiid = WebConfig.IndexDataDic["userGrowthGroup"];
                        break;
                    case 2:
                        apiid = WebConfig.IndexDataDic["memberGrowthGroup"];
                        break;
                    case 3:
                        apiid = WebConfig.IndexDataDic["sendCouponGroup"];
                        break;
                    case 4:
                        apiid = WebConfig.IndexDataDic["destructionCouponGroup"];
                        break;
                    case 5:
                        apiid = WebConfig.IndexDataDic["parkPayGroup"];
                        break;
                    case 6:
                        apiid = WebConfig.IndexDataDic["tuanOrderGroup"];
                        break;
                    case 7:
                        apiid = WebConfig.IndexDataDic["activityGroup"];
                        break;
                    case 8:
                        apiid = WebConfig.IndexDataDic["promotionGroup"];
                        break;
                }
                if (string.IsNullOrEmpty(apiid) || param.MallID <= 0)
                {
                    return ResponseBuilder.Fail<BIResponseModel>(result, "参数有误");
                }
                BIRequestModel request = new BIRequestModel()
                {
                    mallID = param.MallID,
                    apiID = apiid,
                    injection = new TimeRanges
                    {
                        timeRanges = new List<TimeRange> {
                           new TimeRange{
                               start = param.StartTime,
                               end = param.EndTime
                           }
                       }
                    }
                };
                var res = await client.InvokeAsync<BIRequestModel, string>(url, request);
                var jObj = JsonConvert.DeserializeObject(res) as JObject;
                var code = jObj["code"].ToString();
                if (code == "200")
                {
                    var data = jObj["data"].ToObject<BIResponseModel>();
                    result = data;
                }
            }
            catch (Exception e)
            {
                // return ResponseBuilder.Fail<BIResponseModel>(result, e.Message);
            }

            return ResponseBuilder.Success<BIResponseModel>(result);
        }
        /// <summary>
        /// 获取待处理事项
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [System.Web.Http.HttpPost]
        public async Task<APIResponse<List<TodoItem>>> GetTodoItemList(BaseRequest param)
        {
            var todoItemList = await todoViewBiz.GetTodoItemByMallID(param.MallID);
            return ResponseBuilder.Success<List<TodoItem>>(todoItemList);
        }

        /// <summary>
        /// 获取通知
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [System.Web.Http.HttpPost]
        public async Task<APIResponse<List<News>>> GetNoticeList(NewsRequest param)
        {
            var noticeList = await newsRepo.GetNoticeList("", param.CategoryID, false, Enum.Status.Normal, param.PageIndex, param.PageSize, true);
            return ResponseBuilder.Success<List<News>>(noticeList);
        }

        /// <summary>
        /// 获取应用概况
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [System.Web.Http.HttpPost]
        public async Task<APIResponse<MallSurveyModel>> GetMallSurvey(BaseRequest param)
        {
            MallSurveyModel result = new MallSurveyModel();
            Mc.Mall.Entity.Mall mall = await mallRepo.GetAsync(param.MallID);
            if (mall != null && mall.ID > 0)
            {
                var srcPhoto = Mc.Web.Util.ImageUtility.GetPhotoByUrl(mall.Photo, 150, 1, PhotoResizeTypeEnum.WidthBase);
                result.MallPhoto = string.IsNullOrEmpty(srcPhoto) ? WebConfig.SiteDomain_Current + "/assets/img/images-mp/sample-mall.jpg" : srcPhoto;
            }
            var maintenanceEntity = await maintenanceBiz.GetByMallID(param.MallID);
            if (maintenanceEntity != null && maintenanceEntity.ID > 0)
            {
                result.MaintenanceEndTime = maintenanceEntity.EndTime;
            }
            try
            {
                var weApp = await Mallcoo.LiteApp.API.Client.LiteAppServiceClient.GetInstance.GetMallWxaCodeAsync(new GetMallWxMiniAppWxaCodeRequest()
                {
                    MallID = param.MallID,
                    CodeWidth = 280
                });
                if (weApp != null && weApp.Code != ApiReponseCode.WxMiniAppGetWxaCodeNoBind && weApp.Code != ApiReponseCode.WxMiniAppGetWxaCodeNoRelease && weApp.Data != null && !string.IsNullOrWhiteSpace(weApp.Data.ImageBASE64Data))
                {
                    result.WeAppImageBASE64Data = "data:image//png;base64," + weApp.Data.ImageBASE64Data;
                }
            }
            catch { }

            try
            {
                var req = new MPConfigRequest
                {
                    MallID = param.MallID
                };

                var res = Mc.OPService.Client.APIClient.GetInstance.GetPerQrCodeForMall(req);

                if (res != null && res.Code == Mc.OPService.Code.CodeEnum.Success && res.Data != null)
                {
                    result.WeixinUrl = WebConfig.SiteDomain_Current + "/service/QrCode?qr=" + res.Data + "&w=111&h=111";
                }
            }
            catch { }

            //商场App是否已配置
            var projectConfig = await projectConfigRepo.GetAsync(t => t.IDList.Contains(param.MallID));
            if (projectConfig != null)
            {
                result.WeSiteUrl = WebConfig.SiteDomain_Current + "/service/QrCode?qr=" + WebConfig.SiteDomain_SPLapp + param.MallID + "&w=100&h=100";
            }

            return ResponseBuilder.Success<MallSurveyModel>(result);
        }

    }

}