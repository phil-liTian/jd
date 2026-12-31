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
    [DependencyIoc(typeof(WxMiniAppVisitPageService))]
    public class WxMiniAppVisitPageService
    {
        private WxMiniAppVisitPageReposiotry wxRep = GlobalAppContext.ServiceProvider.GetRequiredService<WxMiniAppVisitPageReposiotry>();
        private static SourceCodeUtil sourceUtil = new SourceCodeUtil(null);
        static Log _log = new Log("WxMiniAppVisitPageService");

        public async Task InsertBatchAsync(List<WxMiniAppVisitPage> entityList)
        {
            await wxRep.InsertBatchAsync(entityList);
        }

        public async Task<WxMiniAppVisitPage> GetDateVisitPageData(string appId, DateTime getDate, string accessToken)
        {
            //根据appid获取数据
            var distributionData = await GetDateVisitPageDataFromWeixin(appId, getDate, accessToken);
            //格式化数据
            var wxMiniAppVisitPage = CreateWxMiniAppVisitPage(distributionData, appId, getDate);
            _log.Info("页面分析 格式化 appId: " + appId + ", access_token" + accessToken + " 格式化后:" + JsonConvert.SerializeObject(wxMiniAppVisitPage));
            return wxMiniAppVisitPage;
        }

        private async Task<DataCubeGetVisitPageResponse> GetDateVisitPageDataFromWeixin(string appId, DateTime getDate, string accessToken)
        {
            try
            {
                var getDateValue = getDate.ToString("yyyyMMdd");
                var request = new DataCubeGetVisitPageRequest()
                {
                    access_token = accessToken,
                    begin_date = getDateValue,
                    end_date = getDateValue
                };
                var distributionData = await sourceUtil.DataCubeGetVisitPage(request);
                _log.Info("页面分析:\r\n" + "appId:" + appId + ",access_token" + accessToken + "\r\n" + "请求:" + JsonConvert.SerializeObject(request) + "\r\n" + "响应:" + JsonConvert.SerializeObject(distributionData));
                return distributionData;
            }
            catch (Exception ex)
            {
                _log.Info("错误 -页面分析:" + "appId: " + appId + ", access_token" + accessToken + ":错误信息" + ex.ToString(), "WxMiniAppVisitPageService.GetDateVisitPageDataFromWeixin");
            }
            return null;
        }

        private WxMiniAppVisitPage CreateWxMiniAppVisitPage(DataCubeGetVisitPageResponse pageData, string appId, DateTime getDate)
        {
            var data = new WxMiniAppVisitPage()
            {
                AppId = appId,
                AccessDate = getDate
            };
            if (pageData?.list == null || pageData.list.Count <= 0)
            {
                return data;
            }

            data.DataList = pageData.list.Select(x => new VisitPageDataItem()
            {
                 PagePath = x.page_path,
                PageVisitPv = x.page_visit_pv,
                PageVisitUv = x.page_visit_uv,
                PageStaytimePv = x.page_staytime_pv,
                EntryPagePv = x.entrypage_pv,
                ExitPagePv = x.exitpage_pv,
                PageSharePv = x.page_share_pv,
                PageShareUv = x.page_share_uv
            }).ToList();
          
            return data;
        }
    }
}
