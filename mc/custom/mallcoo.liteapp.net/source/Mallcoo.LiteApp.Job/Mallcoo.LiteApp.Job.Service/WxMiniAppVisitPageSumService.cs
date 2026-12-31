using Mallcoo.LiteApp.Business;
using Mallcoo.LiteApp.Business.Ioc;
using Mallcoo.LiteApp.Entity;
using Mallcoo.LiteApp.Job.Repository;
using Microsoft.Extensions.DependencyInjection;

namespace Mallcoo.LiteApp.Job.Service
{
    [DependencyIoc(typeof(WxMiniAppVisitPageSumService))]
    public class WxMiniAppVisitPageSumService
    {
        private WxMiniAppVisitPageSumRepository wxSumRep = GlobalAppContext.ServiceProvider.GetRequiredService<WxMiniAppVisitPageSumRepository>();

        public async Task<bool> IsGetData(DateTime date)
        {
            var dataList = await wxSumRep.GetListByDate(date);
            return dataList != null && dataList.Count > 0;
        }

        public async Task InsertAsync(WxMiniAppVisitPageSum entity)
        {
            await wxSumRep.InsertAsync(entity);
        }

        public void AddDataToSum(List<WxMiniAppVisitPage> pageDataList, WxMiniAppVisitPageSum sumData)
        {
            foreach (var pageData in pageDataList)
            {
                foreach(var pageDataItem in pageData.DataList)
                {
                    //根据pagepath到总和对象种查找数据
                    var existPagePathData = sumData.DataList.FirstOrDefault(x => x.PagePath == pageDataItem.PagePath);
                    if(existPagePathData == null)//新增
                    {
                        var newVisitPageDataItem = new VisitPageDataItem()
                        {
                            PagePath = pageDataItem.PagePath,
                            PageVisitPv = pageDataItem.PageVisitPv,
                            PageVisitUv = pageDataItem.PageVisitUv,
                            PageStaytimePv = pageDataItem.PageStaytimePv,
                            EntryPagePv = pageDataItem.EntryPagePv,
                            ExitPagePv = pageDataItem.ExitPagePv,
                            PageSharePv = pageDataItem.PageSharePv,
                            PageShareUv = pageDataItem.PageShareUv
                        };
                        sumData.DataList.Add(newVisitPageDataItem);
                    }
                    else//修改
                    {
                        existPagePathData.PageVisitPv += pageDataItem.PageVisitPv;
                        existPagePathData.PageVisitUv += pageDataItem.PageVisitUv;
                        existPagePathData.PageStaytimePv += pageDataItem.PageStaytimePv;
                        existPagePathData.EntryPagePv += pageDataItem.EntryPagePv;
                        existPagePathData.ExitPagePv += pageDataItem.ExitPagePv;
                        existPagePathData.PageSharePv += pageDataItem.PageSharePv;
                        existPagePathData.PageShareUv += pageDataItem.PageShareUv;
                    }
                }
            }
        }
    }
}
