using Mc.Park.Entity;
using Mc.Park.Entity.dingzhi;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Discount.Service
{
    public class JFServiceBase : BaseDiscountService
    {
        private int discountType = 4;

        protected async Task<Tuple<int, string>> CheckUserLimit(JDCarCouponRightSet set, long uid, bool isNeedQuery, string rightId, string orderTradeNo, string plateNo, string discountName = "")
        {
            Tuple<int, string> res = new Tuple<int, string>(0, "");
            try
            {
                DateTime now = DateTime.Now;
                DateTime startTime = set.StartTime;
                DateTime endTime = set.EndTime.AddDays(1).AddSeconds(-1);
                if (set.StoreCount <= 0)
                {
                    return new Tuple<int, string>(1100, "券库存不足");
                }
                if (now < startTime || now > endTime)
                {
                    return new Tuple<int, string>(1100, "不在有效期内");
                }
                if (set.LimitType == 0)
                {
                    if (!string.IsNullOrWhiteSpace(rightId))
                    {
                        // 检查下券库存
                        string value_1 = set.MallID.ToString() + "_" + set.ParkID.ToString();
                        string prefix_1 = "JDCarCheckCouponUsedInfo";
                        if (LockTakeWait(prefix_1, value_1, 1))
                        {
                            try
                            {
                                var resultCoupon = await jdCarCouponRightSetRepo.FindOneAndUpdateAsync(x => x.ID == set.ID && x.StoreCount > 0, x => x.Inc(m => m.StoreCount, -1));
                                if (null == resultCoupon)
                                {
                                    await jmRightUseInfoRepo.FindOneAndUpdateAsync(x => x.ID == rightId, x => x.Set(m => m.Status, Enum.Status.Deleted).Set(m => m.DiscountName, "核销失败，券已售完"));
                                    return new Tuple<int, string>(1100, "核销失败，券已售完");
                                }
                                var voucherId = $"{set.VoucherCoupons[0].CardVoucherRealID}|{set.VoucherCoupons[0].ID}|{set.VoucherCoupons[0].Type}";
                                // 核销补齐一些参数
                                await jmRightUseInfoRepo.FindOneAndUpdateAsync(x => x.ID == rightId && x.MallID == set.MallID && x.ParkID == set.ParkID
                                , x => x.Set(m => m.Status, Enum.Status.Freezed)
                                .Set(m => m.RightID, voucherId)
                                .Set(m => m.UpdateTime, DateTime.Now).Set(m => m.OrderTradeNo, orderTradeNo).Set(m => m.PlateNo, plateNo));
                                return new Tuple<int, string>(1, rightId);
                            }
                            catch (Exception exx)
                            {
                                return new Tuple<int, string>(1100, exx.Message);
                            }
                            finally
                            {
                                Cache.QualificationDiscountCache.Instance.LockRelease(value_1, prefix_1);
                            }
                        }
                        else
                        {
                            return new Tuple<int, string>(1100, "核销失败，请重新尝试！");
                        }
                    }
                    else
                    {
                        // 可使用，生成可使用记录
                        var useInfo = await InsertDiscountUseInfo(set, uid, discountName);
                        return new Tuple<int, string>(1, useInfo.ID);
                    }
                } 
                else if (set.LimitType == 1 || set.LimitType == 2)
                {
                    string value = uid.ToString();
                    string prefix = "JDCarCheckDiscountUsedInfo";
                    if (LockTakeWait(prefix, value, 1))
                    {
                        try
                        {
                            if (set.LimitType == 1)
                            {
                                DateTime startTime_1 = now.Date;
                                DateTime endTime_1 = now.AddDays(1).AddSeconds(-1);
                                var useRecord = await jmRightUseInfoRepo.GetListByTypeWithUID(set.MallID, set.ParkID, uid, startTime_1, endTime_1, orderTradeNo: orderTradeNo, discountType: discountType);
                                if (useRecord?.Count >= set.DayLimitValue)
                                {
                                    return new Tuple<int, string>(1101, $"每日限制次数已达({useRecord?.Count}|{set.DayLimitValue})");
                                }
                            }
                            else if (set.LimitType == 2)
                            {
                                DateTime startTime_1 = startTime;
                                // 重购设置，通过更改开启时间
                                startTime_1 = set.LimitBuyTime;
                                DateTime endTime_1 = endTime;
                                var useRecord = await jmRightUseInfoRepo.GetListByTypeWithUID(set.MallID, set.ParkID, uid, startTime_1, endTime_1, orderTradeNo: orderTradeNo, discountType: discountType);
                                if (useRecord?.Count >= set.LimitValue)
                                {
                                    return new Tuple<int, string>(1102, $"活动期间限制次数已达({useRecord?.Count}|{set.LimitValue})");
                                }
                            }
                            if (isNeedQuery)
                            {
                                var rightModel = await jmRightUseInfoRepo.GetModelByUID(set.MallID, set.ParkID, uid);
                                if (rightModel != null)
                                {
                                    return new Tuple<int, string>(1, rightModel.ID);
                                }
                            }
                            if (!string.IsNullOrWhiteSpace(rightId))
                            {
                                // 检查下券库存
                                string value_1 = set.MallID.ToString() + "_" + set.ParkID.ToString();
                                string prefix_1 = "JDCarCheckCouponUsedInfo";
                                if (LockTakeWait(prefix_1, value_1, 1))
                                {
                                    try
                                    {
                                        var resultCoupon = await jdCarCouponRightSetRepo.FindOneAndUpdateAsync(x => x.ID == set.ID && x.StoreCount > 0, x => x.Inc(m => m.StoreCount, -1));
                                        if (null == resultCoupon)
                                        {
                                            await jmRightUseInfoRepo.FindOneAndUpdateAsync(x => x.ID == rightId, x => x.Set(m => m.Status, Enum.Status.Deleted).Set(m => m.DiscountName, "核销失败，券已售完"));
                                            return new Tuple<int, string>(1100, "核销失败，券已售完");
                                        }
                                        var voucherId = $"{set.VoucherCoupons[0].CardVoucherRealID}|{set.VoucherCoupons[0].ID}|{set.VoucherCoupons[0].Type}";
                                        // 核销补齐一些参数
                                        await jmRightUseInfoRepo.FindOneAndUpdateAsync(x => x.ID == rightId && x.MallID == set.MallID && x.ParkID == set.ParkID
                                        , x => x.Set(m => m.Status, Enum.Status.Freezed)
                                        .Set(m => m.RightID, voucherId)
                                        .Set(m => m.UpdateTime, DateTime.Now).Set(m => m.OrderTradeNo, orderTradeNo).Set(m => m.PlateNo, plateNo));
                                        return new Tuple<int, string>(1, rightId);
                                    }
                                    catch (Exception exx) {
                                        return new Tuple<int, string>(1100, exx.Message);
                                    }
                                    finally
                                    {
                                        Cache.QualificationDiscountCache.Instance.LockRelease(value, prefix);
                                        Cache.QualificationDiscountCache.Instance.LockRelease(value_1, prefix_1);
                                    }
                                }
                                else
                                {
                                    return new Tuple<int, string>(1100, "核销失败，请重新尝试！");
                                }
                            }
                            else
                            {
                                // 可使用，生成可使用记录
                                var useInfo = await InsertDiscountUseInfo(set, uid, discountName);
                                return new Tuple<int, string>(1, useInfo.ID);
                            }
                        }
                        catch (Exception){}
                        finally
                        {
                            Cache.QualificationDiscountCache.Instance.LockRelease(value, prefix);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return new Tuple<int, string>(1100, ex.Message);
            }
            return res;
        }

        protected async Task<JMRightUseInfo> InsertDiscountUseInfo(JDCarCouponRightSet set, long uid, string name)
        {
            JMRightUseInfo useInfo = new JMRightUseInfo();
            useInfo.MallID = set.MallID;
            useInfo.ParkID = set.ParkID;
            useInfo.UID = uid;
            useInfo.Identify = set.Price.ToString();
            useInfo.DiscountType = discountType;
            useInfo.Status = Park.Enum.Status.Normal;
            useInfo.CreateTime = DateTime.Now;
            useInfo.DiscountName = name;
            await jmRightUseInfoRepo.InsertAsync(useInfo);
            return useInfo;
        }

        protected async Task<bool> RollBackRight(ParkFeeOrder order)
        {
            JDCarCouponRightSet set = await jdCarCouponRightSetRepo.GetModel(order.MallID, order.ParkID);
            if (null != set)
            {
                // 检查下券库存
                string value_1 = set.MallID.ToString() + "_" + set.ParkID.ToString();
                string prefix_1 = "JDCarCheckCouponUsedInfo";
                if (LockTakeWait(prefix_1, value_1, 2))
                {
                    try
                    {
                        await jdCarCouponRightSetRepo.FindOneAndUpdateAsync(x => x.ID == set.ID, x => x.Inc(m => m.StoreCount, 1));
                        return true;
                    }
                    catch (Exception ex){
                        return false;
                    }
                    finally
                    {
                        Cache.QualificationDiscountCache.Instance.LockRelease(value_1, prefix_1);
                    }
                }
            }
            return false;
        }

        private bool LockTakeWait(string prefix, string value, int lockExpirySeconds = 1, double waitLockSeconds = 1.1)
        {
            //间隔等待50毫秒
            int waitIntervalMs = 50;

            DateTime begin = DateTime.Now;

            while (true)
            {
                //循环获取取锁
                if (Cache.QualificationDiscountCache.Instance.LockTake(value, prefix, lockExpirySeconds))
                {
                    return true;
                }

                //不等待锁则返回
                if (waitLockSeconds == 0) break;

                //超过等待时间，则不再等待
                if ((DateTime.Now - begin).TotalSeconds >= waitLockSeconds) break;

                System.Threading.Thread.Sleep(waitIntervalMs);
            }
            return false;

        }
    }
}
