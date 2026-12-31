using Mallcoo.LiteApp.Business;
using Mallcoo.LiteApp.Entity;
using Mallcoo.LiteApp.Job.Service;
using Quartz;

namespace Mallcoo.LiteApp.Job
{
    [DisallowConcurrentExecution]
    public class VisitDistributeGetDataJob : JobBase
    {
        static WxMiniAppService wxMiniAppService = GlobalAppContext.ServiceProvider.GetRequiredService<WxMiniAppService>();
        static WxMiniAppVisitDistributeSumService wxVisitDistributeSumService = GlobalAppContext.ServiceProvider.GetRequiredService<WxMiniAppVisitDistributeSumService>();
        static WxMiniAppVisitDistributeService wxVisitDistributeService = GlobalAppContext.ServiceProvider.GetRequiredService<WxMiniAppVisitDistributeService>();
        static Log _log = new Log("VisitDistributeGetDataJob");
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
                
                var isGetData = await wxVisitDistributeSumService.IsGetData(getDate);
                if (isGetData) return;

                List<WxMiniApp> apps = null;
                int pageIndex = 1;
                var sumData = new WxMiniAppVisitDistributeSum()
                {
                    AccessDate = getDate
                };
                //保存已经获取过的appId，避免重复获取数据
                var appIdList = new List<string>();
                do
                {
                    try
                    {
                        var dataList = new List<WxMiniAppVisitDistribute>();
                        apps = await wxMiniAppService.GetWxMiniApps(pageIndex, pageSize);

                        if (apps == null || apps.Count <= 0) continue;
                        var appIds = apps.Select(x => x.AppID).Distinct();
                        foreach (var appId in appIds)
                        {
                            if (appIdList.Contains(appId)) continue;
                            //拉取数据
                            var wxMiniAppVisitDistribute = await wxVisitDistributeService.GetDateVisitDistributionData(appId, getDate, await GetMiniToken(appId));
                            //保存到列表里
                            dataList.Add(wxMiniAppVisitDistribute);
                            appIdList.Add(appId);
                        }

                        if(dataList.Count > 0)
                        {
                            //每页一次性插入数据库
                            await wxVisitDistributeService.InsertBatchAsync(dataList);
                            //添加数据到合计对象中
                            wxVisitDistributeSumService.AddDataToSum(dataList, sumData);
                        }

                    }
                    catch (Exception ex)
                    {
                        _log.Info(ex, "VisitDistributeGetDataJob");
                    }
                    pageIndex++;
                } while (apps != null && apps.Count == pageSize);
                //一次性添加合计数据到库里
                await wxVisitDistributeSumService.InsertAsync(sumData);
            }
            catch (Exception ex)
            {
                _log.Info(ex, "VisitDistributeGetDataJob");
            }
            finally
            {
                _running = false;
            }
        }
    }
}
