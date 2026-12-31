using Mallcoo.LiteApp.Business;
using Mallcoo.LiteApp.Business.Ioc;
using Mallcoo.LiteApp.Entity;
using Mallcoo.LiteApp.Job.Enum;
using Mallcoo.LiteApp.Job.Repository;
using Microsoft.Extensions.DependencyInjection;

namespace Mallcoo.LiteApp.Job.Service
{
    [DependencyIoc(typeof(WxMiniAppVisitDistributeSumService))]
    public class WxMiniAppVisitDistributeSumService
    {
        private WxMiniAppVisitDistributeSumRepository wxSumRep = GlobalAppContext.ServiceProvider.GetRequiredService<WxMiniAppVisitDistributeSumRepository>();

        public async Task<bool> IsGetData(DateTime date)
        {
            var dataList = await wxSumRep.GetListByDate(date);
            return dataList != null && dataList.Count > 0;
        }

        public async Task InsertAsync(WxMiniAppVisitDistributeSum entity)
        {
            await wxSumRep.InsertAsync(entity);
        }

        public void AddDataToSum(List<WxMiniAppVisitDistribute> distributionDataList, WxMiniAppVisitDistributeSum sumData)
        {
            Func<List<DistributeDataItem>, int, DistributeDataItem> querySumExistDataFunc = (sumDataList, key) =>
            {
                var existDataItem =
                    sumDataList.FirstOrDefault(x => x.Key == key);
                return existDataItem;
            };

            Action<List<DistributeDataItem>, DistributeDataItem> addOneNewDataToSum = (sumDataList, dataItemValue) =>
            {
                sumDataList.Add(new DistributeDataItem()
                {
                    Key = dataItemValue.Key,
                    Value = dataItemValue.Value
                });
            };

            Action<List<DistributeDataItem>, DistributionType> addDataToSumAction = (dataItemList, distributionType) =>
            {
                foreach (var dataItemValue in dataItemList)
                {
                    //先从合计对象数据集合中查找是否有对应key的数据
                    DistributeDataItem existDataItem = null;
                    switch (distributionType)
                    {
                        case DistributionType.Source:
                            existDataItem = querySumExistDataFunc(sumData.AccessSourceSessionCnt, dataItemValue.Key);
                            break;
                        case DistributionType.StayTime:
                            existDataItem = querySumExistDataFunc(sumData.AccessStaytimeInfo, dataItemValue.Key);
                            break;
                        case DistributionType.Depth:
                            existDataItem = querySumExistDataFunc(sumData.AccessDepthInfo, dataItemValue.Key);
                            break;
                    }
                    //没有对应key的数据，就添加一个全新对象
                    if (existDataItem == null)
                    {
                        switch (distributionType)
                        {
                            case DistributionType.Source:
                                addOneNewDataToSum(sumData.AccessSourceSessionCnt, dataItemValue);
                                break;
                            case DistributionType.StayTime:
                                addOneNewDataToSum(sumData.AccessStaytimeInfo, dataItemValue);
                                break;
                            case DistributionType.Depth:
                                addOneNewDataToSum(sumData.AccessDepthInfo, dataItemValue);
                                break;
                        }
                    }
                    else
                    {
                        //有就直接添加数据进行更新
                        existDataItem.Value += dataItemValue.Value;
                    }
                }
            };

            Func<List<DistributeDataItem>, bool> dataIsEmptyFunc = dataItemList => dataItemList == null || dataItemList.Count <= 0;

            foreach (var distributionData in distributionDataList)
            {
                //分别对三部分数据进行添加到总计对象中
                //要添加的总计的数据不为空，才进行添加
                //1、来源数据
                if (!dataIsEmptyFunc(distributionData.AccessSourceSessionCnt))
                {
                    addDataToSumAction(distributionData.AccessSourceSessionCnt, DistributionType.Source);
                }

                //2、访问时长数据
                if (!dataIsEmptyFunc(distributionData.AccessStaytimeInfo))
                {
                    addDataToSumAction(distributionData.AccessStaytimeInfo, DistributionType.StayTime);
                }

                //3、访问深度数据
                if (!dataIsEmptyFunc(distributionData.AccessDepthInfo))
                {
                    addDataToSumAction(distributionData.AccessDepthInfo, DistributionType.Depth);
                }

            }
        }
    }
}
