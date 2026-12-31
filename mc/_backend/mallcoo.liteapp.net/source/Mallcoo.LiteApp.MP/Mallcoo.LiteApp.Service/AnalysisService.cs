using Mallcoo.LiteApp.Business;
using Mallcoo.LiteApp.Code;
using Mallcoo.LiteApp.DataAccess.lite;
using Mallcoo.LiteApp.Entity;
using Mallcoo.LiteApp.Enum;
using Mallcoo.LiteApp.Wechat;
using Mallcoo.LiteApp.WechatEnity;
using Microsoft.Extensions.DependencyInjection;

namespace Mallcoo.LiteApp.Service
{
    public class AnalysisService
    {
        private WxMiniAppVisitDistributeRepository analysisRep = GlobalAppContext.ServiceProvider.GetRequiredService<WxMiniAppVisitDistributeRepository>();
        private WxMiniAppVisitDistributeSumRepository analysisSumRep = GlobalAppContext.ServiceProvider.GetRequiredService<WxMiniAppVisitDistributeSumRepository>();

        private WxMiniAppVisitPageRepository analysisPageRep = GlobalAppContext.ServiceProvider.GetRequiredService<WxMiniAppVisitPageRepository>();
        private WxMiniAppVisitPageSumRepository analysisPageSumRep = GlobalAppContext.ServiceProvider.GetRequiredService<WxMiniAppVisitPageSumRepository>();

        private WxMiniAppBehaiverAnalysisRepository behaiverAnalysisRep = GlobalAppContext.ServiceProvider.GetRequiredService<WxMiniAppBehaiverAnalysisRepository>();

        private SourceCodeUtil sourceUtil = new SourceCodeUtil(new LiteLogService());

        private int[] sourceArrary = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 11, 13, 14 };
        private int[] stayTimeArrary = { 1, 2, 3, 4, 5, 6, 7, 8};
        private int[] depthArrary = { 1, 2, 3, 4, 5, 6, 7 };

        public async Task<VisitDistributeStaticsData> GetVisitDistributeData(string appId, AnalysisDateRangeType dateRangeType, DateTime? beginDate, DateTime? endDate)
        {
            if(dateRangeType == AnalysisDateRangeType.SevenDay)
            {
                beginDate = DateTime.Now.Date.AddDays(-8);
                endDate = DateTime.Now.Date;
            }
            else if(dateRangeType == AnalysisDateRangeType.OneMonth)
            {
                beginDate = DateTime.Now.Date.AddMonths(-1).AddDays(-1);
                endDate = DateTime.Now.Date;
            }
            else
            {
                endDate = endDate.Value.AddDays(1);
            }
           
            if (string.IsNullOrEmpty(appId))//小程序Id如果为空，说明查询全部，就到合计表去读取
            {
                var visitDistributeDataSum = await analysisSumRep.GetVisitDistributeData(appId, beginDate, endDate);
                return CreateStaticsData(visitDistributeDataSum);
              
            }
            else//否则去原始表去读取
            {
                var visitDistributeData = await analysisRep.GetVisitDistributeData(appId, beginDate, endDate);
                return CreateStaticsData(visitDistributeData);
            }
        }

        private VisitDistributeStaticsData CreateStaticsData(IEnumerable<WxMiniAppVisitDistributeSum> visitDistributeData)
        {
            var staticsResult = new VisitDistributeStaticsData();
            staticsResult.AccessSourceSessionCnt = CreateStaticsItemData(sourceArrary, visitDistributeData, StaticsVisitDistributeType.Source);
            staticsResult.AccessStaytimeInfo = CreateStaticsItemData(stayTimeArrary, visitDistributeData, StaticsVisitDistributeType.StayTime);
            staticsResult.AccessDepthInfo = CreateStaticsItemData(depthArrary, visitDistributeData, StaticsVisitDistributeType.Depth);
            return staticsResult;
        }

        private List<int> CreateStaticsItemData(int[] staticsArray, IEnumerable<WxMiniAppVisitDistributeSum> visitDistributeData, StaticsVisitDistributeType staticsType)
        {
            Func<List<DistributeDataItem>, int, int> calSumFun = (data, staticsItem) =>
            {
                return data.Where(x => x.Key == staticsItem).Sum(x => x.Value);
            };
            var staticsResultData = new List<int>();
            foreach (var staticsItem in staticsArray)
            {
                var staticsSum = 0;
                foreach (var dataItem in visitDistributeData)
                {
                    var itemStaticsSum = 0;
                    switch (staticsType)
                    {
                        case StaticsVisitDistributeType.Source:
                            itemStaticsSum = calSumFun(dataItem.AccessSourceSessionCnt, staticsItem); 
                            break;
                        case StaticsVisitDistributeType.StayTime:
                           itemStaticsSum = calSumFun(dataItem.AccessStaytimeInfo, staticsItem); 
                            break;
                        case StaticsVisitDistributeType.Depth:
                            itemStaticsSum = calSumFun(dataItem.AccessDepthInfo, staticsItem); 
                            break;
                        default:
                            break;
                    }
                    staticsSum += itemStaticsSum;
                }
                staticsResultData.Add(staticsSum);
            }
            return staticsResultData;
        }

        public async Task<List<VisitPageDataItemExt>> GetVisitPageData(string appId, AnalysisDateRangeType dateRangeType, DateTime? beginDate, DateTime? endDate)
        {
            if (dateRangeType == AnalysisDateRangeType.SevenDay)
            {
                beginDate = DateTime.Now.Date.AddDays(-8);
                endDate = DateTime.Now.Date;
            }
            else if (dateRangeType == AnalysisDateRangeType.OneMonth)
            {
                beginDate = DateTime.Now.Date.AddMonths(-1).AddDays(-1);
                endDate = DateTime.Now.Date;
            }
            else
            {
                endDate = endDate.Value.AddDays(1);
            }

            if (string.IsNullOrEmpty(appId))//小程序Id如果为空，说明查询全部，就到合计表去读取
            {
                var visitPageDataSum = await analysisPageSumRep.GetVisitPageData(appId, beginDate, endDate);
                return CreateVisitPageStaticsData(visitPageDataSum);

            }
            else//否则去原始表去读取
            {
                var visitPageData = await analysisPageRep.GetVisitPageData(appId, beginDate, endDate);
                return CreateVisitPageStaticsData(visitPageData);
            }
        }

        private List<VisitPageDataItemExt> CreateVisitPageStaticsData(IEnumerable<WxMiniAppVisitPageSum> visitPageData)
        {
            var tempResult = new List<VisitPageDataItem>();
            foreach (var visitPageDataItem in  visitPageData)
            {
                tempResult.AddRange(visitPageDataItem.DataList);
            }
            var result = tempResult.GroupBy(x => x.PagePath).Select(g => new VisitPageDataItem()
            {
                PagePath = g.Key,
                PageVisitPv = g.Sum(item => item.PageVisitPv),
                PageVisitUv = g.Sum(item => item.PageVisitUv),
                PageStaytimePv = g.Sum(item => item.PageStaytimePv),
                EntryPagePv = g.Sum(item => item.EntryPagePv),
                ExitPagePv = g.Sum(item => item.ExitPagePv),
                PageSharePv = g.Sum(item => item.PageSharePv),
                PageShareUv = g.Sum(item => item.PageShareUv)
            }).ToList();
            return result.Select(x => new VisitPageDataItemExt()
            {
                PagePath = x.PagePath,
                PageVisitPv = x.PageVisitPv,
                PageVisitUv =x.PageVisitUv,
                PageStaytimePv = x.PageStaytimePv,
                EntryPagePv = x.EntryPagePv,
                ExitPagePv = x.ExitPagePv,
                PageSharePv = x.PageSharePv,
                PageShareUv = x.PageShareUv,
                ExitPageRate = CalExitPageRate(x.ExitPagePv, x.PageVisitPv)
            }).OrderByDescending(x => x.PageVisitPv).ToList();

        }

        private static string CalExitPageRate(long exitPagePv, long pageVisitPv)
        {
            var t = ((decimal)exitPagePv / (decimal)pageVisitPv)*100; 
            var result = Math.Round(t, 2) + "%";
            return result;
        }

        public async Task<BehaiverAnalysisData> GetBehaiverAnalysisData(string appId, AnalysisDateRangeType dateRangeType, DateTime? beginDate, DateTime? endDate, List<string> indexList)
        {
            if (dateRangeType == AnalysisDateRangeType.SevenDay)//最近七天
            {
                beginDate = DateTime.Now.Date.AddDays(-8); //多减一天
                endDate = DateTime.Now.Date;//虽然昨天是最后一天，但是是<判断
            }
            else if (dateRangeType == AnalysisDateRangeType.OneMonth)
            {
                beginDate = DateTime.Now.Date.AddMonths(-1).AddDays(-1);//多减一天
                endDate = DateTime.Now.Date;
            }
            else
            {//开始日期是">="判断不需要处理
                endDate = endDate.Value.AddDays(1); //这里进行了加一天处理，结束条件是“<”来判断
            }
            var dateList = CreateDateList(beginDate.Value, endDate.Value.AddDays(-1));//因为结束条件是“<”来判断，所以真实的EndDate要减一天
            var visitDistributeData = await behaiverAnalysisRep.GetBehaiverAnalysisData(appId, beginDate, endDate);
            var resultData =  CreateBehaiverAnalysisStaticsData(indexList, visitDistributeData, dateList);
            resultData.DateList = dateList;
            return resultData;
        }

        private List<string > CreateDateList(DateTime beginDate , DateTime endDate)
        {
            var dateList = new List<string>();
            var beginDateValue = beginDate.Date;
            var endDateValue = endDate.Date;
            do
            {
                dateList.Add(beginDateValue.ToShortDateString());
                beginDateValue = beginDateValue.AddDays(1).Date;
            }
            while (DateTime.Compare(beginDateValue, endDateValue) <= 0);
            return dateList;
        }

        private BehaiverAnalysisData CreateBehaiverAnalysisStaticsData(List<string> indexList, IEnumerable<WxMiniAppBehaiverAnalysis> behaiverAnalysisDataList, List<string> dateList)
        {
            var staticsResult = new BehaiverAnalysisData();
            foreach(var indexItem in indexList)
            {
                var indexData = new IndexData()
                {
                    Index = indexItem,
                    IndexValues = GetIndexValues(indexItem, behaiverAnalysisDataList, dateList)
                };
                staticsResult.IndexDataList.Add(indexData);
            }
            return staticsResult;
        }

        private List<string> GetIndexValues(string index, IEnumerable<WxMiniAppBehaiverAnalysis> behaiverAnalysisDataList, List<string> dateList)
        {
            var dataType = (BehaiverAnalysisDataType)System.Enum.Parse(typeof(BehaiverAnalysisDataType), index);
            var valueList = new List<string>();
            foreach(var date in dateList)
            {
                var findData = behaiverAnalysisDataList.FirstOrDefault(x => x.AccessDate == Convert.ToDateTime(date));
                if(findData == null)
                {
                    valueList.Add("0");
                }
                else
                {
                    var propertyValue = GetPropertyValue(dataType.GetDesc(), findData);
                    valueList.Add(propertyValue);
                }
            }
            return valueList;
        }

        private string GetPropertyValue(string propertyName, object obj)
        {
            try
            {
                Type ts = obj.GetType();
                var o = ts.GetProperty(propertyName).GetValue(obj, null);
                string value = Convert.ToString(o);
                if (string.IsNullOrEmpty(value)) return string.Empty;
                return value;
            }
            catch
            {
                return string.Empty;
            }
        }

        public async Task<BehaiverAnalysisData> GetBehaiverAnalysisTimeData(string appId, AnalysisDateRangeType dateRangeType, string index)
        {
            DateTime beginDate, endDate, preBeginDate, preEndDate;
            if (dateRangeType == AnalysisDateRangeType.SevenDay)//最近七天
            {
                beginDate = DateTime.Now.Date.AddDays(-8); //多减一天
                endDate = DateTime.Now.Date;//虽然昨天是最后一天，但是是<判断
                preBeginDate = beginDate.AddDays(-7);
                preEndDate = endDate.AddDays(-7);
            }
            else if (dateRangeType == AnalysisDateRangeType.OneMonth)
            {
                beginDate = DateTime.Now.Date.AddMonths(-1).AddDays(-1);//多减一天
                endDate = DateTime.Now.Date;
                preBeginDate = beginDate.AddMonths(-1);
                preEndDate = endDate.AddMonths(-1);
            }
            else
            {
                return null;
            }
            var dateList = CreateDateList(beginDate, endDate.AddDays(-1));//因为结束条件是“<”来判断，所以真实的EndDate要减一天
            var preTimeData = await behaiverAnalysisRep.GetBehaiverAnalysisData(appId, preBeginDate, preEndDate);
            var timeData = await behaiverAnalysisRep.GetBehaiverAnalysisData(appId, beginDate, endDate);
            var resultData = CreateTimeBehaiverAnalysisStaticsData(index, preTimeData, timeData, dateList);
            resultData.DateList = dateList;
            return resultData;
        }

        private BehaiverAnalysisData CreateTimeBehaiverAnalysisStaticsData(string index, IEnumerable<WxMiniAppBehaiverAnalysis> preBehaiverAnalysisDataList, IEnumerable<WxMiniAppBehaiverAnalysis> behaiverAnalysisDataList, List<string> dateList)
        {
            var staticsResult = new BehaiverAnalysisData();
            var preIndexData = new IndexData()
            {
                Index = index,
                IndexValues = GetIndexValues(index, preBehaiverAnalysisDataList, dateList)
            };
            staticsResult.IndexDataList.Add(preIndexData);

            var indexData = new IndexData()
            {
                Index = index,
                IndexValues = GetIndexValues(index, behaiverAnalysisDataList, dateList)
            };
            staticsResult.IndexDataList.Add(indexData);
            return staticsResult;
        }

        #region
        /// <summary>
        /// 拉取访问数据
        /// </summary>
        /// <returns></returns>
        public async Task PullVisitDistribution(string appId, DateTime beginDate, DateTime endDate,string token)
        {
            var visitDistributeData = await analysisRep.GetVisitDistributeData(appId, beginDate, endDate.AddDays(1));
            //拉取数据
            var wxMiniAppVisitDistribute = await GetDateVisitDistributionData(appId, beginDate, token);
            if ((wxMiniAppVisitDistribute.AccessSourceSessionCnt?.Count??0)<=0&& (wxMiniAppVisitDistribute.AccessDepthInfo ?.Count ?? 0) <= 0&& (wxMiniAppVisitDistribute.AccessDepthInfo?.Count ??0) <= 0) {

                throw new Exception("未获取到数据"+Newtonsoft.Json.JsonConvert.SerializeObject(wxMiniAppVisitDistribute));
            }
            if (visitDistributeData==null)
            {
                await analysisRep.InsertAsync(wxMiniAppVisitDistribute);
                throw new Exception("添加成功：" + Newtonsoft.Json.JsonConvert.SerializeObject(wxMiniAppVisitDistribute));
            }
            else 
            {
                wxMiniAppVisitDistribute.ID = visitDistributeData.FirstOrDefault().ID;
                wxMiniAppVisitDistribute=await analysisRep.UpdateVisitDistributeData(wxMiniAppVisitDistribute);
                throw new Exception("更新成功：" + Newtonsoft.Json.JsonConvert.SerializeObject(wxMiniAppVisitDistribute));
            }
        }

        public async Task<WxMiniAppVisitDistribute> GetDateVisitDistributionData(string appId, DateTime getDate, string accessToken)
        {
            //根据appid获取数据
            var distributionData = await GetDateVisitDistributionDataFromWeixin(appId, getDate, accessToken);
            //格式化数据
            var wxMiniAppVisitDistribute = CreateWxMiniAppVisitDistribute(distributionData, appId, getDate);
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
                if (distributionData?.list == null || distributionData.list.Count <= 0) 
                {
                    throw new Exception("数据不存在："+ distributionData.errmsg);
                }
                return distributionData;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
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
        #endregion
    }
}
