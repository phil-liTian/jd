using ShoppingMall.ClientApp.Business;
using ShoppingMall.ClientApp.Code;
using ShoppingMall.ClientApp.ServiceModel;
using ShoppingMall.ClientApp.ServiceModel.Distribution;
using System;
using System.Linq;

namespace ShoppingMall.ClientApp.Service
{
    /// <summary>
    /// 分销服务
    /// </summary>
    public class DistributionService
    {
        #region 分销活动列表，分销活动商品列表

        /// <summary>
        /// 分销活动列表
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="perSize">每个活动最多获取的内容数量</param>
        /// <param name="pi"></param>
        /// <param name="ps"></param>
        /// <returns></returns>
        public ResponseModel<DisActivityListResponse> GetList(long mid, int perSize = 6, int pi = 1, int ps = 10)
        {
            var res = new ResponseModel<DisActivityListResponse>() { Data = new DisActivityListResponse() };

            var data = DistributionBusiness.GetInstance.GetList(mid, perSize, pi, ps);

            res.Data.DAList = data;

            return res;
        }

        /// <summary>
        /// 分销活动商品列表
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="id"></param>
        /// <param name="pi"></param>
        /// <param name="ps"></param>
        /// <returns></returns>
        public ResponseModel<DisActivityResponse> GetDAByID(long mid, long id, int pi = 1, int ps = 10)
        {
            var res = new ResponseModel<DisActivityResponse>() { Data = new DisActivityResponse() };

            var data = DistributionBusiness.GetInstance.GetDAByID(mid, id, pi, ps);

            res.Data.DA = data;

            return res;
        }

        #endregion

        #region 分销生成海报前校验和分销号获取

        /// <summary>
        /// 开始分享商品的分享
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        public ResponseModel<StartDisShareResponse> StartDisShare(long mid, long uid)
        {
            var res = new ResponseModel<StartDisShareResponse>() { Data = new StartDisShareResponse() };

            try
            {
                res.Data = DistributionBusiness.GetInstance.StartDisShare(mid, uid);
            }
            catch (System.Exception ex)
            {
                res.Code = Code.CodeEnum.Error;
                res.Message = ex.Message.ToString();
                return res;
            }

            return res;
        }

        #endregion

        #region 个人中心 - 推广

        /// <summary>
        /// 个人中心 - 推广
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        public ResponseModel<DisSummaryResponse> Summary(long mid, long uid)
        {
            var res = new ResponseModel<DisSummaryResponse>() { Data = new DisSummaryResponse() };

            try
            {
                var distributer = DistributionBusiness.GetInstance.GetOneByUID(mid, uid);

                if (distributer == null || string.IsNullOrEmpty(distributer.DistributerNo))
                {
                    //res.Code = Code.CodeEnum.Error;
                    //res.Message = "该用户未成为该商场的分销员";
                    return res;
                }

                #region 统计数据  [TODO:是否要与mpapi中提供给猫管家用的summary接口统一]
                //当月
                DateTime now = DateTime.Now;
                var sMTime = new DateTime(now.Year, now.Month, 1);//2020-08-01 00:00:00
                var eMTime = sMTime.AddMonths(1).AddSeconds(-1); //2020-08-30 23:59:59

                //当日
                var sDTime = new DateTime(now.Year, now.Month, now.Day);//2020-08-01 00:00:00
                var eDTime = sDTime.AddDays(1).AddSeconds(-1); //2020-08-30 23:59:59

                var disMonthTradeList = DistributionBusiness.GetInstance.GetDisTradeForSummary(distributer.DistributerNo, sMTime, eMTime);
                var disDayTradeList = disMonthTradeList.Where(x => x.CreateTime >= sDTime && x.CreateTime <= eDTime);
                //实际收入：维权期后解冻后的佣金总和，而不是实际用户提现的佣金总和
                res.Data.RealIncome = distributer.RealIncome;
                //待结算收入：维权期内有效的佣金总和 （剔除掉退款部分佣金）
                res.Data.UnSettledIncome = distributer.UnSettledIncome;
                //本月分销订单数：本月参与分销的订单，而不是订单明细(触发佣金总额(单人和活动)限制的数据需要保留统计) 
                res.Data.MonthDisOrders = disMonthTradeList.Select(x => x.DOrderNo).Distinct().Count();
                //今日分销收益：今日支付成功的分销订单明细的总佣金收益 1. 剔除掉退款部分佣金 2. 剔除掉触发佣金总额(单人和活动)限制的
                res.Data.TodayIncome = disDayTradeList.Sum(x => x.SubDisAmount);
                //今日分销订单数：今日参与分销的订单，而不是订单明细
                res.Data.TodayDisOrders = disDayTradeList.Select(x => x.DOrderNo).Distinct().Count();
                //今日分销客户：今日参与分销的订单明细对应的下单用户，当日内去重，与历史数据不去重
                res.Data.TodayCusmter = disDayTradeList.Select(x => x.UID).Distinct().Count();

                #endregion

            }
            catch (System.Exception ex)
            {
                res.Code = Code.CodeEnum.Error;
                res.Message = ex.Message.ToString();
                return res;
            }

            return res;
        }

        #endregion

        #region 分销订单明细

        /// <summary>
        /// 获取周期内的分销订单明细数据
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="uid"></param>
        /// <param name="year"></param>
        /// <param name="month"></param>
        /// <param name="day"></param>
        /// <param name="pi"></param>
        /// <param name="ps"></param>
        /// <returns></returns>
        public ResponseModel<DisOrderDetailListResponse> DOrderDetailList(long mid, long uid, int year, int month = 0, int day = 0, int pi = 1, int ps = 10)
        {
            var res = new ResponseModel<DisOrderDetailListResponse>() { Data = new DisOrderDetailListResponse() };

            try
            {
                var getData = DistributionBusiness.GetInstance.GetPeriodDisOrderDetail(mid, uid, year, month, day, pi, ps);
                if (getData.Code != CodeEnum.Success)
                {
                    res.Code = Code.CodeEnum.Error;
                    res.Message = getData.Message.ToString();
                    return res;
                }
                res.Data = getData.Data;

            }
            catch (System.Exception ex)
            {
                res.Code = Code.CodeEnum.Error;
                res.Message = ex.Message.ToString();
                return res;
            }

            return res;
        }

        #endregion
    }
}
