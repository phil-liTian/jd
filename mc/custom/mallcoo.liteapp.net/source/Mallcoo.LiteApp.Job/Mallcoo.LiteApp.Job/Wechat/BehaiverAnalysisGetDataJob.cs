using Mallcoo.LiteApp.Business;
using Mallcoo.LiteApp.Entity;
using Mallcoo.LiteApp.Job.Service;
using Quartz;

namespace Mallcoo.LiteApp.Job
{
    [DisallowConcurrentExecution]
    public class BehaiverAnalysisGetDataJob : JobBase
    {
        static WxMiniAppService wxMiniAppService = new WxMiniAppService();
      
        static WxMiniAppBehaiverAnalysisService wxBehaiverAnalysisService = new WxMiniAppBehaiverAnalysisService();
        static Log _log = new Log("BehaiverAnalysisGetDataJob");
        static bool _running;
        static int pageSize = 10;

        public override async Task DistributeExecute(IJobExecutionContext context)
        {
            if (_running)
                return;
            _running = true;
            try
            {
                var getDate = DateTime.Now.Date.AddDays(-1);
                
                var isGetData = await wxBehaiverAnalysisService.IsGetData(getDate);
                if (isGetData) return;

                List<WxMiniApp> apps = null;
                int pageIndex = 1;
               
                //保存已经获取过的appId，避免重复获取数据
                var appIdList = new List<string>();
                do
                {
                    try
                    {
                        var dataList = new List<WxMiniAppBehaiverAnalysis>();
                        apps = await wxMiniAppService.GetWxMiniApps(pageIndex, pageSize);

                        if (apps == null || apps.Count <= 0) continue;
                        var appIds = apps.Select(x => x.AppID).Distinct();
                        foreach (var appId in appIds)
                        {
                            if (appIdList.Contains(appId)) continue;
                            //拉取数据
                            var wxMiniAppBehaiverAnalysis = await wxBehaiverAnalysisService.GetDateBehaiverAnalysisData(appId, getDate, await GetMiniToken(appId));
                            //保存到列表里
                            dataList.Add(wxMiniAppBehaiverAnalysis);
                            appIdList.Add(appId);
                        }

                        if(dataList.Count > 0)
                        {
                            //每页一次性插入数据库
                            await wxBehaiverAnalysisService.InsertBatchAsync(dataList);
                        }
                      
                    }
                    catch (Exception ex)
                    {
                        _log.Info(ex, "BehaiverAnalysisGetDataJob");
                    }
                    pageIndex++;
                } while (apps != null && apps.Count == pageSize);
              
            }
            catch (Exception ex)
            {
                _log.Info(ex, "BehaiverAnalysisGetDataJob");
            }
            finally
            {
                _running = false;
            }
        }
    }
}
