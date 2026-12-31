using Mc.Coupon.API.ContractModel.DTO.V1.PutIn;
using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.JMJT;
using Mc.Custom.MP.Repository;
using MongoDB.Driver;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Business
{
    public class JMJTPunchCardActivityBusiness: BaseBusiness
    {

        private MLong_CustomRepostory<ClockInActivity> ClockInActivityRepostory => RepositoryContainer.Resolve<MLong_CustomRepostory<ClockInActivity>>();
        private MLong_CustomRepostory<ClockInPalce> ClockInPalceRepostory => RepositoryContainer.Resolve<MLong_CustomRepostory<ClockInPalce>>();
        private MLong_CustomRepostory<ClockInAnnal> ClockInAnnalRepostory => RepositoryContainer.Resolve<MLong_CustomRepostory<ClockInAnnal>>();
        AutoIncrementedRepository autoIncrementedRepository => RepositoryContainer.Resolve<AutoIncrementedRepository>();


        public async Task<Tuple<List<ClockInActivity>, long>> ActicityList(long mallid, DateTime? begin, DateTime? end,string Name, int pageIndex = 1, int pageSize = 10)
        {

            List<FilterDefinition<ClockInActivity>> filterList = new List<FilterDefinition<ClockInActivity>>();
            filterList.Add(MLong_CustomRepostory<ClockInActivity>.Filter.Eq(x => x.MallID, mallid));
            filterList.Add(MLong_CustomRepostory<ClockInActivity>.Filter.Eq(x => x.IsDel, false));
            if (begin.HasValue && end.HasValue)
            {
                filterList.Add(MLong_CustomRepostory<ClockInActivity>.Filter.Gte(x => x.Begin, begin));
                filterList.Add(MLong_CustomRepostory<ClockInActivity>.Filter.Lte(x => x.End, end));
            }
            if (!string.IsNullOrEmpty(Name))
            {
                filterList.Add(MLong_CustomRepostory<ClockInActivity>.Filter.Where(x => x.ActivityName.Contains(Name)));
            }
            var filter = MLong_CustomRepostory<ClockInActivity>.Filter.And(filterList);


            long count = await ClockInActivityRepostory.CountAsync(filter);
            var result = await ClockInActivityRepostory.GetListAsync(filter, null, MLong_CustomRepostory<ClockInActivity>.Sort.Descending(x => x.CreateTime), pageSize, (pageIndex - 1) * pageSize);
            return new Tuple<List<ClockInActivity>, long>(result, count);
        }

        public async Task<Tuple<ClockInActivity, string>> GetByid(long? id)
        {
            if (!id.HasValue)
            {
                return new Tuple<ClockInActivity, string>(new ClockInActivity(),string.Empty);
            }
            try
            {
                var result = await ClockInActivityRepostory.GetAsync(x => x.ID == id);
                return new Tuple<ClockInActivity, string>(result, string.Empty);
            }
            catch (Exception ex)
            {
                return new Tuple<ClockInActivity, string>(null, $"获取详情异常：{ex.Message}");
            }
        }

        public async Task<List<ClockInPalce>> ClockInPalceTab(long clockInActivityId)
        {
            var list= await ClockInPalceRepostory.GetListAsync(x => x.ClockInActivityId == clockInActivityId  && x.IsDel == false);
            return list;
        }

        public async Task<Tuple<bool, string>> SaveActicity(ClockInActivity entity)
        {
            try
            {
                entity = DefaultVal<ClockInActivity>(entity);
                var cindex = 1;
                if (entity.ID > 0)
                {
                    var inviteInfo= await ClockInActivityRepostory.GetAsync(x => x.ID == entity.ID);
                    entity.ActivityNo = inviteInfo.ActivityNo;
                    // 券相关操作
                    if (!entity.IsRewardCoupon)
                    {
                        if (inviteInfo.IsRewardCoupon)
                        {
                            entity.CouponRuleList = inviteInfo.CouponRuleList;
                            entity.CouponRuleList.ForEach(item =>
                            {
                                item.UpdatePutInCount -= item.RemainCount;
                            });
                        }
                        else
                        {
                            entity.CouponRuleList = new List<Entity.PutInCoupon>();
                        }
                    }
                    if (entity.CouponRuleList.Count > 0)
                    {
                        // 调整库存
                        var updateCoupons = entity.CouponRuleList.Where(e => e.UpdatePutInCount.HasValue && e.UpdatePutInCount.Value != 0).ToList();
                        if (updateCoupons != null && updateCoupons.Count > 0)
                        {
                            var updatePutInCoupons = updateCoupons.Select(e =>
                            {
                                return new PutInCouponEntity
                                {
                                    ID = e.PutID,
                                    CardVoucherRuleID = e.RuleID,
                                    EDMaxGet = e.RemainCount + e.UpdatePutInCount.Value,
                                    EPMaxGet = e.RemainCount + e.UpdatePutInCount.Value,
                                    IsEPMaxGetInfinite = true,
                                    IsEDMaxGetInfinite = true,
                                    PutInChannelID = 18,
                                    StoreCount = e.UpdatePutInCount.Value,
                                    ThirdPartyID = entity.ActivityNo,
                                    ThirdPartyItemID = (cindex++),
                                    ThirdPartyName = entity.ActivityName,
                                    Type = CouponCenter.Enum.CardVoucherType.Coupon
                                };
                            }).ToList();
                            // 券投放操作
                            var updatePutInRes = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.PutInCouponBatch(new PutInCouponsParam
                            {
                                UpdatePutInCoupon = updatePutInCoupons,
                                MallID = entity.MallID,
                                UserID = CurrentUser.UserId,
                                UserName = CurrentUser.UserName,
                            });
                            if (updatePutInRes.Code == Coupon.API.ClientCode.APIClientCode.Success)
                            {
                                if (!string.IsNullOrEmpty(updatePutInRes.Data.FailKey))
                                {
                                    return new Tuple<bool, string>(false, $"券投放失败{updatePutInRes.Message}");
                                }
                                foreach (var putInData in updatePutInRes.Data.ItemResult.Values)
                                {
                                    var putInCoupon = updateCoupons.FirstOrDefault(e => e.RuleID == putInData.CardVoucherRuleID);
                                    putInCoupon.RemainCount += putInCoupon.UpdatePutInCount.Value;
                                }
                            }
                            else
                            {
                                return new Tuple<bool, string>(false, $"券投放库存修改失败{updatePutInRes.Message}");
                            }
                        }

                        // 新增投放券
                        var addCoupons = entity.CouponRuleList.Where(e => e.PutID <= 0).ToList();
                        if (addCoupons != null && addCoupons.Count > 0)
                        {
                            var putInCoupons = addCoupons.Select(e =>
                            {
                                return new PutInCouponEntity
                                {
                                    CardVoucherRuleID = e.RuleID,
                                    EDMaxGet = e.PutInCount,
                                    EPMaxGet = e.PutInCount,
                                    IsEPMaxGetInfinite = true,
                                    IsEDMaxGetInfinite = true,
                                    PutInChannelID = 18,
                                    StoreCount = e.PutInCount,
                                    ThirdPartyID = entity.ActivityNo,
                                    ThirdPartyItemID = (cindex++),
                                    ThirdPartyName = entity.ActivityName,
                                    Type = CouponCenter.Enum.CardVoucherType.Coupon
                                };
                            }).ToList();
                            // 券投放操作
                            var putInRes = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.PutInCouponBatch(new PutInCouponsParam
                            {
                                AddPutInCoupon = putInCoupons,
                                MallID = entity.MallID,
                                UserID = CurrentUser.UserId,
                                UserName = CurrentUser.UserName,
                            });
                            if (putInRes.Code == Coupon.API.ClientCode.APIClientCode.Success)
                            {
                                if (!string.IsNullOrEmpty(putInRes.Data.FailKey))
                                {
                                    return new Tuple<bool, string>(false, $"券投放失败{putInRes.Message}");
                                }
                                foreach (var putInData in putInRes.Data.ItemResult.Values)
                                {
                                    var putInCoupon = addCoupons.FirstOrDefault(e => e.RuleID == putInData.CardVoucherRuleID);
                                    putInCoupon.PutID = putInData.PutInID;
                                }
                            }
                            else
                            {
                                return new Tuple<bool, string>(false, $"券投放失败{putInRes.Message}");
                            }
                        }
                    }
                    await ClockInActivityRepostory.UpdateOneAsync(x => x.ID == entity.ID, entity);
                }
                else
                {
                    entity.ActivityNo = await autoIncrementedRepository.GetSerialNumberWidthMallID(nameof(ClockInActivity), "ActivityNo", entity.MallID);
                    if (entity.IsRewardCoupon)
                    {
                        var putInCoupons = entity.CouponRuleList.Select(e =>
                        {
                            return new PutInCouponEntity
                            {
                                CardVoucherRuleID = e.RuleID,
                                EDMaxGet = e.PutInCount,
                                EPMaxGet = e.PutInCount,
                                IsEPMaxGetInfinite = true,
                                IsEDMaxGetInfinite = true,
                                PutInChannelID = 18,
                                StoreCount = e.PutInCount,
                                ThirdPartyID = entity.ActivityNo,
                                ThirdPartyItemID = (cindex++),
                                ThirdPartyName = entity.ActivityName,
                                Type = CouponCenter.Enum.CardVoucherType.Coupon
                            };
                        }).ToList();

                        // 券投放操作
                        var putInRes = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.PutInCouponBatch(new PutInCouponsParam
                        {
                            AddPutInCoupon = putInCoupons,
                            MallID = entity.MallID,
                            UserID = CurrentUser.UserId,
                            UserName = CurrentUser.UserName,
                        });
                        if (putInRes.Code == Coupon.API.ClientCode.APIClientCode.Success)
                        {
                            if (!string.IsNullOrEmpty(putInRes.Data.FailKey))
                            {
                                return new Tuple<bool, string>(false, $"券投放失败{putInRes.Message}");
                            }
                            foreach (var putInData in putInRes.Data.ItemResult.Values)
                            {
                                var putInCoupon = entity.CouponRuleList.FirstOrDefault(e => e.RuleID == putInData.CardVoucherRuleID);
                                putInCoupon.PutID = putInData.PutInID;
                            }
                        }
                        else
                        {
                            return new Tuple<bool, string>(false, $"券投放失败{putInRes.Message}");
                        }
                    }
                    await ClockInActivityRepostory.InsertAsync(entity);
                }
                return new Tuple<bool, string>(true, string.Empty);
            }
            catch (Exception ex)
            {
                return new Tuple<bool, string>(false, $"保存活动配置信息失败：{ex.Message}");
            }
        }

        public async Task<Tuple<bool, string>> DeleteActicity(long Id)
        {
            try
            {
                var entity = await ClockInActivityRepostory.GetAsync(Id);
                if (entity != null)
                {
                    entity.IsDel = true;
                }
                else
                {
                    return new Tuple<bool, string>(false, $"删除失败要删除的数据不存在");
                }
                await ClockInActivityRepostory.UpdateOneAsync(x => x.ID == Id, entity);
                return new Tuple<bool, string>(true, "");
            }
            catch (Exception ex)
            {
                return new Tuple<bool, string>(false, $"删除失败{ex.Message}");
            }
        }

        public async Task<List<ClockInPalce>> ClockInPalceList(long ClockInActivityId)
        {
            return await ClockInPalceRepostory.GetListAsync(x => x.ClockInActivityId == ClockInActivityId && x.IsDel == false, null, x => x.CreateTime, SortType.Descending);
        }
        public async Task<ClockInPalce> GetClockInPalceById(long id)
        {
            return await ClockInPalceRepostory.GetAsync(id);
        }
        public async Task<Tuple<bool, string>> SaveClockInPalce(ClockInPalce entity)
        {
            try
            {
                entity = DefaultVal<ClockInPalce>(entity);
                if (entity.ID > 0)
                {

                    ClockInActivity clockInActivity = await ClockInActivityRepostory.GetAsync(x => x.ID == entity.ClockInActivityId);
                    if (clockInActivity == null)
                    {
                        return new Tuple<bool, string>(false, $"打卡活动不存在");
                    }
                    clockInActivity.PunchPointCount += 1;
                    await ClockInActivityRepostory.UpdateOneAsync(x => x.ID == clockInActivity.ID, clockInActivity);
                    await ClockInPalceRepostory.UpdateOneAsync(x => x.ID == entity.ID, entity);
                }
                else
                {
                    await ClockInPalceRepostory.InsertAsync(entity);
                }
                return new Tuple<bool, string>(true, string.Empty);
            }
            catch (Exception ex)
            {
                return new Tuple<bool, string>(false, $"保存活动配置信息失败：{ex.Message}");
            }
        }
        public async Task<Tuple<bool, string>> DeleteClockInPalce(long Id)
        {
            try
            {
                var entity = await ClockInPalceRepostory.GetAsync(Id);
                if (entity != null)
                {
                    entity.IsDel = true;
                }
                else
                {
                    return new Tuple<bool, string>(false, $"删除失败要删除的数据不存在");
                }
                ClockInActivity clockInActivity = await ClockInActivityRepostory.GetAsync(x => x.ID == entity.ClockInActivityId);
                if (clockInActivity == null)
                {
                    return new Tuple<bool, string>(false, $"打卡活动不存在");
                }
                await ClockInPalceRepostory.UpdateOneAsync(x => x.ID == Id, entity);
                clockInActivity.PunchPointCount -= 1;
                await ClockInActivityRepostory.UpdateOneAsync(x => x.ID == clockInActivity.ID, clockInActivity);

                return new Tuple<bool, string>(true, "");
            }
            catch (Exception ex)
            {
                return new Tuple<bool, string>(false, $"删除失败{ex.Message}");
            }
        }

        public async Task<Tuple<List<ClockInAnnal>, long>> ClockInAnnals(long ClockInActivityId, string Name,string phone, int pageIndex = 1, int pageSize = 10)
        {
            List<FilterDefinition<ClockInAnnal>> filterList = new List<FilterDefinition<ClockInAnnal>>();
            filterList.Add(MLong_CustomRepostory<ClockInAnnal>.Filter.Eq(x => x.ClockInActivityId, ClockInActivityId));
            filterList.Add(MLong_CustomRepostory<ClockInAnnal>.Filter.Eq(x => x.IsDel, false));

            if (!string.IsNullOrEmpty(Name))
            {
                filterList.Add(MLong_CustomRepostory<ClockInAnnal>.Filter.Where(x => x.userName.Contains(Name)));
            }
            if (!string.IsNullOrEmpty(phone))
            {
                filterList.Add(MLong_CustomRepostory<ClockInAnnal>.Filter.Where(x => x.userPhone.Contains(phone)));
            }
            var filter = MLong_CustomRepostory<ClockInAnnal>.Filter.And(filterList);
            long count = await ClockInAnnalRepostory.CountAsync(filter);
            var result = await ClockInAnnalRepostory.GetListAsync(filter, null, MLong_CustomRepostory<ClockInAnnal>.Sort.Descending(x => x.CreateTime), pageSize, (pageIndex - 1) * pageSize);
            return new Tuple<List<ClockInAnnal>, long>(result, count);
        }
    }
}
