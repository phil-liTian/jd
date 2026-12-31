
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Mall.Code;
using MongoDB.Driver;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Repository;
using Mc.ClientUser.ThirdPartAgent.Interface;
using Mc.ClientUser.ThirdPartAgent.Model;
using Mc.ClientUser.Util;
using Mc.ClientUser.ThirdPartAgent.Base;
using Mc.Mall.Entity;
using Mc.ClientUser.Enum;
using MongoDB.Repository;
using Mc.ClientUser.Code;

using Mc.ClientUser.Entity.Statistics;

using Mc.ClientUser.Service.ContractModel;
using Mc.ClientUser.MQ;
using Mc.ClientUser.MQ.Model.SubModel;
using MallCoo.Framework.MongoDB;
using Mc.ClientUser.ThirdPartAgent.Interface.Model;


#if Mc_Mall_Enum
using Mc.Mall.Enum;
#else
using Mallcoo.Lib.Enum;
#endif

namespace Mc.ClientUser.ThirdPartAgent.Agent
{
    /// <summary>
    /// Mallcoo标准版crm1.0
    /// </summary>
    public class CRM1_Agent : UserBase, IUser
    {
        #region 仓储

        private UserRepo userRepo
        {
            get { return RepositoryContainer.Resolve<UserRepo>(); }
        }

        private MallCardRepo mallCardRepo
        {
            get { return RepositoryContainer.Resolve<MallCardRepo>(); }
        }

        private MemberCardConfigRepo memberCardConfigRepo
        {
            get { return RepositoryContainer.Resolve<MemberCardConfigRepo>(); }
        }

        private MallCardSettingRepo mallCardSettingRepo
        {
            get { return RepositoryContainer.Resolve<MallCardSettingRepo>(); }
        }

        private static GradeRecordRepo gradeRecordRepo
        {
            get { return RepositoryContainer.Resolve<GradeRecordRepo>(); }
        }

        private ProjectConfigRepo projectConfigRepo
        {
            get { return RepositoryContainer.Resolve<ProjectConfigRepo>(); }
        }

        private GradeChangeRuleRepo gradeChangeRuleRepo
        {
            get { return RepositoryContainer.Resolve<GradeChangeRuleRepo>(); }
        }

        private BonusHistoryUserRepo bonushistoryuserrep
        {
            get { return RepositoryContainer.Resolve<BonusHistoryUserRepo>(); }
        }

        private UserInfoRepo userInfoRepo
        {
            get { return RepositoryContainer.Resolve<UserInfoRepo>(); }
        }

        //private UserUpDeStaticRepo userUpDeStaticRepo
        //{
        //    get { return RepositoryContainer.Resolve<UserUpDeStaticRepo>(); }
        //}

        private static BonusClearRuleRepo bonusClearRuleRepo
        {
            get { return RepositoryContainer.Resolve<BonusClearRuleRepo>(); }
        }

        private static UserBonusClearHistoryRepo userBonusClearHistoryRepo
        {
            get { return RepositoryContainer.Resolve<UserBonusClearHistoryRepo>(); }
        }

        private static BonusHistoryUserRepo bonusHistoryUserRepo
        {
            get { return RepositoryContainer.Resolve<BonusHistoryUserRepo>(); }
        }

        private static GradeChangeRuleV2Repo gradeChangeRuleV2Repo
        {
            get { return RepositoryContainer.Resolve<GradeChangeRuleV2Repo>(); }
        }

        private static MallRepo mallRepo
        {
            get { return RepositoryContainer.Resolve<MallRepo>(); }
        }
        private static ConsumeSkuRepo consumeSkuRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ConsumeSkuRepo>();
            }
        }
        private static ConsumeRepo consumeRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ConsumeRepo>();
            }
        }
        private static AddMemberRepo addMemberRepo
        {
            get
            {
                return RepositoryContainer.Resolve<AddMemberRepo>();
            }
        }

        private UserBusinessPoolRepo userBusinessPoolRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserBusinessPoolRepo>();
            }
        }
        public ChangeMobileHistoryRepo changeMobileHistoryRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ChangeMobileHistoryRepo>();
            }
        }

        private FixMobileCountryCodeHistoryRepo _fixMobileCountryCodeHistoryRepo => RepositoryContainer.Resolve<FixMobileCountryCodeHistoryRepo>();

        private UserSNSInfoRepo userSNSInfoRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserSNSInfoRepo>();
            }
        }

        private ChangeUserStatusHistoryRepo changeUserStatusHistoryRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ChangeUserStatusHistoryRepo>();
            }
        }
        #endregion

        #region 用户信息

        public async Task<BaseModel> ChangeUserMobile(MallCard mallCard, long mallid, long userid, string newMobile, string oldMobile, long updatorID, string updator)
        {
            BaseModel res = new Model.BaseModel();
            return res;
        }

        public async Task<BaseModel> ChangeUserMobileCheck(long mallid, string mobile)
        {
            BaseModel res = new Model.BaseModel();
            var user = await GetUserByMobile(mallid, mobile);
            if (user != null)
            {
                res.DStatus = CodeEnum.UserPhoneIsRegistered.GetValue();
                res.Message = CodeEnum.UserPhoneIsRegistered.GetDesc();
                return res;
            }

            return res;
        }

        #endregion

        #region 会员信息

        public async Task<Mc.ClientUser.Entity.MallCard> GetMallCard(long mallID, long userID = 0, long ID = 0, string cardNo = "", string mobile = "", string refID = "", bool isonlythirdCRM = false, bool isrealBonus = false, bool isIgnoreState = false, bool isNotSyncMemberInfo = false)
        {
            if (ID != 0)
            {
                MallCard mallcard = null;
                if (isIgnoreState)
                {
                    mallcard = await mallCardRepo.GetAsync(x => x.MallID == mallID && x.ID == ID && x.Status != Status.Deleted && x.IsBindUser == true, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
                }
                else
                {
                    mallcard = await mallCardRepo.GetAsync(x => x.MallID == mallID && x.ID == ID && x.Status == Status.Normal && x.IsBindUser == true, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
                }

                if (mallcard == null)
                {
                    return null;
                }

                mallcard.CacheBonus = mallcard.Bonus;
                return mallcard;
            }

            if (userID != 0)
            {
                MallCard mallcard = null;
                if (isIgnoreState)
                {
                    mallcard = await mallCardRepo.GetAsync(x => x.MallID == mallID && x.UID == userID && x.Status != Status.Deleted && x.IsBindUser == true, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
                }
                else
                {
                    mallcard = await mallCardRepo.GetAsync(x => x.MallID == mallID && x.UID == userID && x.Status == Status.Normal && x.IsBindUser == true, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
                }

                if (mallcard == null)
                {
                    mallcard = await ActiveMallCard(mallID, userID, mobile, cardNo, refID);
                    if (mallcard == null)
                    {
                        return null;
                    }

                }

                mallcard.CacheBonus = mallcard.Bonus;
                return mallcard;
            }
            else if (!string.IsNullOrWhiteSpace(cardNo))
            {
                MallCard mallcard = null;
                if (isIgnoreState)
                {
                    mallcard = await mallCardRepo.GetAsync(t => t.MallID == mallID && t.CardNo == cardNo && t.Status != Status.Deleted && t.IsBindUser == true, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
                }
                else
                {
                    mallcard = await mallCardRepo.GetAsync(t => t.MallID == mallID && t.CardNo == cardNo && t.Status == Status.Normal && t.IsBindUser == true, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
                }

                if (mallcard == null)
                {
                    mallcard = await ActiveMallCard(mallID, userID, mobile, cardNo, refID);
                    if (mallcard == null)
                    {
                        return null;
                    }
                }

                mallcard.CacheBonus = mallcard.Bonus;
                return mallcard;
            }
            else if (!string.IsNullOrWhiteSpace(mobile))
            {
                MallCard mallcard = null;
                if (isIgnoreState)
                {
                    mallcard = await mallCardRepo.GetAsync(t => t.MallID == mallID && t.Mobile == mobile && t.Status != Status.Deleted && t.IsBindUser == true, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
                }
                else
                {
                    mallcard = await mallCardRepo.GetAsync(t => t.MallID == mallID && t.Mobile == mobile && t.Status == Status.Normal && t.IsBindUser == true, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
                }

                if (mallcard == null)
                {
                    mallcard = await ActiveMallCard(mallID, userID, mobile, cardNo, refID);
                    if (mallcard == null)
                    {
                        return null;
                    }
                }

                mallcard.CacheBonus = mallcard.Bonus;
                return mallcard;
            }
            else if (!string.IsNullOrWhiteSpace(refID))
            {
                MallCard mallcard = null;
                if (isIgnoreState)
                {
                    mallcard = await mallCardRepo.GetAsync(t => t.MallID == mallID && t.RefID == refID && t.Status != Status.Deleted && t.IsBindUser == true, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
                }
                else
                {
                    mallcard = await mallCardRepo.GetAsync(t => t.MallID == mallID && t.RefID == refID && t.Status == Status.Normal && t.IsBindUser == true, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
                }

                if (mallcard == null)
                {
                    mallcard = await ActiveMallCard(mallID, userID, mobile, cardNo, refID);
                    if (mallcard == null)
                    {
                        return null;
                    }
                }

                mallcard.CacheBonus = mallcard.Bonus;
                return mallcard;
            }
            else
            {
                return null;
            }
        }

        public async Task<double> GetUserRealBonus(long mallid, long userid)
        {
            var mallcard = await mallCardRepo.GetAsync(t => t.MallID == mallid && t.UID == userid && t.Status == Status.Normal && t.IsBindUser == true);
            if (mallcard != null)
            {
                return mallcard.Bonus;
            }
            else
            {
                return 0;
            }
        }

        public async Task<BaseModel> UpdateMallCard(long id, Mc.ClientUser.Entity.MallCard mallcard, string cardCode, string remark, int? gradeChangeType, string graderecordRemark, Status? status, bool isChangeMallCard = true, int businessType = 0, string businessName = "", string businessParameter = "")
        {
            BaseModel basemodel = new BaseModel();
            if (isChangeMallCard)
            {
                long? logicID = null;
                if (mallcard.Status != Status.Normal)
                {
                    logicID = id;
                }

                mallcard.LogicID =logicID;
                await mallCardRepo.UpdateOneAsync(x => x.ID == id, mallcard);
            }
            return basemodel;
        }

        public async Task<BaseModel> AddMallCard(Mc.ClientUser.Entity.MallCard mallcard, bool IsChangeCard = false, string cardCode = "", string unionID = "")
        {
            BaseModel resBaseModel = new Model.BaseModel();
            mallcard.IsFromThird = false;
            mallcard.SourceMallID = mallcard.MallID;
            await InsertMallCard(mallcard);
            //await mallCardRepo.InsertAsync(mallcard, WriteConcern.Acknowledged);
            return resBaseModel;
        }

        public async Task<BonusUpdateDModel> UpdateBonus(long mallid, long userid, double bonus, string password, BonusAction bonusAction, string reason = "", string refID = "", double cost = 0, string other = "", string shopName = "", int businessSourceID = 0, string businessSourceData = "", bool isAsynchronous = false, DateTime? BonusTime = null, long creatorID = 0, string creator = "", DateTime? bonusClearTime = null, string oriRefID_Revoke = "")
        {
            BonusUpdateDModel res = new BonusUpdateDModel();
            Mc.ClientUser.Entity.MallCard mallcard = await mallCardRepo.GetAsync(t => t.UID == userid && t.MallID == mallid && t.Status == Status.Normal && t.IsBindUser == true, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);

            if (mallcard == null || mallcard.Status != Status.Normal)
            {
                res.DStatus = CodeEnum.MallCardIsNull.GetValue();
                res.Message = CodeEnum.MallCardIsNull.GetDesc();
                return res;
            }
            var mallobj = await mallRepo.GetAsync(g => g.ID == mallid && g.Status == Status.Normal);
            if (mallobj == null)
            {
                res.DStatus = CodeEnum.MallNotExistOrNormal.GetValue();
                res.Message = CodeEnum.MallNotExistOrNormal.GetDesc();
                return res;

            }

            //积分池
            List<long> listMallIDBonus = new List<long>();
            var userBusinessBonusPool = await userBusinessPoolRepo.GetAsync(t => t.GroupID == mallobj.GroupID && t.IDList.Contains(mallobj.ID) && (t.BusinessType == Enum.BusinessType.BonusPool || t.BusinessType == Enum.BusinessType.MemberBonusPool) && t.Status == Status.Normal);
            if (userBusinessBonusPool != null && userBusinessBonusPool.IDList != null && userBusinessBonusPool.IDList.Count > 0)
            {
                listMallIDBonus = userBusinessBonusPool.IDList;
            }
            res.MallCard = mallcard;
            //积分时间取值
            var bonusTime = BonusTime.HasValue && BonusTime.Value > DateTime.MinValue ? BonusTime.Value : DateTime.Now;
            //获取消费时会员卡等级
            var cardtypeid = await gradeRecordRepo.GetCardTypeIDByTime(mallid, userid, bonusTime, (mallcard.CardTypeID.HasValue ? mallcard.CardTypeID.Value : 0));
            res.CardTypeID = cardtypeid;

            Mc.ClientUser.Entity.MallCard upres = null;
            if (bonus == 0)
            {
                return res;
            }

            if (bonus > 0)
            {
                UpdateDefinition<Mc.ClientUser.Entity.MallCard> update = null;
                //退还积分不统计

                if (bonusAction == Enum.BonusAction.Activity_Redu_Return || bonusAction == Enum.BonusAction.FullGift_Redu_Return || bonusAction == Enum.BonusAction.Product_Redu_Return || bonusAction == Enum.BonusAction.Cost_Return || bonusAction == Enum.BonusAction.FullGift_Return)
                {
                    update = MallCardRepo.Update.Inc(x => x.Bonus, bonus).Set("UpdateTime", DateTime.Now);
                }
                else
                {
                    //更新本地积分
                    update = MallCardRepo.Update.Inc(x => x.Bonus, bonus).Inc(x => x.TotalBonus, bonus).Set("UpdateTime", DateTime.Now);
                }

                //按积分池更新积分
                if (listMallIDBonus.Count > 1)
                {
                    // await mallCardRepo.UpdateManyAsync(t => t.ProjectType == mallcard.ProjectType && t.UID == mallcard.UID && t.IsBindUser == true && t.Status == Status.Normal, update);
                    await mallCardRepo.UpdateManyAsync(t => listMallIDBonus.Contains(t.MallID) && t.UID == mallcard.UID && t.IsBindUser == true && t.Status == Status.Normal, update);
                    upres = await mallCardRepo.GetAsync(t => t.ID == mallcard.ID, readPreference: ReadPreference.PrimaryPreferred);
                }
                else
                {
                    upres = await mallCardRepo.FindOneAndUpdateAsync(t => t.ID == mallcard.ID, update, writeConcern: WriteConcern.Acknowledged);
                }


                //记录积分变更日志
                //await userUpDeStaticRepo.UpdateOneAsync(t => t.MallID == mallid && t.UID == userid,
                //    UserUpDeStaticRepo.Update.Set("MallID", mallid).Set("UID", userid).Set("LastBonusTime", DateTime.Now).Set("UpdateTime", DateTime.Now), isUpsert: true);
                if (upres != null)
                {
                    mallcard.Bonus = upres.Bonus;
                    mallcard.TotalBonus = upres.TotalBonus;
                }
            }
            else
            {
                UpdateDefinition<Mc.ClientUser.Entity.MallCard> update = MallCardRepo.Update.Inc(x => x.Bonus, bonus).Set("UpdateTime", DateTime.Now);
                if (bonusAction == Enum.BonusAction.Activity_Redu_Return || bonusAction == Enum.BonusAction.FullGift_Redu_Return || bonusAction == Enum.BonusAction.Product_Redu_Return || bonusAction == Enum.BonusAction.Cost_Return || bonusAction == Enum.BonusAction.FullGift_Return)
                {
                    update = MallCardRepo.Update.Inc(x => x.Bonus, bonus).Inc(x => x.TotalBonus, bonus).Set("UpdateTime", DateTime.Now);
                }

                //按积分池更新积分
                if (listMallIDBonus.Count > 1)
                {
                    var up = await mallCardRepo.UpdateManyAsync(t => listMallIDBonus.Contains(t.MallID) && t.UID == mallcard.UID && t.IsBindUser == true && t.Status == Status.Normal && t.Bonus >= -bonus, update, writeConcern: WriteConcern.Acknowledged);
                    if (up.ModifiedCount == 0)
                    {
                        res.DStatus = Mc.ClientUser.Code.BonusCodeEnum.BonusLessError.GetValue();
                        res.Message = Mc.ClientUser.Code.BonusCodeEnum.BonusLessError.GetDesc();
                        return res;
                    }

                    upres = await mallCardRepo.GetAsync(t => t.ID == mallcard.ID, readPreference: ReadPreference.PrimaryPreferred);
                }
                else
                {
                    var up = upres = await mallCardRepo.FindOneAndUpdateAsync(t => t.ID == mallcard.ID && t.Bonus >= -bonus, update, writeConcern: WriteConcern.Acknowledged);
                    if (up == null)
                    {
                        res.DStatus = Mc.ClientUser.Code.BonusCodeEnum.BonusLessError.GetValue();
                        res.Message = Mc.ClientUser.Code.BonusCodeEnum.BonusLessError.GetDesc();
                        return res;
                    }
                }

                if (upres != null)
                {
                    mallcard.Bonus = upres.Bonus;
                    mallcard.TotalBonus = upres.TotalBonus;
                }
            }

            if (upres == null)
            {
                res.DStatus = BonusCodeEnum.BonusValueError.GetValue();
                res.Message = BonusCodeEnum.BonusValueError.GetDesc();
                return res;
            }
            else
            {
                ///当获得积分大于或者小于0时触发积分推送
                if (bonus != 0)
                {
                    #region 消息中心推送2.0
                    try
                    {
                        //触发积分变更推送
                        //消息推送参数
                        Dictionary<string, string> parameters = new Dictionary<string, string>();
                        parameters.Add("curScore", (mallcard.Bonus).ToString());
                        parameters.Add("changeScore", bonus.ToString());
                        parameters.Add("changeTime", DateTime.Now.ToString("yyyy年MM月dd日 HH:mm:ss"));
                        parameters.Add("scoreType", bonusAction.GetDesc());
                        parameters.Add("changeRemark", reason);
                        MessageCenter2.Client.Std.contract.SendMessageRequest msgRequest = new MessageCenter2.Client.Std.contract.SendMessageRequest()
                        {
                            Module = "point",
                            Event = "pointchange",
                            MallId = mallid,
                            Parameters = parameters,
                            UserAuth = new MessageCenter2.Client.Std.contract.UserAuth() { UserId = userid }
                        };
                        await Mc.MessageCenter2.Client.Std.MessageService.Instance.SendMessage(msgRequest);
                    }
                    catch (Exception ex)
                    {

                    }
                    #endregion
                }
                #region 积分变更事件埋点

                try
                {
                    //积分变更事件埋点

                    ClientUser.MQ.Model.MQBonusChange mqBonusChange = new ClientUser.MQ.Model.MQBonusChange()
                    {
                        EventID = string.Format("{0}{1}{2}", mallcard.MallID, bonusAction, refID),
                        MallID = mallcard.MallID,
                        UserID = mallcard.UID,
                        CardNo = mallcard.CardNo,
                        GetBonus = bonus,
                        AfterBonus = mallcard.Bonus,
                        BonusAction = bonusAction,
                        Desc = reason,
                        RefID = refID,
                        CreateTime = DateTime.Now,
                        BusinessSourceID = businessSourceID,
                        BusinessSourceData = businessSourceData,
                        CardTypeID = cardtypeid
                    };

                    MQClient.Instance.mqclient.Publish<string>(Newtonsoft.Json.JsonConvert.SerializeObject(mqBonusChange), "user.bonuschange", "user");
                    //增加按MallID路由exchange，给定制使用
                    MQClientTopic.Instance.mqClientTopic.Publish<string>(Newtonsoft.Json.JsonConvert.SerializeObject(mqBonusChange), "usertopic.bonuschange." + mqBonusChange.MallID, "usertopic");


                }
                catch (Exception ex)
                {

                }
                #endregion

            }

            return res;
        }

        /// <summary>
        /// 添加积分历史
        /// </summary>
        /// <param name="bonusHistoryUser"></param>
        /// <returns></returns>
        public async Task<bool> AddBonusHistory(BonusHistoryUser bonusHistoryUser)
        {
            await bonushistoryuserrep.InsertAsync(bonusHistoryUser);
            return true;
        }

        /// <summary>
        /// 查询积分历史
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="userid"></param>
        /// <param name="pageindex"></param>
        /// <param name="pagesize"></param>
        /// <returns></returns>
        public async Task<BonusHistoryListDModel> GetBonusHistoryList(long mallid, long userid, DateTime? bonusStartTime, DateTime? bonusEndTime, int pageindex, int pagesize)
        {
            BonusHistoryListDModel res = new Model.BonusHistoryListDModel() { BonusHistoryList = new List<Model.BonusHistoryDModel>() };
            Dictionary<long, string> mallDict = new Dictionary<long, string>();
            var projectconfig = await projectConfigRepo.GetAsync(t => t.IDList.Contains(mallid));
            if (projectconfig != null)
            {
                var mallList = await mallRepo.GetMallListByIds(projectconfig.IDList);
                if (mallList != null && mallList.Count > 0)
                {
                    mallList.ForEach(t => mallDict.Add(t.ID, t.Name));
                }
            }

            var mallcard = await mallCardRepo.GetAsync(t => t.MallID == mallid && t.UID == userid && t.IsBindUser == true && t.Status == Mall.Enum.Status.Normal);
            if (mallcard == null)
            {
                return res;
            }

            res.Bonus = mallcard.Bonus;
            //var bonushislist = await bonushistoryuserrep.GetListAsync(t => t.MallID == mallid && t.MallCardID == mallcard.ID && t.Bonus != 0, null, t => t.CreateTime, MongoDB.Repository.SortType.Descending, pagesize, pagesize * (pageindex - 1));
            var bonushislist = await bonushistoryuserrep.GetListByInterface(mallid, mallcard.ID, bonusStartTime, bonusEndTime, pageindex, pagesize);

            if (bonushislist != null && bonushislist.Count > 0)
            {
                List<Entity.Consumes.ConsumeSku> consumeSkuList = new List<Entity.Consumes.ConsumeSku>();
                List<Mc.ClientUser.Entity.Consumes.Consume> consumeList = new List<Mc.ClientUser.Entity.Consumes.Consume>();
                var refIDList = bonushislist.Where(t => t.BonusAction == BonusAction.Cost && !string.IsNullOrEmpty(t.RefID)).Select(t => t.RefID).ToList();
                if (refIDList != null && refIDList.Count > 0)
                {
                    consumeList = await consumeRepo.GetListAsync(t => t.MallID == mallid && refIDList.Contains(t.TradeID), readPreference: ReadPreference.PrimaryPreferred);
                    consumeSkuList = await consumeSkuRepo.GetListAsync(t => t.MallID == mallid && refIDList.Contains(t.TradeID) && t.Status == Status.Normal, readPreference: ReadPreference.PrimaryPreferred);
                }
                foreach (var item in bonushislist)
                {
                    var bonusHistoryDModel = new BonusHistoryDModel()
                    {
                        MallName = mallDict[item.MallID],
                        Bonus = item.Bonus,
                        BonusAction = item.BonusAction,
                        BonusType = item.BonusAction.GetDesc(),
                        BonusTime = item.BonusTime,
                        Desc = item.Desc,
                        BonusHistoryID = item.ID.ToString(),
                        Remark1 = item.Remark1,
                        Remark2 = item.Remark2,
                        Remark3 = item.Remark3,
                        Remark4 = item.Remark4
                    };
                    if (consumeList != null && consumeList.Count > 0)
                    {
                        var consumes = consumeList.FirstOrDefault(t => t.TradeID == item.RefID);
                        if (consumes != null)
                        {
                            bonusHistoryDModel.TotalAmount = consumes.TotalAmount;
                            bonusHistoryDModel.PromotionAmount = consumes.PromotionAmount;
                        }
                    }
                    if (consumeSkuList != null && consumeSkuList.Count > 0)
                    {
                        var consumeSkus = consumeSkuList.Where(t => t.TradeID == item.RefID).ToList();
                        if (consumeSkus != null && consumeSkus.Count > 0)
                        {
                            bonusHistoryDModel.ConsumeSkuList = new List<ConsumeSkuDModel>();
                            consumeSkus.ForEach(t =>
                            {
                                bonusHistoryDModel.ConsumeSkuList.Add(new ConsumeSkuDModel()
                                {
                                    ShopName = t.ShopName,
                                    ShopType = t.ShopType,
                                    ShopNumber = t.ShopNumber,
                                    SkuNumber = t.SkuNumber,
                                    ShopUnitCost = t.ShopUnitCost,
                                    ShopTotalPrice = t.ShopTotalPrice,
                                    DiscountsAmount = t.DiscountsAmount,
                                    DealWithAmount = t.DealWithAmount,
                                    Remark = t.Remark
                                });
                            });
                        }
                    }

                    res.BonusHistoryList.Add(bonusHistoryDModel);
                }
                //bonushislist.ForEach(t =>
                //{
                //    res.BonusHistoryList.Add(new BonusHistoryDModel()
                //    {
                //        MallName=mallDict[t.MallID],
                //        Bonus = t.Bonus,
                //        BonusAction = t.BonusAction,
                //        BonusType = t.BonusAction.GetDesc(),
                //        BonusTime = t.BonusTime,
                //        Desc = t.Desc,
                //        BonusHistoryID = t.ID.ToString(),
                //        Remark1 = t.Remark1,
                //        Remark2 = t.Remark2,
                //        Remark3 = t.Remark3,
                //        Remark4 = t.Remark4
                //    });
                //});
            }

            return res;
        }

        #endregion

        #region 会员卡

        public async Task<MemberCardConfig> GetMemberCardConfig(long id)
        {
            var membercardconfig = await memberCardConfigRepo.GetAsync(x => x.ID == id);
            return membercardconfig;
        }

        public async Task<List<MemberCardConfig>> GetMemberCardConfigList(long? mallID)
        {
            var memberCardConfigList = await memberCardConfigRepo.GetList(mallID);
            return memberCardConfigList;
        }

        public Task<Dictionary<Mc.ClientUser.Entity.MallCard, UserInfo>> GetThirdMallCardList(long mallID, string mobile, long uid, string userinfostr, UserInfo userinfotemp = null, BindSearchType? bindSearchType = null, string openID = "", string unionID = "")
        {
            throw new NotImplementedException();
        }

        #endregion

        /// <summary>
        /// 是否第三方CRM
        /// </summary>
        /// <returns></returns>
        public bool IsThirdCRM()
        {
            return false;
        }

        /// <summary>
        /// 按UserId查询用户简要信息
        /// </summary>
        /// <param name="mallCard"></param>
        /// <param name="sub_IMSRuleEngineSence"></param>        
        /// <param name="operateType">操作类型，1：移入黑名单，2：移入白名单</param>        
        /// <returns></returns>
        public async Task<UserCRMDModel> GetbyUserId(long mallId, string userRefId)
        {
            return null;
        }

        public async Task<BaseModel> UpdateUserInfo(UserInfo userinfo, long uid, long mallID, string userinfoStr = "", long updatorID = 0, string updator = "", int modifySource = 0)
        {
            BaseModel bm = new Model.BaseModel();
            userinfo.UpdateTime = DateTime.Now;
            if (userinfo.UID != 0)
            {
                await userInfoRepo.UpdateOneAsync(t => t.UID == userinfo.UID, userinfo, isUpsert: true, writeConcern: WriteConcern.Acknowledged);
            }
            else
            {
                userinfo.UID = uid;
                await userInfoRepo.InsertAsync(userinfo);
            }

            return bm;
        }

        public async Task<CodeDModel> GetCode(long mallID, string cardNo, string mobile, string refID, long uid = 0)
        {
            CodeDModel model = new Model.CodeDModel() { BarCode = cardNo, QrCode = cardNo, };
            return model;
        }

        public async Task<BonusRollbackDModel> BonusRollback(long mallID, long UID, string TradeSerialNo, BonusAction BonusAction)
        {
            //throw new NotImplementedException
            BonusRollbackDModel model = new BonusRollbackDModel();
            return model;
        }

        /// <summary>
        /// 积分清零的积分计算
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="UID"></param>
        /// <returns></returns>
        public async Task<BonusClearDModel> BonusClear(long mallID, long UID)
        {
            BonusClearDModel model = new BonusClearDModel();
            //是否再次计算
            bool IsOnceAgain = false;
            var bonusClearRuleList = await bonusClearRuleRepo.GetListAsync(filterExp: t => t.MallID == mallID && t.Status == Status.Normal, sortExp: t => t.ClearTime, sortType: SortType.Ascending);
            if (bonusClearRuleList != null && bonusClearRuleList.Count > 0)
            {
                DateTime currentTime = DateTime.Now;
                bonusClearRuleList.ForEach((t) =>
                {
                    var days = t.ClearTime.Day;
                    if (t.ClearTime.Month == 2 && t.ClearTime.Day == 29)
                    {
                        if ((currentTime.Year % 4 == 0 && currentTime.Year % 100 != 0) || currentTime.Year % 400 == 0)
                        {

                        }
                        else
                        {
                            days = 28;
                        }
                    }

                    DateTime date = new DateTime(currentTime.Year, t.ClearTime.Month, days);
                    t.ClearTime = date.Date;
                });
            }
            else
            {
                return model;
            }

            //获取积分清零规则（距离当前时间最近，且清零时间大于当前时间的一条清零规则）
            var bonusClearRule = bonusClearRuleList.FirstOrDefault(t => t.MallID == mallID && t.Status == Status.Normal && t.ClearTime > DateTime.Now);
            if (bonusClearRule == null)
            {
                IsOnceAgain = true;
                //bonusClearRuleList = await bonusClearRuleRepo.GetListAsync(filterExp: t => t.MallID == request.MallID && t.Status == Status.Normal, sortExp: t => t.ClearTime, sortType: MongoDB.Repository.SortType.Ascending);
                if (bonusClearRuleList != null && bonusClearRuleList.Count > 0)
                {
                    bonusClearRuleList.ForEach((t) => { t.ClearTime = t.ClearTime.AddYears(1); });

                    //获取积分清零规则（距离当前时间最近，且清零时间大于当前时间的一条清零规则）
                    bonusClearRule = bonusClearRuleList.FirstOrDefault(t => t.MallID == mallID && t.Status == Status.Normal && t.ClearTime > DateTime.Now);
                }
            }

            if (bonusClearRule != null)
            {
                //获取会员卡
                var mallCard = await mallCardRepo.GetAsync(t => t.MallID == mallID && t.UID == UID && t.Status == Status.Normal && t.IsBindUser == true);
                if (mallCard != null)
                {
                    #region 积分清零截止日期计算

                    DateTime currentTime = DateTime.Now;
                    var days = bonusClearRule.ClearEndTime.Day;
                    if (bonusClearRule.ClearEndTime.Month == 2 && bonusClearRule.ClearEndTime.Day == 29)
                    {
                        if ((currentTime.Year % 4 == 0 && currentTime.Year % 100 != 0) || currentTime.Year % 400 == 0)
                        {

                        }
                        else
                        {
                            days = 28;
                        }
                    }

                    DateTime date = new DateTime(currentTime.Year, bonusClearRule.ClearEndTime.Month, days);
                    DateTime clearEndTime = date.Date.AddYears(-(int)bonusClearRule.ClearYear);
                    if (IsOnceAgain)
                    {
                        clearEndTime = clearEndTime.AddYears(1);
                    }

                    #endregion

                    //获取用户积分清零历史记录
                    var clearHistory = await userBonusClearHistoryRepo.GetAsync(t => t.MallID == mallID && t.UserID == UID, sortExp: x => x.ClearTime, sortType: SortType.Descending);

                    if (clearHistory == null || (clearHistory != null && clearHistory.ClearTime.HasValue && clearHistory.ClearTime.Value < clearEndTime))
                    {
                        //获取会员清零截止日期之后的获得积分变更历史
                        var clearRearBonusHistoryList = await bonusHistoryUserRepo.GetListAsync(t => t.UserID == UID && t.MallID == mallID && t.CalculateTime >= clearEndTime && t.RealBonus > 0, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred, includeFieldExp: t => new { t.RealBonus });

                        double lastTotalBonus = (clearRearBonusHistoryList != null && clearRearBonusHistoryList.Count > 0 ? clearRearBonusHistoryList.Sum(t => t.RealBonus) : 0);

                        //用户可用积分大于截止日期之后的获得积分
                        if (mallCard.Bonus > lastTotalBonus)
                        {
                            double clearBonus = mallCard.Bonus - lastTotalBonus;
                            model.ClearBonus = clearBonus;
                            //2021-5-19 返回实际清零时间不做时间加减
                            ////显示清零时间为清零时间减一天
                            //model.ClearTime = bonusClearRule.ClearTime.AddDays(-1);
                            model.RealClearTime = model.ClearTime = bonusClearRule.ClearTime;
                        }
                    }
                }
            }

            return model;
        }

        /// <summary>
        /// 集团商场激活生成会员
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="uid"></param>
        /// <param name="mobile"></param>
        /// <returns></returns>
        public new async Task<MallCard> ActiveMallCard(long mallid, long uid, string mobile, string cardno, string refid)
        {
            return await base.ActiveMallCard(mallid, uid, mobile, cardno, refid);
        }

        public async Task RegisterPotentialUser(long mallID, string openID)
        {
            //throw new NotImplementedException();
        }

        public async Task<GradeMarginConditionModelResponse> GetMallCardUpCondition(long mallID, long userID, string refID)
        {
            throw new NotImplementedException();
        }

        private static async Task<GradeMarginConditionModelResponse> GetGradeMarginCondition(MallCard mallcard, List<GradeChangeRuleV2> gradeList, long mallID, long userID)
        {
            throw new NotImplementedException();
        }

        #region 获取升降级规则列表

        /// <summary>
        /// 获取升降级规则列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GradeChangeRuleV2CModelResponse> GetGradeChangeRuleV2List(long mallID, long UserID)
        {
            GradeChangeRuleV2CModelResponse res = new GradeChangeRuleV2CModelResponse();
            res.Data = new List<GradeChangeRuleV2CModel>();


            var cardconfiglist = await memberCardConfigRepo.GetListAsync(t => t.MallID == mallID, t => new { t.ID, t.Title, t.CardLevel });


            var rulelist = await gradeChangeRuleV2Repo.GetListAsync(t => t.MallID == mallID && t.Status == Mall.Enum.Status.Normal);
            if (rulelist != null && rulelist.Count > 0)
            {
                rulelist.ForEach((t) =>
                {
                    var cardcurr = cardconfiglist.Where(s => s.ID == t.CurrentMemberCardConfigID).FirstOrDefault();
                    var cardposi = cardconfiglist.Where(s => s.ID == t.PositionMemberCardConfigID).FirstOrDefault();
                    res.Data.Add(new GradeChangeRuleV2CModel()
                    {
                        CurrentMemberCardConfigID = t.CurrentMemberCardConfigID,
                        GradeType = t.GradeType,
                        MallID = t.MallID,
                        PositionMemberCardConfigID = t.PositionMemberCardConfigID,
                        CurrentMemberCardConfigTitle = cardcurr != null ? cardcurr.Title : "",
                        PositionMemberCardConfigTitle = cardposi != null ? cardposi.Title : "",
                        PositionCardLevel = cardposi != null ? cardposi.CardLevel : 0,
                        GradeConditionList = GetGradeConditionData(t.GradeConditionList)
                    });
                });
            }

            return res;
        }

        /// <summary>
        /// 升降级条件转换
        /// </summary>
        /// <param name="conditionList"></param>
        /// <returns></returns>
        private List<GradeCondition> GetGradeConditionData(List<GradeChangeRuleV2.GradeCondition> conditionList)
        {
            List<GradeCondition> gradeConditionList = new List<GradeCondition>();
            if (conditionList == null || conditionList.Count == 0)
            {
                return gradeConditionList;
            }

            conditionList.ForEach((t) =>
            {
                gradeConditionList.Add(new GradeCondition()
                {
                    DeGradeTimeCondition = t.DeGradeTimeCondition,
                    DeGradeCondition = t.DeGradeCondition,
                    UpGradeTimeCondition = t.UpGradeTimeCondition,
                    UpGradeCondition = t.UpGradeCondition,
                    ConditionValue = t.ConditionValue,
                    GradeTimeYearCondition = t.GradeTimeYearCondition
                });
            });

            return gradeConditionList;
        }

        #endregion

        /// <summary>
        /// 获取商场会员卡相关配置
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<Mc.ClientUser.Service.ContractModel.MallCardSettingResponse> GetMallCardSettingAsync(long mallID)
        {
            Mc.ClientUser.Service.ContractModel.MallCardSettingResponse res = new MallCardSettingResponse();
            var mallCardSetting = await mallCardSettingRepo.GetAsync(t => t.MallID == mallID);
            if (mallCardSetting != null)
            {
                res.Data = new MallCardSettingCModel
                {
                    ID = mallCardSetting.ID,
                    MallID = mallCardSetting.MallID,
                    IsCardAutoUpgrade = mallCardSetting.IsCardAutoUpgrade,
                    IsCardAutoDegrade = mallCardSetting.IsCardAutoDegrade,
                    FiscalStartMonth = mallCardSetting.FiscalStartMonth
                };
            }
            return res;
        }

        public async Task<int> CRMType(long mallID)
        {
            return 1;
        }

        public async Task<bool> LoginOffMallCard(long mallid, long userid, long loginofftype, UserLoginOffWays userLoginOffWays, string remarks, long creatorID = 0, string creator = "")
        {
            //注销本地会员
            return await LoginOffGroupMallCard(mallid, userid, loginofftype, userLoginOffWays, true, remarks, creatorID, creator);
        }
        /// <summary>
        /// 积分回滚
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ModifyVipBonusRevokeResponse> ModifyVipBonusRevoke(ModifyVipBonusRevokeRequest request)
        {
            ModifyVipBonusRevokeResponse res = new ModifyVipBonusRevokeResponse();

            var bhu = await bonushistoryuserrep.GetAsync(t => t.MallID == request.MallID && t.BonusAction == request.BonusAction && t.RefID == request.RefID, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
            if (bhu == null)
            {
                res.Code = BonusCodeEnum.BonusRollBackNotExist.GetValue();
                res.Message = BonusCodeEnum.BonusRollBackNotExist.GetDesc();
                return res;
            }
            BonusAction? rollbcBonusAction = GetRollBackBonusAction(bhu.BonusAction);
            if (!rollbcBonusAction.HasValue)
            {
                res.Code = -1;
                res.Message = "当前积分类型不支持回滚";
                return res;
            }
            //更改积分
            var updatebonusresult = await UpdateBonus(request.MallID, request.UserID, -bhu.Bonus, "", rollbcBonusAction.Value, refID: request.RollBackRefID, businessSourceID: request.BusinessSourceID, businessSourceData: request.BusinessSourceData);
            if (updatebonusresult.DStatus == 1)
            {
                res.Data = new ModifyVipBonusRevokeModel();
                res.Data.RollBackBonusAction = rollbcBonusAction;
                res.Data.Bonus = updatebonusresult.MallCard.Bonus;
                res.Data.GetBonus = -bhu.Bonus;
                res.Data.MallCardID = updatebonusresult.MallCard.ID;
                res.Data.CardNo = updatebonusresult.MallCard.CardNo;
                res.Data.Mobile = updatebonusresult.MallCard.Mobile;
                res.Data.CardTypeID = updatebonusresult.CardTypeID;
            }
            else
            {
                res.Code = updatebonusresult.DStatus;
                res.Message = updatebonusresult.Message;
            }
            return res;
        }

        /// <summary>
        /// 获取会员等级变更记录信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>

        public async Task<GetGradeRecordResponse> GetGradeRecord(long mallID, long userID)
        {
            GetGradeRecordResponse res = new GetGradeRecordResponse();

            var list = await gradeRecordRepo.GetListAsync(t => t.MallID == mallID && t.UserID == userID && !t.IsCreatCard && t.IsRecalculateCreate != true);
            if (list?.Count > 0)
            {
                res.Data = new List<GradeRecordCModel>();
                list.ForEach(t =>
                {
                    res.Data.Add(new GradeRecordCModel()
                    {
                        UserID = t.UserID,
                        CardNo = t.CardNo,
                        MallCardID = t.MallCardID,
                        ConsumeBonusID = t.ConsumeBonusID,
                        Mobile = t.Mobile,
                        GradeType = t.GradeType,
                        TitleAfter = t.TitleAfter,
                        TitleBefore = t.TitleBefore,
                        CardTypeAfterID = t.CardTypeAfterID,
                        CardTypeBeforeID = t.CardTypeBeforeID,
                        IsHandadjustment = t.IsHandadjustment,
                        Bonus = t.Bonus,
                        CreateTime = t.CreateTime,
                        Remark = t.Remark,
                        GradeChangeRuleID = t.GradeChangeRuleID,
                        GradeChangeType = t.GradeChangeType
                    });
                });
            }
            return res;
        }

        #region 获取待审核超上限积分
        /// <summary>
        /// 获取待审核超上限积分
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetWaitApproveBonusLimitResponse> GetWaitApproveBonusLimit(long mallID)
        {
            GetWaitApproveBonusLimitResponse res = new GetWaitApproveBonusLimitResponse();
            res.Data = new BonusLimitCModel();
            return res;
        }

        #endregion

        /// <summary>
        /// 新增异常用户（进入待审核列表-风控中心）
        /// </summary>
        /// <param name="mallCard"></param>
        /// <param name="sub_IMSRuleEngineSence"></param>
        /// <returns></returns>
        public async Task<ResponseModel> CreateRiskUserAuditHistory(MallCard mallCard, MQ_Sub_IMSRuleEngineSence sub_IMSRuleEngineSence)
        {
            ResponseModel res = new ResponseModel();
            res.Message = "该商场不支持此功能";
            return res;
        }
        /// <summary>
        /// 新增异常用户-风控中心
        /// </summary>
        /// <param name="mallCard"></param>
        /// <param name="sub_IMSRuleEngineSence">操作类型，1：移入黑名单，2：移入白名单</param>        
        /// <param name="operateType"></param>        
        /// <returns></returns>
        public async Task<ResponseModel> RiskuserInsert(MallCard mallCard, MQ.Model.SubModel.MQ_Sub_IMSRuleEngineSence sub_IMSRuleEngineSence, int operateType)
        {
            Service.ContractModel.ResponseModel res = new Service.ContractModel.ResponseModel();
            res.Message = "该商场不支持此功能";
            return res;
        }

        /// <summary>
        /// 获取用户积分清零明细
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="mallCard"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<GetClearBonusDetailResponse> GetClearBonusDetail(long mallID, MallCard mallCard, int pageIndex = 1, int pageSize = 20)
        {
            GetClearBonusDetailResponse res = new GetClearBonusDetailResponse();
            res.Code = 0;
            res.Message = "不支持此功能";
            return res;
        }

        public async Task<GetMallCardPreDeConditionResponse> GetMallCardPreDeCondition(long mallID, long userID, string refID)
        {
            GetMallCardPreDeConditionResponse res = new GetMallCardPreDeConditionResponse();
            //res.Code = 0;
            //res.Message = "不支持此功能";
            return res;
        }

        public async Task<UserExpiredBounsPlanResponse> GetUserExpiredBounsPlan(long mallID, long userID, string refID, DateTime? clearTime, int? clearPlanType)
        {
            UserExpiredBounsPlanResponse res = new UserExpiredBounsPlanResponse();
            //res.Code = 0;
            res.Message = "不支持此功能";
            return res;
        }

        /// <summary>
        /// 仅限注销删除会员
        /// </summary>
        /// <param name="mallCard"></param>
        /// <param name="loginofftype"></param>
        /// <param name="userLoginOffWays"></param>
        /// <param name="remarks"></param>
        /// <returns></returns>
        public async Task<bool> LoginOffMallCardOnly(MallCard mallCard, long loginofftype, UserLoginOffWays userLoginOffWays, string remarks, long creatorID = 0, string creator = "")
        {
            //注销本地会员
            return await LoginOffGroupMallCard(mallCard.MallID, mallCard.UID, loginofftype, userLoginOffWays, false,remarks, creatorID, creator);
        }

        public async Task<ResponseModel> AddProtectionRecord(long mallID, long userID, string refID)
        {
            ResponseModel res = new ResponseModel();
            //res.Code = 0;
            res.Message = "不支持此功能";
            return res;
        }

        #region { 修复国际手机号 }

        /// <summary>
        /// 修复国际手机号（将无区号手机号更新为带国际区号的手机号）
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="userID"></param>
        /// <param name="newMobile"></param>
        /// <param name="oldMobile"></param>
        /// <param name="remark"></param>
        /// <returns></returns>
        public async Task<Model.BaseModel> ChangeUserMobileWithoutNotificationAsync(long mallID, long userID, string newMobile, string oldMobile, string remark)
        {
            var now = DateTime.Now;
            var response = new Model.BaseModel();

            //更改mallcoo系统手机号
            await userRepo.UpdateOneAsync(t => t.ID == userID, UserRepo.Update
                .Set(t => t.Mobile, newMobile)
                .Set(t => t.UpdateTime, now));

            var projectConfig = await projectConfigRepo.GetAsync(t => t.IDList.Contains(mallID));
            if (projectConfig != null)
            {
                // 修改会员上手机号时，需要修改这个用户下所以不等于删除状态的会员
                await mallCardRepo.UpdateManyAsync(t => t.UID == userID && t.ProjectType == projectConfig.ID && t.Status != Status.Deleted, MallCardRepo.Update
                    .Set(t => t.Mobile, newMobile)
                    .Set(t => t.UpdateTime, now));

                // 查询会员(不等于删除状态)
                var existsNotDeleted = await mallCardRepo.ExistsAsync(t => t.UID == userID && t.ProjectType == projectConfig.ID && t.Status != Status.Deleted);
                if (existsNotDeleted)
                {
                    //不存在会员时，查询是否有失败的异步开卡并修改手机号
                    await addMemberRepo.UpdateManyAsync(t => projectConfig.IDList.Contains(t.MallID) && t.UID == userID && t.SyncState == SyncState.Fail, AddMemberRepo.Update
                        .Set(t => t.Mobile, newMobile)
                        .Set(t => t.UpdateTime, now));
                }
            }
            else
            {
                // 修改会员上手机号时，需要修改这个用户下所有不等于删除状态的会员
                await mallCardRepo.UpdateManyAsync(t => t.UID == userID && t.MallID == mallID && t.Status != Status.Deleted, MallCardRepo.Update
                    .Set(t => t.Mobile, newMobile)
                    .Set(t => t.UpdateTime, now));
            }
            // 记录修复国际手机号变更日志
            await _fixMobileCountryCodeHistoryRepo.CreateAsync(mallID, userID, newMobile, oldMobile, remark);

            return response;
        }

        #endregion

        /// <summary>
        /// 查询会员最近一次等级变更记录
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="userID"></param>
        /// <returns></returns>
        public async Task<GetLastGradeRecordResponse> GetLastGradeRecord(long mallID, long userID)
        {
            GetLastGradeRecordResponse res = new GetLastGradeRecordResponse();
            var gradeRecord = await gradeRecordRepo.GetAsync(t => t.MallID == mallID && t.UserID == userID && !t.IsCreatCard && !t.IsRecalculateCreate, sortExp: t => t.CreateTime, sortType: SortType.Descending);
            if (gradeRecord != null)
            {
                res.Data = new GradeRecordCModel
                {
                    CardNo = gradeRecord.CardNo,
                    UserID = gradeRecord.UserID,
                    MallCardID = gradeRecord.MallCardID,
                    ConsumeBonusID = gradeRecord.ConsumeBonusID,
                    Mobile = gradeRecord.Mobile,
                    GradeType = gradeRecord.GradeType,
                    TitleAfter = gradeRecord.TitleAfter,
                    CardTypeAfterID = gradeRecord.CardTypeAfterID,
                    TitleBefore = gradeRecord.TitleBefore,
                    CardTypeBeforeID = gradeRecord.CardTypeBeforeID,
                    IsHandadjustment = gradeRecord.IsHandadjustment,
                    Bonus = gradeRecord.Bonus,
                    CreateTime = gradeRecord.CreateTime,
                    Remark = gradeRecord.Remark,
                    GradeChangeRuleID = gradeRecord.GradeChangeRuleID,
                    GradeChangeType = gradeRecord.GradeChangeType
                };
            }

            return res;
        }

        public async Task<ResponseModel> MergeMember(long mallID, string mobile, User user, MallCard mallCard, Dictionary<string, string> fileDataDict, UserInfo userInfo, string userInfoStr = "")
        {
            ResponseModel res = new ResponseModel();
            var projectConfig = await projectConfigRepo.GetAsync(x => x.IDList.Contains(mallID));
            if (projectConfig == null)
            {
                res.Code = CodeEnum.Fail.GetValue();
                res.Message = "商场基础配置未完成—projectConfig不存在";
                return res;
            }
            long sourceMallID = 0;
            if (fileDataDict.ContainsKey("SourceMallID")
                && fileDataDict["SourceMallID"] != null
                && fileDataDict["SourceMallID"].ToString().Trim() != "")
            {
                if (long.TryParse(fileDataDict["SourceMallID"].ToString().Trim(), out sourceMallID))
                {
                    if (sourceMallID <= 0)
                    {
                        res.Code = CodeEnum.Fail.GetValue();
                        res.Message = "“SourceMallID”必须填写正确有效的大于0的数值;";
                        return res;
                    }
                }
                else
                {
                    res.Code = CodeEnum.Fail.GetValue();
                    res.Message = "“SourceMallID”必须填写正确有效的大于0的数值;";
                    return res;
                }
            }

            DateTime? createTimed = null;
            if (fileDataDict.ContainsKey("CreateTime") && fileDataDict["CreateTime"] != null)
            {
                int createTime;
                DateTime createTimedOut;
                if (int.TryParse(fileDataDict["CreateTime"].ToString().Trim(), out createTime))
                {
                    var createtimeDate = DateTime.FromOADate(Convert.ToInt32(createTime));
                    createTimed = createtimeDate;
                }
                else if (DateTime.TryParse(fileDataDict["CreateTime"].ToString().Trim(), out createTimedOut))
                {
                    createTimed = createTimedOut;
                }
                else
                {
                    res.Code = CodeEnum.Fail.GetValue();
                    res.Message = "“CreateTime”必须填写正确的文本格式的日期;";
                    return res;
                }
            }

            DateTime? applyTimed = null;
            if (fileDataDict.ContainsKey("ApplyTime") && fileDataDict["ApplyTime"] != null)
            {
                int applytime;
                DateTime applyTimedOut;
                if (int.TryParse(fileDataDict["ApplyTime"].ToString().Trim(), out applytime))
                {
                    var applytimeDate = DateTime.FromOADate(Convert.ToInt32(applytime));
                    applyTimed = applytimeDate;
                }
                else if (DateTime.TryParse(fileDataDict["ApplyTime"].ToString().Trim(), out applyTimedOut))
                {
                    applyTimed = applyTimedOut;
                }
                else
                {
                    res.Code = CodeEnum.Fail.GetValue();
                    res.Message = "“ApplyTime”必须填写正确的文本格式的日期;";
                    return res;
                }
            }

            MemberCardConfig memberCardConfig = null;

            if (mallCard == null)
            {
                memberCardConfig = await memberCardConfigRepo.GetAsync(t => t.MallID == mallID && t.IsDefault && t.Status == Status.Normal);
                if (memberCardConfig == null)
                {
                    res.Code = CodeEnum.Fail.GetValue();
                    res.Message = "商场基础配置未完成—membercardcofig不存在";
                    return res;
                }

                if (!fileDataDict.ContainsKey("CardNO")
                   || (fileDataDict.ContainsKey("CardNO") && string.IsNullOrWhiteSpace(fileDataDict["CardNO"])))
                {
                    res.Code = CodeEnum.Fail.GetValue();
                    res.Message = "新增会员时“CardNO”必须填写;";
                    return res;
                }
                else
                {

                }

                if (!fileDataDict.ContainsKey("CardId")
                   || (fileDataDict.ContainsKey("CardId") && string.IsNullOrWhiteSpace(fileDataDict["CardId"])))
                {
                    res.Code = CodeEnum.Fail.GetValue();
                    res.Message = "新增会员时“CardId”必须填写;";
                    return res;
                }
            }

            if (user == null)
            {
                //用户处理   
                user = new Mall.Entity.User()
                {
                    ID = await userRepo.CreateIncIDAsync(),
                    MallID = mallID,
                    MobileVerStatus = string.IsNullOrWhiteSpace(mobile) ? Mall.Enum.MobileVerStatus.UnAuthenticate : Mall.Enum.MobileVerStatus.Authenticated,
                    NickName = fileDataDict.ContainsKey("NickName") && fileDataDict["NickName"] != null ? fileDataDict["NickName"] : ("Mallcoo" + Guid.NewGuid().ToString().Replace("-", "").Substring(8, 5)),
                    ProjectType = projectConfig.ID,
                    Mobile = mobile,
                    Pwd = fileDataDict.ContainsKey("Password") && fileDataDict["Password"] != null ? Common.StrToMd5(fileDataDict["Password"]) : "",
                    BusinessSourceID = 203,
                    //BusinessSourceData = buTask.ID.ToString()
                    //PPUID = um.ID,
                    //DataSource = DataSource.Weixin,
                };

                await userRepo.InsertAsync(user);
            }
            else
            {
                if (fileDataDict.ContainsKey("NickName") && fileDataDict["NickName"] != null)
                {
                    await userRepo.FindOneAndUpdateAsync(t => t.ID == user.ID, UserRepo.Update.Set(t => t.NickName, fileDataDict["NickName"]).Set(t => t.UpdateTime, DateTime.Now));
                }
                if (fileDataDict.ContainsKey("Password") && fileDataDict["Password"] != null)
                {
                    await userRepo.FindOneAndUpdateAsync(t => t.ID == user.ID, UserRepo.Update.Set(t => t.Pwd, Common.StrToMd5(fileDataDict["Password"])).Set(t => t.UpdateTime, DateTime.Now));
                }
            }

            if (userInfo.ID == 0)
            {
                userInfo.MallID = mallID;
                userInfo.ProjectType = user.ProjectType;
                userInfo.UID = user.ID;
            }

            if (userInfo.ID > 0)
            {
                userInfo.UpdateTime = DateTime.Now;
                await userInfoRepo.UpdateOneAsync(t => t.ID == userInfo.ID, userInfo);
            }
            else
            {
                await userInfoRepo.InsertAsync(userInfo);
            }

            if (fileDataDict.ContainsKey("OpenID") && !string.IsNullOrWhiteSpace(fileDataDict["OpenID"]))
            {
                var openID = fileDataDict["OpenID"];
                var userSnsInfoHas = await userSNSInfoRepo.GetAsync(t => t.UserID == user.ID && t.MallID == mallID && t.SNSEnum == SNSType.WeiXin && t.Status == Status.Normal);
                if (userSnsInfoHas == null)
                {
                    UserSNSInfo userSnsInfo = new UserSNSInfo()
                    {
                        MallID = mallID,
                        OauthID = openID,
                        ProjectType = projectConfig.ID,
                        SNSEnum = SNSType.WeiXin,
                        UserID = user.ID,
                        UserID_Bac = user.ID,
                    };

                    await userSNSInfoRepo.InsertAsync(userSnsInfo);
                }
                else
                {
                    userSnsInfoHas.OauthID = openID;
                    userSnsInfoHas.UpdateTime = DateTime.Now;
                    //await userSNSInfoRepo.UpdateManyAsync(t => t.MallID == mallID && t.OauthID == openID && t.SNSEnum == SNSType.WeiXin && t.Status == Status.Normal, UserSNSInfoRepo.Update.Set("Status", Status.Deleted).Set(t => t.UpdateTime, DateTime.Now));
                    var userSNSInfoList = await userSNSInfoRepo.GetListAsync(t => t.MallID == mallID && t.OauthID == openID && t.SNSEnum == SNSType.WeiXin && t.Status == Status.Normal);
                    if (userSNSInfoList?.Count > 0)
                    {
                        foreach (var userSNSInfoItem in userSNSInfoList)
                        {
                            await userSNSInfoRepo.UpdateOneAsync(t => t.ID == userSNSInfoItem.ID,
                                UserSNSInfoRepo.Update.Set(t => t.Status, Status.Deleted)
                                .Set(t => t.LogicID, userSNSInfoItem.ID)
                                .Set(t => t.UpdateTime, DateTime.Now));
                        }
                    }
                    await userSNSInfoRepo.UpdateOneAsync(t => t.ID == userSnsInfoHas.ID, userSnsInfoHas);
                }
            }

            //是否修改状态-状态为冻结时
            bool isChangeStatus = false;
            if (fileDataDict.ContainsKey("Status") && fileDataDict["Status"] != null)
            {
                int statusValue = 0;
                if (int.TryParse(fileDataDict["Status"].ToString().Trim(), out statusValue))
                {
                    //只能冻结
                    if (statusValue == 0)
                    {
                        isChangeStatus = true;
                    }
                }
            }

            if (mallCard == null)
            {
                Entity.MallCard mallcard = new Entity.MallCard()
                {
                    Address = userInfo.Address,
                    Birthday = userInfo.Birthday,
                    //Bonus = um.Bonus.HasValue ? um.Bonus.Value : 0,
                    //TotalBonus = um.TotalBonus,
                    Gender = userInfo.Gender,
                    IDNum = userInfo.IDNum,
                    ProjectType = projectConfig.ID,
                    Mobile = mobile,
                    RefID = fileDataDict.ContainsKey("CardId") && !string.IsNullOrWhiteSpace(fileDataDict["CardId"]) ? fileDataDict["CardId"] : "",
                    MallID = mallID,
                    UserName = userInfo.UserName,
                    UID = user.ID,
                    CardNo = fileDataDict.ContainsKey("CardNO") && !string.IsNullOrWhiteSpace(fileDataDict["CardNO"]) ? fileDataDict["CardNO"] : "",
                    CardTitle = memberCardConfig.Title,
                    CardTypeID = memberCardConfig.ID,
                    IsBindUser = true,
                    IsBindCard = true,
                    CreateTime = createTimed.HasValue ? createTimed.Value : DateTime.Now,
                    ApplyTime = applyTimed.HasValue ? applyTimed.Value : DateTime.Now,
                    SourceMallID = sourceMallID > 0 ? sourceMallID : mallID,
                    BusinessSourceID = 203,
                    //BusinessSourceData = ebTask.ID.ToString()
                    //DataSource = smc.DataSource
                };

                //首次开卡生成卡等级记录
                GradeRecord gradeRecord = new GradeRecord()
                {
                    CardNo = mallcard.CardNo,
                    GradeType = GradeType.Upgrade,
                    MallCardID = mallcard.ID,
                    MallID = mallcard.MallID,
                    Mobile = mallcard.Mobile,
                    TitleAfter = mallcard.CardTitle,
                    CardTypeAfterID = mallcard.CardTypeID.Value,
                    UserID = mallcard.UID,
                    IsCreatCard = true,
                    CreateTime = mallcard.CreateTime,

                };

                await mallCardRepo.InsertAsync(mallcard, writeConcern: WriteConcern.Acknowledged);
                await gradeRecordRepo.InsertAsync(gradeRecord, writeConcern: WriteConcern.Acknowledged);
            }
            else
            {
                var upd = MallCardRepo.Update.Set("MallID", mallCard.MallID);
                if (fileDataDict.ContainsKey("CardNO"))
                {
                    upd = upd.Set(t => t.CardNo, fileDataDict["CardNO"]);
                }
                if (fileDataDict.ContainsKey("CardId"))
                {
                    upd = upd.Set(t => t.RefID, fileDataDict["CardId"]);
                }
                if (fileDataDict.ContainsKey("CreateTime"))
                {
                    if (createTimed.HasValue)
                    {
                        upd = upd.Set(t => t.CreateTime, createTimed.Value);
                    }
                }
                if (fileDataDict.ContainsKey("ApplyTime"))
                {
                    if (applyTimed.HasValue)
                    {
                        upd = upd.Set(t => t.ApplyTime, applyTimed.Value);
                    }
                }
                //if (fileDataDict.ContainsKey("Bonus"))
                //{
                //    if (um.Bonus.HasValue)
                //    {
                //        upd = upd.Set("Bonus", um.Bonus.Value);
                //    }
                //}
                if (fileDataDict.ContainsKey("Gender"))
                {
                    upd = upd.Set(t => t.Gender, userInfo.Gender);
                }
                //只能冻结
                if (isChangeStatus)
                {
                    upd = upd.Set(t => t.Status, Status.Freezed);
                    upd = upd.Set(t => t.LogicID, mallCard.ID);
                }
                if (fileDataDict.ContainsKey("SourceMallID") && sourceMallID > 0)
                {
                    upd = upd.Set(t => t.SourceMallID, sourceMallID);
                }
                upd = upd.Set(t => t.UpdateTime, DateTime.Now);
                await mallCardRepo.UpdateOneAsync(t => t.ID == mallCard.ID, update: upd);

                //存在状态字段并为冻结，生成冻结记录
                if (isChangeStatus)
                {
                    await changeUserStatusHistoryRepo.InsertAsync(new ChangeUserStatusHistory
                    {
                        Remark = "会员工具冻结",
                        TableKeyID = mallCard.ID,
                        MallID = mallCard.MallID,
                        CreateTime = DateTime.Now,
                        UpdateStatus = Status.Freezed,
                        UserUpdateStatusType = UserUpdateStatusType.MallCard,
                        Desc = ""
                    });
                }
            }

            return res;
        }

        /// <summary>
        /// 调整等级-会员工具使用
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="mallCard"></param>
        /// <param name="CardCode">会员卡Code</param>
        /// <param name="adjustmentWay">调整方式（0:不限制；1:只升级；2:只降级；）</param>
        /// <returns></returns>
        /// <returns></returns>
        public async Task<ResponseModel> UpdateMemberLevel(long mallID, MallCard mallCard, string cardCode, int adjustmentWay, long updatorID, string updator)
        {
            ResponseModel res = new ResponseModel();
            if (mallCard == null)
            {
                res.Code = CodeEnum.MallCardIsNull.GetValue();
                res.Message = CodeEnum.MallCardIsNull.GetDesc();
                return res;
            }

            var projectConfig = await projectConfigRepo.GetAsync(x => x.IDList.Contains(mallID));

            if (projectConfig == null)
            {
                res.Code = CodeEnum.Fail.GetValue();
                res.Message = "商场基础配置未完成—projectConfig不存在";
                return res;
            }

            var mall = await mallRepo.GetAsync(t => t.ID == mallID && t.Status == Status.Normal);
            if (mall == null)
            {
                res.Code = CodeEnum.MallNotExistOrNormal.GetValue();
                res.Message = CodeEnum.MallNotExistOrNormal.GetDesc();
                return res;
            }

            var memberCardConfig = await memberCardConfigRepo.GetAsync(t => t.MallID == mallID && t.Code == cardCode && t.Status == Mall.Enum.Status.Normal);
            if (memberCardConfig == null)
            {
                res.Code = CodeEnum.MemberCardConfigIsNull.GetValue();
                res.Message = CodeEnum.MemberCardConfigIsNull.GetDesc();
                return res;
            }

            var curMemberCard = await memberCardConfigRepo.GetAsync(t => t.MallID == mallID && t.ID == mallCard.CardTypeID.Value && t.Status == Mall.Enum.Status.Normal);
            if (curMemberCard == null)
            {
                res.Code = CodeEnum.MemberCardConfigIsNull.GetValue();
                res.Message = CodeEnum.MemberCardConfigIsNull.GetDesc();
                return res;
            }

            //记录变更日志
            //生成升级记录
            var graderecord = new GradeRecord();

            graderecord.CardTypeBeforeID = curMemberCard.ID;
            graderecord.TitleBefore = curMemberCard.Title;
            graderecord.CardTypeAfterID = memberCardConfig.ID;
            graderecord.TitleAfter = memberCardConfig.Title;
            graderecord.CardNo = mallCard.CardNo;
            graderecord.MallCardID = mallCard.ID;
            graderecord.MallID = mallCard.MallID;
            graderecord.TriggerMallID = mallCard.MallID;
            graderecord.Mobile = mallCard.Mobile;
            graderecord.UserID = mallCard.UID;
            graderecord.GradeChangeType = GradeChangeType.ManualAdjust;
            if ((int)memberCardConfig.CardLevel > (int)curMemberCard.CardLevel)
            {
                graderecord.GradeType = GradeType.Upgrade;
            }
            else
            {
                graderecord.GradeType = GradeType.Degrade;
            }
            graderecord.Bonus = mallCard.TotalBonus;
            graderecord.Remark = "会员工具-批量调整会员等级";

            //升级
            await gradeRecordRepo.InsertAsync(graderecord);

            await mallCardRepo.FindOneAndUpdateAsync(t => t.MallID == mallID && t.UID == mallCard.UID && t.IsBindUser == true && t.Status == Mall.Enum.Status.Normal,
                MallCardRepo.Update.Set(t => t.CardTypeID, memberCardConfig.ID)
                    .Set(t => t.CardTitle, memberCardConfig.Title)
                    .Set(t => t.UpdateTime, DateTime.Now));

            return res;
        }

        /// <summary>
        /// 集团商场激活生成会员-会员工具使用
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="uid"></param>
        /// <param name="mobile"></param>
        /// <summary>
        /// 只升级会员等级并写入降级白名单（默认不支持）
        /// </summary>
        public async Task<ResponseModel> UpgradeMemberLevelWithWhite(long mallID, MallCard mallCard, long positionMemberCardConfigId, DateTime? startTime, DateTime? endTime, long operateId, string @operator, string remark)
        {
            return new ResponseModel();
        }

        /// <param name="cardno"></param>
        /// <param name="refid"></param>
        /// <returns></returns>
        public async Task<MallCard> MemberToolsActiveMallCard(long mallid, long uid, string mobile, string cardno, string refid)
        {
            return await base.ActiveMallCard(mallid, uid, mobile, cardno, refid);
        }

        #region 获取升降级规则列表(新版)
        /// <summary>
        /// 获取升降级规则列表(新版)
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="userID"></param>
        /// <returns></returns>
        public async Task<NewGradeChangeRuleResponse> GetNewGradeChangeRuleList(long mallID, long userID)
        {
            NewGradeChangeRuleResponse res = new NewGradeChangeRuleResponse();
            res.Data = new List<NewGradeChangeRuleCModel>();

            var cardconfiglist = await memberCardConfigRepo.GetListAsync(t => t.MallID == mallID && t.Status == Status.Normal, t => new { t.ID, t.Title, t.CardLevel, t.Code });

            var rulelist = await gradeChangeRuleV2Repo.GetListAsync(t => t.MallID == mallID && t.Status == Mall.Enum.Status.Normal);
            if (rulelist != null && rulelist.Count > 0)
            {
                rulelist.ForEach((t) =>
                {
                    var cardcurr = cardconfiglist.Where(s => s.ID == t.CurrentMemberCardConfigID).FirstOrDefault();
                    var cardposi = cardconfiglist.Where(s => s.ID == t.PositionMemberCardConfigID).FirstOrDefault();
                    res.Data.Add(new NewGradeChangeRuleCModel()
                    {
                        CurrentMemberCardConfigID = t.CurrentMemberCardConfigID,
                        GradeType = t.GradeType,
                        MallID = t.MallID,
                        PositionMemberCardConfigID = t.PositionMemberCardConfigID,
                        CurrentMemberCardConfigTitle = cardcurr != null ? cardcurr.Title : "",
                        PositionMemberCardConfigTitle = cardposi != null ? cardposi.Title : "",
                        PositionCardLevel = cardposi != null ? cardposi.CardLevel : 0,
                        GradeConditionList = GetNewGradeConditionData(t.GradeConditionList, t.GradeType)
                    });
                });
            }

            return res;
        }

        /// <summary>
        /// 升降级条件转换
        /// </summary>
        /// <param name="conditionList"></param>
        /// <returns></returns>
        private static List<NewGradeCondition> GetNewGradeConditionData(List<GradeChangeRuleV2.GradeCondition> conditionList, GradeType gradeType)
        {
            List<NewGradeCondition> gradeConditionList = new List<NewGradeCondition>();
            if (conditionList == null || conditionList.Count == 0)
            {
                return gradeConditionList;
            }

            conditionList.ForEach((t) =>
            {
                if (gradeType == GradeType.Degrade && t.DeGradeTimeCondition == DeGradeTimeCondition.CurrentTotalYear)
                {
                    var myGradeTimeYearCondition = t.GradeTimeYearCondition;
                    var myCustomNumber = 0;
                    switch (t.GradeTimeYearCondition)
                    {
                        case GradeYearCondition.OneYear:
                        case GradeYearCondition.TwoYear:
                        case GradeYearCondition.ThreeYear:
                        case GradeYearCondition.FourYear:
                        case GradeYearCondition.FiveYear:
                            myCustomNumber = (int)t.GradeTimeYearCondition;
                            myGradeTimeYearCondition = t.GradeTimeYearCondition;
                            break;
                        case GradeYearCondition.ThreeMonth:
                            myCustomNumber = 3;
                            myGradeTimeYearCondition = GradeYearCondition.CustomMonth;
                            break;
                        case GradeYearCondition.SixMonth:
                            myCustomNumber = 6;
                            myGradeTimeYearCondition = GradeYearCondition.CustomMonth;
                            break;
                        case GradeYearCondition.NineMonth:
                            myCustomNumber = 9;
                            myGradeTimeYearCondition = GradeYearCondition.CustomMonth;
                            break;
                    }

                    gradeConditionList.Add(new NewGradeCondition()
                    {
                        DeGradeTimeCondition = t.DeGradeTimeCondition,
                        DeGradeCondition = t.DeGradeCondition,
                        UpGradeTimeCondition = t.UpGradeTimeCondition,
                        UpGradeCondition = t.UpGradeCondition,
                        ConditionValue = t.ConditionValue,
                        GradeTimeYearCondition = myGradeTimeYearCondition,
                        CustomNumber = myCustomNumber
                    });
                }
                else
                {
                    gradeConditionList.Add(new NewGradeCondition()
                    {
                        DeGradeTimeCondition = t.DeGradeTimeCondition,
                        DeGradeCondition = t.DeGradeCondition,
                        UpGradeTimeCondition = t.UpGradeTimeCondition,
                        UpGradeCondition = t.UpGradeCondition,
                        ConditionValue = t.ConditionValue,
                        GradeTimeYearCondition = t.GradeTimeYearCondition
                    });
                }
            });

            return gradeConditionList;
        }
        #endregion

        /// <summary>
        /// 获取会员预降级记录
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="userID"></param>
        /// <param name="refID"></param>
        /// <returns></returns>
        public virtual async Task<GetMallCardPreDeConditionResponse> GetNewMallCardPreDeCondition(long mallID, long userID, string refID)
        {
            GetMallCardPreDeConditionResponse res = new GetMallCardPreDeConditionResponse();

            return res;
        }

        /// <summary>
        /// 查询用户资料修改记录
        /// </summary>
        /// <returns></returns>
        public async Task<Service.ContractModel.GetUserInfoChangeHistoryResponse> GetUserInfoChangeHistory(long mallID, long userID, string refID, int modifySource, DateTime? createTimeStart, DateTime? createTimeEnd, int pageIndex, int pageSize)
        {
            Service.ContractModel.GetUserInfoChangeHistoryResponse res = new Service.ContractModel.GetUserInfoChangeHistoryResponse();
            return res;
        }

        /// <summary>
        /// 查询用户资料修改记录明细
        /// </summary>
        /// <returns></returns>
        public async Task<Service.ContractModel.GetUserInfoChangeItemsResponse> GetUserInfoChangeItems(long mallID, long userID, string refID, long historyID, int pageIndex, int pageSize)
        {
            Service.ContractModel.GetUserInfoChangeItemsResponse res = new Service.ContractModel.GetUserInfoChangeItemsResponse();
            return res;
        }

        /// <summary>
        /// 获取升降级备注配置
        /// </summary>
        /// <returns></returns>
        public async Task<Service.ContractModel.GetGradeCommentConfigResponse> GetGradeCommentConfig(long mallID)
        {
            Service.ContractModel.GetGradeCommentConfigResponse res = new Service.ContractModel.GetGradeCommentConfigResponse();
            return res;
        }

        /// <summary>
        /// 查询消费积分汇总
        /// </summary>
        /// <returns></returns>
        public async Task<Service.ContractModel.GetConsBonusSumResponse> GetConsBonusSum(long mallID, long UID)
        {
            Service.ContractModel.GetConsBonusSumResponse res = new Service.ContractModel.GetConsBonusSumResponse();
            return res;
        }

        /// <summary>
        /// 查询消费积分汇总(批量)
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="UIDList"></param>
        /// <returns></returns>
        public async Task<Service.ContractModel.GetConsBonusSumBatchResponse> GetConsBonusSumBatch(long mallID, List<long> UIDList)
        {
            Service.ContractModel.GetConsBonusSumBatchResponse res = new Service.ContractModel.GetConsBonusSumBatchResponse();
            return res;
        }
        /// <summary>
        /// 获取用户消费金额总和
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="UID"></param>
        /// <returns></returns>
        public async Task<GetConsumeAmonutSumResponse> GetConsumeAmonutSum(long mallID, long UID, int? year)
        {
            GetConsumeAmonutSumResponse res = new GetConsumeAmonutSumResponse();
            return res;
        }

        /// <summary>
        /// 消费积分作废
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="userID"></param>
        /// <param name="consBonusHistory"></param>
        /// <param name="updateID"></param>
        /// <param name="updator"></param>
        /// <param name="remarks"></param>
        /// <returns></returns>
        public async Task<ResponseModel> ConsumeDiscard(long mallID, long userID, SerialNumberStrong serialNumberStrong, SerialNumberWeak serialNumberWeak, long updateID, string updator, string remarks = "")
        {
            Service.ContractModel.ResponseModel res = new Service.ContractModel.ResponseModel();
            return res;
        }

        #region 招商定制接口
        /// <summary>
        /// 查询荟豆历史
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="userid"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="pageindex"></param>
        /// <param name="pagesize"></param>
        /// <returns></returns>
        public async Task<GetZsskHuiDouListResponse> ZsskGetHuiDouList(long mallid, long userid, DateTime? startTime, DateTime? endTime, int pageindex, int pagesize)
        {
            GetZsskHuiDouListResponse res = new Service.ContractModel.GetZsskHuiDouListResponse();
            return res;
        }

        /// <summary>
        /// 查询荟豆详情
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="userid"></param>
        /// <param name="transId"></param>
        /// <param name="transType"></param>
        /// <returns></returns>
        public async Task<GetZsskHuiDouDetailResponse> ZsskGetHuiDouDetail(long mallid, long userid, string transId, int transType)
        {
            Service.ContractModel.GetZsskHuiDouDetailResponse res = new Service.ContractModel.GetZsskHuiDouDetailResponse();
            return res;
        }

        /// <summary>
        /// 切换成社商银行的时候，crm中用户积分拆解详情
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="userid"></param>
        /// <returns></returns>
        public async Task<GetCrmUserBonusDetailListResponse> GetCrmUserBonusDetailList(long mallid, long userid)
        {
            Service.ContractModel.GetCrmUserBonusDetailListResponse res = new Service.ContractModel.GetCrmUserBonusDetailListResponse();
            return res;
        }
        #endregion

        /// <summary>
        /// 查询用户命中消费积分规则
        /// </summary>
        /// <returns></returns>
        public async Task<Service.ContractModel.GetConsumeBoostRuleResponse> GetConsumeBoostRule(long mallID, long userID, long shopID, string shopCode, long commercialTypeId)
        {
            Service.ContractModel.GetConsumeBoostRuleResponse res = new Service.ContractModel.GetConsumeBoostRuleResponse();
            return res;
        }

        /// <summary>
        /// 批量查询用户命中消费积分规则
        /// </summary>
        /// <returns></returns>
        public async Task<Service.ContractModel.GetConsumeBoostRuleBatchResponse> GetConsumeBoostRuleBatch(long mallID, long userID, List<long> shopIDList)
        {
            Service.ContractModel.GetConsumeBoostRuleBatchResponse res = new Service.ContractModel.GetConsumeBoostRuleBatchResponse();
            return res;
        }

        /// <summary>
        /// 商户消费积分规则查询
        /// </summary>
        /// <returns></returns>
        public async Task<Service.ContractModel.GetShopConsumeBoostRuleResponse> GetShopConsumeBoostRule(long mallID, List<long> shopIDList)
        {
            Service.ContractModel.GetShopConsumeBoostRuleResponse res = new Service.ContractModel.GetShopConsumeBoostRuleResponse();
            return res;
        }
        /// 消费判重检查，判断当前项目下有无积分成功的记录
        /// </summary>
        public async Task<Service.ContractModel.GetConsumeHistoryCheckResponse> GetConsumeHistoryCheck(Service.ContractModel.GetConsumeHistoryCheckRequest request)
        {
            Service.ContractModel.GetConsumeHistoryCheckResponse res = new Service.ContractModel.GetConsumeHistoryCheckResponse();
            return res;
        }
    }
}
