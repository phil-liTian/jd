using Mallcoo.LiteApp.Business;
using Mallcoo.LiteApp.Business.Ioc;
using Mallcoo.LiteApp.Entity;
using Mallcoo.LiteApp.Job.Repository;
using Mallcoo.LiteApp.Wechat;
using Mallcoo.LiteApp.WechatEnity;
using Microsoft.Extensions.DependencyInjection;
using Newtonsoft.Json;

namespace Mallcoo.LiteApp.Job.Service
{
    [DependencyIoc(typeof(WxMiniAppBehaiverAnalysisService))]
    public class WxMiniAppBehaiverAnalysisService
    {
        private WxMiniAppBehaiverAnalysisRepository wxRep = GlobalAppContext.ServiceProvider.GetRequiredService<WxMiniAppBehaiverAnalysisRepository>();
        private static SourceCodeUtil sourceUtil = new SourceCodeUtil(null);
        static Log _log = new Log("WxMiniAppBehaiverAnalysisService");

        public async Task<bool> IsGetData(DateTime date)
        {
            var dataList = await wxRep.GetListByDate(date);
            return dataList != null && dataList.Count > 0;
        }

        public async Task InsertBatchAsync(List<WxMiniAppBehaiverAnalysis> entityList)
        {
            await wxRep.InsertBatchAsync(entityList);
        }

        public async Task<WxMiniAppBehaiverAnalysis> GetDateBehaiverAnalysisData(string appId, DateTime getDate, string accessToken)
        {
            //根据appid获取数据
            var dailySummaryData = await GetDateDailySummaryDataFromWeixin(appId, getDate, accessToken);
            var dailyVisitTrendData = await GetDateDailyVisitTrendDataFromWeixin(appId, getDate, accessToken);
            
            //格式化数据
            var wxMiniAppBehaiverAnalysis = CreateWxMiniAppBehaiverAnalysis(dailySummaryData, dailyVisitTrendData, appId, getDate);
            _log.Info("行为分析 格式化 appId: " + appId + ", access_token" + accessToken + "格式化后:" + JsonConvert.SerializeObject(wxMiniAppBehaiverAnalysis));
            return wxMiniAppBehaiverAnalysis;
        }

        private async Task<DataCubeGetDailySummaryResponse> GetDateDailySummaryDataFromWeixin(string appId, DateTime getDate, string accessToken)
        {
            try
            {
                var getDateValue = getDate.ToString("yyyyMMdd");
                var request = new DataCubeGetDailySummaryRequest()
                {
                    access_token = accessToken,
                    begin_date = getDateValue,
                    end_date = getDateValue
                };
                var resultData = await sourceUtil.DataCubeGetDailySummary(request);
                _log.Info("行为分析:\r\n" + "appId:" + appId + ",access_token" + accessToken + "\r\n" + "请求:" + JsonConvert.SerializeObject(request) + "\r\n" + "响应:" + JsonConvert.SerializeObject(resultData));
                return resultData;
            }
            catch (Exception ex)
            {
                _log.Info("错误 - 行为分析:" + "appId: " + appId + ", access_token" + accessToken + ":错误信息" + ex.ToString(), "WxMiniAppBehaiverAnalysisService.GetDateDailySummaryDataFromWeixin");
            }
            return null;
        }

        private async Task<DataCubeGetDailyVisitTrendResponse> GetDateDailyVisitTrendDataFromWeixin(string appId, DateTime getDate, string accessToken)
        {
            try
            {
                var getDateValue = getDate.ToString("yyyyMMdd");
                var request = new DataCubeGetDailyVisitTrendRequest()
                {
                    access_token = accessToken,
                    begin_date = getDateValue,
                    end_date = getDateValue
                };
                var resultData = await sourceUtil.DataCubeGetDailyVisitTrend(request);
                return resultData;
            }
            catch (Exception ex)
            {
                _log.Info(ex, "WxMiniAppBehaiverAnalysisService.GetDateDailyVisitTrendDataFromWeixin");
            }
            return null;
        }
        

        private WxMiniAppBehaiverAnalysis CreateWxMiniAppBehaiverAnalysis(DataCubeGetDailySummaryResponse dailySummaryData, DataCubeGetDailyVisitTrendResponse dailyVisitTrendData, string appId, DateTime getDate)
        {
            var data = new WxMiniAppBehaiverAnalysis()
            {
                AppId = appId,
                AccessDate = getDate
            };
            if (dailySummaryData != null && dailySummaryData.list !=null && dailySummaryData.list.Count > 0)
            {
                data.VisitTotal = dailySummaryData.list[0].visit_total;
                data.SharePv = dailySummaryData.list[0].share_pv;
                data.ShareUv = dailySummaryData.list[0].share_uv;
            }
            if(dailyVisitTrendData != null && dailyVisitTrendData.list != null && dailyVisitTrendData.list.Count > 0)
            {
                data.SessionCnt = dailyVisitTrendData.list[0].session_cnt;
                data.VisitPv = dailyVisitTrendData.list[0].visit_pv;
                data.VisitUv = dailyVisitTrendData.list[0].visit_uv;
                data.VisitUvNew = dailyVisitTrendData.list[0].visit_uv_new;
                data.StayTimeUv = dailyVisitTrendData.list[0].stay_time_uv; 
                data.StayTimeSession = dailyVisitTrendData.list[0].stay_time_session;
                data.VisitDepth = dailyVisitTrendData.list[0].visit_depth;
            }

            return data;
        }
    }
}
