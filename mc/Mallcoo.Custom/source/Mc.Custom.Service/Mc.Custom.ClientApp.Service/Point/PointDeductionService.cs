using Mc.ClientUser.Service.ContractModel;
using Mc.Custom.ClientApp.Repository.Point;
using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel.Point;
using Mc.Custom.Entity.Point;
using MongoDB.Repository;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.Point
{
    /// <summary>
    /// 积分抵现
    /// </summary>
    public class PointDeductionService
    {
        const string UseRedisLockKey = "PointDeduction_RedisLockKey_Use_";
        const string ReturnRedisLockKey = "PointDeduction_RedisLockKey_Return_";
        const string ExMallConfig_DynamicMallCardCode = "PointDeduction_DynamicMallCardCode";
        const string ExMallConfig_PointDeductionCheckFloorAmount = "PointDeduction_CheckFloorAmount";
        /// <summary>
        /// 获取锁的间隔时间(毫秒)
        /// </summary>
        const int UseRedisLockWaitTime = 50;
        private readonly static object UseLock = new object();
        static CommonService commonService => new CommonService();
        static IntegralDeductionRuleRepo ruleRepo => RepositoryContainer.Resolve<IntegralDeductionRuleRepo>();
        static PointDeductionRecordRepo recordRepo => RepositoryContainer.Resolve<PointDeductionRecordRepo>();


        /// <summary>
        /// Redis上锁 - 仅单Redis实例时可用
        /// </summary>
        /// <param name="redisLockKey"></param>
        /// <returns></returns>
        private static async Task<bool> RedisLock(string redisLockKey)
        {
            string guid = Guid.NewGuid().ToString();

            //总等待时间为2000毫秒，防止操作超时
            for (int waitTime = 0; waitTime < 2000; waitTime += UseRedisLockWaitTime)
            {
                //检查Redis是否有锁
                var redisLockValue = await RedisServiceClient.CacheInstance.GetAsync<string>(redisLockKey);

                if (redisLockValue == guid)
                {
                    //成功上锁
                    return true;
                }

                //未上锁
                if (string.IsNullOrWhiteSpace(redisLockValue))
                {
                    //上锁 过期时间比接口超时时间长2s，防止超时处理时锁被提前释放
                    await RedisServiceClient.CacheInstance.SetAsync(redisLockKey, guid, new TimeSpan(0, 0, 5));

                    //等待 时长=UseRedisLockWaitTime
                    await Task.Delay(UseRedisLockWaitTime);
                    waitTime += UseRedisLockWaitTime;

                    //确认是否锁住
                    redisLockValue = await RedisServiceClient.CacheInstance.GetAsync<string>(redisLockKey);
                    if (redisLockValue == guid)
                    {
                        //成功上锁
                        return true;
                    }
                }
                await Task.Delay(UseRedisLockWaitTime);
            }
            return false;
        }

        /// <summary>
        /// Redis解锁 - 仅单Redis实例时可用
        /// </summary>
        /// <param name="redisLockKey"></param>
        /// <returns></returns>
        private static async Task RedisUnLock(string redisLockKey)
        {
            await RedisServiceClient.CacheInstance.RemoveAsync(redisLockKey);
        }

        private static async Task<PointDeductionCheckResponse> Check(PointDeductionCheckRequest request, MallCardGetResponse mallcardRes, bool isFloor = false)
        {
            DateTime now = DateTime.Now;
            TimeSpan nowTime = now - now.Date;
            var res = new PointDeductionCheckResponse();
            if (mallcardRes.Code != 1)
            {
                res.Code = mallcardRes.Code;
                res.Message = mallcardRes.Message;
                return res;
            }
            if (mallcardRes.Data.Bonus <= 0)
            {
                res.Code = 0;
                res.Message = "积分不足";
                return res;
            }

            //当前在有效期的规则
            var allRules = await ruleRepo.GetActiveList(request.MallID);

            //筛选生效条件
            allRules = from r in allRules
                           //生效时段判断 时间 && 星期
                       where (r.HasAvailableTime == false || (r.HasAvailableTime == true && TimeSpan.Parse(r.AvailableTimeBegin) <= nowTime && TimeSpan.Parse(r.AvailableTimeEnd) >= nowTime)) && (r.HasAvailableWeek == false || (r.HasAvailableWeek == true && r.WeekDays.Contains(now.DayOfWeek)))
                       select r;

            if (allRules == null || allRules.Count() == 0)
            {
                res.Code = 0;
                res.Message = "当前无有效活动";
                return res;
            }

            //取出符合条件的规则
            var shopRules = allRules.Where(o => o.Shops.Exists(p => p.ShopId == request.ShopID));

            //店铺是否存在规则
            if (shopRules == null || shopRules.Count() == 0)
            {
                res.Code = 0;
                res.Message = "该店铺无抵现活动";
                return res;
            }

            var cardRules = shopRules.Where(o => o.CardRules.Exists(p => p.CardId == mallcardRes.Data.CardTypeID.Value)).ToList();

            //卡级是否存在规则
            if (cardRules == null || cardRules.Count() == 0)
            {
                res.Code = 0;
                res.Message = "当前卡级无可参加活动";
                return res;
            }

            var ruleResDic = new Dictionary<long, PointDeductionCheckResponse>();

            // 计算所有可参与规则的扣减情况
            for (int i = 0; i < cardRules.Count; i++)
            {
                var _rule = cardRules[i];
                //检查抵扣规则的统计数据是否正确
                if (_rule.LastOrderTime.Date < now.Date && _rule.SingeTotalAmount != 0 && _rule.SingeTotalCount != 0)
                {
                    //日期变更，更新信息
                    //更新抵扣统计信息
                    _rule = await ruleRepo.UpdateRuleStatisticsDataAndGet(_rule.ID);
                    cardRules[i] = _rule;
                }

                var _cardRule = _rule.CardRules.Find(o => o.CardId == mallcardRes.Data.CardTypeID.Value);

                //理论最大抵扣金额
                double maxRuleDeduction = double.MaxValue;

                //判断总份额-笔数
                if (_rule.ActivitiesTotalNumber > 0)
                {
                    if (_rule.ActivitiesTotalNumber <= _rule.OrderTotalCount)
                    {
                        ruleResDic.Add(_rule.ID, new PointDeductionCheckResponse()
                        {
                            Code = 0,
                            Message = "活动已结束",
                        });
                        continue;
                    }
                }
                //判断总份额-金额
                if (_rule.ActivityTotalAmount > 0)
                {
                    if (_rule.ActivityTotalAmount <= _rule.OrderTotalAmount)
                    {
                        ruleResDic.Add(_rule.ID, new PointDeductionCheckResponse()
                        {
                            Code = 0,
                            Message = "活动已结束",
                        });
                        continue;
                    }
                    maxRuleDeduction = Math.Min(maxRuleDeduction, _rule.ActivityTotalAmount - _rule.OrderTotalAmount);
                }

                //判断当日份额-笔数
                if (_rule.HasSingeTotalNumberLimit == true && _rule.SingeTotalNumberLimit.HasValue == true && _rule.SingeTotalNumberLimit.Value > 0)
                {
                    if (_rule.SingeTotalNumberLimit.Value <= _rule.SingeTotalCount)
                    {
                        ruleResDic.Add(_rule.ID, new PointDeductionCheckResponse()
                        {
                            Code = 0,
                            Message = "今日活动已结束",
                        });
                        continue;
                    }
                }
                //判断当日份额-金额
                if (_rule.HasSingeTotalAmountLimit == true && _rule.SingeTotalAmountLimit.HasValue == true && _rule.SingeTotalAmountLimit.Value > 0)
                {
                    if (_rule.SingeTotalAmountLimit.Value <= _rule.SingeTotalAmount)
                    {
                        ruleResDic.Add(_rule.ID, new PointDeductionCheckResponse()
                        {
                            Code = 0,
                            Message = "今日活动已结束",
                        });
                        continue;
                    }
                    maxRuleDeduction = Math.Min(maxRuleDeduction, _rule.SingeTotalAmountLimit.Value - _rule.SingeTotalAmount);
                }

                //判断卡级今日份额
                var todayCount = await recordRepo.TodayCount(request.MallID, _rule.ID, mallcardRes.Data.UID);
                if (_cardRule.CashNumberLimit > 0 && todayCount >= _cardRule.CashNumberLimit)
                {
                    ruleResDic.Add(_rule.ID, new PointDeductionCheckResponse()
                    {
                        Code = 0,
                        Message = "已达到最大抵扣上限",
                    });
                    continue;
                }
                //当天抵扣金额
                var todayDeductionAmountCount = await recordRepo.TodayDeductionAmountCount(request.MallID, _rule.ID, mallcardRes.Data.UID);
                if (_cardRule.CreditLimit > 0)
                {
                    if (todayDeductionAmountCount >= _cardRule.CreditLimit)
                    {
                        ruleResDic.Add(_rule.ID, new PointDeductionCheckResponse()
                        {
                            Code = 0,
                            Message = "已达到最大抵扣上限",
                        });
                        continue;
                    }
                    maxRuleDeduction = Math.Min(maxRuleDeduction, _cardRule.CreditLimit - todayDeductionAmountCount);
                }
                //判断店铺今日份额
                var todayShopCount = await recordRepo.TodayCount(request.MallID, _rule.ID, mallcardRes.Data.UID, request.ShopID);
                if (_cardRule.SingleShopNumberLimit > 0 && todayShopCount >= _cardRule.SingleShopNumberLimit)
                {
                    ruleResDic.Add(_rule.ID, new PointDeductionCheckResponse()
                    {
                        Code = 0,
                        Message = "已达该店最大抵扣上限",
                    });
                    continue;
                }
                var todayShopDeductionAmountCount = await recordRepo.TodayDeductionAmountCount(request.MallID, _rule.ID, mallcardRes.Data.UID, request.ShopID);
                if (_cardRule.SingleShopCreditLimit > 0)
                {
                    if (todayShopDeductionAmountCount >= _cardRule.SingleShopCreditLimit)
                    {
                        ruleResDic.Add(_rule.ID, new PointDeductionCheckResponse()
                        {
                            Code = 0,
                            Message = "已达该店最大抵扣上限",
                        });
                        continue;
                    }
                    maxRuleDeduction = Math.Min(maxRuleDeduction, _cardRule.SingleShopCreditLimit - todayShopDeductionAmountCount);
                }


                //计算抵扣
                //订单最大抵扣金额
                var orderDeduction = _rule.OrderDeductionRatio * request.Amount / 100;

                //与理论最大抵扣金额取最小值
                if (maxRuleDeduction > 0)
                {
                    orderDeduction = Math.Min(maxRuleDeduction, orderDeduction);
                }
                else if (maxRuleDeduction < 0)
                {
                    ruleResDic.Add(_rule.ID, new PointDeductionCheckResponse()
                    {
                        Code = 0,
                        Message = "活动已结束",
                    });
                    continue;
                }

                //积分最多抵扣金额
                var maxDeduction = mallcardRes.Data.Bonus / _cardRule.CashInRatio;

                if (_cardRule.SingleMinDeductionAmount > 0 && orderDeduction < _cardRule.SingleMinDeductionAmount)
                {
                    ruleResDic.Add(_rule.ID, new PointDeductionCheckResponse()
                    {
                        Code = 0,
                        Message = "笔单价不足",
                        Data = new PointDeductionCheckResponseData()
                        {
                            DeductionAmount = orderDeduction
                        }
                    });
                    continue;
                }
                if (_cardRule.SingleMinDeductionAmount > 0 && maxDeduction < _cardRule.SingleMinDeductionAmount)
                {
                    ruleResDic.Add(_rule.ID, new PointDeductionCheckResponse()
                    {
                        Code = 0,
                        Message = "积分不足",
                        Data = new PointDeductionCheckResponseData()
                        {
                            Bonus = mallcardRes.Data.Bonus
                        }
                    });
                    continue;
                }
                //应抵扣金额
                var deductionAmount = Math.Min(orderDeduction, maxDeduction);

                //最高抵扣金额处理
                if (isFloor == true)
                {
                    deductionAmount = Math.Floor(deductionAmount);
                }
                else
                {
                    //保留两位小数 - 向下取
                    deductionAmount = (double)Math.Floor((decimal)deductionAmount * 100) / 100;
                }

                //单笔抵扣金额
                if (_cardRule.SingleMaxDeductionAmount > 0)
                {
                    deductionAmount = Math.Min(deductionAmount, _cardRule.SingleMaxDeductionAmount);
                }


                //判断总份额-金额
                if (_rule.ActivityTotalAmount > 0)
                {
                    deductionAmount = Math.Min(deductionAmount, _rule.ActivityTotalAmount - _rule.OrderTotalAmount);
                    if (deductionAmount > 0)
                    {

                    }
                    else
                    {
                        ruleResDic.Add(_rule.ID, new PointDeductionCheckResponse()
                        {
                            Code = 0,
                            Message = "活动已结束",
                        });
                        continue;
                    }
                }
                //判断当日份额-金额
                if (_rule.HasSingeTotalAmountLimit == true)
                {
                    if (_rule.SingeTotalAmountLimit.HasValue && _rule.SingeTotalAmountLimit.Value > 0)
                    {

                        deductionAmount = Math.Min(deductionAmount, _rule.SingeTotalAmountLimit.Value - _rule.SingeTotalAmount);
                        if (deductionAmount > 0)
                        {

                        }
                        else
                        {
                            ruleResDic.Add(_rule.ID, new PointDeductionCheckResponse()
                            {
                                Code = 0,
                                Message = "今日活动已结束",
                            });
                            continue;
                        }
                    }
                }

                //消耗积分
                var useBonus = (double)Math.Ceiling((decimal)(deductionAmount * _cardRule.CashInRatio));
                //最低消耗积分
                var useBonusMin = (double)Math.Ceiling((decimal)(_cardRule.SingleMinDeductionAmount * _cardRule.CashInRatio));
                //剩余积分
                var bonus = mallcardRes.Data.Bonus - useBonus;


                ruleResDic.Add(_rule.ID, new PointDeductionCheckResponse()
                {
                    Code = 1,
                    Data = new PointDeductionCheckResponseData()
                    {
                        RuleID = _rule.ID,
                        RuleTitle = _rule.ActivityName,
                        CardTitle = _cardRule.CardTitle,
                        DeductionAmountMin = _cardRule.SingleMinDeductionAmount,
                        DeductionAmount = deductionAmount,
                        UseBonusMin = useBonusMin,
                        UseBonus = useBonus,
                        Bonus = bonus,
                        CashInRatio = _cardRule.CashInRatio,
                    }
                });
            }

            //存在可抵扣规则
            if (ruleResDic.Count > 0)
            {
                var ruleIds = ruleResDic.Where(o => o.Value.Code == 1).Select(o => o.Key);

                if (ruleIds.Count() == 0)
                {
                    //无可抵扣规则
                    //返回更新时间最新的规则计算结果
                    return ruleResDic[cardRules.OrderByDescending(o => o.UpdateTime).First().ID];
                }

                var rule = cardRules.Where(o => ruleIds.Contains(o.ID)).OrderByDescending(o => o.UpdateTime).First();
                return ruleResDic[rule.ID];
            }
            else
            {
                res.Code = 0;
                res.Message = "当前无有效活动";
                return res;
            }

            #region 旧计算

            ////最新生效规则
            //var rule = cardRules.OrderByDescending(o => o.UpdateTime).First();
            //var cardRule = rule.CardRules.Find(o => o.CardId == mallcardRes.Data.CardTypeID.Value);

            ////判断当日份额
            //if (rule.HasSingeTotalNumber == true && rule.SingeTotalNumber.HasValue == true && rule.SingeTotalNumber.Value > 0)
            //{
            //    var _todayCount = await recordRepo.TodayCount(request.MallID, rule.ID);
            //    if (_todayCount >= rule.SingeTotalNumber.Value)
            //    {
            //        res.Code = 0;
            //        res.Message = "今日活动已结束";
            //        return res;
            //    }
            //}
            //if (rule.HasSingeTotalAmount == true && rule.SingeTotalAmount.HasValue == true && rule.SingeTotalAmount.Value > 0)
            //{
            //    var _todayDeductionAmountCount = await recordRepo.TodayDeductionAmountCount(request.MallID, rule.ID);
            //    if (_todayDeductionAmountCount >= rule.SingeTotalAmount.Value)
            //    {
            //        res.Code = 0;
            //        res.Message = "今日活动已结束";
            //        return res;
            //    }
            //}


            ////判断卡级今日份额
            //var todayCount = await recordRepo.TodayCount(request.MallID, rule.ID, mallcardRes.Data.UID);
            //if (cardRule.CashNumberLimit > 0 && todayCount >= cardRule.CashNumberLimit)
            //{
            //    res.Code = 0;
            //    res.Message = "已达到最大抵扣上限";
            //    return res;
            //}
            //var todayDeductionAmountCount = await recordRepo.TodayDeductionAmountCount(request.MallID, rule.ID, mallcardRes.Data.UID);
            //if (cardRule.CreditLimit > 0 && todayDeductionAmountCount >= cardRule.CreditLimit)
            //{
            //    res.Code = 0;
            //    res.Message = "已达到最大抵扣上限";
            //    return res;
            //}
            ////判断店铺今日份额
            //var todayShopCount = await recordRepo.TodayCount(request.MallID, rule.ID, mallcardRes.Data.UID, request.ShopID);
            //if (cardRule.SingleShopNumberLimit > 0 && todayShopCount >= cardRule.SingleShopNumberLimit)
            //{
            //    res.Code = 0;
            //    res.Message = "已达该店最大抵扣上限";
            //    return res;
            //}
            //var todayShopDeductionAmountCount = await recordRepo.TodayDeductionAmountCount(request.MallID, rule.ID, mallcardRes.Data.UID, request.ShopID);
            //if (cardRule.SingleShopCreditLimit > 0 && todayShopDeductionAmountCount >= cardRule.SingleShopCreditLimit)
            //{
            //    res.Code = 0;
            //    res.Message = "已达该店最大抵扣上限";
            //    return res;
            //}

            ////计算抵扣
            ////订单最大抵扣金额
            //var orderDeduction = rule.OrderDeductionRatio * request.Amount / 100;
            ////积分最多抵扣金额
            //var maxDeduction = mallcardRes.Data.Bonus / cardRule.CashInRatio;

            //if (cardRule.SingleMinDeductionAmount > 0 && orderDeduction < cardRule.SingleMinDeductionAmount)
            //{
            //    res.Code = 0;
            //    res.Message = "笔单价不足";
            //    res.Data = new PointDeductionCheckResponseData()
            //    {
            //        DeductionAmount = orderDeduction
            //    };
            //    return res;
            //}
            //if (cardRule.SingleMinDeductionAmount > 0 && maxDeduction < cardRule.SingleMinDeductionAmount)
            //{
            //    res.Code = 0;
            //    res.Message = "积分不足";
            //    res.Data = new PointDeductionCheckResponseData()
            //    {
            //        Bonus = mallcardRes.Data.Bonus
            //    };
            //    return res;
            //}
            ////应抵扣金额
            //var deductionAmount = Math.Min(orderDeduction, maxDeduction);
            ////保留两位小数
            //deductionAmount = Math.Round(deductionAmount, 2);
            ////单笔抵扣金额
            //if (cardRule.SingleMaxDeductionAmount > 0)
            //{
            //    deductionAmount = Math.Min(deductionAmount, cardRule.SingleMaxDeductionAmount);
            //}
            ////消耗积分
            //var useBonus = Math.Ceiling(deductionAmount * cardRule.CashInRatio);
            ////剩余积分
            //var bonus = mallcardRes.Data.Bonus - useBonus;

            //res.Data = new PointDeductionCheckResponseData()
            //{
            //    RuleID = rule.ID,
            //    RuleTitle = rule.ActivityName,
            //    CardTitle = cardRule.CardTitle,
            //    DeductionAmount = deductionAmount,
            //    UseBonus = useBonus,
            //    Bonus = bonus,
            //    CashInRatio = cardRule.CashInRatio,
            //};

            #endregion
        }
        /// <summary>
        /// 积分抵现检查
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<PointDeductionCheckResponse> CheckOpenAPI(PointDeductionCheckRequest request)
        {
            var isEnableDynamic = await IsEnableDynamicMallcardNo(request.MallID, nameof(CheckOpenAPI));
            var isFloorAmount = await IsCheckFloorAmount(request.MallID);
            var res = await commonService.GetMallCardAndUser(request.MallID, request.CardNo, true, isEnableDynamic);
            //获取会员信息失败
            if (res.Item1 == false)
            {
                return new PointDeductionCheckResponse()
                {
                    Code = res.Item3.Code
                };
            }
            return await Check(request, res.Item3, isFloorAmount);
        }

        /// <summary>
        /// 积分抵现
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<PointDeductionUseResponse> UseOpenAPI(PointDeductionUseRequest request)
        {
            var res = new PointDeductionUseResponse();
            var isEnableDynamic = await IsEnableDynamicMallcardNo(request.MallID, nameof(UseOpenAPI));
            var userAndMallcardRes = await commonService.GetMallCardAndUser(request.MallID, request.CardNo, true, isEnableDynamic);
            //获取会员信息失败
            if (userAndMallcardRes.Item1 == false)
            {
                return new PointDeductionUseResponse()
                {
                    Code = userAndMallcardRes.Item3.Code
                };
            }
            var userRes = userAndMallcardRes.Item2;
            var mallcardRes = userAndMallcardRes.Item3;
            if (mallcardRes.Code != 1)
            {
                res.Code = mallcardRes.Code;
                res.Message = mallcardRes.Message;
                return res;
            }
            if (userRes.Code != 1)
            {
                return new PointDeductionUseResponse()
                {
                    Code = userRes.Code,
                    Message = userRes.Message,
                };
            }
            //判重
            var _record = await recordRepo.GetAsync(o => o.ConsumeOrderNo == request.TradeSerialNo);
            if (_record != null)
            {
                var _r = await ruleRepo.GetAsync(o => o.MallID == _record.MallID && o.ID == _record.RuleID);
                res.Code = 3;
                res.Data = new PointDeductionUseResponseData()
                {
                    RuleID = _record.RuleID,
                    RuleTitle = _r.ActivityName,
                    CardTitle = _record.MallCardTitle,
                    DeductionAmount = _record.DeductionAmount,
                    UseBonus = _record.UseBonus,
                    Bonus = mallcardRes.Data.Bonus,
                };
                return res;
            }

            //使用redis锁
            string redisLockKey = UseRedisLockKey + request.MallID;
            bool lockFlag = await RedisLock(redisLockKey);
            if (lockFlag == false)
            {
                res.Code = -1;
                res.Message = "系统繁忙";
                return res;
            }

            //判重-二次
            _record = await recordRepo.GetAsync(o => o.ConsumeOrderNo == request.TradeSerialNo);
            if (_record != null)
            {
                var _r = await ruleRepo.GetAsync(o => o.MallID == _record.MallID && o.ID == _record.RuleID);
                res.Code = 3;
                res.Data = new PointDeductionUseResponseData()
                {
                    RuleID = _record.RuleID,
                    RuleTitle = _r.ActivityName,
                    CardTitle = _record.MallCardTitle,
                    DeductionAmount = _record.DeductionAmount,
                    UseBonus = _record.UseBonus,
                    Bonus = mallcardRes.Data.Bonus,
                };
            }
            else
            {

                //当前时间点
                DateTime now = DateTime.Now;
                //先检查抵扣规则
                var checkRes = await Check(request, mallcardRes);

                if (checkRes.Code != 1)
                {
                    res.Code = checkRes.Code;
                    res.Message = checkRes.Message;
                    return res;
                }

                //对比参数
                if (request.RuleID != checkRes.Data.RuleID)
                {
                    res.Code = 0;
                    res.Message = "活动已结束";
                    return res;
                }
                if (request.DeductionAmount > checkRes.Data.DeductionAmount)
                {
                    res.Code = 0;
                    res.Message = "传入金额超过可抵扣上限";
                    return res;
                }
                //计算消耗积分数
                var bonus = (double)Math.Ceiling((decimal)(request.DeductionAmount * checkRes.Data.CashInRatio));
                var mallcard = mallcardRes.Data;
                //扣减积分
                var bonusOrderNo = $"PD_{request.TradeSerialNo}";
                var bonusModifyRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.ModifyVipBonusAsync(new ClientUser.Service.ContractModel.BonusPostRequest()
                {
                    MallID = request.MallID,
                    UserID = userRes.Data.ID,
                    Bonus = 0 - bonus,
                    BonusAction = ClientUser.Enum.BonusAction.Cost_Rede,
                    Reason = request.ShopName,
                    //Reason = $"定制积分抵现_【{checkRes.Data.RuleID}】",
                    BonusTime = now,
                    RefID = bonusOrderNo,
                });
                if (bonusModifyRes.Code == 1)
                {
                    var record = new PointDeductionRecord()
                    {
                        MallID = request.MallID,
                        CardNo = mallcard.CardNo,
                        Mobile = mallcard.Mobile,
                        UID = userRes.Data.ID,
                        NickName = userRes.Data.NickName,
                        ShopID = request.ShopID,
                        ShopName = request.ShopName,
                        ConsumeOrderNo = request.TradeSerialNo,
                        MallCardTitle = mallcard.CardTitle,
                        MallCardTypeID = mallcard.CardTypeID.Value,
                        RuleID = checkRes.Data.RuleID,
                        Amount = request.Amount,
                        DeductionAmount = request.DeductionAmount,
                        UseBonus = bonus,
                        BonusOrderNo = bonusOrderNo,
                    };
                    await recordRepo.Save(record, now);

                    res.Data = new PointDeductionUseResponseData()
                    {
                        RuleID = checkRes.Data.RuleID,
                        RuleTitle = checkRes.Data.RuleTitle,
                        CardTitle = checkRes.Data.CardTitle,
                        DeductionAmount = request.DeductionAmount,
                        UseBonus = bonus,
                        Bonus = bonusModifyRes.Data.Bonus,
                    };

                    //更新累计金额及笔数
                    await ruleRepo.UpdateBySingleDeduction(checkRes.Data.RuleID, request.DeductionAmount, now);
                }
                else
                {
                    res.Code = bonusModifyRes.Code;
                    res.Message = bonusModifyRes.Message;
                }
            }
            //Redis解锁
            await RedisUnLock(redisLockKey);
            return res;
        }

        /// <summary>
        /// 积分抵现 - 退回
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<PointDeductionReturnResponse> ReturnOpenAPI(PointDeductionReturnRequest request)
        {
            var res = new PointDeductionReturnResponse();
            var isEnableDynamic = await IsEnableDynamicMallcardNo(request.MallID, nameof(ReturnOpenAPI));
            var userAndMallcardRes = await commonService.GetMallCardAndUser(request.MallID, request.CardNo, true, isEnableDynamic);
            //获取会员信息失败
            if (userAndMallcardRes.Item1 == false)
            {
                return new PointDeductionReturnResponse()
                {
                    Code = userAndMallcardRes.Item3.Code
                };
            }
            var userRes = userAndMallcardRes.Item2;
            var mallcardRes = userAndMallcardRes.Item3;
            if (mallcardRes.Code != 1)
            {
                res.Code = mallcardRes.Code;
                res.Message = mallcardRes.Message;
                return res;
            }
            if (userRes.Code != 1)
            {
                res.Code = userRes.Code;
                res.Message = userRes.Message;
                return res;
            }

            //判重
            var _record = await recordRepo.GetAsync(o => o.ReturnOrderNo == request.TransID);
            if (_record != null)
            {
                if (_record.IsReturn == false)
                {
                    var _r = await ruleRepo.GetAsync(o => o.MallID == _record.MallID && o.ID == _record.RuleID);
                    res.Code = 3;
                    res.Data = new PointDeductionReturnResponseData()
                    {
                        RuleID = _record.RuleID,
                        RuleTitle = _r.ActivityName,
                        CardTitle = _record.MallCardTitle,
                        DeductionAmount = _record.DeductionAmount,
                        UseBonus = _record.UseBonus,
                        Bonus = mallcardRes.Data.Bonus,
                    };
                    return res;
                }
                else
                {
                    res.Code = 0;
                    res.Message = "该笔交易已退回";
                    return res;
                }
            }

            //使用redis锁
            string redisLockKey = ReturnRedisLockKey + request.MallID;
            bool lockFlag = await RedisLock(redisLockKey);
            if (lockFlag == false)
            {
                res.Code = -1;
                res.Message = "系统繁忙";
                return res;
            }

            #region 业务主体

            var record = await recordRepo.GetAsync(o => o.MallID == request.MallID && o.ShopID == request.ShopID && o.UID == userRes.Data.ID && o.ConsumeOrderNo == request.TradeSerialNo);
            if (record == null)
            {
                res.Code = 0;
                res.Message = "未找到扣减订单";
            }
            else
            {

                var rule = await ruleRepo.GetAsync(o => o.MallID == record.MallID && o.ID == record.RuleID);
                if (record.IsReturn == false)
                {
                    //积分回退
                    var returnBonusOrderNo = $"PD_R_{request.TransID}";
                    var bonusModifyRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.ModifyVipBonusAsync(new ClientUser.Service.ContractModel.BonusPostRequest()
                    {
                        MallID = request.MallID,
                        UserID = record.UID,
                        Bonus = record.UseBonus,
                        BonusAction = ClientUser.Enum.BonusAction.Cost_Rede,
                        Reason = $"{record.ShopName}-退回",
                        //Reason = $"积分抵现下消费-退回",
                        BonusTime = DateTime.Now,
                        RefID = returnBonusOrderNo,
                    });
                    if (bonusModifyRes.Code == 1)
                    {
                        record.IsReturn = true;
                        record.ReturnOrderNo = request.TransID;
                        record.ReturnBonusOrderNo = returnBonusOrderNo;

                        await recordRepo.Save(record);
                        res.Data = new PointDeductionReturnResponseData()
                        {
                            RuleID = record.RuleID,
                            RuleTitle = (rule ?? new Entity.BJHJ.IntegralDeductionRule()).ActivityName,
                            CardTitle = record.MallCardTitle,
                            DeductionAmount = record.DeductionAmount,
                            UseBonus = record.UseBonus,
                            Bonus = bonusModifyRes.Data.Bonus,
                        };
                    }
                    else
                    {
                        //积分操作失败
                        res.Code = bonusModifyRes.Code;
                        res.Message = bonusModifyRes.Message;
                    }
                }
                else
                {
                    res.Code = 3;
                    res.Data = new PointDeductionReturnResponseData()
                    {
                        RuleID = record.RuleID,
                        RuleTitle = rule.ActivityName,
                        CardTitle = record.MallCardTitle,
                        DeductionAmount = record.DeductionAmount,
                        UseBonus = record.UseBonus,
                        Bonus = mallcardRes.Data.Bonus,
                    };

                }
            }

            #endregion

            //Redis解锁
            await RedisUnLock(redisLockKey);

            return res;
        }

        /// <summary>
        /// 定时任务 - 规则统计
        /// </summary>
        /// <returns></returns>
        public async Task RuleOrderInfoStatisticsJob()
        {
            var rules = await ruleRepo.GetAllActiveList();
            foreach (var rule in rules)
            {
                await ruleRepo.UpdateRuleStatisticsData(rule.ID);
            }
        }

        /// <summary>
        /// 是否开启动态会员码
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="action"></param>
        /// <returns></returns>
        private static async Task<bool> IsEnableDynamicMallcardNo(long mallId, string action)
        {
            var exConfigRes = await MallExtentionConfigService.GetMallExtentionConfig(new ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
            {
                MallID = mallId,
                ConfigKey = ExMallConfig_DynamicMallCardCode,
            });
            if (exConfigRes.Code == 1 && exConfigRes.Data != null && string.IsNullOrWhiteSpace(exConfigRes.Data.ConfigValue) == false)
            {
                var actionList = Newtonsoft.Json.JsonConvert.DeserializeObject<List<string>>(exConfigRes.Data.ConfigValue);
                if (actionList.Contains(action))
                {
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// 是否开启整数返回模式
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        private static async Task<bool> IsCheckFloorAmount(long mallId)
        {
            var exConfigRes = await MallExtentionConfigService.GetMallExtentionConfig(new ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
            {
                MallID = mallId,
                ConfigKey = ExMallConfig_PointDeductionCheckFloorAmount,
            });
            if (exConfigRes.Code == 1 && exConfigRes.Data != null && string.IsNullOrWhiteSpace(exConfigRes.Data.ConfigValue) == false)
            {
                return exConfigRes.Data.ConfigValue.ToLower() == "true";
            }
            return false;
        }
    }
}
