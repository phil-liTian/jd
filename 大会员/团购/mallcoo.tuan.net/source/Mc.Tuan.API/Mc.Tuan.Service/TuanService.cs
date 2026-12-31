using Mc.Coupon.API.ClientCode;
using Mc.Coupon.API.ContractModel.DTO.V1.PutIn;
using Mc.CouponCenter.Enum;
using Mc.Mall.Code;
using Mc.Tuan.API.ContractModel.Customization;
using Mc.Tuan.API.ContractModel.Dto;
using Mc.Tuan.API.ContractModel.TuanList;
using Mc.Tuan.Code;
using Mc.Tuan.Entity;
using Mc.Tuan.Enum;
using Mc.Tuan.Repository.Abstract;
using Mc.Tuan.Service.Abstract;
using Mc.Tuan.TaskLib;
using Mc.Tuan.Util;
using Mc.Tuan.Util.Cache;
using Microsoft.Extensions.DependencyInjection;
using Raven.Rpc.IContractModel;
using StackExchange.Redis;

namespace Mc.Tuan.Service
{
    [DependencyIoc(typeof(ITuanService))]
    public class TuanService : ITuanService
    {
        IUserBuyCountRepository _userBuyCountRepository = null;
        ITuanRepository _tuanRepository = null;
        Log _log = null;
        private IDistributedCache distributedCache = null;
        TaskCenter _taskCenter = null;

        //GetLockOption _decreStockLockOption = new GetLockOption { Retry = true, RetryInterval = 30, Timeout = 120 };

        IGroupFoundRepository _groupFoundRepository = null;
        IGroupItemRepository _groupItemRepository = null;
        IGoodsInfoRepository _goodsInfoRepository = null;



        ITuanMarketRecordRepository _tuanMarketRecordRep = null;
        //ITuanActivityRuleRepository _activityRuleRep = null;
        //ITuanMarketRecordRepository _marketRecordRep = null;
        //ITuanActivityRepository _tuanActivityRep = null;
        IOrderRecordRepository _orderRecordRep = null;


        public TuanService()
        {
            _log = new Log("TuanService");
            _userBuyCountRepository = GlobalAppContext.ServiceProvider.GetRequiredService<IUserBuyCountRepository>();
            _tuanRepository = GlobalAppContext.ServiceProvider.GetRequiredService<ITuanRepository>();
            _orderRecordRep = GlobalAppContext.ServiceProvider.GetRequiredService<IOrderRecordRepository>();
            try
            {
                distributedCache = GlobalAppContext.ServiceProvider.GetRequiredService<IDistributedCache>();
            }
            catch (Exception ex)
            {
                _log.Error(ex);
            }
            _taskCenter = GlobalAppContext.ServiceProvider.GetRequiredService<TaskCenter>();
            _groupFoundRepository = GlobalAppContext.ServiceProvider.GetRequiredService<IGroupFoundRepository>();
            _groupItemRepository = GlobalAppContext.ServiceProvider.GetRequiredService<IGroupItemRepository>();
            _goodsInfoRepository = GlobalAppContext.ServiceProvider.GetRequiredService<IGoodsInfoRepository>();
            _tuanMarketRecordRep = GlobalAppContext.ServiceProvider.GetRequiredService<ITuanMarketRecordRepository>();
            _taskCenter.OnTaskRun(TaskConstant.ReturnCouponStockTaskKey, OnReturnCouponStock);

        }

        public async Task<ResponseModel<int>> DecreStockAsync(long tuanId, int stock, string orderId)
        {
            string lockresId = string.Format("destock_{0}_{1}", tuanId, orderId);

            //using (var lockItem = _redisLock.UsingIgnoreException(resId, 100, _decreStockLockOption))

            using (var lockResult = distributedCache.DistributedLock(lockresId, 100))
            {
                if (!lockResult.GetLockResult())
                    return ResponseBuilder.Create(APIResponseCode.ResourceBusy);

                string resId = string.Format("tuandestock_{0}_{1}", tuanId, orderId);
                var resultString = distributedCache.Get(resId);

                if (!string.IsNullOrEmpty(resultString))
                {
                    return ResponseBuilder.Create(APIResponseCode.StockDecred);
                }
                int updated = await _tuanRepository.DecreStockAsync(tuanId, stock);
                if (updated == 1)
                {
                    //var t = _idempotentChecker.SetAsync(resId, null, 1);

                    //TODO  和校长确定缓存时间
                    distributedCache.Set(resId, "1", TimeSpan.FromSeconds(1));
                    return new ResponseModel<int> { Code = (int)APIResponseCode.Success };
                }
                return ResponseBuilder.Create(APIResponseCode.TuanStockNotEnough);
            }
        }

        public async Task<ResponseModel<int>> DecreUserBuyLimitAsync(long tuanId, long userId, int tuanBuyLimit, int count, string orderId)
        {
            int updatedCount = await _userBuyCountRepository.IncreBuyCountAsync(tuanId, userId, count);
            if (updatedCount > tuanBuyLimit)
            {
                await _userBuyCountRepository.DecreBuyCountAsync(tuanId, userId, count);
                return ResponseBuilder.Create(APIResponseCode.BuyLimit);
            }
            return new ResponseModel<int> { Code = (int)APIResponseCode.Success };
        }

        public async Task<int> GetUserBuyLimitAsync(long tuanId, int tuanBuyLimit, long userId, List<KeyValuePair<string, DateTime>> eventTimes = null)
        {
            if (tuanBuyLimit <= 0)
                return 1;
            if (eventTimes != null)
                eventTimes.Add(new KeyValuePair<string, DateTime>("GetUserBuyLimit", DateTime.Now));
            int userBuyCount = await _userBuyCountRepository.GetBuyCountAsync(tuanId, userId);
            int maxbuy = tuanBuyLimit - userBuyCount;
            return maxbuy >= 0 ? maxbuy : 0;
        }

        /// <summary>
        /// 扣用户购买次数
        /// </summary>
        /// <param name="tuan"></param>
        /// <param name="userId"></param>
        /// <param name="count"></param>
        /// <param name="buyLimitType"></param>
        /// <param name="createTime"></param>
        /// <returns></returns>
        public async Task<ResponseModel<int>> DecreTuanUserBuyLimitAsync(TuanOffer tuan, long userId, int count, BuyLimitType buyLimitType, DateTime createTime)
        {
            //是否开启全局限购
            int tuanBuyLimit = 0;
            if (buyLimitType == BuyLimitType.Day)
            {
                tuanBuyLimit = tuan.BuyLimitParams.DayBuyLimit;
            }
            else if (buyLimitType == BuyLimitType.Week)
            {
                tuanBuyLimit = tuan.BuyLimitParams.WeekBuyLimit;
            }
            else if (buyLimitType == BuyLimitType.Month)
            {
                tuanBuyLimit = tuan.BuyLimitParams.MonthBuyLimit;
            }
            else
            {
                tuanBuyLimit = tuan.BuyLimitParams.GeneralBuyLimit;
            }
            int updatedCount = await _userBuyCountRepository.IncreTuanBuyCountAsync(tuan.ID, userId, count, buyLimitType, createTime);
            if (updatedCount > tuanBuyLimit)
            {
                await _userBuyCountRepository.DecreTuanBuyCountAsync(tuan.ID, userId, count, buyLimitType, createTime);
                return ResponseBuilder.Create(APIResponseCode.BuyLimit);
            }
            return new ResponseModel<int> { Code = (int)APIResponseCode.Success };
        }

        public async Task<API.ContractModel.TuanBuyLimitDto> GetTuanUserBuyLimitAsync(TuanOffer tuan, long userId, List<KeyValuePair<string, DateTime>> eventTimes = null)
        {
            API.ContractModel.TuanBuyLimitDto buyLimitDto = new API.ContractModel.TuanBuyLimitDto
            {
                IsOpenLimit = false
            };

            if (eventTimes != null)
                eventTimes.Add(new KeyValuePair<string, DateTime>("GetTuanUserBuyLimit", DateTime.Now));

            #region 全局限购以及周期性限购
            //是否开启全局限购
            bool isOpenLimit = false;
            //是否开启周期性限购
            bool isOpenCyclicBuyLimit = false;
            //可购买数量
            int canBuyQuantity = 0;
            //限购数量
            int buyLimitQuantity = 0;
            //周期性限购数量
            int cyclicQuantity = 0;

            //是否开启单笔限购
            bool isOpenSingleBuyLimit = false;

            if (tuan.BuyLimitParams != null)
            {
                isOpenLimit = tuan.BuyLimitParams.GeneralBuyLimit > 0;
                //全局限购
                if (isOpenLimit)
                {
                    buyLimitDto.buyLimitType = BuyLimitType.General;
                    buyLimitQuantity = tuan.BuyLimitParams.GeneralBuyLimit;
                    if (userId > 0)
                    {
                        int userBuyCount = await _userBuyCountRepository.GetBuyCountAsync(tuan.ID, userId);
                        int maxbuyQuantity = buyLimitQuantity - userBuyCount;
                        canBuyQuantity = maxbuyQuantity >= 0 ? maxbuyQuantity : 0;
                    }
                    else
                    {
                        canBuyQuantity = buyLimitQuantity;
                    }
                    if (canBuyQuantity <= 0)
                    {
                        buyLimitDto.IsOpenLimit = isOpenLimit;
                        buyLimitDto.BuyableQuantity = canBuyQuantity;
                        buyLimitDto.BuyLimitQuantity = buyLimitQuantity;
                        return buyLimitDto;
                    }

                }
                if (tuan.BuyLimitParams.DayBuyLimit > 0)
                {
                    buyLimitDto.buyLimitType = BuyLimitType.Day;
                    isOpenCyclicBuyLimit = true;
                    cyclicQuantity = tuan.BuyLimitParams.DayBuyLimit;
                }
                else if (tuan.BuyLimitParams.WeekBuyLimit > 0)
                {
                    buyLimitDto.buyLimitType = BuyLimitType.Week;
                    isOpenCyclicBuyLimit = true;
                    cyclicQuantity = tuan.BuyLimitParams.WeekBuyLimit;
                }
                else if (tuan.BuyLimitParams.MonthBuyLimit > 0)
                {
                    buyLimitDto.buyLimitType = BuyLimitType.Month;
                    isOpenCyclicBuyLimit = true;
                    cyclicQuantity = tuan.BuyLimitParams.MonthBuyLimit;
                }
                //周期性限购
                if (isOpenCyclicBuyLimit)
                {
                    //周期性可购买数量
                    int cyclicBuyableQuantity = 0;

                    if (userId > 0)
                    {
                        //用户已购买数量
                        int userBuyCount = await _userBuyCountRepository.GetTuanUserBuyCountAsync(tuan.ID, userId, cyclicQuantity, buyLimitDto.buyLimitType);
                        int maxbuyQuantity = cyclicQuantity - userBuyCount;
                        cyclicBuyableQuantity = maxbuyQuantity >= 0 ? maxbuyQuantity : 0;
                    }
                    //开启全局限购
                    if (isOpenLimit)
                    {
                        //周期性限购和全局限购两者取最小值
                        if (cyclicBuyableQuantity < canBuyQuantity)
                        {
                            canBuyQuantity = cyclicBuyableQuantity;
                            buyLimitQuantity = cyclicQuantity;
                        }
                        else
                        {
                            buyLimitDto.buyLimitType = BuyLimitType.General;
                        }
                    }
                    else
                    {
                        isOpenLimit = true;
                        buyLimitQuantity = cyclicQuantity;
                        canBuyQuantity = cyclicBuyableQuantity;
                    }
                }
                //如果开启了单次限购
                isOpenSingleBuyLimit = tuan.BuyLimitParams.SingleBuyLimit > 0;
                if (isOpenSingleBuyLimit)
                {
                    if (isOpenLimit)
                    {
                        //单次限购和之前得全局限量购或者周期性限购比较，取最小值
                        if (tuan.BuyLimitParams.SingleBuyLimit < canBuyQuantity)
                        {
                            canBuyQuantity = tuan.BuyLimitParams.SingleBuyLimit;
                            buyLimitQuantity = tuan.BuyLimitParams.SingleBuyLimit;
                            buyLimitDto.buyLimitType = BuyLimitType.SingleBuyLimit;
                        }
                    }
                    else
                    {
                        canBuyQuantity = tuan.BuyLimitParams.SingleBuyLimit;
                        buyLimitQuantity = tuan.BuyLimitParams.SingleBuyLimit;
                        buyLimitDto.buyLimitType = BuyLimitType.SingleBuyLimit;
                    }
                }
            }
            #endregion
            buyLimitDto.IsOpenLimit = isOpenLimit;
            buyLimitDto.BuyableQuantity = canBuyQuantity;
            buyLimitDto.BuyLimitQuantity = buyLimitQuantity;
            return buyLimitDto;
        }



        public ResponseModel<int> RollbackStock(long tuanId, int stock, string orderId)
        {
            string bizId = string.Format("tuan_rollbackstock_{0}_{1}", tuanId, orderId);
            try
            {
                using (var lockResult = distributedCache.DistributedLock(bizId, 1000))
                {
                    //未取到锁，返回待下一次执行
                    if (!lockResult.GetLockResult())
                    {
                        return ResponseBuilder.Create(APIResponseCode.ResourceBusy);
                    }
                    string resId = string.Format("tuan_rollbackstock_resId_{0}_{1}", tuanId, orderId);
                    var resultString = distributedCache.Get(resId);

                    if (!string.IsNullOrEmpty(resultString))
                    {
                        return ResponseBuilder.Create(APIResponseCode.Success);
                    }
                    // _log.Info($"RollbackStockAsync,tuanId:{tuanId}, orderId:{orderId}");
                    _tuanRepository.IncreStock(tuanId, stock);
                    distributedCache.Set(resId, "1", TimeSpan.FromSeconds(1800));
                    return ResponseBuilder.Create(APIResponseCode.Success);
                }
            }
            catch (Exception ex)
            {
                _log.Error("RollbackStockAsync exception, tuanId:{0}, orderId:{1}, {2}", tuanId, orderId, ex);
                return ResponseBuilder.Create(APIResponseCode.Error);
            }
        }

        public ResponseModel<int> RollbackUserBuyLimit(long tuanId, long userId, int count, string orderId)
        {
            string bizId = string.Format("tuan_rollbackuserbuycount_{0}_{1}_{2}", tuanId, orderId, userId);
            try
            {
                using (var lockResult = distributedCache.DistributedLock(bizId, 1000))
                {
                    //未取到锁，返回待下一次执行
                    if (!lockResult.GetLockResult())
                    {
                        return ResponseBuilder.Create(APIResponseCode.ResourceBusy);
                    }

                    byte[] ds = null;
                    //var checkRes = _idempotentChecker.Check(bizId, out ds);
                    //if (checkRes)
                    //    return ResponseBuilder.Create(APIResponseCode.Success);
                    string resId = string.Format("tuan_rollbackuserbuycount_resId_{0}_{1}_{2}", tuanId, orderId, userId);
                    var resultString = distributedCache.Get(resId);
                    if (!string.IsNullOrEmpty(resultString))
                    {
                        return ResponseBuilder.Create(APIResponseCode.Success);
                    }
                    _userBuyCountRepository.DecreBuyCount(tuanId, userId, count);
                    //_idempotentChecker.Set(bizId, null, 1800);
                    distributedCache.Set(resId, "1", TimeSpan.FromSeconds(1800));
                    return ResponseBuilder.Create(APIResponseCode.Success);
                }
            }
            catch (Exception ex)
            {
                _log.Error("RollbackUserBuyLimitAsync exception, tuanId:{0}, userId:{1}, count:{2}, orderId:{3} {4}", tuanId, userId, count, orderId, ex);
                return ResponseBuilder.Create(APIResponseCode.Error);
            }
        }

        /// <summary>
        /// 回滚团购周期性用户购买数量
        /// </summary>
        /// <param name="tuanId"></param>
        /// <param name="userId"></param>
        /// <param name="count"></param>
        /// <param name="orderId"></param>
        /// <param name="buyLimitType"></param>
        /// <param name="createTime"></param>
        /// <returns></returns>
        public ResponseModel<int> RollbackTuanCyclicUserBuyLimit(long tuanId, long userId, int count, string orderId, BuyLimitType buyLimitType, DateTime createTime)
        {
            string bizId = string.Format("tuan_rollbackcyclicuserbuycount_{0}_{1}_{2}", tuanId, orderId, userId);
            string lockId = null;
            bool lockGot = false;
            try
            {
                using (var lockResult = distributedCache.DistributedLock(bizId, 1000))
                {
                    //未取到锁，返回待下一次执行
                    if (!lockResult.GetLockResult())
                    {
                        return ResponseBuilder.Create(APIResponseCode.ResourceBusy);
                    }
                    byte[] ds = null;
                    string resId = string.Format("tuan_rollbackcyclicuserbuycount_resId_{0}_{1}_{2}", tuanId, orderId, userId);
                    var resultString = distributedCache.Get(resId);

                    if (!string.IsNullOrEmpty(resultString))
                    {
                        return ResponseBuilder.Create(APIResponseCode.Success);
                    }
                    _userBuyCountRepository.DecreTuanBuyCountAsync(tuanId, userId, count, buyLimitType, createTime);
                    //_idempotentChecker.Set(bizId, null, 1800);
                    distributedCache.Set(resId, "1", TimeSpan.FromSeconds(1800));
                    return ResponseBuilder.Create(APIResponseCode.Success);
                }
            }
            catch (Exception ex)
            {
                _log.Error("RollbackCyclicUserBuyLimitAsync exception, tuanId:{0}, userId:{1}, count:{2}, orderId:{3} {4}", tuanId, userId, count, orderId, ex);
                return ResponseBuilder.Create(APIResponseCode.Error);
            }
        }




        public async Task<ResponseModel<int>> IncreTuanSaled(long tuanId, int saled, string orderId)
        {
            try
            {
                await _tuanRepository.IncreSaledAsync(tuanId, saled);
                return ResponseBuilder.Create(APIResponseCode.Success);
            }
            catch (Exception ex)
            {
                _log.Error(ex);
                return ResponseBuilder.Create(APIResponseCode.DBError);
            }
        }

        public async Task CreateRollbackStockTaskAsync(long tuanId, int stock, string orderId, OrderStatus expectedStatus)
        {
            await _taskCenter.CreateTaskAsync(new TaskInfo
            {
                Key = TaskConstant.RollbackStockTaskKey,
                Id = orderId,
                Context = new System.Collections.Hashtable { { "stock", stock }, { "tuanId", tuanId }, { "expStatus", expectedStatus.ToString() } }
            });
        }

        public async Task CreateRollbackUserBuyLimitTaskAsync(long tuanId, long userId, int count, string orderId, OrderStatus expectedStatus)
        {
            await _taskCenter.CreateTaskAsync(new TaskInfo
            {
                Key = TaskConstant.RollbackUserBuyCountTaskKey,
                Id = orderId,
                Context = new System.Collections.Hashtable { { "userId", userId }, { "tuanId", tuanId }, { "count", count }, { "expStatus", expectedStatus.ToString() } }
            });
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="tuanId"></param>
        /// <param name="userId"></param>
        /// <param name="count"></param>
        /// <param name="orderId"></param>
        /// <param name="expectedStatus"></param>
        /// <param name="buyLimitType"></param>
        /// <returns></returns>
        public async Task CreateRollbackCyclicUserBuyLimitTaskAsync(long tuanId, long userId, int count, string orderId, OrderStatus expectedStatus, BuyLimitType buyLimitType)
        {
            await _taskCenter.CreateTaskAsync(new TaskInfo
            {
                Key = TaskConstant.RollbackCyclicBuyCountTaskKey,
                Id = orderId,
                Context = new System.Collections.Hashtable { { "userId", userId }, { "tuanId", tuanId },
                    { "count", count }, { "expStatus", expectedStatus.ToString() },{ "buyLimitType", Convert.ToInt32(buyLimitType) }
            }
            });
        }



        public async Task<ResponseModel<int>> UpdateOpenGroupInfo(GroupFound group)
        {
            try
            {
                await _groupFoundRepository.UpdateOpenGroupInfo(group);
                return ResponseBuilder.Create(APIResponseCode.Success);
            }
            catch (Exception ex)
            {
                _log.Error(ex);
                return ResponseBuilder.Create(APIResponseCode.DBError);
            }
        }

        public async Task<ResponseModel<int>> UpdateOfferedGroupInfo(GroupItem groupItem)
        {
            try
            {
                await _groupItemRepository.UpdateOfferedGroupInfo(groupItem);
                return ResponseBuilder.Create(APIResponseCode.Success);
            }
            catch (Exception ex)
            {
                _log.Error(ex);
                return ResponseBuilder.Create(APIResponseCode.DBError);
            }
        }

        public async Task CreateRollbackOfferedNumberTaskAsync(long groupId, string orderId, OrderStatus expectedStatus)
        {
            await _taskCenter.CreateTaskAsync(new TaskInfo
            {
                Key = TaskConstant.RollbackOfferedNumberTaskKey,
                Id = orderId,
                Context = new System.Collections.Hashtable { { "groupId", groupId }, { "expStatus", expectedStatus.ToString() } }
            });
        }

        /// <summary>
        /// 拼团回滚参团人数
        /// </summary>
        /// <param name="groupId"></param>
        /// <param name="orderId"></param>
        /// <returns></returns>
        public ResponseModel<int> RollbackOfferedNumber(long groupId, string orderId)
        {
            string resourceId = string.Format("tuan_rollbackofferedNumber_{0}", groupId);
            int lockExpire = 200;

            using (var lockResult = distributedCache.DistributedLock(resourceId, lockExpire))
            {
                try
                {
                    //未取到锁，返回待下一次执行
                    if (!lockResult.GetLockResult())
                        return ResponseBuilder.Create(APIResponseCode.ResourceBusy);
                    _groupFoundRepository.DeductOfferedNumberSync(groupId);
                    return ResponseBuilder.Create(APIResponseCode.Success);
                }
                catch (Exception ex)
                {
                    _log.Error("tuan_rollbackofferedNumber exception, groupId:{0}, orderId:{1}, {2}", groupId, orderId, ex);
                    return ResponseBuilder.Create(APIResponseCode.Error);
                }
            }
        }


        /// <summary>
        /// 参团失败处理
        /// </summary>
        /// <param name="groupItem"></param>
        /// <returns></returns>
        public ResponseModel<int> DisposeOfferedGroupFailedResult(GroupItem groupItem)
        {
            string bizId = string.Format("tuan_offeredgroupfail{0}_{1}", groupItem.OrderId, groupItem.ID);
            try
            {


                using (var lockResult = distributedCache.DistributedLock(bizId, 1000))
                {
                    //未取到锁，返回待下一次执行
                    if (!lockResult.GetLockResult())
                    {
                        return ResponseBuilder.Create(APIResponseCode.ResourceBusy);
                    }
                    byte[] ds = null;
                    string resId = string.Format("tuan_offeredgroupfail_resId_{0}_{1}", groupItem.OrderId, groupItem.ID);
                    var resultString = distributedCache.Get(resId);
                    if (!string.IsNullOrEmpty(resultString))
                    {
                        return ResponseBuilder.Create(APIResponseCode.Success);
                    }
                    _groupItemRepository.UpdateOfferedGroupFailedResult(groupItem);
                    //_idempotentChecker.Set(bizId, null, 1800);
                    distributedCache.Set(resId, "1", TimeSpan.FromSeconds(1800));
                    return ResponseBuilder.Create(APIResponseCode.Success);
                }

            }
            catch (Exception ex)
            {
                _log.Error("DisposeOfferedGroupFailedResult exception, orderId:{0}, groupItemId:{1}, {2}", groupItem.OrderId, groupItem.ID, ex);
                return ResponseBuilder.Create(APIResponseCode.Error);
            }
        }


        public async Task CreateOfferedGroupFailedTaskAsync(long groupId, long tuanId, string orderId, long mallId)
        {
            await _taskCenter.CreateTaskAsync(new TaskInfo
            {
                Key = TaskConstant.OfferedGroupFailTaskKey,
                Id = orderId,
                Context = new System.Collections.Hashtable {
                    { "groupId", groupId },
                    { "tuanId", tuanId},
                    { "mallId", mallId},
                    { "offeredFailedTime", DateTime.Now.ToString()}
                }
            });
        }


        #region   返还券库存任务


        private List<PutInCouponEntity> GetPutInCouponEntityList(TuanOffer tuan, List<GoodsInfo> goodsInfoList, int stock)
        {
            List<PutInCouponEntity> putinCouponList = new List<PutInCouponEntity>();
            //初始化投放信息
            goodsInfoList.ForEach(gi =>
            {
                putinCouponList.Add(new PutInCouponEntity()
                {
                    CardVoucherRuleID = gi.CVRID,
                    PutInChannelID = 4,
                    StoreCount = stock != 0 ? stock : tuan.Stock,
                    ThirdPartyID = tuan.ID.ToString(),
                    ThirdPartyName = tuan.Name,
                    ThirdPartyItemID = gi.ID.ToString(),//商品id
                    Type = (CardVoucherType)gi.CardVoucherTypeID,//卡券类型
                    //EDMaxGet=
                    EPMaxGet = tuan.BuyLimit,
                    ID = gi.CouponPutId,
                    IsEDMaxGetInfinite = true,
                    IsEPMaxGetInfinite = true,
                });
            });
            return putinCouponList;
        }


        /// <summary>
        /// 运行返还券库存任务
        /// </summary>
        /// <param name="message"></param>
        /// <returns></returns>
        bool OnReturnCouponStock(TaskRunInfo message)
        {
            if (message.IsExpire())
                return true;
            long tuanId = long.Parse(message.InfoId);

            var mallId = long.Parse(message.Context["MallID"].ToString());
            //获取团购
            var tuan = _tuanRepository.GetTuanSync(mallId, tuanId);
            if (tuan == null)
            {
                return true;
            }
            //获取商品信息
            var goodInfos = _goodsInfoRepository.GetGoodsInfosSync(tuanId);
            if (goodInfos == null)
            {
                return true;
            }
            //返还券库存
            var param = new PutInCouponsParam()
            {
                MallID = tuan.MallId,
                UserID = tuan.UpdateID,
                UserName = tuan.Updator,
                DeletePutInCoupon = GetPutInCouponEntityList(tuan, goodInfos, tuan.Stock)
            };
            var response = Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.PutInCouponBatchSync(param);
            if (response.Code == APIClientCode.Success && response.Data?.ItemResult != null &&
            response.Data.ItemResult.Count > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        #endregion

        #region 营销活动
        /// <summary>
        /// 插入营销活动用户购买信息
        /// </summary>
        /// <param name="record"></param>
        /// <returns></returns>
        public async Task<ResponseModel<int>> InsertRecordAsync(TuanMarketRecord record)
        {
            await _tuanMarketRecordRep.RecordInsertOrUpdateAsync(record);
            return new ResponseModel<int> { Code = (int)APIResponseCode.Success };
        }
        /// <summary>
        /// 更改用户营销活动购买记录
        /// </summary>
        /// <param name="id"></param>
        /// <param name="tuanId"></param>
        /// <param name="count"></param>
        /// <param name="isUpdate"></param>
        /// <returns></returns>
        public async Task<ResponseModel<int>> UpdateRecordAsync(long id, long tuanId, int count, bool isUpdate = false)
        {
            if (isUpdate)
            {
                await _tuanMarketRecordRep.AddRecordTuanCountAsync(id, tuanId, count);
            }
            else
            {
                await _tuanMarketRecordRep.AddRecordTuanInfoAsync(id, tuanId, count);
            }
            return new ResponseModel<int> { Code = (int)APIResponseCode.Success };
        }
        /// <summary>
        /// 回滚营销活动用户购买数
        /// </summary>
        /// <param name="tuanId"></param>
        /// <param name="userId"></param>
        /// <param name="count"></param>
        /// <param name="orderId"></param>
        /// <param name="activityId"></param>
        /// <returns></returns>
        public ResponseModel<int> RollbackActivityUserBuyCount(long tuanId, long userId, int count, string orderId, long activityId)
        {
            string bizId = string.Format("tuan_rollbackactivitybuycount_{0}_{1}_{2}_{3}", tuanId, orderId, userId, activityId);
            try
            {
                using (var lockResult = distributedCache.DistributedLock(bizId, 1000))
                {
                    //未取到锁，返回待下一次执行
                    if (!lockResult.GetLockResult())
                    {
                        return ResponseBuilder.Create(APIResponseCode.ResourceBusy);
                    }
                    byte[] ds = null;

                    string resId = string.Format("tuan_rollbackactivitybuycount_resId_{0}_{1}_{2}_{3}", tuanId, orderId, userId, activityId);
                    var resultString = distributedCache.Get(resId);
                    if (!string.IsNullOrEmpty(resultString))
                    {
                        return ResponseBuilder.Create(APIResponseCode.Success);
                    }
                    _tuanMarketRecordRep.DecreRecordTuanBuyCountSync(userId, tuanId, count, activityId);
                    distributedCache.Set(resId, "1", TimeSpan.FromSeconds(1800));
                    return ResponseBuilder.Create(APIResponseCode.Success);
                }
            }
            catch (Exception ex)
            {
                _log.Error("tuan_rollbackactivitybuycount_ exception, tuanId:{0}, userId:{1}, count:{2}, orderId:{3},activityId:{4},{5}", tuanId, userId, count, orderId, ex);
                return ResponseBuilder.Create(APIResponseCode.Error);
            }
        }
        /// <summary>
        /// 回滚营销活动用户购买数
        /// </summary>
        /// <param name="tuanId"></param>
        /// <param name="userId"></param>
        /// <param name="count"></param>
        /// <param name="orderId"></param>
        /// <param name="activityId"></param>
        /// <returns></returns>
        public async Task CreateRollbackActivityBuyCountTaskAsync(long tuanId, long userId, int count, string orderId, long activityId)
        {
            await _taskCenter.CreateTaskAsync(new TaskInfo
            {
                Key = TaskConstant.RollbackActivityBuyCountTaskKey,
                Id = orderId,
                Context = new System.Collections.Hashtable {
                    { "count", count },
                    { "tuanId", tuanId},
                    { "userId", userId},
                    { "ActivityId", activityId}
                }
            });
        }
        /// <summary>
        /// 回滚营销活动订单
        /// </summary>
        /// <param name="tuanId"></param>
        /// <param name="userId"></param>
        /// <param name="mallId"></param>
        /// <param name="orderId"></param>
        /// <param name="isAbnormalOrder">异常订单，如果是下单过程中取消，不希望参与营销活动团购订单数量显示，请传true</param>
        /// <returns></returns>
        public async Task CreateRollbackActivityOrderAsync(long tuanId, long userId, long mallId, string orderId, bool isAbnormalOrder = false)
        {
            await _taskCenter.CreateTaskAsync(new TaskInfo
            {
                Key = TaskConstant.RollbackActivityOrderTaskKey,
                Id = orderId,
                Context = new System.Collections.Hashtable {
                    { "mallId", mallId },
                    { "tuanId", tuanId},
                    { "userId", userId},
                    { "abnormalOrder",isAbnormalOrder}
                }
            }).ConfigureAwait(false);
        }
        #endregion



        #region 同步新增已售数量


        /// <summary>
        /// 拼团回滚参团人数
        /// </summary>
        /// <param name="groupId"></param>
        /// <param name="orderId"></param>
        /// <returns></returns>
        public ResponseModel<int> AddSaledNumberSync(long tuanId, string orderId, int saledNumber)
        {
            string resourceId = string.Format("tuan_AddSaledNumberSync_{0}_{1}", tuanId, orderId);
            int lockExpire = 200;
            using (var lockResult = distributedCache.DistributedLock(resourceId, lockExpire))
            {
                try
                {
                    //未取到锁，返回待下一次执行
                    if (!lockResult.GetLockResult())
                        return ResponseBuilder.Create(APIResponseCode.ResourceBusy);
                    _tuanRepository.IncreSaledNumberSync(tuanId, saledNumber);
                    return ResponseBuilder.Create(APIResponseCode.Success);
                }
                catch (Exception ex)
                {
                    _log.Error("tuan_rollbackofferedNumber exception, tuanId:{0}, orderId:{1}, {2}", tuanId, orderId, ex);
                    return ResponseBuilder.Create(APIResponseCode.Error);
                }
            }
        }
        #endregion


        #region 根据条件查询
        /// <summary>
        /// 根据条件查询
        /// </summary>
        /// <param name="request">入参</param>
        /// <returns></returns>
        public async Task<TuanListResponseModel> GetTuanList(GetTuanListRequest request, List<CategoryDto> categoryDtos)
        {
            var result = new TuanListResponseModel();
            result.Data = new TuanModelListItem();
            if (request == null || request.MallID < 1)
            {
                result.Code = Code.APIResponseCode.ParamsError.GetValue();
                result.Message ="参数错误";
                return result;
            }
            var tuanList = await _tuanRepository.GetTuanOfferList(mallID: request.MallID, categoryID: request.CategoryID, searchType: request.SearchType, name: request.Name, tuanType: request.TuanType, showType: request.ShowType, tuanSort: request.TuanSort, pageIndex: request.PageIndex, pageSize: request.PageSize);
            if(tuanList == null || tuanList.Count < 1)
                return result;
            result.Data = new TuanModelListItem();
            result.Data.TuanListModelItems = GetListModelItems(tuanOffers: tuanList, categoryDtos: categoryDtos);
            return result;
        }
        #endregion

        #region 查询商场的商家下是否存在有效的团购
        public async Task<TuanByShopResponse> GetTuanByShop(GetTuanByShopRequest request)
        {
            var result = new TuanByShopResponse();
            if(request == null || request.MallID < 1 || request.ShopIDList == null || request.ShopIDList.Count < 1)
            {
                result.Code = Code.APIResponseCode.ParamsError.GetValue();
                result.Message = "参数错误";
                return result;
            }
            if(request.ShopIDList.Count > 50)
            {
                result.Code = Code.APIResponseCode.QueryNOReachedMaximum.GetValue();
                result.Message = "查询数量达到上限";
                return result;
            }
            var shopEnList = new List<TuanListByShopModel>();
            TuanListByShopModel model;
            var list = await _tuanRepository.GetTuanListByShop(request.MallID, request.ShopIDList);
            foreach (var shopId in request.ShopIDList)
            {
                model = new TuanListByShopModel();
                model.ShopID = shopId;
                if (list != null && list.Count> 0)
                {
                    model.Exist = list.Exists(x => x.ShopIDList.Contains(shopId));
                }
                else
                {
                    model.Exist = false;
                }
                shopEnList.Add(model);
            }
            result.Data = shopEnList;
            return result;
        }
        #endregion

        #region 拼接返回数据
        private List<TuanListModelItem> GetListModelItems(List<TuanOffer> tuanOffers, List<CategoryDto> categoryDtos)
        {
            var list = new List<TuanListModelItem>();
            foreach(var item in tuanOffers)
            {
                var model = new TuanListModelItem()
                {
                    Id = item.ID,
                    Name = item.Name,
                    Type = (int)item.Type,
                    CategoryName = "",
                    StartTime = item.BeginTime.ToString("yyyy-MM-dd HH:mm:ss"),
                    StarTimeStamp = Common.ConvertDateTimeInt(item.BeginTime),
                    EndTime = item.EndTime.ToString("yyyy-MM-dd HH:mm:ss"),
                    EndTimeStamp = Common.ConvertDateTimeInt(item.EndTime),
                    MarketPrice = item.MarketPrice,
                    Price = item.Price,
                    BigImage = item.BigImage,
                    SmallImage = item.SmallImage,
                    TuanStatus = item.BeginTime > DateTime.Now ? 1 : (item.EndTime < DateTime.Now ? 3 : 2),
                    Remarks = new List<TuanLabelItem>()
                };
                if(item.Remarks!= null && item.Remarks.Count > 0)
                {
                    var orderRemarks = item.Remarks.OrderByDescending(c => c.Order).ToList();
                    foreach (var remarkLabel in orderRemarks)
                    {
                        model.Remarks.Add(new TuanLabelItem()
                        {
                            Text = remarkLabel.Text,
                            Order = remarkLabel.Order
                        });
                    }
                }
                if(item.Type == TuanType.Group)
                {
                    model.Price = item.GroupPrice;
                }
                if(categoryDtos != null && categoryDtos.Count > 0)
                {
                    var categoryEn = categoryDtos.Find(x => x.Id == item.CategoryId);
                    if(categoryEn !=null)
                        model.CategoryName = categoryEn.Name;
                }
                list.Add(model);
            }
            return list;
        }
        #endregion

        /// <summary>
        /// 查询
        /// </summary>
        /// <param name="request"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        public async Task<GetRemindResponse> GetIsNeedSignRecordRemind(GetRemindRequest request, long userId)
        {
            var result = new GetRemindResponse();

            // 参数验证
            if (request == null || request.MallID <= 0 || userId <= 0)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = "参数错误";
                return result;
            }
            try
            {
                string bizId = string.Format("tuan_user_need{0}_{1}", request.MallID, userId);
                using (var lockResult = distributedCache.DistributedLock(bizId, 2000))
                {
                    //未取到锁，返回待下一次执行
                    if (!lockResult.GetLockResult())
                    {
                        result.Code = APIResponseCode.ResourceBusy.GetValue();
                        result.Message = "资源忙碌";
                        return result;
                    }
                    bool hasUnread = await _orderRecordRep.GetIsNeedRemaind(userId: userId, mallId: request.MallID);
                    result.Data = hasUnread;
                    return result;
                }
            }
            catch (Exception ex)
            {
                result.Code = CodeEnum.Error.GetValue();
                result.Message = $"异常:{ex.Message}";
                return result;
            }
        }
        /// <summary>
        /// 标记
        /// </summary>
        /// <param name="request"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        public async Task<Mc.Tuan.API.ContractModel.ResponseModel> Read(GetRemindRequest request, long userId)
        {
            var result = new Mc.Tuan.API.ContractModel.ResponseModel();
            // 参数验证
            if (request == null || request.MallID <= 0 || userId <= 0)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = "参数错误";
                return result;
            }
            string bizId = string.Format("tuan_user_read{0}_{1}", request.MallID, userId);
            try
            {
                using (var lockResult = distributedCache.DistributedLock(bizId, 2000))
                {
                    //未取到锁，返回待下一次执行
                    if (!lockResult.GetLockResult())
                    {
                        result.Code = APIResponseCode.ResourceBusy.GetValue();
                        result.Message = "资源忙碌";
                        return result;
                    }
                    bool hasUnread = await _orderRecordRep.GetIsNeedRemaind(userId: userId, mallId: request.MallID);
                    if (hasUnread)
                    {
                        // 存在未读消息，标记为已读
                        await _orderRecordRep.UpdateRemindStatusAsync(userId, request.MallID, false);
                    }

                    return result;
                }
            }
            catch (Exception ex)
            {
                result.Code = CodeEnum.Error.GetValue();
                result.Message = $"异常:{ex.Message}";
                return result;
            }

        }

    }
}
