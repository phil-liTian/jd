using Mc.ClientUser.Enum;
using Mc.ClientUser.Service.Client;
using Mc.ClientUser.Service.ContractModel;
using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity;
using Mc.Custom.Entity.ITC;
using Mc.Custom.MP.Repository;
using Mc.Custom.MP.Repository.ITC;
using Mc.Gift.ClientApp.Service.ContractModel;
using Mc.Mall.Enum;
using MongoDB.Driver;
using MongoDB.Driver.Linq;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Business
{
    public class CustomCsTicketBonusBusiness : BaseBusiness
    {
        private CustomCsTicketBonusRepository iTCCsTicketBonusRepository => RepositoryContainer.Resolve<CustomCsTicketBonusRepository>();
        private AutoIncrementedRepository autoIncrementedRepository => RepositoryContainer.Resolve<AutoIncrementedRepository>();
        private MLong_CustomReportRepostory<ITCGiftUnionActivity> ITCGiftUnionActivityRepository2 => RepositoryContainer.Resolve<MLong_CustomReportRepostory<ITCGiftUnionActivity>>();
        private MLong_CustomRepostory<ITCGiftUnionActivity> ITCGiftUnionActivityRepository => RepositoryContainer.Resolve<MLong_CustomRepostory<ITCGiftUnionActivity>>();

        private MLong_CustomRepostory<ITCGiftOrActivity> ITCGiftOrActivityRepostory => RepositoryContainer.Resolve<MLong_CustomRepostory<ITCGiftOrActivity>>();


        private CustomCsTicketBonusLogReRepository customCsTicketBonusLogReRepository=>
            RepositoryContainer.Resolve<CustomCsTicketBonusLogReRepository>();
        public async Task<bool> asyncITCGiftUnionActivity()
        {
            var list = await ITCGiftUnionActivityRepository2.GetListAsync();
            await ITCGiftUnionActivityRepository.InsertBatchAsync(list);
            return true;
        }

        public async Task<Tuple<List<CustomCsTicketBonus>, long>> TupleList(long? mallID, string cardno, string mobile, DateTime? applytimeStart, DateTime? applytimeEnd, PosTicketBonusStatus? status, int? verifyErrCode, string Giftdetails,string ActivityName, long? unionNo, int pageIndex = 1, int pageSize = 10)
        {
            return await iTCCsTicketBonusRepository.GetTupleList(mallID, cardno, mobile, applytimeStart, applytimeEnd, status, verifyErrCode, Giftdetails, ActivityName, unionNo, pageIndex, pageSize);
        }
        public async Task<CustomCsTicketBonus> GetById(long value)
        {
            return await iTCCsTicketBonusRepository.GetAsync(value);
        }


        public async Task<long> GetIncValue(long mallID, string collection, string field, long value = 1, long def = 10000001)
        {
            return await autoIncrementedRepository.GetIncValue(mallID, collection, field, value, def);
        }

        public async Task<bool> InsertAsync(CustomCsTicketBonus customCsTicketBonus)
        {
            try
            {
                await iTCCsTicketBonusRepository.InsertAsync(customCsTicketBonus);
            }
            catch (Exception ex)
            {
                return false;
            }
            return true;
        }

        public async Task<List<CustomCsTicketBonus>> getByUserId(long mallid, long uid, long noshowUnionId)
        {
            return await iTCCsTicketBonusRepository.GetListAsync(x => x.MallID == mallid && x.UID == uid && x.CreateTime >= DateTime.Now.Date&&x.IsRedeemgifts==false&&x.Status== PosTicketBonusStatus.Approved);
        }

        /// <summary>
        /// ITC客服台积分列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="cardno"></param>
        /// <param name="mobile"></param>
        /// <param name="applytimeStart"></param>
        /// <param name="applytimeEnd"></param>
        /// <param name="status"></param>
        /// <param name="verifyErrCode"></param>
        /// <param name="Giftdetails"></param>
        /// <returns></returns>
        public async Task<List<CustomCsTicketBonus>> GetList(long? mallID, string cardno, string mobile, DateTime? applytimeStart, DateTime? applytimeEnd, PosTicketBonusStatus? status, int? verifyErrCode, string Giftdetails,string ActivityName, long? unionNo)
        {
            var list = await iTCCsTicketBonusRepository.GetList(mallID, cardno, mobile, applytimeStart, applytimeEnd, status, verifyErrCode, Giftdetails, ActivityName, unionNo);
            return list;
        }

        /// <summary>
        /// 保存小票并积分
        /// </summary>
        /// <param name="model"></param>
        /// <param name="CMSUserId"></param>
        /// <param name="CMSUserName"></param>
        /// <returns></returns>
        public async Task<Tuple<long, string, long>> DoCsTicketBonusEdit(CustomCsTicketBonus model, long CMSUserId, string CMSUserName)
        {
            if (model == null)
            {
                return new Tuple<long, string, long>(0, "未获取到请求参数", 0);
            }
            long UnionNo = model.UnionNo;
            if (UnionNo == 0)
            {
                UnionNo = await GetIncValue(model.MallID, "CsTicketBonus", nameof(CustomCsTicketBonus.UnionNo));
                #region 解决UnionNo在不同商场是重复的问题
                try
                {
                    UnionNo = long.Parse(model.MallID.ToString() + UnionNo.ToString());
                }
                catch (Exception)
                {

                }
                #endregion
            }
            string allErrMsg = string.Empty;

            string msg = string.Empty;
            model.UnionNo = UnionNo;
            var mallCard = await APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest()
            {
                MallID = model.MallID,
                UserID = model.UID
            });
            if (mallCard == null || mallCard.Code != 1 || mallCard.Data == null)
            {
                msg = "该会员卡号/手机号不存在";
                return new Tuple<long, string, long>(0, msg, 0);
            }

            if (model != null && model.TradeTime.HasValue && DateTime.Now < model.TradeTime.Value)
            {
                msg = "消费时间不能大于当前时间";
                return new Tuple<long, string, long>(0, msg, 0);
            }
            var consumeConfig = await APIClient.GetInstance.GetConsumeConfigAsync(new GetConsumeConfigRequest()
            {
                MallID = model.MallID
            });
            int day = 7;
            if (consumeConfig != null && consumeConfig.Code == 1 && consumeConfig.Data != null)
            {
                day = consumeConfig.Data.ConsumeDay;
            }
            if (model.ID <= 0)
            {
                if (model.TradeTime.HasValue && model.TradeTime.Value.AddDays(day) < DateTime.Now)
                {
                    msg = "消费时间超出有效期" + day + "天，操作失败！";
                    return new Tuple<long, string, long>(0, msg, 0);
                }
                var csTicketBonusIncNo = await GetIncValue(model.MallID, "CsTicketBonus", nameof(CustomCsTicketBonus.CsTicketBonusIncNo) + "_2", def: 1000000000000);
                model.CsTicketBonusIncNo = csTicketBonusIncNo;
            }
            Mc.Consume.Service.ContractModel.ConsumeRequestV2 request = new Consume.Service.ContractModel.ConsumeRequestV2()
            {
                MallID = model.MallID,
                ShopID = model.ShopID ?? model.ShopID.Value,
                TradeSerialNo = model.SerialNo,
                TradeTime = model.TradeTime.Value,
                UserID = mallCard.Data.UID,
                DeviceID = model.DeviceID,
                Channel = 4,
                BonusChannel = ConsBonusOrigin.CRMRecord,
                IsComplate = true,
                OpreateUserID = CMSUserId,
                OpreateUserName = CMSUserName,
                RefID = model.CsTicketBonusIncNo.ToString(),
                Desc = model.Desc,
                PayType = model.PayType,
                PayAmount = model.Amount,
                ConsumePhotoList = model.CsTicketPhotos,
                TotalAmount = model.OrderTotalAmount,
                ConsumePayList = model.ConsumePayList == null ? new List<Consume.Service.ContractModel.ConsumePay>() : model.ConsumePayList.Select(x => new Consume.Service.ContractModel.ConsumePay()
                {
                    Amount = x.Amount,
                    PayNo = x.PayNo,
                    PayType = x.PayType
                }).ToList(),
                ConsumePromotionList = model.ConsumePromotionList == null ? new List<Consume.Service.ContractModel.ConsumePromotion>() : model.ConsumePromotionList.Select(x => new Consume.Service.ContractModel.ConsumePromotion()
                {
                    Amount = x.Amount,
                    Desc = x.Desc,
                    PromotionType = x.PromotionType,
                }).ToList(),
                PromotionAmount = model.PromotionTotalAmount
            };
            Consume.Service.ContractModel.ConsumeResponse response = null;
            response = await Consume.Service.Client.APIClient.GetInstance.ConsumeV2Async(request);

            model.Bonus = 0;// consumeBonus.Data.Bonus;
            model.UID = mallCard.Data.UID;
            model.UserName = model.UserName;
            model.CardNo = mallCard.Data.CardNo;
            model.CardTitle = mallCard.Data.CardTitle;
            model.Mobile = mallCard.Data.Mobile;
            model.BonusAction = BonusAction.Cost;
            model.CsTicketBonusSource = CsTicketBonusSource.MallBackstage;
            model.ApprovedTime = DateTime.Now;
            model.ApproverID = CMSUserId;
            model.Approver = CMSUserName;

            if ((response != null && response.Code == 1))
            {
                model.Status = PosTicketBonusStatus.Approving;
                model.TradeID = response.Data.TradeID;
            }
            else
            {
                if (response != null)
                {
                    if (response.Code == 1001)
                    {
                        msg = "已积分，不能重复积分";
                    }
                    else
                    {
                        msg = "积分操作失败，" + response.Message;
                    }
                }
                else
                {
                    msg = "积分操作失败";
                }
                model.Status = PosTicketBonusStatus.Fail;
                model.VerifyErrCode = 7;
                model.VerifyMsg = msg;
            }
            if (!string.IsNullOrEmpty(msg))
            {
                allErrMsg += msg + "、";
            }
            await InsertAsync(model);
            #region 写入日志
            await customCsTicketBonusLogReRepository.InsertAsync(new CustomCsTicketBonusLog(model.MallID, model.ID,CMSUserId,CMSUserName, model.IsDefaultPosNo? "录入换礼消费" : "录入有效消费", ""));
            #endregion
            Tuple<long, string,long> result = new Tuple<long, string, long>(UnionNo, string.IsNullOrEmpty(allErrMsg) ? allErrMsg : allErrMsg.Substring(0, allErrMsg.Length - 1),model.ID);
            return result;
        }

        public async Task<double> LookSum(long mallID, string activityName, string redeemGifts)
        {
            var list = await iTCCsTicketBonusRepository.GetListAsync(x => x.MallID == mallID && x.ActivityName == activityName && redeemGifts == x.RedeemGifts, x => x.Amount);
            return list.Sum(x => x.Amount);
        }

        public async Task<bool> RefreshStatus(long unionNo,long mallid)
        {
            var count = await iTCCsTicketBonusRepository.CountAsync(x =>x.MallID== mallid&& x.UnionNo == unionNo && x.Status != PosTicketBonusStatus.Approved);
            if(count == 0)
            {
                return true;
            }
            return false;
        }

        public async Task<(bool, string)> UpUnionNo(long unionId, List<long> ids)
        {
            try
            {
              await  iTCCsTicketBonusRepository.UpdateManyAsync(x => ids.Contains(x.ID), new UpdateDefinitionBuilder<CustomCsTicketBonus>().Set(x => x.UnionNo, unionId), false);
                return (true, "");
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }

        public async Task<(bool,string)> CancelRelation(long MallID, long id)
        {
            try
            {
                var UnionNo = await GetIncValue(MallID, "CsTicketBonus", nameof(CustomCsTicketBonus.UnionNo));
                await iTCCsTicketBonusRepository.UpdateManyAsync(x => id == x.ID, new UpdateDefinitionBuilder<CustomCsTicketBonus>().Set(x => x.UnionNo, UnionNo), false);
                return (true,"");
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }

        public async Task<List<CustomCsTicketBonus>> GetByUnionId(long unionId, long mallid)
        {
            return await iTCCsTicketBonusRepository.GetListAsync(x => x.UnionNo == unionId && x.MallID == mallid);
        }


        /// <summary>
        /// 小票兑换礼品
        /// </summary>
        /// <param name="CsTicketBonusIncNo"></param>
        /// <param name="Giftdetails"></param>
        /// <returns></returns>
        public async Task<Tuple<bool, string>> RedeemGifts(long id, long UnionNo, string Giftdetails, long MallID, string ActivityName, string Remark, List<Dictionary<string, long>> giftIds, List<long> ActivityIds, long CMSUserId, string CMSUserName)
        {
            string ITCDefaultPosNo = string.Empty;
            var giftId = giftIds.Select(k => k["id"]).ToList();
            var gifts = await ITCGiftOrActivityRepostory.GetListAsync(x => giftId.Contains(x.ID));
            var Activitys = await ITCGiftOrActivityRepostory.GetListAsync(x => ActivityIds.Contains(x.ID));
            Giftdetails = string.Join(",", gifts.Select(x => x.Name.Trim()).ToArray());
            ActivityName = string.Join(",", Activitys.Select(x => x.Name.Trim()).ToArray());
            var ITCDefaultPosNoConfig = await Mc.Custom.Client.APIClient.GetInstance.GetMallExtentionConfigAsync(new ClientApp.Service.ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
            {
                ConfigKey = "ITCDefaultPosNo",
                MallID = MallID
            });
            if (ITCDefaultPosNoConfig.Code == 1 && ITCDefaultPosNoConfig.Data != null)
            {
                ITCDefaultPosNo = ITCDefaultPosNoConfig.Data.ConfigValue;
            }
            List<CustomCsTicketBonus> customCsTicketBonuss = new List<CustomCsTicketBonus>();
            if (UnionNo == 0 && id > 0)
            {
                customCsTicketBonuss = await iTCCsTicketBonusRepository.GetListAsync(x => x.ID == id);
            }
            else
            {
                customCsTicketBonuss = await iTCCsTicketBonusRepository.GetByCsTicketBonusIncNo(UnionNo, MallID);
            }
            if (customCsTicketBonuss.Count(x => x.Status != PosTicketBonusStatus.Approved) > 0)
            {
                return new Tuple<bool, string>(false, "部分消费积分未成功，请稍后再试！");
            }
            string allMsg = string.Empty;
            #region 判断是否有正在执行的消费
            var isLock = false;
            foreach (var customCsTicketBonus in customCsTicketBonuss)
            {
                string redisKey = $"CustomCsTicketBonus:RedeemGifts_{customCsTicketBonus.ID}";
                isLock = await RedisServiceClient.CacheInstance.Database.LockTakeAsync(redisKey, redisKey, TimeSpan.FromSeconds(10));
                if (!isLock) {
                    break;
                }
            }
            if (!isLock) {
                return new Tuple<bool, string>(false, "部分消费正在处理中，请稍后再试！");
            }
            #endregion
            foreach (var customCsTicketBonus in customCsTicketBonuss)
            {
                BonusPostResponse modifyRes = null;
                if (customCsTicketBonus.DeviceID == ITCDefaultPosNo)
                {
                    modifyRes = await APIClient.GetInstance.ModifyVipBonusAsync(new BonusPostRequest
                    {
                        Bonus = -customCsTicketBonus.Bonus,
                        BonusAction = BonusAction.Gift_Redu,
                        Reason = $"兑换礼品{Giftdetails}扣除积分",
                        BonusTime = DateTime.Now,
                        CreatorID = customCsTicketBonus.UID,
                        MallID = MallID,
                        UserID = customCsTicketBonus.UID,
                        RefID = $"CustomPos_{customCsTicketBonus.ID}"
                    });
                    #region 写入日志
                    await customCsTicketBonusLogReRepository.InsertAsync(new CustomCsTicketBonusLog(customCsTicketBonus.MallID, customCsTicketBonus.ID, CMSUserId, CMSUserName, "换礼消费:扣减积分", Newtonsoft.Json.JsonConvert.SerializeObject(modifyRes)));
                    #endregion
                }
                bool canupdate = false;
                if (customCsTicketBonus.DeviceID == ITCDefaultPosNo)
                {
                    if (modifyRes != null && modifyRes.Code == 1)
                    {
                        canupdate = true;
                    }
                    else if (modifyRes != null)
                    {
                        allMsg += modifyRes.Message + "、";
                    }
                }
                else
                {
                    canupdate = true;
                }
                if (canupdate)
                {
                    try
                    {
                        if (customCsTicketBonus.DeviceID != ITCDefaultPosNo)
                        {
                            customCsTicketBonus.Bonus = 0;
                        }
                        await iTCCsTicketBonusRepository.FindOneAndUpdateAsync(x => x.ID == customCsTicketBonus.ID, CustomCsTicketBonusRepository.Update.Set(x => x.RedeemGifts, Giftdetails).Set(x => x.DeductPoints, customCsTicketBonus.Bonus).Set(x => x.IsRedeemgifts, true).Set(x => x.ActivityName, ActivityName).Set(x => x.Remark, customCsTicketBonuss.Count == 1 ? "否" : "是").Set(x => x.ExchangeTotalAmount, customCsTicketBonuss.Where(k => k.DeviceID == ITCDefaultPosNo).Sum(k => k.Amount)));
                        #region 写入日志
                        await customCsTicketBonusLogReRepository.InsertAsync(new CustomCsTicketBonusLog(customCsTicketBonus.MallID,customCsTicketBonus.ID, CMSUserId, CMSUserName, "更新记录数据：写入扣减金额和活动礼品信息", ""));
                        #endregion
                    }
                    catch (Exception ex)
                    {
                        #region 写入日志
                        await customCsTicketBonusLogReRepository.InsertAsync(new CustomCsTicketBonusLog(customCsTicketBonus.MallID,customCsTicketBonus.ID, CMSUserId, CMSUserName, "更新记录数据失败"+ex.Message, ""));
                        #endregion
                    }
                }
            }

            _ = Task.Run(async () =>
            {
                await Task.Delay(1000);
                var ITCGiftUnionActivitys = await ITCGiftUnionActivityRepository.GetListAsync(x => ActivityIds.Contains(x.ActivityId));
                var GiftRecords = new List<giftRecord>();
                foreach (var activity in Activitys)
                {
                    #region 写入日志
                    await customCsTicketBonusLogReRepository.BatchInsert(customCsTicketBonuss.Select(x => x.ID).ToList(), new CustomCsTicketBonusLog(activity.MallID,0, 0, "系统", "执行活动【"+ activity.Name+ "】", ""));
                    #endregion
                    var sendGifts = gifts.Where(k => ITCGiftUnionActivitys.Where(x => x.ActivityId == activity.ID).Select(x => x.GiftId).FirstOrDefault().Contains(k.ID));
                    foreach (var gift in sendGifts)
                    {
                        #region 写入日志
                        await customCsTicketBonusLogReRepository.BatchInsert(customCsTicketBonuss.Select(x => x.ID).ToList(), new CustomCsTicketBonusLog(activity.MallID,0, 0, "系统", "执行礼品【" + gift.Name + "】", ""));
                        #endregion
                        var count = (int)giftIds.Where(x => x["id"] == gift.ID).FirstOrDefault()["count"];
                        if (gift.giftstandard != null && gift.giftstandard.Count() > 0)
                        {
                            foreach (var item in gift.giftstandard)
                            { 
                                item.count = item.count * count;
                                var exchangeResult = await Mc.Gift.Client.APIClient.GetInstance.ExchangeForMp(new ExchangeRequest()
                                {
                                    Count = item.count,
                                    MallID = MallID,
                                    GID = item.giftId,
                                    UID = customCsTicketBonuss.FirstOrDefault().UID,
                                });
                                #region 写入日志
                                await customCsTicketBonusLogReRepository.BatchInsert(customCsTicketBonuss.Select(x => x.ID).ToList(), new CustomCsTicketBonusLog(activity.MallID,0, 0, "系统", "兑换礼物【" + item.giftName + "】", Newtonsoft.Json.JsonConvert.SerializeObject(exchangeResult)));
                                #endregion
                                GiftRecords.Add(new giftRecord()
                                {
                                    Count = item.count,
                                    CustomGiftName = gift.Name.Trim(),
                                    CustomGiftId = gift.ID,
                                    GiftId = item.giftId,
                                    GiftName = item.giftName.Trim(),
                                    Success = exchangeResult.Code == 1,
                                    userChange = exchangeResult.Code != 1,
                                    userAdd = false,
                                    OrderNo = exchangeResult.OrderNo?.Trim(),
                                    msg = exchangeResult.Message?.Trim(),
                                    Activitie = new ActivityData()
                                    {
                                        id = activity.ID,
                                        name = activity.Name.Trim()
                                    }
                                });
                               
                            }
                        }
                    }
                }
                foreach (var item in customCsTicketBonuss)
                {
                    await iTCCsTicketBonusRepository.FindOneAndUpdateAsync(x => x.ID == item.ID, CustomCsTicketBonusRepository.Update.Set(x => x.GiftRecords, GiftRecords).Set(x => x.UpdateTime, DateTime.Now));
                    #region 写入日志
                    await customCsTicketBonusLogReRepository.InsertAsync(new CustomCsTicketBonusLog(item.MallID,item.ID, 0, "系统", "更新记录数据:添加兑换信息", Newtonsoft.Json.JsonConvert.SerializeObject(GiftRecords)));
                    #endregion
                }
            });
            return new Tuple<bool, string>(string.IsNullOrEmpty(allMsg) ? true : false, string.IsNullOrEmpty(allMsg) ? allMsg : allMsg.Substring(0, allMsg.Length - 1));
        }


        public async Task<Tuple<bool, string>> saveGiftRecord(List<giftRecord> giftRecords, long id, long CMSUserId, string CMSUserName)
        {
            if (giftRecords==null|| giftRecords.Count<=0) {
                return new Tuple<bool, string>(false, "礼品数据不能为空");
            }
            var entity = await iTCCsTicketBonusRepository.GetAsync(x => x.ID == id);
            if (entity == null)
            {
                return new Tuple<bool, string>(false, "id参数错误");
            }
            var list = await iTCCsTicketBonusRepository.GetListAsync(x => x.UnionNo == entity.UnionNo&&x.MallID== entity.MallID);
            foreach(var item in list)
            {
                await iTCCsTicketBonusRepository.UpdateOneAsync(x => x.ID == item.ID, CustomCsTicketBonusRepository.Update.Set(x => x.GiftRecords, giftRecords).Set(x=>x.UpdateTime,DateTime.Now)
                    .Set(x => x.Updator, CMSUserName).Set(x => x.UpdatorID, CMSUserId));
                #region 写入日志
                await customCsTicketBonusLogReRepository.InsertAsync(new CustomCsTicketBonusLog(item.MallID, item.ID, CMSUserId, CMSUserName, "记录数据:添加兑换信息", Newtonsoft.Json.JsonConvert.SerializeObject(giftRecords)));
                #endregion
            }
            return new Tuple<bool, string> (true, "成功");
        }

        public async Task<Tuple<string, List<ITCGiftOrActivity>, List<GiftInfoModel>>> ListGiftOrActivity(long MallID, string name, int limit = 0)
        {
            Tuple<string, List<ITCGiftOrActivity>, List<GiftInfoModel>> result;
            try
            {
                var gifts = await Mc.Gift.Client.APIClient.GetInstance.GetListAsync(new Gift.ClientApp.Service.ContractModel.GiftInfoListRequest()
                {
                    MallID = MallID,
                    PageIndex = 1,
                    PageSize = 1000,
                     IsMPGift = true,
                });
                if (gifts.Code != 1)
                {
                    throw new Exception(gifts.Message);
                }

                name = (name + "").Trim();
                var list = await ITCGiftOrActivityRepostory.GetListAsync(x => x.IsDel == false && x.MallID == MallID && x.Name.Contains(name));
                if (limit > 0)
                {
                    list = list.Take(limit).ToList();
                }
                result = new Tuple<string, List<ITCGiftOrActivity>, List<GiftInfoModel>>("", list, gifts.Data);
            }
            catch (Exception ex)
            {
                result = new Tuple<string, List<ITCGiftOrActivity>, List<GiftInfoModel>>(ex.Message, null, null);
            }
            return result;
        }

        public async Task<Tuple<string, bool>> SaveGiftOrActivity(ITCGiftOrActivity entity)
        {
            Tuple<string, bool> result;
            entity = DefaultVal<ITCGiftOrActivity>(entity);
            try
            {
                List<long> tempGiftUnionActivity = entity.GiftUnionActivity;
                if (entity.ID <= 0)
                {
                   await ITCGiftOrActivityRepostory.InsertAsync(entity);
                }
                else
                {
                    entity = await ITCGiftOrActivityRepostory.FindOneAndUpdateAsync(x => x.MallID == entity.MallID && x.ID == entity.ID, entity, true);
                }
                if (tempGiftUnionActivity != null && tempGiftUnionActivity.Count > 0)
                {
                    var tempITCGiftUnionActivity = await ITCGiftUnionActivityRepository.GetAsync(x => x.MallID == entity.MallID && x.ActivityId == entity.ID);
                    ITCGiftUnionActivity iTCGiftUnion = new ITCGiftUnionActivity()
                    {
                        MallID = entity.MallID,
                        ActivityId = entity.ID,
                        GiftId = tempGiftUnionActivity.Distinct().ToList(),
                        ID = tempITCGiftUnionActivity == null ? 0 : tempITCGiftUnionActivity.ID
                    };
                    iTCGiftUnion = DefaultVal<ITCGiftUnionActivity>(iTCGiftUnion);
                    await ITCGiftUnionActivityRepository.FindOneAndUpdateAsync(x => x.MallID == entity.MallID && x.ActivityId == entity.ID, iTCGiftUnion, true);
                }
                result = new Tuple<string, bool>("", true);
            }
            catch (Exception ex)
            {
                result = new Tuple<string, bool>(ex.Message, false);
            }
            return result;
        }

        public async Task<Tuple<string, bool>> DelGiftOrActivity(long id)
        {
            Tuple<string, bool> result;
            ITCGiftOrActivity entity = await ITCGiftOrActivityRepostory.GetAsync(x => x.ID == id);
            try
            {
                await Del(ITCGiftOrActivityRepostory, entity);
                result = new Tuple<string, bool>("", true);
            }
            catch (Exception ex)
            {
                result = new Tuple<string, bool>(ex.Message, false);
            }
            return result;
        }


        public async Task<Tuple<bool, List<ITCGiftUnionActivity>,string >> ITCGiftUnionActivities(long mallid)
        {
            try
            {
                var data= await ITCGiftUnionActivityRepository.GetListAsync(x => x.MallID == mallid);
                return new Tuple<bool, List<ITCGiftUnionActivity>, string>(true, data,"");
            }
            catch (Exception ex)
            {
                return new Tuple<bool, List<ITCGiftUnionActivity>, string>(false, null,ex.Message);
            }
        }
        /// <summary>
        /// 修改积分换礼备注
        /// </summary>
        /// <param name="id"></param>
        /// <param name="giftExchangeRemark"></param>
        /// <returns></returns>
        public async Task<Tuple<bool, string>> EditGiftExchangeRemark(long id, string giftExchangeRemark)
        {
           var entity=await iTCCsTicketBonusRepository.GetAsync(x => x.ID == id);
            if (entity == null)
            {
                return new Tuple<bool, string>(false, "数据异常");
            }
            try
            {
                entity.GiftExchangeRemarks = giftExchangeRemark;
                entity = DefaultVal<CustomCsTicketBonus>(entity);
                await iTCCsTicketBonusRepository.UpdateOneAsync(x => x.ID == id, entity);
                return new Tuple<bool, string>(true, string.Empty);
            }
            catch (Exception ex)
            {
                return new Tuple<bool, string>(false, ex.Message);
            }
        }

        public async Task<List<CustomCsTicketBonusLog>> getCustomCsTicketBonusLog(long mallId,long id) {

            return await customCsTicketBonusLogReRepository.GetList(mallId,id);
        }
    }
}
