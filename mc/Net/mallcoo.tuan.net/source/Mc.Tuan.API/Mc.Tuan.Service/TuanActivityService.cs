using Mc.Mall.Code;
using Mc.Market.Client.Contract;
using Mc.Tuan.API.ContractModel;
using Mc.Tuan.Code;
using Mc.Tuan.Config;
using Mc.Tuan.Entity;
using Mc.Tuan.Enum;
using Mc.Tuan.Repository;
using Mc.Tuan.Repository.Abstract;
using Mc.Tuan.TaskLib;
using Mc.Tuan.Util;
using Mc.Tuan.Util.Cache;
using Microsoft.Extensions.DependencyInjection;
using System.Collections;

namespace Mc.Tuan.Service
{
    [DependencyIoc(typeof(ITuanActivityService))]
    public class TuanActivityService : ITuanActivityService
    {
        ITuanActivityRepository _tuanActivityRep = null;
        ITuanActivityRuleRepository _tuanActivityRuleRep = null;
        ITuanBuyChanceRecordRepository _tuanBuyChanceRep = null;
        ITuanBuyChanceOrderRepository _tuanBuyChanceOrderRep = null;
        ICategoryRepository _categoryRepository = null;
        ITuanRepository _tuanRepository = null;
        IOrderExtendRepository orderExtendRepository = null;

        TaskCenter _taskCenter = null;

        Log _log = null;

        private IDistributedCache distributedCache = null;
        //查询最大限制
        readonly int QueryMaximumLimit = 50;

        readonly string GoodsListUrl = ConfigContainer.TuanGoodsList_Url;
        readonly string GoodsDetailUrl = ConfigContainer.TuanGoodsDetail_Url;



        public TuanActivityService()
        {
            _log = new Log("TuanActivityService");
            _tuanActivityRep = GlobalAppContext.ServiceProvider.GetRequiredService<ITuanActivityRepository>();
            _tuanBuyChanceRep = GlobalAppContext.ServiceProvider.GetRequiredService<ITuanBuyChanceRecordRepository>();
            _taskCenter = GlobalAppContext.ServiceProvider.GetRequiredService<TaskCenter>();
            _tuanBuyChanceOrderRep = GlobalAppContext.ServiceProvider.GetRequiredService<ITuanBuyChanceOrderRepository>();
            _taskCenter.OnTaskRun(TaskConstant.AddUserExtraBuyChanceTaskKey, OnAddTuanUserBuyChanceTask);
            distributedCache = GlobalAppContext.ServiceProvider.GetRequiredService<IDistributedCache>();
            _tuanRepository = GlobalAppContext.ServiceProvider.GetRequiredService<ITuanRepository>();
            _categoryRepository = GlobalAppContext.ServiceProvider.GetRequiredService<ICategoryRepository>();
            _tuanActivityRuleRep = GlobalAppContext.ServiceProvider.GetRequiredService<ITuanActivityRuleRepository>();
            _taskCenter.OnTaskRun(TaskConstant.RollbackActivityOrderTaskKey, OnRollbackActivityOrderTask);
            orderExtendRepository = GlobalAppContext.ServiceProvider.GetRequiredService<IOrderExtendRepository>();
        }

        /// <summary>
        /// 获取商品限购机会活动列表
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<GetGoodsLimitActivityListResult> GetGoodsLimitChanceActivityList(GetGoodsLimitActivityListRequest param)
        {
            var res = new GetGoodsLimitActivityListResult();
            res.Code = APIResponseCode.Success.GetValue();
            res.Message = APIResponseCode.Success.GetDesc();
            res.Data = new GoodsLimitActivityListResultModel();
            res.Data.ActivityList = new List<GoodsLimitActivityResultModel>();

            //进行机会查询
            var ActivityResponse = await Mc.Market.Client.McMarketServiceClient.GetInstance.GetGoodsLimitChanceActivityList(new Market.Client.Contract.Request.GetQuotaChanceInfoListRequest()
            {
                MallID = param.MallID,
                Name = param.Name,
                paging = param.paging,
                pageIndex = param.pageIndex,
                pageSize = param.pageSize,
            });

            if (ActivityResponse.Code != 1 || ActivityResponse.Data == null)
            {
                throw new McTuanException(APIResponseCode.MarketingServiceError, ActivityResponse.Message);
            }

            var dict = ActivityResponse.Data?.activityList;
            res.Data.Count = ActivityResponse.Data.totalSize;
            if (dict != null)
            {
                var activiyList = dict.Where(p => p.type == (int)TuanActivityType.GlobalLimitBuy).ToList();
                if (activiyList != null && dict.Count > 0)
                {
                    dict.ForEach(x =>
                    {
                        GoodsLimitActivityResultModel tDto = new GoodsLimitActivityResultModel();
                        tDto.ID = x.id;
                        tDto.Name = x.name;
                        tDto.TagName = x.tagName;
                        tDto.CreateTime = Convert.ToDateTime(x.createTime);
                        tDto.Type = (TuanActivityType)x.type;
                        tDto.MallId = x.mallId;
                        tDto.GoodsNumber = x.goodsNumber;
                        res.Data.ActivityList.Add(tDto);
                    });
                }
            }
            return res;
        }

        /// <summary>
        /// 增加用户额外购买机会
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<ResponseModel> AddUserExtraBuyChance(AddUserBuyChanceRequest param)
        {
            var res = new ResponseModel();
            res.Code = APIResponseCode.Success.GetValue();
            res.Message = APIResponseCode.Success.GetDesc();
            try
            {
                if (param == null || param.MallID <= 0 || string.IsNullOrEmpty(param.BusinessOrderId) || param.UserId <= 0 || param.ActivityId <= 0 || param.Count <= 0 || param.BusinessType == Enum.BuyChanceBusinessType.None || string.IsNullOrEmpty(param.BusinessCode))
                {
                    res.Code = APIResponseCode.ParamsError.GetValue();
                    res.Message = APIResponseCode.ParamsError.GetDesc();
                    return res;
                }
                string resourceId = string.Empty;
                resourceId = string.Format("UserExtraBuyChance{0}_{1}", param.MallID, param.UserId);
                int expire = 1000;//锁过期时间
                using (var lockResult = distributedCache.DistributedLock(resourceId, expire))
                {
                    if (!lockResult.GetLockResult())
                    {
                        res.Code = APIResponseCode.ResourceBusy.GetValue();
                        res.Message = APIResponseCode.ResourceBusy.GetDesc();
                        return res;
                    }

                    //插入异步任务
                    Hashtable context = new Hashtable();
                    context.Add("MallID", param.MallID);
                    context.Add("UserId", param.UserId);
                    context.Add("ActivityId", param.ActivityId);
                    context.Add("Count", param.Count);
                    context.Add("BusinessOrderId", param.BusinessOrderId);
                    context.Add("BusinessType", param.BusinessType.ToString());
                    context.Add("BusinessCode", param.BusinessCode.ToString());
                    await _taskCenter.CreateTaskAsync(new TaskInfo
                    {
                        Key = TaskConstant.AddUserExtraBuyChanceTaskKey,
                        Id = param.BusinessOrderId,
                        Context = context
                    });
                    return res;
                }
            }
            catch (Exception ex)
            {
                res.Code = APIResponseCode.Error.GetValue();
                res.Message = "未知异常:" + ex.Message;
                return res;
            }
        }

        /// <summary>
        /// 执行增加营销活动用户机会任务
        /// </summary>
        /// <param name="message"></param>
        /// <returns></returns>
        bool OnAddTuanUserBuyChanceTask(TaskRunInfo message)
        {
            string orderId = message.InfoId;
            long activityId = long.Parse(message.Context["ActivityId"].ToString());
            long userId = long.Parse(message.Context["UserId"].ToString());
            long mallId = long.Parse(message.Context["MallID"].ToString());
            int buyChanceCount = int.Parse(message.Context["Count"].ToString());

            var businessTypeItem = message.Context["BusinessType"];
            var businessCode = message.Context["BusinessCode"].ToString();

            BuyChanceBusinessType businessType = (BuyChanceBusinessType)System.Enum.Parse(typeof(BuyChanceBusinessType), businessTypeItem.ToString());

            if (message.IsExpire())
            {
                _log.Error("TuanActivityService新增团购购买机会过期, mallId:{0}, userId:{1}, count:{2}, orderId:{3},activityId:{4}", mallId, userId, buyChanceCount, orderId, activityId);
                return true;
            }

            if (mallId <= 0 || activityId <= 0 || userId <= 0 || buyChanceCount <= 0 || string.IsNullOrEmpty(orderId))
            {
                return true;
            }

            string resourceId = string.Empty;
            resourceId = string.Format("UserExtraBuyChance{0}_{1}", mallId, userId);
            int expire = 100;//锁过期时间
            using (var lockResult = distributedCache.DistributedLock(resourceId, expire))
            {
                if (!lockResult.GetLockResult())
                {
                    return false;
                }
                try
                {
                    //增加机会
                    var addBuyChanceResponse = Mc.Market.Client.McMarketServiceClient.GetInstance.AddUserExtraBuyChance(new Market.Client.Contract.Request.AddQuotaChanceRequest()
                    {
                        UserId = userId,
                        MallID = mallId,
                        ActivityId = activityId,
                        BusinessType = (int)businessType,
                        BusinessOrderId = orderId,
                        Count = buyChanceCount,
                        BusinessCode = businessCode
                    });
                    //1是增加成功，3是重复添加
                    if (addBuyChanceResponse.Code == 1 || addBuyChanceResponse.Code == 3)
                    {
                        return true;
                    }
                    else
                    {
                        _log.Error("TuanActivityService，添加营销活动购买机会异常：mallId:{0}, userId:{1}, count:{2}, orderId:{3},activityId:{4},{5}", mallId, userId, buyChanceCount, orderId, activityId, addBuyChanceResponse.Message);
                        return false;
                    }
                }
                catch (Exception ex)
                {
                    _log.Error("TuanActivityService，添加营销活动购买机会异常：mallId:{0}, userId:{1}, count:{2}, orderId:{3},activityId:{4},{5}", mallId, userId, buyChanceCount, orderId, activityId, ex.Message);
                    return false;
                }
            }
        }
        /// <summary>
        /// 插入营销活动记录
        /// </summary>
        /// <param name="buyChanceRecord"></param>
        /// <returns></returns>
        private bool AddTuanBuyChance(TuanBuyChanceRecord buyChanceRecord, int count)
        {
            try
            {
                return _tuanBuyChanceRep.UpdateBuyChanceRecordSync(buyChanceRecord, count);
            }
            catch (Exception ex)
            {
                _log.Error(ex);
                return false;
            }
        }

        /// <summary>
        /// 根据Ids获取商品限购机会活动列表
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<TuanActivityListResult> GetTuanActivityListByIds(GetActivityListByIdsRequest param)
        {
            TuanActivityListResult result = new TuanActivityListResult()
            {
                Code = (int)APIResponseCode.Success,
                Data = new List<TuanActivityDetailResultl>(),
                Message = APIResponseCode.Success.GetDesc()
            };
            //判断参数是否正确
            if (param == null || param.ActivityIDs == null || param.ActivityIDs.Count == 0 || param.MallId <= 0)
            {
                result.Code = (int)APIResponseCode.ParamsError;
                result.Message = APIResponseCode.ParamsError.GetDesc();
                return result;
            }
            //最多传入50个
            if (param.ActivityIDs.Count > QueryMaximumLimit)
            {
                result.Code = APIResponseCode.QueryNOReachedMaximum.GetValue();
                result.Message = APIResponseCode.QueryNOReachedMaximum.GetDesc();
                return result;
            }
            //获取营销活动列表
            var activitylist = await _tuanActivityRep.DoGetActivityListByIDs(param.ActivityIDs, param.MallId);
            if (activitylist == null && activitylist.Count <= 0)
            {
                return result;
            }
            //C端商品列表地址
            var linkListUrl = "";
            if (!string.IsNullOrEmpty(GoodsListUrl))
            {
                linkListUrl = GetGoodsUrl(GoodsListUrl, param.MallId);
            }
            //是否展示团购
            if (param.IsShowTuans)
            {
                //获取活动Id
                var activityIds = activitylist.Select(l => l.ID).ToList();
                //获取商场团购分类
                var categoryList = await _categoryRepository.GetCategoryList(param.MallId);
                //根据activityIds获取营销所有营销活动规则
                var activityRuleList = await _tuanActivityRuleRep.GetActivityRuleByActivityIds(param.MallId, activityIds);
                foreach (var item in activitylist)
                {
                    TuanActivityDetailResultl tDto = new TuanActivityDetailResultl();
                    tDto.ID = item.ID;
                    tDto.Name = item.Name;
                    tDto.TagName = item.TagName;
                    tDto.CreateTime = item.CreateTime.ToString("yyyy-MM-dd HH:mm:ss");
                    tDto.Type = item.Type;
                    tDto.MallId = item.MallId;
                    tDto.GoodsNumber = item.GoodsNumber;
                    tDto.LimitType = (GoodsLimitType)item.GoodsLimitType;
                    tDto.Status = item.Status;
                    tDto.GoodsListUrl = linkListUrl;
                    tDto.GoodsList = new List<TuanGoodsDetailModel>();
                    //获取
                    var ruleList = activityRuleList.Where(p => p.ActivityId == item.ID).Distinct().ToList();

                    if (ruleList != null && ruleList.Count > 0)
                    {
                        var tuanIds = ruleList.Select(o => o.TuanId).Distinct().ToList();
                        var tuanGoodsList = await _tuanRepository.DoGetTuanListByTuanIDs(tuanIds, null, null, null, null);
                        tuanGoodsList.ForEach(x =>
                        {
                            var category = categoryList.FirstOrDefault(c => c.ID == x.CategoryId);
                            TuanGoodsDetailModel gDto = new TuanGoodsDetailModel();
                            gDto.CategoryName = category.Name;
                            gDto.TuanID = x.ID;
                            gDto.TuanName = x.Name;
                            gDto.TuanBeginTime = x.BeginTime.ToString("yyyy-MM-dd HH:mm:ss");
                            gDto.TuanEndTime = x.EndTime.ToString("yyyy-MM-dd HH:mm:ss");
                            gDto.TuanPrice = x.Price;
                            gDto.TuanTypeName = x.Type.GetDescription();
                            gDto.MallId = x.MallId;
                            gDto.ShelfStatus = x.ShelfStatus;
                            gDto.TuanStatusDesc = x.Status.GetDescription();
                            gDto.ShelfStatusDesc = x.ShelfStatus.GetDescription();
                            gDto.TuanStock = x.Stock;
                            gDto.GoodsDetailUrl = string.IsNullOrEmpty(GoodsDetailUrl) ? "" : GetGoodsUrl(GoodsDetailUrl, x.MallId, x.ID);
                            tDto.GoodsList.Add(gDto);
                        });
                    }
                    result.Data.Add(tDto);
                }
            }
            else
            {
                activitylist.ForEach(item =>
                {
                    TuanActivityDetailResultl tDto = new TuanActivityDetailResultl();
                    tDto.ID = item.ID;
                    tDto.Name = item.Name;
                    tDto.TagName = item.TagName;
                    tDto.CreateTime = item.CreateTime.ToString("yyyy-MM-dd HH:mm:ss");
                    tDto.Type = item.Type;
                    tDto.MallId = item.MallId;
                    tDto.GoodsNumber = item.GoodsNumber;
                    tDto.LimitType = (GoodsLimitType)item.GoodsLimitType;
                    tDto.Status = item.Status;
                    tDto.GoodsListUrl = linkListUrl;
                    tDto.GoodsList = new List<TuanGoodsDetailModel>();
                    result.Data.Add(tDto);
                });
            }
            return result;
        }

        /// <summary>
        /// 获取商品地址
        /// </summary>
        /// <param name="goodsUrl"></param>
        /// <param name="mallId"></param>
        /// <param name="tuanId"></param>
        /// <returns></returns>
        private string GetGoodsUrl(string goodsUrl, long mallId, long id = 0)
        {
            Dictionary<string, string> inputParas = new Dictionary<string, string>();
            if (mallId > 0)
            {
                inputParas.Add("mid", mallId.ToString());
            }
            if (id > 0)
            {
                inputParas.Add("tid", id.ToString());
            }
            return NormalizeDicPlaceholder(goodsUrl, inputParas);
        }

        /// <summary>
        /// 替换字符串中占位符
        /// </summary>
        /// <param name="normalizeString"></param>
        /// <param name="inputParams"></param>
        /// <returns></returns>
        private string NormalizeDicPlaceholder(string normalizeString, Dictionary<string, string> inputParams)
        {
            string tempString = normalizeString;
            foreach (var item in inputParams)
            {
                var needCatchRegex = new System.Text.RegularExpressions.Regex("{" + item.Key + "}");
                if (needCatchRegex.IsMatch(tempString))
                {
                    tempString = needCatchRegex.Replace(tempString, inputParams[item.Key] ?? "");
                }
            }
            return tempString;
        }

        /// <summary>
        /// 执行增加营销活动用户机会任务
        /// 保证这个任务只是
        /// </summary>
        /// <param name="message"></param>
        /// <returns></returns>
        bool OnRollbackActivityOrderTask(TaskRunInfo message)
        {
            string orderId = message.InfoId;
            long tuanId = long.Parse(message.Context["tuanId"].ToString());
            long userId = long.Parse(message.Context["userId"].ToString());
            long mallId = long.Parse(message.Context["mallId"].ToString());
            bool isAbnormalOrder = false;
            if (message.Context.ContainsKey("abnormalOrder"))
            {
                isAbnormalOrder = (bool)message.Context["abnormalOrder"];
            }

            if (message.IsExpire())
            {
                _log.Error($"TuanActivityService回滚营销活动订单过期, mallId:{mallId}, userId:{userId}, tuanId:{tuanId}, orderId:{orderId}");
                return true;
            }

            if (mallId <= 0 || tuanId <= 0 || userId <= 0 || string.IsNullOrEmpty(orderId))
            {
                return true;
            }
            string resourceId = string.Empty;
            resourceId = string.Format("RollbackActivityOrder_{0}_{1}", tuanId, orderId);
            int expire = 100;//锁过期时间
            using (var lockResult = distributedCache.DistributedLock(resourceId, expire))
            {
                if (!lockResult.GetLockResult())
                {
                    return false;
                }
                var activityOrderResponse = Mc.Market.Client.McMarketServiceClient.GetInstance.RollBackOrderAsync(new RollBackOrderRequest()
                {
                    mallId = mallId,
                    goodsId = tuanId,
                    businessType = 1,
                    orderNo = orderId,
                    IsAbnormalOrder = isAbnormalOrder
                }).Result;
                //不是营销活动
                if (activityOrderResponse.Code == 1002)
                {
                    return true;
                }
                if (activityOrderResponse.Code == 1 && activityOrderResponse.Data != null && activityOrderResponse.Data.rollbackRes)
                {
                    return true;
                }

                _log.Error("TuanActivityService回滚营销活动订单失败, mallId:{0}, orderId:{1}，失败原因:{2}", mallId, orderId, activityOrderResponse?.Message ?? "空");
                return false;
            }
        }

    }
}
