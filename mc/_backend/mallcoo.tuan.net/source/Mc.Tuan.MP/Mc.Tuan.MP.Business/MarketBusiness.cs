using Mc.Tuan.MP.Repository;
using Mc.Tuan.Util;
using Microsoft.Extensions.DependencyInjection;

namespace Mc.Tuan.MP.Business
{
    public class MarketBusiness
    {
        /// <summary>
        /// 订单
        /// </summary>
        private static MarketOrderRecordRepository MarketOrderRep
        {
            get { return GlobalAppContext.ServiceProvider.GetRequiredService<MarketOrderRecordRepository>(); }
        }

        /// <summary>
        /// 订单
        /// </summary>
        private static OrderRepository TuanOrderRep
        {
            get { return GlobalAppContext.ServiceProvider.GetRequiredService<OrderRepository>(); }
        }


        private static OrderExtendRepository OrderExtendRep => GlobalAppContext.ServiceProvider.GetRequiredService<OrderExtendRepository>();


        static Log _log = new Log("MarketBusiness");

        //每次取数据限制条件
        static int QueryLimit = 100;

        /// <summary>
        /// 根据TuanId获取云闪付异常订单
        /// </summary>
        /// <param name="tuanId"></param>
        /// <returns></returns>
        public static async Task<string> SetTuanOrderActivityInfo()
        {

            int pageIndex = 0;
            int listCount = 0;
            //总共执行条数
            int totalUpdateCount = 0;
            //总共查询条数
            int totalQueryCount = 0;

            try
            {
                //初始化
                pageIndex = 1;
                do
                {
                    var list = await MarketOrderRep.GetList(pageIndex, QueryLimit);

                    if (list.Any())
                    {
                        listCount = list.Count;

                        totalQueryCount += listCount;


                        if (listCount > 0)
                        {
                            var orderIds = list.Select(p => p.OrderNo).ToList();
                            var orderExtendList=await  OrderExtendRep.GetByIds(orderIds);

                            var orderList= await TuanOrderRep.GetByIds(orderIds);

                            foreach (var marketOrder in list)
                            {

                                if (string.IsNullOrEmpty(marketOrder.OrderNo))
                                {
                                    var orderExtend = orderExtendList.Where(x => x.ID == marketOrder.OrderNo && x.ActivityRuleIds!=null && x.ActivityRuleIds.Count>0).FirstOrDefault();

                                    var tuanOrder = orderList.Where(x => x.ID == marketOrder.OrderNo).FirstOrDefault();

                                    if (tuanOrder!=null && orderExtend != null)
                                    {
                                        string activityInfo = "";
                                        foreach (var applyActivityId in orderExtend.ActivityRuleIds)
                                        {
                                            activityInfo += $"#{applyActivityId}#,";
                                        }
                                        //去掉最后一个,
                                        if (activityInfo.Length > 0)
                                        {
                                            activityInfo = activityInfo.Substring(0, activityInfo.Length - 1);
                                        }

                                        tuanOrder.ActivityInfo = activityInfo;


                                        if (TuanOrderRep.Update(tuanOrder))
                                        {
                                            totalUpdateCount++;
                                        }
                                    }
                                }
                            }
                        }
                    }
                    else
                    {
                        listCount = 0;
                    }
                    pageIndex++;

                } while (listCount == QueryLimit);
                _log.Info("获取商户任务结束:" + DateTime.Now.ToString() + "，总共更新" + totalUpdateCount + "次");
            }
            catch (Exception ex)
            {
                _log.Error("获取商户任务异常:" + ex.Message);
                _log.Error(ex);
            }
            return $"执行成功{totalUpdateCount}条，查询总数据{totalQueryCount}条";
        }

    }
}
