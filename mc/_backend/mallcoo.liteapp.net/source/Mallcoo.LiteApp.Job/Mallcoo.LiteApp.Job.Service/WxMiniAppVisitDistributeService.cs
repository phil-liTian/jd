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
    [DependencyIoc(typeof(WxMiniAppVisitDistributeService))]
    public class WxMiniAppVisitDistributeService
    {
        private WxMiniAppVisitDistributeRepository wxRep = GlobalAppContext.ServiceProvider.GetRequiredService<WxMiniAppVisitDistributeRepository>();
        private static SourceCodeUtil sourceUtil = new SourceCodeUtil(null);
        static Log _log = new Log("WxMiniAppVisitDistributeService");

        public async Task InsertBatchAsync(List<WxMiniAppVisitDistribute> entityList)
        {
            await wxRep.InsertBatchAsync(entityList);
        }

        public async Task<WxMiniAppVisitDistribute> GetDateVisitDistributionData(string appId, DateTime getDate, string accessToken)
        {
            //根据appid获取数据
            var distributionData = await GetDateVisitDistributionDataFromWeixin(appId, getDate, accessToken);
            //格式化数据
            var wxMiniAppVisitDistribute = CreateWxMiniAppVisitDistribute(distributionData, appId, getDate);
            _log.Info("来源分析 格式化 appId: " + appId + ", access_token" + accessToken + " 格式化后:" + JsonConvert.SerializeObject(wxMiniAppVisitDistribute));
            return wxMiniAppVisitDistribute;
        }

        private async Task<DataCubeGetVisitDistributionResponse> GetDateVisitDistributionDataFromWeixin(string appId, DateTime getDate, string accessToken)
        {
            try
            {
                var getDateValue = getDate.ToString("yyyyMMdd");
                var request = new DataCubeGetVisitDistributionRequest()
                {
                    access_token = accessToken,
                    begin_date = getDateValue,
                    end_date = getDateValue
                };
                var distributionData = await sourceUtil.DataCubeGetVisitDistribution(request);
                _log.Info("来源分析:\r\n" + "appId:" + appId + ",access_token" + accessToken + "\r\n" + "请求:" + JsonConvert.SerializeObject(request) + "\r\n" + "响应:" + JsonConvert.SerializeObject(distributionData));
                return distributionData;
            }
            catch (Exception ex)
            {
                _log.Info("错误 -来源分析:" + "appId: " + appId + ", access_token" + accessToken + ":错误信息" + ex.ToString(), "WxMiniAppVisitDistributeService.GetDateVisitDistributionDataFromWeixin");
            }
            return null;
        }

        private WxMiniAppVisitDistribute CreateWxMiniAppVisitDistribute(DataCubeGetVisitDistributionResponse distributionData, string appId, DateTime getDate)
        {
            var data = new WxMiniAppVisitDistribute()
            {
                AppId = appId,
                AccessDate = getDate
            };
            if (distributionData?.list == null || distributionData.list.Count <= 0)
            {
                return data;
            }

            Func<List<DataItemValue>, List<DistributeDataItem>> convertData = responseDataList =>
                responseDataList.Select(x => new DistributeDataItem() { Key = x.key, Value = x.value }).ToList();

            foreach (var item in distributionData.list)
            {
                if (item.item_list == null || item.item_list.Count <= 0) continue;
                switch (item.index)
                {
                    case "access_source_session_cnt":
                        data.AccessSourceSessionCnt = convertData(item.item_list);
                        break;
                    case "access_staytime_info":
                        data.AccessStaytimeInfo = convertData(item.item_list);
                        break;
                    case "access_depth_info":
                        data.AccessDepthInfo = convertData(item.item_list);
                        break;
                    default:
                        break;
                }
            }
            return data;
        }
    }
}
