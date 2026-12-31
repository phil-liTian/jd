using Mc.Coupon.API.ContractModel.DTO.V1.PutIn;
using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Code;
using Mc.Custom.Entity.SYGJ;
using Mc.Custom.MP.Repository;
using Mc.Custom.MP.Repository.Survey;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Business
{
    public class SYGJBusiness : BaseBusiness
    {
        private static MLong_CustomRepostory<SYGJActivity> SYGJActivityRepository => RepositoryContainer.Resolve<MLong_CustomRepostory<SYGJActivity>>();
        private static MLong_CustomRepostory<SYGJCollectionRecord> SYGJCollectionRecordRepository => RepositoryContainer.Resolve<MLong_CustomRepostory<SYGJCollectionRecord>>();
        AutoIncrementedRepository autoIncrementedRepository => RepositoryContainer.Resolve<AutoIncrementedRepository>();
        /// <summary>
        /// 分页查询活动
        /// </summary>
        /// <param name="Mallid"></param>
        /// <param name="begin1"></param>
        /// <param name="begin2"></param>
        /// <param name="end1"></param>
        /// <param name="end2"></param>
        /// <param name="title"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<Tuple<List<SYGJActivity>, long>> List(long Mallid, DateTime? begin1, DateTime? begin2, DateTime? end1, DateTime? end2, string title, int pageIndex = 1, int pageSize = 10)
        {
            Expression<Func<SYGJActivity, bool>> filter = x => x.IsDel == false && x.MallID == Mallid;
            if (begin1.HasValue)
            {
                filter = filter.And(x => x.Begin >= begin1.Value);
            }
            if (begin2.HasValue)
            {
                filter = filter.And(x => x.Begin < begin2.Value);
            }
            if (end1.HasValue )
            {
                filter = filter.And(x => x.End >= end1.Value);
            }
            if (end2.HasValue)
            {
                filter = filter.And(x => x.End < end2.Value);
            }
            if (!string.IsNullOrEmpty(title))
            {
                filter = filter.And(x => x.Titile.Contains(title));
            }
            return await SYGJActivityRepository.TupleList(filter, x => new {x.MallID, x.Titile, x.Begin, x.UpdateTime, x.Updator, x.End ,x.Quota,x.RemainingPlaces}, x => x.ID, SortType.Descending, null, null, pageIndex, pageSize);

        }

        /// <summary>
        /// 获取单个活动信息
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns>
        public async Task<SYGJActivity> getSYGJActivity(long? Id)
        {
            if (!Id.HasValue)
            {
                return new SYGJActivity() { CouponRuleList = new List<Entity.PutInCoupon>() };
            }
            var entity = await SYGJActivityRepository.GetAsync(x => x.ID == Id);
            return entity;
        }

        /// <summary>
        /// 保存活动
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task<Tuple<bool, string>> SaveSYGJActivity(SYGJActivity entity)
        {
            try
            {
                entity = DefaultVal<SYGJActivity>(entity);
                entity.RemainingPlaces = entity.Quota;
                int cindex = 0;
                if (entity.ID > 0)
                {
                    var inviteInfo = await SYGJActivityRepository.GetAsync(x => x.ID == entity.ID);
                    entity.ActivityNo = inviteInfo.ActivityNo;
                    entity.RemainingPlaces = inviteInfo.RemainingPlaces + entity.Quota - inviteInfo.Quota;
                    if (entity.RemainingPlaces < 0)
                    {
                        entity.RemainingPlaces = 0;
                    }
                    cindex = inviteInfo.CouponRuleList.Count;
                    var updatePutInCoupons = entity.CouponRuleList.Where(x => x.UpdatePutInCount.HasValue && x.UpdatePutInCount.Value != 0 && x.PutID > 0).Select(e =>
                              {
                                  return new PutInCouponEntity
                                  {
                                      ID = e.PutID,
                                      CardVoucherRuleID = e.RuleID,
                                      EDMaxGet = e.RemainCount + e.UpdatePutInCount.Value,
                                      EPMaxGet = e.RewardCount,
                                      IsEPMaxGetInfinite = true,
                                      IsEDMaxGetInfinite = true,
                                      PutInChannelID = 33,
                                      StoreCount = e.UpdatePutInCount.Value,
                                      ThirdPartyID = inviteInfo.ActivityNo,
                                      ThirdPartyItemID = inviteInfo.CouponRuleList.IndexOf(inviteInfo.CouponRuleList.FirstOrDefault(k=> k.PutID==e.PutID)),
                                      ThirdPartyName = entity.Titile,
                                      Type = CouponCenter.Enum.CardVoucherType.Coupon
                                  };
                              }).ToList();
                    var addPutInCoupons = entity.CouponRuleList.Where(x => x.PutID == 0).Select(e =>
                   {
                       return new PutInCouponEntity
                       {
                           CardVoucherRuleID = e.RuleID,
                           EDMaxGet = e.PutInCount,
                           EPMaxGet = e.RewardCount,
                           IsEPMaxGetInfinite = true,
                           IsEDMaxGetInfinite = true,
                           PutInChannelID = 33,
                           StoreCount = e.PutInCount,
                           ThirdPartyID = inviteInfo.ActivityNo,
                           ThirdPartyItemID = (cindex++),
                           ThirdPartyName = entity.Titile,
                           Type = CouponCenter.Enum.CardVoucherType.Coupon,
                           ID=e.PutID
                       };
                   }).ToList();
                    var deletePutInCoupons = inviteInfo.CouponRuleList.Where(x=>!entity.CouponRuleList.Where(k=>k.PutID!=0).Select(k=>k.PutID).Contains(x.PutID)).Select(e =>
                    {
                        return new PutInCouponEntity
                        {
                            ID=e.PutID,
                            ThirdPartyID = inviteInfo.ActivityNo,
                            ThirdPartyItemID = (cindex++),
                            ThirdPartyName = entity.Titile
                        };
                    }).ToList();

                    PutInCouponsParam putInCouponsParam = new PutInCouponsParam()
                    {
                        MallID = entity.MallID,
                        UserID = CurrentUser.UserId,
                        UserName = CurrentUser.UserName
                    };
                    bool needUpdate = false;
                    if (updatePutInCoupons.Count > 0)
                    {
                        putInCouponsParam.UpdatePutInCoupon = updatePutInCoupons;
                        needUpdate = true;
                    }
                    if (addPutInCoupons.Count > 0)
                    {
                        putInCouponsParam.AddPutInCoupon = addPutInCoupons;
                        needUpdate = true;
                    }
                    if (deletePutInCoupons.Count > 0)
                    {
                        putInCouponsParam.DeletePutInCoupon = deletePutInCoupons;
                        needUpdate = true;
                    }
                    if (needUpdate)
                    {                   
                        // 券投放更新
                        var updatePutInRes = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.PutInCouponBatch(putInCouponsParam);
                        if (updatePutInRes.Code == Coupon.API.ClientCode.APIClientCode.Success)
                        {
                            if (!string.IsNullOrEmpty(updatePutInRes.Data.FailKey))
                            {
                                return new Tuple<bool, string>(false, $"券投放失败{updatePutInRes.Message}");
                            }
                            foreach (var putInData in updatePutInRes.Data.ItemResult.Values)
                            {
                                var putInCoupon = entity.CouponRuleList.Where(x => x.UpdatePutInCount.HasValue && x.UpdatePutInCount.Value != 0 && x.PutID > 0).FirstOrDefault(e => e.RuleID == putInData.CardVoucherRuleID);
                                if (putInCoupon != null)
                                {
                                    putInCoupon.RemainCount += putInCoupon.UpdatePutInCount.Value;
                                }
                                var AputInCoupon = entity.CouponRuleList.FirstOrDefault(e => e.RuleID == putInData.CardVoucherRuleID);
                                if (AputInCoupon != null)
                                {
                                    AputInCoupon.PutID = putInData.PutInID;
                                }
                            }
                        }
                        else
                        {
                            return new Tuple<bool, string>(false, $"券投放库存修改失败{updatePutInRes.Message}");
                        }
                    }


                    await SYGJActivityRepository.UpdateOneAsync(x => x.ID == entity.ID, entity);
                }
                else
                {
                    var ActivityNo= await autoIncrementedRepository.GetSerialNumberWidthMallID(nameof(SYGJActivity), "ActivityNo", entity.MallID);
                    entity.ActivityNo = ActivityNo;
                    var updatePutInCoupons = entity.CouponRuleList.Select(e =>
                    {
                        return new PutInCouponEntity
                        {
                            CardVoucherRuleID = e.RuleID,
                            EDMaxGet = e.PutInCount,
                            EPMaxGet = e.PutInCount,
                            IsEPMaxGetInfinite = true,
                            IsEDMaxGetInfinite = true,
                            PutInChannelID = 2,
                            StoreCount = e.PutInCount,
                            ThirdPartyID = ActivityNo,
                            ThirdPartyItemID = (cindex++),
                            ThirdPartyName = entity.Titile,
                            Type = CouponCenter.Enum.CardVoucherType.Coupon
                        };
                    }).ToList();
                    // 券投放操作
                    var updatePutInRes = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.PutInCouponBatch(new PutInCouponsParam
                    {
                        AddPutInCoupon = updatePutInCoupons,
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
                    }
                    foreach (var putInData in updatePutInRes.Data.ItemResult.Values)
                    {
                        var putInCoupon = entity.CouponRuleList.FirstOrDefault(e => e.RuleID == putInData.CardVoucherRuleID);
                        putInCoupon.PutID = putInData.PutInID;
                    }
                    await SYGJActivityRepository.InsertAsync(entity);
                }
                return new Tuple<bool, string>(true,"");
            }
            catch (Exception ex)
            {
                return new Tuple<bool, string>(false, ex.Message);
            }
        }

        public async Task<List<SYGJCollectionRecord>> CearteQR(long mallid, int QrNum, long ActivityId)
        {
            var entity = await SYGJActivityRepository.GetAsync(x => x.ID == ActivityId);
            if (entity == null)
            {
                throw new Exception("未找到活动信息");
            }
            if (entity.RemainingPlaces < QrNum)
            {
                throw new Exception("剩余名额不足");
            }
            var codes = RandomHelper.GetCSPRNGStringListNoRepeat(QrNum, 3);
            var fixedCode = ((DateTime.Now.Ticks - TimeZone.CurrentTimeZone.ToLocalTime(new DateTime(1970, 1, 1)).Ticks) / 10000000).ToString();
            var tempSYGJCollectionRecords = codes.Select(x => new SYGJCollectionRecord()
            {
                ActivityId = ActivityId,
                MallID = mallid,
                Code = fixedCode + x
            }).ToList();
            Task.Run(() =>
            {
                SYGJCollectionRecordRepository.InsertBatchAsync(tempSYGJCollectionRecords);
                entity.RemainingPlaces = entity.RemainingPlaces - QrNum;
                SYGJActivityRepository.UpdateOneAsync(x => x.ID == entity.ID, entity);
            });
            return tempSYGJCollectionRecords;
        }


        public async Task<List<SYGJCollectionRecord>> CearteNoUseQR(long mallid, long ActivityId)
        {
            var result = await SYGJCollectionRecordRepository.GetListAsync(x => x.MallID == mallid && x.ActivityId == ActivityId && x.CardId == 0);
            return result;
        }
    }
}
