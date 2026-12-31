using Mc.Mall.Code;
using Mc.Mall.Entity;
using Mc.Mall.Repository;
using Mc.Mall.Service.ContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Service
{
    public class PromotionService
    {
        #region 仓储
        private static PromotionRepo promotionRepo
        {
            get { return MongoDB.Repository.RepositoryContainer.Resolve<PromotionRepo>(); }
        }

        private static PromotionSignRepo promotionSignRepo
        {
            get { return MongoDB.Repository.RepositoryContainer.Resolve<PromotionSignRepo>(); }
        }

        private static PromotionSignDailyStatRepo promotionSignDailyStatRepo
        {
            get { return MongoDB.Repository.RepositoryContainer.Resolve<PromotionSignDailyStatRepo>(); }
        }

        private static PromotionSignTotalStatRepo promotionSignTotalStatRepo
        {
            get { return MongoDB.Repository.RepositoryContainer.Resolve<PromotionSignTotalStatRepo>(); }
        }
        


        #endregion

        /// <summary>
        /// 获取用于核销的活动列表
        /// </summary>
        public static async Task<GetActivityList_ForConsumeResponse> GetActivityList_ForConsume(GetActivityList_ForConsumeRequest request)
        {
            var res = new GetActivityList_ForConsumeResponse();
            var entityList = await promotionRepo.GetList(Enum.PromotionUsedForType.Activity, mallID: request.MallID, status: Enum.Status.Normal, keyword: request.Keyword, forConsume: true, pageIndex: request.PageIndex, pageSize: request.PageSize);
            var modelList = ModelConvertJson.ConvertModel<List<Mc.Mall.Entity.Promotion>, List<Mc.Mall.Service.ContractModel.ActivitySmpInfo>>(entityList);
            res.Data = modelList;
            return res;
        }

        /// <summary>
        /// 活动入场核销
        /// </summary>
        public static async Task<ResponseModel> ConsumeActivity(ConsumeActivityRequest request)
        {
            var res = new ResponseModel();
            try {
                if (request.MallID <= 0)
                {
                    res.Message = "MallID参数有误";
                    return res;
                }
                if (request.UserID <= 0)
                {
                    res.Message = "UserID参数有误";
                    return res;
                }
                if (request.PromotionID <= 0)
                {
                    res.Message = "活动ID参数有误";
                    return res;
                }

                var entity = await promotionSignRepo.GetAsync(t => t.MallID == request.MallID && t.UID == request.UserID && t.PromotionID == request.PromotionID);
                if (entity == null)
                {
                    //无效入场券！用户未报名本活动！504
                    res.Code = (int)CodeEnum.ActivityNotsign;
                    res.Message = CodeEnum.ActivityNotsign.GetDesc();
                    return res;
                }
                else if (entity.IsConsumed == true)
                {
                    //该入场券已被核销！502
                    res.Code = (int)CodeEnum.ActivityConsumed;
                    if (entity.ConsumeTime != null)
                    {
                        res.Message = string.Format("该入场券已于{0}被核销！", entity.ConsumeTime.ToString("yyyy-MM-dd hh:mm:ss"));
                    }
                    else
                    {
                        res.Message = "该入场券已被核销！";
                    }
                    return res;
                }

                DateTime now = DateTime.Now;
                var promotion = await promotionRepo.GetAsync(t => t.ID == request.PromotionID && t.UsedForType == Enum.PromotionUsedForType.Activity && t.Status == Enum.Status.Normal);
                if (promotion == null)
                {
                    res.Message = "找不到活动，或者活动已禁用删除";
                    return res;
                }
                else if (promotion.EndTime < now)
                {
                    res.Message = "活动还没开始";
                    return res;
                }
                else if (promotion.StartTime > now)
                {
                    res.Message = "活动已经结束";
                    return res;
                }

                var flag = await promotionSignRepo.ConsumeActivity(request.MallID, request.PromotionID, request.UserID, request.OperatorID, request.Operator, DateTime.Now);
                //核销失败503
                if (flag == false)
                {
                    res.Code = (int)CodeEnum.ActivityConsumeFail;
                    res.Message = CodeEnum.ActivityConsumeFail.GetDesc();
                }
                else
                {
                    //核销统计
                    await DayStat(request.MallID, 0, request.PromotionID, request.UserID, Util.GetDaysNumber(), true);
                    await TotalStat(request.MallID, 0, request.PromotionID, request.UserID, true);
                }
            }
            catch(Exception ex)
            {
                res.Code = -1;
                res.Message = "异常" + ex.Message;
            }
            return res;
        }

        /// <summary>
        /// 每日统计
        /// </summary>
        private static async Task DayStat(long mallID, long shopID, long activityID, long userID, long createTimeCount, bool isConsume)
        {
            #region 每日统计
            //商场+活动+用户111 今天
            await promotionSignDailyStatRepo.Statistics("111", mallID, shopID, activityID, userID, createTimeCount, isConsume);

            //商场100 今天
            await promotionSignDailyStatRepo.Statistics("100", mallID, shopID, 0, 0, createTimeCount, isConsume);

            //商场+活动110 今天
            await promotionSignDailyStatRepo.Statistics("110", mallID, shopID, activityID, 0, createTimeCount, isConsume);

            //商场+用户101 今天
            await promotionSignDailyStatRepo.Statistics("101", mallID, shopID, 0, userID, createTimeCount, isConsume);

            //用户001 今天
            await promotionSignDailyStatRepo.Statistics("001", 0, 0, 0, userID, createTimeCount, isConsume);
            #endregion
        }

        /// <summary>
        /// 总数统计
        /// </summary>
        private static async Task TotalStat(long mallID, long shopID, long activityID, long userID, bool isConsume)
        {
            #region 总数统计
            //商场+活动+用户111 今天
            await promotionSignTotalStatRepo.Statistics("111", mallID, shopID, activityID, userID, isConsume);

            //商场100 今天
            await promotionSignTotalStatRepo.Statistics("100", mallID, shopID, 0, 0, isConsume);

            //商场+活动110 今天
            await promotionSignTotalStatRepo.Statistics("110", mallID, shopID, activityID, 0, isConsume);

            //商场+用户101 今天
            await promotionSignTotalStatRepo.Statistics("101", mallID, shopID, 0, userID, isConsume);

            //用户001 今天
            await promotionSignTotalStatRepo.Statistics("001", 0, 0, 0, userID, isConsume);
            #endregion

        }

        /// <summary>
        /// 活动报名
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ResponseModel<bool>> SignUp(PromotionSignRequest request)
        {
            var res = new ResponseModel<bool>();
            #region 报名
            try
            {
                if (request.MallID <= 0 || request.PromotionID <= 0 || request.UID <= 0)
                {
                    res.Code = CodeEnum.ParamsError.GetValue();
                    res.Message = CodeEnum.ParamsError.GetDesc();
                    return res;
                }

                //查询是否存在优惠、活动
                var promtionModel = await promotionRepo.GetAsync(t => t.UsedForType== Enum.PromotionUsedForType.Activity && t.ID == request.PromotionID && t.Status == Enum.Status.Normal);
                if (promtionModel == null)
                {
                    res.Code = CodeEnum.ParamsError.GetValue();
                    res.Message = CodeEnum.ParamsError.GetDesc();
                    return res;
                }
                //是否有等级限制
                if (promtionModel.IsNeedCardType)
                {
                    if (!promtionModel.MallCardTypeIDList.Contains(request.CardTypeID))
                    {
                        res.Code = CodeEnum.ParamsError.GetValue();
                        res.Message = "对不起，您的会员卡等级不符合报名条件";
                        return res;
                    }
                }

                var promotionSign = await promotionSignRepo.GetAsync(x=>x.MallID==request.MallID&&x.PromotionID==request.PromotionID&&x.UID==request.UID);
                if (promotionSign != null)
                {
                    res.Code = CodeEnum.ActivityIsSign.GetValue();
                    res.Message = CodeEnum.ActivityIsSign.GetDesc();
                    return res;
                }

                //是否有人数限制
                if (promtionModel.TotalCountLimit.HasValue)
                {
                    var promotion = await promotionRepo.FindOneAndUpdateAsync(x => x.ID== promtionModel.ID && x.TotalSignCount < promtionModel.TotalCountLimit.Value, PromotionRepo.Update.Inc(s=>s.TotalSignCount,1));
                    if (promotion == null)
                    {
                        res.Code = CodeEnum.ParamsError.GetValue();
                        res.Message = "对不起，报名人数已达到上限";
                        return res;
                    }
                }

                //实体转换
                var insertEntity = GetData(request);
                await promotionSignRepo.InsertAsync(insertEntity);
                res.Data = true;

            }
            catch (Exception ex)
            {
                res.Code = -1;
                res.Message = "异常" + ex.Message;
            }
            #endregion

            #region 报名统计
            try
            {
                await DayStat(request.MallID, 0, request.PromotionID, request.UID, Util.GetDaysNumber(), false);
                await TotalStat(request.MallID, 0, request.PromotionID, request.UID, false);
            }
            catch { }
            #endregion

            return res;
        }

        //public static async Task<bool> UpdatePromotionData()
        //{
        //    await promotionRepo.UpdateManyAsync(x=>x.ID>=0,PromotionRepo.Update.Set("TotalSignCount", 0));
            
        //    var promotion =await promotionRepo.GetListAsync(x => x.UsedForType == Enum.PromotionUsedForType.Activity&& x.TotalCountLimit > 0);
            
        //    foreach (var item in promotion)
        //    {
        //        var promotionSignList = await promotionSignRepo.GetListAsync(x=>x.PromotionID==item.ID&&x.MallID==item.MallID);
        //        if (promotionSignList != null && promotionSignList.Count > 0)
        //        {
        //            await promotionRepo.FindOneAndUpdateAsync(x => x.ID == item.ID, PromotionRepo.Update.Set("TotalSignCount", promotionSignList.Count));
        //        }
        //    }
        //    return true;
        //}

        /// <summary>
        /// 实体转换
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        private static PromotionSign GetData(PromotionSignRequest entity)
        {
            return new PromotionSign()
            {
                CardNo = entity.CardNo,
                MallID = entity.MallID,
                Mobile = entity.Mobile,
                PromotionID = entity.PromotionID,
                PromotionName = entity.PromotionName,
                UID = entity.UID,
                SignTime = DateTime.Now
            };
        }


    }
}
