using Mc.Mall.ClientApp.Repository;
using Mc.Mall.ClientApp.Service.CacheUtil;
using Mc.Mall.ClientApp.Service.ContractModel;
using Mc.Mall.Entity;
using Mc.Mall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Promotion = Mc.Mall.ClientApp.ActivityEntity.Promotion;

namespace Mc.Mall.ClientApp.Service
{
    /// <summary>
    /// 优惠接口
    /// </summary>
    public class PromotionSecondService
    {
        #region 仓储与构造
        /// <summary>
        /// 活动、优惠
        /// </summary>
        private readonly PromotionRepo promotionRepo;
        public PromotionSecondService(PromotionRepo promotionRepo)
        {
            this.promotionRepo = promotionRepo;
        }
        #endregion

        #region 查询优惠日历
        /// <summary>
        /// 查询日历数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetPromotionResponse> GetPromotionCalendar(GetPromotionCalendarRequest request)
        {
            var result = DeclareParam(request);
            if(result.Code != 1)
            {
                return result;
            }
            if (request.IsUseParamDate == 0)
            {
                request.StartTime = DateTime.Now.AddDays(1 - DateTime.Now.Day).Date.AddMonths(-1);
                request.EndTime = DateTime.Now.AddDays(1 - DateTime.Now.Day).Date.AddMonths(2).AddSeconds(-1);
            }
            result = await HuiLocalCache<GetPromotionResponse>.Instance().GetCache($"{request.MallID}_{request.IsUseParamDate}_{request.StartTime.ToString("yyyy-MM-dd HH:mm:ss")}_{request.EndTime.ToString("yyyy-MM-dd HH:mm:ss")}_getpromotioncalendardata", async () =>
            {
                return await GetPromotionCalendarData(request);
            }, seconds: 180);

            return result;
        }
        #endregion

        #region 私有

        #region 获取返回数据
        private async Task<GetPromotionResponse> GetPromotionCalendarData(GetPromotionCalendarRequest request)
        {
            var result = new GetPromotionResponse();
            result.Data = new GetPromotionModel();
            var effectivePrmotionList = await GetPromotions(request: request); //3分钟本地缓存
            if (effectivePrmotionList == null || effectivePrmotionList.Count < 1)
            {
                result.Code = 2;
                result.Message = "未找到有效的优惠数据";
                return result;
            }
            var itemList = SplicingPromotion(plist: effectivePrmotionList, startTime: request.StartTime, endTime: request.EndTime);
            result.Data.Items = itemList.OrderBy(x => x.TimeLong).ToList();
            return result;
        }
        #endregion

        #region 参数判断
        private GetPromotionResponse DeclareParam(GetPromotionCalendarRequest request)
        {
            var result = new GetPromotionResponse();
            if(request == null)
            {
                result.Code = 0;
                result.Message = "入参不能为空";
                return result;
            }
            if (request.MallID < 1)
            {
                result.Code = 0;
                result.Message = "商场ID必传";
                return result;
            }
            if (request.IsUseParamDate == 0)
            {
                request.StartTime = DateTime.Now.AddDays(1 - DateTime.Now.Day).Date.AddMonths(-1);

                request.EndTime = DateTime.Now.AddDays(1 - DateTime.Now.Day).Date.AddMonths(2).AddSeconds(-1);
            }
            if (request.EndTime.Day - request.StartTime.Day > 153)
            {
                result.Code = 0;
                result.Message = "查询日期区间不能大于5个月";
                return result;
            }

            if (request.StartTime > request.EndTime)
            {
                result.Code = 0;
                result.Message = "有效时间不正确";
                return result;
            }
            return result;
        }
        #endregion

        #region 查询优惠数据
        private async Task<List<Mc.Mall.ClientApp.ActivityEntity.Promotion>> GetPromotions(GetPromotionCalendarRequest request)
        {
            return await HuiLocalCache<List<Mc.Mall.ClientApp.ActivityEntity.Promotion>>.Instance().GetCache($"{request.MallID}_{request.StartTime.ToString("yyyy-MM-dd HH:mm:ss")}_{request.EndTime.ToString("yyyy-MM-dd HH:mm:ss")}_getlistbycondition", async () =>
            {
               return await promotionRepo.GetListByCondition(mallId:request.MallID,startTime:request.StartTime,endTime:request.EndTime);
            }, seconds: 180);
        }
        #endregion

        #region 拼接优惠返回数据
        private List<GetPromotionItem> SplicingPromotion(List<Mc.Mall.ClientApp.ActivityEntity.Promotion> plist, DateTime startTime, DateTime endTime)
        {
            var effectiveList = InitEffectiveDate(startTime: startTime, endTime: endTime);
            foreach (var item in plist)
            {
                for (; item.StartTime <= item.EndTime; item.StartTime.AddDays(1))
                {
                    var timeLong = Mc.Util.TimeHelper.GetAppointDaysNumber(item.StartTime);
                    var findEn = effectiveList.Find(x => x.TimeLong == timeLong && x.IsHasPromotion == false);
                    if (findEn != null)
                    {
                        effectiveList.Remove(findEn);
                        findEn.IsHasPromotion = true;
                        effectiveList.Add(findEn);
                    }
                    item.StartTime = item.StartTime.AddDays(1);
                }
            }
            return effectiveList;
        }
        #endregion

        #region 初始化有效日期背景数据
        private List<GetPromotionItem> InitEffectiveDate(DateTime startTime, DateTime endTime)
        {
            var dateList = new List<GetPromotionItem>();

            for (; startTime <= endTime; startTime.AddDays(1))
            {
                dateList.Add(new GetPromotionItem()
                {
                    TimeLong = Mc.Util.TimeHelper.GetAppointDaysNumber(startTime),
                    ShowDate = startTime,
                    IsHasPromotion = false,
                    IsReceive = false
                });
                startTime = startTime.AddDays(1);
            }
            return dateList;
        }
        #endregion

        #endregion

    }
}
