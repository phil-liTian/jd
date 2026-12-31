using Mallcoo.LiteApp.Business;
using Mallcoo.LiteApp.Entity;
using Mallcoo.LiteApp.Job.Service;
using Quartz;

namespace Mallcoo.LiteApp.Job
{
    [DisallowConcurrentExecution]
    public class VisitPageGetDataJob : JobBase
    {
        static WxMiniAppService wxMiniAppService = GlobalAppContext.ServiceProvider.GetRequiredService<WxMiniAppService>();
        static WxMiniAppVisitPageSumService wxVisitPageSumService = GlobalAppContext.ServiceProvider.GetRequiredService<WxMiniAppVisitPageSumService>();
        static WxMiniAppVisitPageService wxVisitPageService = GlobalAppContext.ServiceProvider.GetRequiredService<WxMiniAppVisitPageService>();
        static Log _log = new Log("VisitPageGetDataJob");
        static bool _running;
        static int pageSize = 10;

        public override async  Task DistributeExecute(IJobExecutionContext context)
        {
            if (_running)
                return;
            _running = true;
            try
            {
                var getDate = DateTime.Now.Date.AddDays(-1);
                
                var isGetData = await wxVisitPageSumService.IsGetData(getDate);
                if (isGetData) return;

                List<WxMiniApp> apps = null;
                int pageIndex = 1;
                var sumData = new WxMiniAppVisitPageSum()
                {
                    AccessDate = getDate
                };
                //保存已经获取过的appId，避免重复获取数据
                var appIdList = new List<string>();
                do
                {
                    try
                    {
                        var dataList = new List<WxMiniAppVisitPage>();
                        apps = await wxMiniAppService.GetWxMiniApps(pageIndex, pageSize);

                        if (apps == null || apps.Count <= 0) continue;
                        var appIds = apps.Select(x => x.AppID).Distinct();
                        foreach (var appId in appIds)
                        {
                            if (appIdList.Contains(appId)) continue;
                            //拉取数据
                            var wxMiniAppVisitDistribute = await wxVisitPageService.GetDateVisitPageData(appId, getDate, await GetMiniToken(appId));
                            //保存到列表里
                            dataList.Add(wxMiniAppVisitDistribute);
                            appIdList.Add(appId);
                        }

                        if(dataList.Count > 0)
                        {
                            //每页一次性插入数据库
                            await wxVisitPageService.InsertBatchAsync(dataList);
                            //添加数据到合计对象中
                            wxVisitPageSumService.AddDataToSum(dataList, sumData);
                        }

                    }
                    catch (Exception ex)
                    {
                        _log.Info(ex, "VisitPageGetDataJob");
                    }
                    pageIndex++;
                } while (apps != null && apps.Count == pageSize);
                //一次性添加合计数据到库里
                await wxVisitPageSumService.InsertAsync(sumData);
            }
            catch (Exception ex)
            {
                _log.Info(ex, "VisitPageGetDataJob");
            }
            finally
            {
                _running = false;
            }
        }
    }
}
