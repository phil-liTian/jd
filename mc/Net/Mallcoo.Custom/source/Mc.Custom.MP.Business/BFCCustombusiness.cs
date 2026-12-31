using Mc.Coupon.API.ContractModel.DTO.V1.PutIn;
using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.BFC;
using Mc.Custom.MP.Repository;
using Mc.Custom.MP.Repository.BFC;
using MongoDB.Driver;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Business
{
    public class BFCCustombusiness : BaseBusiness
    {
        private MLong_CustomRepostory<BFCCustomMemberRights> bfcCustomRepostory => RepositoryContainer.Resolve<MLong_CustomRepostory<BFCCustomMemberRights>>();

        private MString_CustomRepostory<BFCReceiveRights> bfcReceiveRightsRepostory => RepositoryContainer.Resolve<MString_CustomRepostory<BFCReceiveRights>>();

        //定制黑卡权益
        private MLong_CustomRepostory<BlackCardRights> blackRightsRepostory => RepositoryContainer.Resolve<MLong_CustomRepostory<BlackCardRights>>();
        private MLong_CustomRepostory<BlackCardTagRights> blackTagRightsRepostory => RepositoryContainer.Resolve<MLong_CustomRepostory<BlackCardTagRights>>();


        AutoIncrementedRepository autoIncrementedRepository => RepositoryContainer.Resolve<AutoIncrementedRepository>();

        /// <summary>
        /// 黑卡车辆入场通知客服
        /// </summary>
        BFCBlackCardCustomerServiceConfigRepository customerServiceConfigRepo => MongoDB.Repository.RepositoryContainer.Resolve<BFCBlackCardCustomerServiceConfigRepository>();

        private MLong_CustomRepostory<BFCPayRewardBonusConfig> payRewardBonusConfigRepo => RepositoryContainer.Resolve<MLong_CustomRepostory<BFCPayRewardBonusConfig>>();

        #region BFC 定制会员权益
        public async Task<Tuple<List<BFCCustomMemberRights>, long>> GetList(long mallid, string title, DateTime? begin, DateTime? end, int pageIndex = 1, int pageSize = 10)
        {
            List<FilterDefinition<BFCCustomMemberRights>> filterList = new List<FilterDefinition<BFCCustomMemberRights>>();
            filterList.Add(MLong_CustomRepostory<BFCCustomMemberRights>.Filter.Where(x => x.MallID == mallid && x.IsDel == false));
            if (!string.IsNullOrEmpty(title))
            {
                filterList.Add(MLong_CustomRepostory<BFCCustomMemberRights>.Filter.Where(x => x.Title.Contains(title)));
            }
            if (begin.HasValue && end.HasValue)
            {
                filterList.Add(MLong_CustomRepostory<BFCCustomMemberRights>.Filter.Where(x => x.BeginTime > begin.Value && x.EndTime < end.Value));
            }

            var filter = MLong_CustomRepostory<BFCCustomMemberRights>.Filter.And(filterList);
            return await bfcCustomRepostory.TupleList(filter, MLong_CustomRepostory<BFCCustomMemberRights>.Sort.Descending(x => x.CreateTime), pageIndex, pageSize);
        }

        public async Task<Tuple<bool, string>> Save(BFCCustomMemberRights entity)
        {
            try
            {
                var cindex = 1;
                entity = DefaultVal<BFCCustomMemberRights>(entity);
                if (entity.ID > 0)
                {
                    var temp = await bfcCustomRepostory.GetAsync(x => x.ID == entity.ID);
                    entity.ActivityNo = temp.ActivityNo;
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
                                    ThirdPartyName = entity.Title,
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
                                    ThirdPartyName = entity.Title,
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


                    await bfcCustomRepostory.UpdateOneAsync(x => x.ID == entity.ID, entity);
                }
                else
                {
                    entity.ActivityNo = await autoIncrementedRepository.GetSerialNumberWidthMallID(nameof(BFCCustomMemberRights), "ActivityNo", entity.MallID);
                    var putInCoupons = entity.CouponRuleList.Select(e =>
                    {
                        e.ThirdPartyItemID = cindex++;
                        return new PutInCouponEntity
                        {
                            CardVoucherRuleID = e.RuleID,
                            EDMaxGet = e.PutInCount,
                            EPMaxGet = e.PutInCount,
                            IsEPMaxGetInfinite = true,
                            IsEDMaxGetInfinite = true,
                            PutInChannelID = 2,
                            StoreCount = e.PutInCount,
                            ThirdPartyID = entity.ActivityNo,
                            ThirdPartyItemID = e.ThirdPartyItemID,
                            ThirdPartyName = entity.Title,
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
                        foreach (var putInData in putInRes.Data.ItemResult)
                        {
                            var putInCoupon = entity.CouponRuleList.FirstOrDefault(e => entity.ActivityNo + e.ThirdPartyItemID == putInData.Key && putInData.Value.CardVoucherRuleID == e.RuleID);
                            putInCoupon.PutID = putInData.Value.PutInID;
                        }
                    }
                    else
                    {
                        return new Tuple<bool, string>(false, $"券投放失败{putInRes.Message}");
                    }
                    UpdateDefinition<BFCCustomMemberRights> update = Builders<BFCCustomMemberRights>.Update.Set(x => x.Status, 0);
                    await bfcCustomRepostory.UpdateManyAsync(y => y.ID != -1, update);

                    entity.Status = 1;
                    await bfcCustomRepostory.InsertAsync(entity);
                }
                return new Tuple<bool, string>(true, string.Empty);
            }
            catch (Exception ex)
            {
                return new Tuple<bool, string>(false, ex.Message);
            }
        }

        public async Task<Tuple<bool, string>> changeStatus(long id, int status)
        {
            try
            {
                UpdateDefinition<BFCCustomMemberRights> update = Builders<BFCCustomMemberRights>.Update.Set(x => x.Status, status);
                await bfcCustomRepostory.UpdateOneAsync(x => x.ID == id, update);
                return new Tuple<bool, string>(true, string.Empty);
            }
            catch (Exception ex)
            {
                return new Tuple<bool, string>(false, ex.Message);

            }
        }

        public async Task<BFCCustomMemberRights> Get(long MenberReghtId)
        {
            return await bfcCustomRepostory.GetAsync(x => x.ID == MenberReghtId && x.IsDel == false);
        }

        public async Task<Tuple<List<BFCReceiveRights>, long>> ReceiveDetail(long mallid, string CardNo, long? BFCCustomMemberRightId, string ZhiFuBaoLevel, string userName, int pageIndex = 1, int pageSize = 10)
        {
            List<FilterDefinition<BFCReceiveRights>> filterList = new List<FilterDefinition<BFCReceiveRights>>();
            filterList.Add(MString_CustomRepostory<BFCReceiveRights>.Filter.Where(x => x.MallID == mallid));
            if (!string.IsNullOrEmpty(CardNo))
            {
                filterList.Add(MString_CustomRepostory<BFCReceiveRights>.Filter.Where(x => x.CardNo.Contains(CardNo)));
            }
            if (!string.IsNullOrEmpty(userName))
            {
                filterList.Add(MString_CustomRepostory<BFCReceiveRights>.Filter.Where(x => x.UserName.Contains(userName)));
            }
            if (BFCCustomMemberRightId.HasValue && BFCCustomMemberRightId > 0)
            {
                filterList.Add(MString_CustomRepostory<BFCReceiveRights>.Filter.Where(x => x.BFCCustomMemberRightId == BFCCustomMemberRightId));
            }
            if (!string.IsNullOrEmpty(ZhiFuBaoLevel))
            {
                filterList.Add(MString_CustomRepostory<BFCReceiveRights>.Filter.Where(x => x.ZhiFuBaoLevel == ZhiFuBaoLevel));
            }
            var filter = MString_CustomRepostory<BFCReceiveRights>.Filter.And(filterList);
            return await bfcReceiveRightsRepostory.TupleList(filter, MString_CustomRepostory<BFCReceiveRights>.Sort.Descending(x => x.ID), pageIndex, pageSize);
        }
        #endregion

        #region BFC 定制黑卡权益
        public async Task<Tuple<List<BlackCardRights>, long>> GetRightsList(long mallid, string title, long? id, int pageIndex = 1, int pageSize = 10)
        {
            List<FilterDefinition<BlackCardRights>> filterList = new List<FilterDefinition<BlackCardRights>>();
            filterList.Add(MLong_CustomRepostory<BlackCardRights>.Filter.Where(x => x.MallID == mallid && x.IsDel == false));
            if (!string.IsNullOrEmpty(title))
            {
                filterList.Add(MLong_CustomRepostory<BlackCardRights>.Filter.Where(x => x.Title.Contains(title)));
            }
            if (id.HasValue)
            {
                filterList.Add(MLong_CustomRepostory<BlackCardRights>.Filter.Where(x => x.ID == id.Value));
            }

            var filter = MLong_CustomRepostory<BlackCardRights>.Filter.And(filterList);
            return await blackRightsRepostory.TupleList(filter, MLong_CustomRepostory<BlackCardRights>.Sort.Descending(x => x.CreateTime), pageIndex, pageSize);
        }

        public async Task<Tuple<bool, string>> SaveMemberRights(BlackCardRights entity)
        {
            try
            {
                entity = DefaultVal<BlackCardRights>(entity);
                if (entity.ID > 0)
                {
                    await blackRightsRepostory.UpdateOneAsync(x => x.ID == entity.ID, entity);
                }
                else
                {
                    await blackRightsRepostory.InsertAsync(entity);
                }
                return new Tuple<bool, string>(true, string.Empty);
            }
            catch (Exception ex)
            {
                return new Tuple<bool, string>(false, ex.Message);
            }
        }

        public async Task<BlackCardRights> GetRightsByID(long rid)
        {
            return await blackRightsRepostory.GetAsync(x => x.ID == rid && x.IsDel == false);
        }
        public async Task<List<BlackCardRights>> GetRightsByIDs(List<long> rids)
        {
            return await blackRightsRepostory.GetListAsync(x => rids.Contains(x.ID) && x.IsDel == false);
        }

        public async Task<Tuple<bool, string>> DelRightsRow(long id)
        {
            try
            {
                UpdateDefinition<BlackCardRights> update = Builders<BlackCardRights>.Update.Set(x => x.IsDel, true);
                await blackRightsRepostory.UpdateOneAsync(x => x.ID == id, update);
                return new Tuple<bool, string>(true, string.Empty);
            }
            catch (Exception ex)
            {
                return new Tuple<bool, string>(false, ex.Message);

            }
        }

        public async Task<Tuple<List<BlackCardTagRights>, long>> GetTagRightsList(long mallid, string title, long? tagid, long? rid, int pageIndex = 1, int pageSize = 10)
        {
            List<FilterDefinition<BlackCardTagRights>> filterList = new List<FilterDefinition<BlackCardTagRights>>();
            filterList.Add(MLong_CustomRepostory<BlackCardTagRights>.Filter.Where(x => x.MallID == mallid && x.IsDel == false));
            if (!string.IsNullOrEmpty(title))
            {
                filterList.Add(MLong_CustomRepostory<BlackCardTagRights>.Filter.Where(x => x.TagTitle.Contains(title)));
            }
            if (tagid.HasValue)
            {
                filterList.Add(MLong_CustomRepostory<BlackCardTagRights>.Filter.Where(x => x.TagID == tagid.Value));
            }
            if (rid.HasValue)
            {
                filterList.Add(MLong_CustomRepostory<BlackCardTagRights>.Filter.Where(x => x.RightsID.Contains(rid.Value)));
            }

            var filter = MLong_CustomRepostory<BlackCardTagRights>.Filter.And(filterList);
            return await blackTagRightsRepostory.TupleList(filter, MLong_CustomRepostory<BlackCardTagRights>.Sort.Descending(x => x.CreateTime), pageIndex, pageSize);
        }
        public async Task<Tuple<bool, string>> SaveMemberTagRights(BlackCardTagRights entity)
        {
            try
            {
                entity = DefaultVal<BlackCardTagRights>(entity);
                if (entity.ID > 0)
                {
                    await blackTagRightsRepostory.UpdateOneAsync(x => x.ID == entity.ID, entity);
                }
                else
                {
                    await blackTagRightsRepostory.InsertAsync(entity);
                }
                return new Tuple<bool, string>(true, string.Empty);
            }
            catch (Exception ex)
            {
                return new Tuple<bool, string>(false, ex.Message);
            }
        }
        public async Task<BlackCardTagRights> GetTagRightsByID(long tid)
        {
            return await blackTagRightsRepostory.GetAsync(x => x.ID == tid && x.IsDel == false);
        }

        public async Task<Tuple<bool, string>> DelTagRightsRow(long id)
        {
            try
            {
                UpdateDefinition<BlackCardTagRights> update = Builders<BlackCardTagRights>.Update.Set(x => x.IsDel, true);
                await blackTagRightsRepostory.UpdateOneAsync(x => x.ID == id, update);
                return new Tuple<bool, string>(true, string.Empty);
            }
            catch (Exception ex)
            {
                return new Tuple<bool, string>(false, ex.Message);

            }
        }

        #endregion


        #region 黑卡车辆入场通知客服
        public async Task<List<BFCBlackCardCustomerServiceConfig>> GetBlackCardCustomerServiceConfigs(long mallId, int? status)
        {
            if (status.HasValue == true)
            {
                return await customerServiceConfigRepo.GetListAsync(o => o.MallID == mallId && o.Status == status.Value);
            }
            else
            {
                return await customerServiceConfigRepo.GetListAsync(o => o.MallID == mallId);
            }
        }

        public async Task<Tuple<List<BFCBlackCardCustomerServiceConfig>, long>> GetBlackCardCustomerServiceConfigs(long mallId, int? status = null, int pageIndex = 1, int pageSize = 10)
        {
            if (status.HasValue == true)
            {
                return await customerServiceConfigRepo.TupleList(o => o.MallID == mallId && o.IsDel == false && o.Status == status.Value, null, pageIndex: pageIndex, pageSize: pageSize);
            }
            else
            {
                return await customerServiceConfigRepo.TupleList(o => o.MallID == mallId && o.IsDel == false, null, pageIndex: pageIndex, pageSize: pageSize);
            }
        }

        public async Task<BFCBlackCardCustomerServiceConfig> GetBlackCardCustomerServiceConfig(long mallId, long id)
        {
            return await customerServiceConfigRepo.GetAsync(o => o.MallID == mallId && o.ID == id);
        }

        public async Task SaveBlackCardCustomerServiceConfig(BFCBlackCardCustomerServiceConfig entity)
        {
            if (entity.ID == 0)
            {
                entity.CreateTime = DateTime.Now;
                entity.CreatorID = CurrentUser.UserId;
                entity.Creator = CurrentUser.UserName;
                await customerServiceConfigRepo.InsertAsync(entity);
            }
            else
            {
                entity.UpdateTime = DateTime.Now;
                entity.UpdatorID = CurrentUser.UserId;
                entity.Updator = CurrentUser.UserName;

                await customerServiceConfigRepo.UpdateOneAsync(entity);
            }
        }
        public async Task<bool> BlackCardCustomerServiceConfigChangeStatus(BFCBlackCardCustomerServiceConfig entity)
        {
            if (entity.ID == 0)
            {
                return false;
            }
            else
            {
                entity.UpdateTime = DateTime.Now;
                entity.UpdatorID = CurrentUser.UserId;
                entity.Updator = CurrentUser.UserName;

                await customerServiceConfigRepo.ChangeStatus(entity);
                return true;
            }
        }
        public async Task<bool> DeleteBlackCardCustomerServiceConfig(BFCBlackCardCustomerServiceConfig entity)
        {
            if (entity.ID == 0)
            {
                return false;
            }
            else
            {
                entity.UpdateTime = DateTime.Now;
                entity.UpdatorID = CurrentUser.UserId;
                entity.Updator = CurrentUser.UserName;

                await customerServiceConfigRepo.Delete(entity);
                return true;
            }
        }



        #endregion

        #region 线上支付送积分
        public async Task<BFCPayRewardBonusConfig> GetPayRewardBonusConfig(long mallId)
        {
            return await payRewardBonusConfigRepo.GetAsync(o => o.MallID == mallId && o.IsDel == false);
        }

        public async Task SavePayRewardBonusConfig(BFCPayRewardBonusConfig entity)
        {
            entity = DefaultVal<BFCPayRewardBonusConfig>(entity);
            await payRewardBonusConfigRepo.UpdateOneAsync(o => o.MallID == entity.MallID, entity, true);
        }
        #endregion
    }
}
