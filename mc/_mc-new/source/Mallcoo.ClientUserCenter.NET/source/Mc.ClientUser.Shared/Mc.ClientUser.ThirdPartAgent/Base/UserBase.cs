#if Mc_Mall_Enum
using Mc.Mall.Enum;
#else
using Mallcoo.Lib.Enum;
#endif
using Mc.ClientUser.Entity;
using Mc.ClientUser.Enum;
using Mc.ClientUser.Repository;
using Mc.ClientUser.ThirdPartAgent.Model;
using Mc.ClientUser.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Mall.Entity;
using Mc.Mall.Code;
using MongoDB.Repository;
using MongoDB.Driver;
using Mc.ClientUser.MQ;
using Newtonsoft.Json.Linq;
using MongoDB.Driver.Builders;
using NLog;
using Mc.ClientUser.MQ.Model;
using MongoDB.Bson;

namespace Mc.ClientUser.ThirdPartAgent.Base
{
    public class UserBase
    {
        #region 仓储

        private UserRepo userRepo
        {
            get { return RepositoryContainer.Resolve<UserRepo>(); }
        }

        private ProjectConfigRepo projectConfigRepo
        {
            get { return RepositoryContainer.Resolve<ProjectConfigRepo>(); }
        }

        private MallCardRepo mallCardRepo
        {
            get { return RepositoryContainer.Resolve<MallCardRepo>(); }
        }

        private GradeRecordRepo gradeRecordRepo
        {
            get { return RepositoryContainer.Resolve<GradeRecordRepo>(); }
        }

        private UserSNSInfoRepo usersnsinfoRepo
        {
            get { return RepositoryContainer.Resolve<UserSNSInfoRepo>(); }
        }

        private GradeChangeRuleRepo gradeChangeRuleRepo
        {
            get { return RepositoryContainer.Resolve<GradeChangeRuleRepo>(); }
        }

        private BonusHistoryUserRepo bonushistoryuserrep
        {
            get { return RepositoryContainer.Resolve<BonusHistoryUserRepo>(); }
        }

        private MemberCardConfigRepo memberCardConfigRepo
        {
            get { return RepositoryContainer.Resolve<MemberCardConfigRepo>(); }
        }

        private AddMemberRepo addMemberRepo
        {
            get { return RepositoryContainer.Resolve<AddMemberRepo>(); }
        }

        private MallGroupRepo mallGroupRepo
        {
            get { return RepositoryContainer.Resolve<MallGroupRepo>(); }
        }

        private MallRepo mallRepo
        {
            get { return RepositoryContainer.Resolve<MallRepo>(); }
        }
        private UserBusinessPoolRepo userBusinessPoolRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserBusinessPoolRepo>();
            }
        }
        private MallCardSNSTaskRepo mallCardSNSTaskRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardSNSTaskRepo>();
            }
        }
        private MallConfigRepo mallConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallConfigRepo>();
            }
        }

        private ThirdPartMemberBindTaskRepo thirdPartMemberBindTaskRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ThirdPartMemberBindTaskRepo>();
            }
        }

        private UserSNSInfoRepo userSNSInfoRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserSNSInfoRepo>();
            }
        }
        private ChangeMobileBusTaskRepo changeMobileBusTaskRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ChangeMobileBusTaskRepo>();
            }
        }

        private MemberLoginOffHistoryRepo memberLoginOffHistoryRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MemberLoginOffHistoryRepo>();
            }
        }

        private static LocalCRMMQHistoryRepo localCRMMQHistoryRepo
        {
            get
            {
                return MongoDB.Repository.RepositoryContainer.Resolve<LocalCRMMQHistoryRepo>();
            }
        }

        #endregion

        #region 用户信息

        //public async Task<User> GetUser(long userid)
        //{
        //    var user = await userRepo.GetAsync(x => x.ID == userid && x.Status == Status.Normal);
        //    return user;
        //}

        /// <summary>
        /// 添加会员
        /// </summary>
        /// <param name="userDM"></param>
        /// <returns></returns>
        public async Task AddUser(Mall.Entity.User user)
        {
            await userRepo.InsertAsync(user, writeConcern: MongoDB.Driver.WriteConcern.Acknowledged);
            #region 注册用户事件
            //注册用户事件
            try
            {
                MQ.Model.MQRegisterUser mqRegisterUser = ModelConverter.ConvertObject<User, MQ.Model.MQRegisterUser>(user);
                MQ.MQClientTopic.Instance.mqClientTopic.Publish<string>(Newtonsoft.Json.JsonConvert.SerializeObject(mqRegisterUser), "usertopic.registeruser." + user.MallID, "usertopic");
            }
            catch (Exception ex)
            {

            }
            #endregion
        }

        /// <summary>
        /// 修改会员
        /// </summary>
        /// <param name="userDM"></param>
        /// <returns></returns>
        public async Task UpdateUser(Mall.Entity.User user)
        {
            await userRepo.UpdateOneAsync(x => x.ID == user.ID, user, false);
        }

        #endregion
        public async Task<Mall.Entity.User> GetUser(long mallid, long userid)
        {
            var projectconfig = await projectConfigRepo.GetAsync(t => t.IDList.Contains(mallid));
            if (projectconfig == null)
            {
                return null;
            }

            var user = await userRepo.GetAsync(x => x.ProjectType == projectconfig.ID
            && x.ID == userid
            && x.Status == Status.Normal,
            readPreference: ReadPreference.PrimaryPreferred);
            return user;
        }
        /// <summary>
        /// 获取用户-根据商场&用户ID
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="userID"></param>
        /// <returns></returns>
        public async Task<Mall.Entity.User> GetUserByID(long mallid, long userID)
        {
            //根据ProjectType 查询，支持集团商场
            var projectconfig = await projectConfigRepo.GetAsync(t => t.IDList.Contains(mallid));
            if (projectconfig != null)
            {
                var user = await userRepo.GetAsync(x => x.ID == userID && x.ProjectType == projectconfig.ID && x.Status != Status.Deleted, readPreference: ReadPreference.PrimaryPreferred);
                return user;
            }

            return null;
        }

        public async Task<Mall.Entity.User> GetUserByMobile(long mallid, string mobile)
        {
            //根据ProjectType 查询，支持集团商场

            var projectconfig = await projectConfigRepo.GetAsync(t => t.IDList.Contains(mallid));
            //var user = await userRepo.GetAsync(x => x.MallID == mallid && x.Mobile == phone);
            //return user;
            if (projectconfig != null)
            {
                var user = await userRepo.GetAsync(x => x.Mobile == mobile && x.ProjectType == projectconfig.ID && x.Status != Status.Deleted, readPreference: ReadPreference.PrimaryPreferred);
                return user;

            }

            return null;
        }

        public async Task<UserDModel> GetUserByMobile(long mallid, string mobile, string oauthid)
        {
            UserDModel userdmodel = new UserDModel();
            var projectconfig = await projectConfigRepo.GetAsync(t => t.IDList.Contains(mallid));

            if (projectconfig != null)
            {
                var user = await userRepo.GetAsync(x => x.Mobile == mobile && x.ProjectType == projectconfig.ID && x.Status != Status.Deleted, readPreference: ReadPreference.PrimaryPreferred);

                userdmodel.User = user;

                return userdmodel;
            }

            return null;
        }

        public static Mc.MVip.Code.Enum.BonusAction ThirdCRMBonusAction(Mc.ClientUser.Enum.BonusAction bonusAction)
        {
            switch (bonusAction)
            {
                case Mc.ClientUser.Enum.BonusAction.Activity_Redu:
                    return Mc.MVip.Code.Enum.BonusAction.Activity; // MallCardHelper.BonusAction.Activity;
                case Mc.ClientUser.Enum.BonusAction.SignIn:
                    return Mc.MVip.Code.Enum.BonusAction.CheckIn; //MallCardHelper.BonusAction.CheckIn;
                case Mc.ClientUser.Enum.BonusAction.Comment:
                    return Mc.MVip.Code.Enum.BonusAction.Comment;
                case Mc.ClientUser.Enum.BonusAction.Gift_Redu:
                    return Mc.MVip.Code.Enum.BonusAction.ExchangeGift;
                case Mc.ClientUser.Enum.BonusAction.Game_Redu:
                    return Mc.MVip.Code.Enum.BonusAction.Game;
                case Mc.ClientUser.Enum.BonusAction.Groupon_Redu:
                    return Mc.MVip.Code.Enum.BonusAction.Groupon;
                case Mc.ClientUser.Enum.BonusAction.PersonInfo:
                    return Mc.MVip.Code.Enum.BonusAction.Information;
                case Mc.ClientUser.Enum.BonusAction.Activity:
                    return Mc.MVip.Code.Enum.BonusAction.JoinActivity;
                case Mc.ClientUser.Enum.BonusAction.Question:
                    return Mc.MVip.Code.Enum.BonusAction.JoinQuestionNaire;
                case Mc.ClientUser.Enum.BonusAction.MovieTicket_Redu:
                    return Mc.MVip.Code.Enum.BonusAction.MovieTicket;
                case Mc.ClientUser.Enum.BonusAction.ParkCoupon_Redu:
                    return Mc.MVip.Code.Enum.BonusAction.ParkCoupon;
                case Mc.ClientUser.Enum.BonusAction.ParkFee_Redu:
                    return Mc.MVip.Code.Enum.BonusAction.ParkFee;
                case Mc.ClientUser.Enum.BonusAction.Game:
                    return Mc.MVip.Code.Enum.BonusAction.ParticipateGame;
                case Mc.ClientUser.Enum.BonusAction.Product_Redu:
                    return Mc.MVip.Code.Enum.BonusAction.Product;
                case Mc.ClientUser.Enum.BonusAction.NewUser:
                    return Mc.MVip.Code.Enum.BonusAction.Register;
                case Mc.ClientUser.Enum.BonusAction.CostScan:
                    return Mc.MVip.Code.Enum.BonusAction.SweepConsumptionSmallTicket;
                case Mc.ClientUser.Enum.BonusAction.UseCoupon:
                    return Mc.MVip.Code.Enum.BonusAction.UseCoupon;
                case Mc.ClientUser.Enum.BonusAction.UseGrouponCoupon:
                    return Mc.MVip.Code.Enum.BonusAction.UseGrouponCoupon;
                case Mc.ClientUser.Enum.BonusAction.Lottery:
                    return Mc.MVip.Code.Enum.BonusAction.Lottery;
                case Mc.ClientUser.Enum.BonusAction.Lottery_Redu:
                    return Mc.MVip.Code.Enum.BonusAction.Lottery_Redu;
                case Mc.ClientUser.Enum.BonusAction.ParkFeeMianmi_Redu:
                    return Mc.MVip.Code.Enum.BonusAction.ParkFeeMianmi_Redu;
                case Mc.ClientUser.Enum.BonusAction.ParkFee_Redu_Return:
                    return Mc.MVip.Code.Enum.BonusAction.ParkFee_Redu;
                case Mc.ClientUser.Enum.BonusAction.ParkFeeMianmi_Redu_Return:
                    return Mc.MVip.Code.Enum.BonusAction.ParkFeeMianmi_Redu_Return;
                case Mc.ClientUser.Enum.BonusAction.Manual:
                    return Mc.MVip.Code.Enum.BonusAction.Manual;
                case Mc.ClientUser.Enum.BonusAction.Groupon:
                    return Mc.MVip.Code.Enum.BonusAction.JoinGroupon;
                case Mc.ClientUser.Enum.BonusAction.MobileVeryCode:
                    return Mc.MVip.Code.Enum.BonusAction.MobileVeryCode;
                case Mc.ClientUser.Enum.BonusAction.GiftReturn:
                    return Mc.MVip.Code.Enum.BonusAction.GiftReturn;
                case Mc.ClientUser.Enum.BonusAction.FullGift:
                    return Mc.MVip.Code.Enum.BonusAction.FullGift;
                case Mc.ClientUser.Enum.BonusAction.PromotionReward:
                    return Mc.MVip.Code.Enum.BonusAction.PromotionReward;
                case Mc.ClientUser.Enum.BonusAction.MemberRights:
                    return Mc.MVip.Code.Enum.BonusAction.MemberRights;
                case Mc.ClientUser.Enum.BonusAction.TaskReward:
                    return Mc.MVip.Code.Enum.BonusAction.TaskReward;
                case Mc.ClientUser.Enum.BonusAction.MergeMallCard:
                    return Mc.MVip.Code.Enum.BonusAction.MergeMallCard;
                case Mc.ClientUser.Enum.BonusAction.CashCoupon_Redu:
                    return Mc.MVip.Code.Enum.BonusAction.CashCoupon_Redu;
                case Mc.ClientUser.Enum.BonusAction.ProductReservation_Redu:
                    return Mc.MVip.Code.Enum.BonusAction.ProductReservation_Redu;
                case Mc.ClientUser.Enum.BonusAction.ServiceReservation_Redu:
                    return Mc.MVip.Code.Enum.BonusAction.ServiceReservation_Redu;
                case Mc.ClientUser.Enum.BonusAction.Auction_Redu:
                    return Mc.MVip.Code.Enum.BonusAction.Auction_Redu;
                case Mc.ClientUser.Enum.BonusAction.BonusClear_Redu:
                    return Mc.MVip.Code.Enum.BonusAction.BonusClear_Redu;
                case Mc.ClientUser.Enum.BonusAction.FullGift_Redu:
                    return Mc.MVip.Code.Enum.BonusAction.FullGift_Redu;
                case Mc.ClientUser.Enum.BonusAction.Cost_Rede:
                    return Mc.MVip.Code.Enum.BonusAction.Cost_Rede;
                case Mc.ClientUser.Enum.BonusAction.ResBookingSeat_Redu:
                    return Mc.MVip.Code.Enum.BonusAction.ResBookingSeat_Redu;
                case Mc.ClientUser.Enum.BonusAction.ResQueue_Redu:
                    return Mc.MVip.Code.Enum.BonusAction.ResQueue_Redu;
                case Mc.ClientUser.Enum.BonusAction.BonusCoupon_Redu:
                    return Mc.MVip.Code.Enum.BonusAction.BonusCoupon_Redu;
                case Mc.ClientUser.Enum.BonusAction.Activity_Redu_Return:
                    return Mc.MVip.Code.Enum.BonusAction.Activity_Redu_Return;
                case Mc.ClientUser.Enum.BonusAction.Cost_Return:
                    return Mc.MVip.Code.Enum.BonusAction.Cost_Return;
                case Mc.ClientUser.Enum.BonusAction.Product_Redu_Return:
                    return Mc.MVip.Code.Enum.BonusAction.Product_Redu_Return;
                case Mc.ClientUser.Enum.BonusAction.FullGift_Return:
                    return Mc.MVip.Code.Enum.BonusAction.FullGift_Return;
                case Mc.ClientUser.Enum.BonusAction.FullGift_Redu_Return:
                    return Mc.MVip.Code.Enum.BonusAction.FullGift_Redu_Return;
                case Mc.ClientUser.Enum.BonusAction.ResBookingSeat_Redu_Return:
                    return Mc.MVip.Code.Enum.BonusAction.ResBookingSeat_Redu_Return;
                case Mc.ClientUser.Enum.BonusAction.ResQueue_Redu_Return:
                    return Mc.MVip.Code.Enum.BonusAction.ResQueue_Redu_Return;
                case Mc.ClientUser.Enum.BonusAction.Others:
                    return Mc.MVip.Code.Enum.BonusAction.Others;
                case Mc.ClientUser.Enum.BonusAction.OffLine:
                    return Mc.MVip.Code.Enum.BonusAction.OffLine;
                case Mc.ClientUser.Enum.BonusAction.PromotionReward_Return:
                    return Mc.MVip.Code.Enum.BonusAction.PromotionReward_Return;

                #region 2021-7-9 用户中心与线下积分操作行为枚举对应更新
                case Mc.ClientUser.Enum.BonusAction.SignIn_ForOther:
                    return Mc.MVip.Code.Enum.BonusAction.SignIn_ForOther;
                case Mc.ClientUser.Enum.BonusAction.MallcooGold:
                    return Mc.MVip.Code.Enum.BonusAction.MallcooGold;
                case Mc.ClientUser.Enum.BonusAction.RightCenter:
                    return Mc.MVip.Code.Enum.BonusAction.RightCenter;
                case Mc.ClientUser.Enum.BonusAction.Tmall_Redu:
                    return Mc.MVip.Code.Enum.BonusAction.Tmall_Redu;
                case Mc.ClientUser.Enum.BonusAction.BookParking:
                    return Mc.MVip.Code.Enum.BonusAction.BookParking;
                case Mc.ClientUser.Enum.BonusAction.BookParkingExtend:
                    return Mc.MVip.Code.Enum.BonusAction.BookParkingExtend;
                case Mc.ClientUser.Enum.BonusAction.MallcooGold_Redu:
                    return Mc.MVip.Code.Enum.BonusAction.MallcooGold_Redu;
                case Mc.ClientUser.Enum.BonusAction.MMallcooPay_Redu:
                    return Mc.MVip.Code.Enum.BonusAction.MMallcooPay_Redu;
                case Mc.ClientUser.Enum.BonusAction.GoodsLease_Redu:
                    return Mc.MVip.Code.Enum.BonusAction.GoodsLease_Redu;
                case Mc.ClientUser.Enum.BonusAction.Tmall_Redu_Return:
                    return Mc.MVip.Code.Enum.BonusAction.Tmall_Redu_Return;
                case Mc.ClientUser.Enum.BonusAction.MovieTicket_Redu_Return:
                    return Mc.MVip.Code.Enum.BonusAction.MovieTicket_Redu_Return;
                case Mc.ClientUser.Enum.BonusAction.BookParking_Return:
                    return Mc.MVip.Code.Enum.BonusAction.BookParking_Return;
                case Mc.ClientUser.Enum.BonusAction.BookParkingExtend_Return:
                    return Mc.MVip.Code.Enum.BonusAction.BookParkingExtend_Return;
                case Mc.ClientUser.Enum.BonusAction.Groupon_Redu_Return:
                    return Mc.MVip.Code.Enum.BonusAction.Groupon_Redu_Return;
                case Mc.ClientUser.Enum.BonusAction.MallcooGold_Redu_Return:
                    return Mc.MVip.Code.Enum.BonusAction.MallcooGold_Redu_Return;
                case Mc.ClientUser.Enum.BonusAction.MallcooGold_Return:
                    return Mc.MVip.Code.Enum.BonusAction.MallcooGold_Return;
                case Mc.ClientUser.Enum.BonusAction.MMallcooPay_Redu_Return:
                    return Mc.MVip.Code.Enum.BonusAction.MMallcooPay_Redu_Return;
                case Mc.ClientUser.Enum.BonusAction.MemberPro_Rights_Return:
                    return Mc.MVip.Code.Enum.BonusAction.MemberPro_Rights_Return;
                #endregion
                case Mc.ClientUser.Enum.BonusAction.SmartVend_Redu:
                    return Mc.MVip.Code.Enum.BonusAction.SmartVend_Redu;
                case Mc.ClientUser.Enum.BonusAction.YunshanfuMultipleBonus:
                    return Mc.MVip.Code.Enum.BonusAction.YunshanfuMultipleBonus;
                case Mc.ClientUser.Enum.BonusAction.YunshanfuMultipleBonus_Redu:
                    return Mc.MVip.Code.Enum.BonusAction.YunshanfuMultipleBonus_Redu;
                case Mc.ClientUser.Enum.BonusAction.GoodsLease_Redu_Return:
                    return Mc.MVip.Code.Enum.BonusAction.GoodsLease_Redu_Return;
                case Mc.ClientUser.Enum.BonusAction.SmartVend_Deduction:
                    return Mc.MVip.Code.Enum.BonusAction.SmartVend_Deduction;
                case Mc.ClientUser.Enum.BonusAction.SmartVend_Deduction_Return:
                    return Mc.MVip.Code.Enum.BonusAction.SmartVend_Deduction_Return;
                case Mc.ClientUser.Enum.BonusAction.AliPayPVC:
                    return Mc.MVip.Code.Enum.BonusAction.AliPayPVC;
                case Mc.ClientUser.Enum.BonusAction.AliPayPVC_Return:
                    return Mc.MVip.Code.Enum.BonusAction.AliPayPVC_Return;
                default:
                    return Mc.MVip.Code.Enum.BonusAction.None;
            }
        }

        ///// <summary>
        ///// 集团商场激活生成会员
        ///// </summary>
        ///// <param name="mallid"></param>
        ///// <param name="uid"></param>
        ///// <param name="mobile"></param>
        ///// <returns></returns>
        //public async Task<MallCard> ActiveMallCard(long mallid, long uid, string mobile, string cardno, string refid)
        //{
        //    MallCard mallcard = null;
        //    var projectconfig = await projectConfigRepo.GetAsync(t => t.IDList.Contains(mallid));
        //    if (projectconfig != null && projectconfig.IsGroupMember)
        //    {
        //        if (uid != 0)
        //        {
        //            mallcard = await mallCardRepo.GetAsync(t => projectconfig.IDList.Contains(t.MallID) && t.UID == uid && t.Status == Status.Normal && t.IsBindUser == true, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
        //        }
        //        else if (!string.IsNullOrEmpty(mobile))
        //        {
        //            mallcard = await mallCardRepo.GetAsync(t => projectconfig.IDList.Contains(t.MallID) && t.Mobile == mobile && t.Status == Status.Normal && t.IsBindUser == true, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
        //        }
        //        else if (!string.IsNullOrEmpty(cardno))
        //        {
        //            mallcard = await mallCardRepo.GetAsync(t => projectconfig.IDList.Contains(t.MallID) && t.CardNo == cardno && t.Status == Status.Normal && t.IsBindUser == true, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
        //        }
        //        else if (!string.IsNullOrEmpty(refid))
        //        {
        //            mallcard = await mallCardRepo.GetAsync(t => projectconfig.IDList.Contains(t.MallID) && t.RefID == refid && t.Status == Status.Normal && t.IsBindUser == true, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
        //        }
        //    }

        //    if (mallcard != null && mallcard.MallID != mallid)
        //    {
        //        mallcard.MallID = mallid;
        //        mallcard.IsActive = true;
        //        mallcard.IsBindCard = true;
        //        mallcard.UpdateTime = DateTime.Now;
        //        var membercardconfig = await memberCardConfigRepo.GetAsync(t => t.MallID == mallid && t.CardLevel == mallcard.CardLevel && t.Status == Status.Normal);
        //        if (membercardconfig != null)
        //        {
        //            mallcard.CardTypeID = membercardconfig.ID;
        //            mallcard.CardTitle = membercardconfig.Title;
        //            // await mallCardRepo.InsertAsync(mallcard);
        //            await mallCardRepo.UpdateOneAsync(t => t.MallID == mallcard.MallID && t.UID == mallcard.UID && t.Status == Status.Normal && t.IsBindUser == true, mallcard, isUpsert: true);
        //        }
        //    }

        //    return mallcard;
        //}

        /// <summary>
        /// 集团商场激活生成会员
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="uid"></param>
        /// <param name="mobile"></param>
        /// <returns></returns>
        public async Task<MallCard> ActiveMallCard(long mallid, long uid, string mobile, string cardno, string refid)
        {
            MallCard mallcard = null;
            //var projectconfig = await projectConfigRepo.GetAsync(t => t.IDList.Contains(mallid));
            var mallobj = await mallRepo.GetAsync(g => g.ID == mallid && g.Status == Status.Normal, includeFieldExp: t => new { t.ID, t.GroupID });
            if (mallobj == null) return null;

            mallcard = await mallCardRepo.GetAsync(x => x.MallID == mallid && x.UID == uid && x.Status == Status.Normal && x.IsBindUser == true, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
            if (mallcard != null)
            {
                return mallcard;
            }
            //激活会员池会员属性
            var userBusinessPool = await userBusinessPoolRepo.GetAsync(t => t.GroupID == mallobj.GroupID && t.IDList.Contains(mallobj.ID) && (t.BusinessType == BusinessType.MemberPool || t.BusinessType == BusinessType.MemberBonusPool) && t.Status == Status.Normal);
            if (userBusinessPool == null || userBusinessPool.IDList == null || userBusinessPool.IDList.Count == 0)
            {
                return null;
            }
            //var malllist = userBusinessPool.IDList; //await mallRepo.GetListAsync(g => g.SubGroupID == mallobj.SubGroupID && g.Status == Status.Normal, includeFieldExp: p => new { p.ID });

            if (userBusinessPool.IDList?.Count > 0)
            {
                List<long> listMallID = userBusinessPool.IDList;
                if (uid != 0)
                {
                    mallcard = await mallCardRepo.GetAsync(t => listMallID.Contains(t.MallID) && t.UID == uid && t.Status == Status.Normal && t.IsBindUser == true, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
                }
                else if (!string.IsNullOrEmpty(mobile))
                {
                    mallcard = await mallCardRepo.GetAsync(t => listMallID.Contains(t.MallID) && t.Mobile == mobile && t.Status == Status.Normal && t.IsBindUser == true, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
                }
                else if (!string.IsNullOrEmpty(cardno))
                {
                    mallcard = await mallCardRepo.GetAsync(t => listMallID.Contains(t.MallID) && t.CardNo == cardno && t.Status == Status.Normal && t.IsBindUser == true, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
                }
                else if (!string.IsNullOrEmpty(refid))
                {
                    mallcard = await mallCardRepo.GetAsync(t => listMallID.Contains(t.MallID) && t.RefID == refid && t.Status == Status.Normal && t.IsBindUser == true, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
                }
            }

            if (mallcard != null && mallcard.MallID != mallid)
            {
                var mallcardMemberConfig = await memberCardConfigRepo.GetAsync(g => g.ID == mallcard.CardTypeID);
                var mallCardCardLevel = (mallcardMemberConfig?.CardLevel ?? CardLevel.Level0);

                mallcard.MallID = mallid;
                mallcard.IsActive = true;
                mallcard.IsBindCard = true;
                mallcard.UpdateTime = DateTime.Now;
                mallcard.BISyncTime = DateTime.Now;

                //激活积分池积分属性
                var userBusinessBonusPool = await userBusinessPoolRepo.GetAsync(t => t.GroupID == mallobj.GroupID && t.IDList.Contains(mallobj.ID) && (t.BusinessType == BusinessType.BonusPool || t.BusinessType == BusinessType.MemberBonusPool) && t.Status == Status.Normal);
                if (userBusinessBonusPool != null || userBusinessBonusPool.IDList != null && userBusinessBonusPool.IDList.Count > 0)
                {
                    List<long> listMallIDBonus = userBusinessBonusPool.IDList;
                    MallCard bonusMallCard = null;
                    if (uid != 0)
                    {
                        bonusMallCard = await mallCardRepo.GetAsync(t => listMallIDBonus.Contains(t.MallID) && t.UID == uid && t.Status == Status.Normal && t.IsBindUser == true, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
                    }
                    else if (!string.IsNullOrEmpty(mobile))
                    {
                        bonusMallCard = await mallCardRepo.GetAsync(t => listMallIDBonus.Contains(t.MallID) && t.Mobile == mobile && t.Status == Status.Normal && t.IsBindUser == true, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
                    }
                    else if (!string.IsNullOrEmpty(cardno))
                    {
                        bonusMallCard = await mallCardRepo.GetAsync(t => listMallIDBonus.Contains(t.MallID) && t.CardNo == cardno && t.Status == Status.Normal && t.IsBindUser == true, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
                    }
                    else if (!string.IsNullOrEmpty(refid))
                    {
                        bonusMallCard = await mallCardRepo.GetAsync(t => listMallIDBonus.Contains(t.MallID) && t.RefID == refid && t.Status == Status.Normal && t.IsBindUser == true, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
                    }
                    if (bonusMallCard != null)
                    {
                        mallcard.Bonus = bonusMallCard.Bonus;
                        mallcard.TotalBonus = bonusMallCard.TotalBonus;
                    }
                    else
                    {
                        mallcard.Bonus = 0;
                        mallcard.TotalBonus = 0;
                    }
                }

                var membercardconfig = await memberCardConfigRepo.GetAsync(t => t.MallID == mallid && t.CardLevel == mallCardCardLevel && t.Status == Status.Normal);
                //var membercardconfig = await memberCardConfigRepo.GetAsync(t => t.MallID == mallid && t.CardLevel == mallcard.CardLevel && t.Status == Status.Normal);
                if (membercardconfig != null)
                {
                    mallcard.CardTypeID = membercardconfig.ID;
                    mallcard.CardTitle = membercardconfig.Title;

                    #region 判断会员卡是否已经激活
                    //判断是否已经激活
                    string key = string.Format("{0}{1}", mallcard.MallID, mallcard.UID);
                    var isexis = await Mc.ClientUser.Cache.ActiveMallCardCaChe.Instance.ActiveMallCardCaCheExist(key);
                    if (isexis)
                    {
                        return mallcard;
                    }
                    #endregion

                    // await mallCardRepo.InsertAsync(mallcard);
                    var saveRes = await mallCardRepo.UpdateOneAsync(t => t.MallID == mallcard.MallID && t.UID == mallcard.UID && t.Status == Status.Normal && t.IsBindUser == true, mallcard, isUpsert: true);

                    try
                    {
                        try
                        {
                            if (saveRes.UpsertedId != null && saveRes.UpsertedId.AsInt64 > 0)
                            {
                                mallcard.ID = saveRes.UpsertedId.AsInt64;
                                string id = String.Format("{0}_{1}_{2}_{3}_{4}", "MQMallCard", mallcard.MallID, mallcard.Mobile, mallcard.CardNo, mallcard.ID);
                                localCRMMQHistoryRepo.InsertAsync(new Entity.LocalCRMMQHistory()
                                {
                                    ID = id,
                                    MallID = mallcard.MallID,
                                    BusData = mallcard.ToBsonDocument(),
                                    MQName = "MQMallCard"
                                }, writeConcern: WriteConcern.Acknowledged).Wait();
                            }
                        }
                        catch (Exception ex)
                        {
                            Loger.GetInstance.LogInfo("写入LocalCRMMQHistory异常:" + ex.Message);
                        }

                        MQClient.Instance.mqclient.Publish<string>(Newtonsoft.Json.JsonConvert.SerializeObject(mallcard), "user.mallcard", "user");
                    }
                    catch (Exception ex)
                    {

                    }
                }
                else
                {
                    return null;
                }
            }
            return mallcard;
        }
        /// <summary>
        /// 集团会员注销
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        public async Task<bool> LoginOffGroupMallCard(long mallid, long uid, long loginofftype, Enum.UserLoginOffWays userLoginOffWays=UserLoginOffWays.Unknown, bool isAll = false,string remarks="", long creatorID = 0, string creator = "")
        {
            DateTime curTime = DateTime.Now;
            var mallobj = await mallRepo.GetAsync(g => g.ID == mallid && g.Status == Status.Normal, includeFieldExp: t => new { t.ID, t.GroupID });
            if (mallobj == null) return true;

            var mallIDList = new List<long>();
            if (isAll)
            {
                //查询会员池（整个集团）
                var userBusinessPoolList = await userBusinessPoolRepo.GetListAsync(t => t.GroupID == mallobj.GroupID && (t.BusinessType == BusinessType.MemberPool || t.BusinessType == BusinessType.MemberBonusPool) && t.Status == Status.Normal);
                if (userBusinessPoolList == null || userBusinessPoolList.Count == 0)
                {
                    return true;
                }

                foreach (var item in userBusinessPoolList)
                {
                    if (item.IDList == null || item.IDList.Count == 0)
                    {
                        continue;
                    }

                    mallIDList.AddRange(item.IDList);
                }
            }
            else
            {
                //查询会员池（商场所在业务池）
                var userBusinessPool = await userBusinessPoolRepo.GetAsync(t => t.GroupID == mallobj.GroupID && t.IDList.Contains(mallobj.ID) && (t.BusinessType == BusinessType.MemberPool || t.BusinessType == BusinessType.MemberBonusPool) && t.Status == Status.Normal);
                if (userBusinessPool == null || userBusinessPool.IDList == null || userBusinessPool.IDList.Count == 0)
                {
                    return true;
                }

                mallIDList.AddRange(userBusinessPool.IDList);
            }

            if (mallIDList == null || mallIDList.Count == 0)
            {
                return true;
            }

            List<Status> statusList = new List<Status>() { Status.Normal, Status.Freezed };
            //删除用户的正常与冻结的会员卡
            // await mallCardRepo.UpdateManyAsync(t => mallIDList.Contains(t.MallID) && t.UID == uid && statusList.Contains(t.Status),
            //     MallCardRepo.Update.Set(t => t.Status, Status.Deleted).
            //Set(t => t.Updator, "用户主动注销").
            //Set(t => t.UpdateTime, curTime).
            //Set(t => t.Mobile, "").
            //Set(t => t.UserName, "").
            //Set(t => t.Gender, null).
            //Set(t => t.IDNum, "").
            //Set(t => t.Birthday, null).
            //Set(t => t.Address, "").
            //Set(t => t.Business, "").
            //Set(t => t.IsLoginOff, true).
            //Set(t => t.LoginOffTime, curTime));
            var mallCardList = await mallCardRepo.GetListAsync(t => mallIDList.Contains(t.MallID) && t.UID == uid && statusList.Contains(t.Status));
            if (mallCardList?.Count > 0)
            {
                List<MemberLoginOffHistory> memberLoginOffHisList = new List<MemberLoginOffHistory>();
                foreach (var mallCard in mallCardList)
                {
                    try
                    {
                        if (mallCard.Status != Status.Deleted)
                        {
                            memberLoginOffHisList.Add(new MemberLoginOffHistory()
                            {
                                ProjectType = mallCard.ProjectType,
                                MallID = mallCard.MallID,
                                UserID = uid,
                                Mobile = mallCard.Mobile,
                                ApplyTime = mallCard.ApplyTime,
                                NickName = "",
                                LoginOffWays = (UserLoginOffWays)userLoginOffWays,
                                Bonus = mallCard.Bonus,
                                Remarks = remarks,
                                MallCardID = mallCard.ID,
                                MallCardRefID = mallCard.RefID,
                                MallCardNo = mallCard.CardNo,
                                CardTypeID = mallCard.CardTypeID,
                                CardTitle = mallCard.CardTitle,
                                CreatorID = creatorID,
                                Creator = creator,
                                UpdatorID = creatorID,
                                Updator = creator

                            });
                        }
                    }
                    catch (Exception ex)
                    {
                        Loger.GetInstance.LogInfo("添加会员注销记录失败:" + ex.ToString());
                    }

                    await mallCardRepo.UpdateOneAsync(t => t.ID == mallCard.ID,
                    MallCardRepo.Update.Set(t => t.Status, Status.Deleted).
                       Set(t => t.LogicID, mallCard.ID).
                       Set(t => t.Updator, "用户主动注销").
                       Set(t => t.UpdateTime, curTime).
                       Set(t => t.Mobile, Common.StrToMd5(mallCard.Mobile)).
                       Set(t => t.UserName, "").
                       Set(t => t.Gender, null).
                       Set(t => t.IDNum, "").
                       Set(t => t.Birthday, null).
                       Set(t => t.Address, "").
                       Set(t => t.Business, "").
                       Set(t => t.IsLoginOff, true).
                       Set(t => t.LoginOffTime, curTime));
                }

                if (memberLoginOffHisList.Count > 0)
                {
                    await memberLoginOffHistoryRepo.InsertBatchAsync(memberLoginOffHisList);
                }
                
            }

            List<SNSType> snsTypeList = new List<SNSType>() { SNSType.AliPay, SNSType.Yunshanfu };
            //获取用户SNS(支付宝与云闪付)
            var userSNSInfoList = await usersnsinfoRepo.GetListAsync(t => mallIDList.Contains(t.MallID) && t.UserID == uid && t.Status == Status.Normal && snsTypeList.Contains(t.SNSEnum), readPreference: ReadPreference.PrimaryPreferred);
            if (userSNSInfoList?.Count > 0)
            {
                foreach (var userSNSInfo in userSNSInfoList)
                {
                    #region 第三方会员绑定解绑任务
                    //删除UserSNSInfo关系时解绑支付宝与云闪付会员卡
                    var tpmbTask = new Entity.Task.ThirdPartMemberBindTask()
                    {
                        MallID = userSNSInfo.MallID,
                        OldUserID = userSNSInfo.UserID,
                        OpenID = userSNSInfo.OauthID,
                        IsDelCard = true,
                        SNSType = userSNSInfo.SNSEnum
                    };
                    await thirdPartMemberBindTaskRepo.InsertAsync(tpmbTask);
                    #endregion
                }
            }

            return true;
        }
        /// <summary>
        ///换卡更新集团会员卡
        /// </summary>
        /// <param name="mallcard"></param>
        /// <returns></returns>
        public async Task UpdateGroupMallCard(MallCard mallcard)
        {
            var mallobj = await mallRepo.GetAsync(g => g.ID == mallcard.MallID && g.Status == Status.Normal);
            if (mallobj == null) return;

            //会员池
            List<long> listMallIdList = new List<long>();
            var userBusinessBonusPool = await userBusinessPoolRepo.GetAsync(t => t.GroupID == mallobj.GroupID && t.IDList.Contains(mallobj.ID) && (t.BusinessType == Enum.BusinessType.MemberPool || t.BusinessType == Enum.BusinessType.MemberBonusPool) && t.Status == Status.Normal);
            if (userBusinessBonusPool != null && userBusinessBonusPool.IDList != null && userBusinessBonusPool.IDList.Count > 0)
            {
                listMallIdList = userBusinessBonusPool.IDList;
            }

            //var malllist = await mallRepo.GetListAsync(g => g.SubGroupID == mallobj.SubGroupID && g.Status == Status.Normal, includeFieldExp: p => new { p.ID });

            var mallcardMemberConfig = await memberCardConfigRepo.GetAsync(g => g.ID == mallcard.CardTypeID);
            var mallCardCardLevel = (mallcardMemberConfig?.CardLevel ?? CardLevel.Level0);

            if (listMallIdList?.Count > 0)
            {
                //List<long> listMallID = malllist.Select(s => s.ID).ToList();
                foreach (var m in listMallIdList)
                {
                    var membercardconfiglist = await memberCardConfigRepo.GetListAsync(t => t.MallID == m && t.Status == Status.Normal);
                    var memecc = membercardconfiglist != null ? membercardconfiglist.FirstOrDefault(t => t.CardLevel == mallCardCardLevel) : null;

                    var hascard = await mallCardRepo.GetAsync(t => t.MallID == m && t.UID == mallcard.UID && t.Status == Status.Normal && t.IsBindUser == true, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
                    if (hascard != null)
                    {
                        hascard.Address = mallcard.Address;
                        hascard.ApplyTime = mallcard.ApplyTime;
                        hascard.Birthday = mallcard.Birthday;
                        //mallcard.Mobile = 
                        hascard.UserName = mallcard.UserName;
                        //hascard.CardLevel = memecc != null ? memecc.CardLevel : 0;
                        hascard.CardTypeID = memecc != null ? memecc.ID : 0;
                        hascard.CardTitle = memecc != null ? memecc.Title : "";
                        hascard.RefID = mallcard.RefID;
                        hascard.CardNo = mallcard.CardNo;
                        hascard.Bonus = mallcard.Bonus;
                        hascard.TotalBonus = mallcard.TotalBonus;
                        hascard.SourceMallID = mallcard.SourceMallID;
                        await mallCardRepo.UpdateOneAsync(t => t.ID == hascard.ID, hascard);
                    }
                }
            }

            //var projectconfig = await projectConfigRepo.GetAsync(t => t.IDList.Contains(mallcard.MallID));
            //if (projectconfig != null && projectconfig.IsGroupMember)
            //{
            //    foreach (var m in projectconfig.IDList)
            //    {
            //        var membercardconfiglist = await memberCardConfigRepo.GetListAsync(t => t.MallID == m && t.Status == Status.Normal);
            //        var memecc = membercardconfiglist != null ? membercardconfiglist.FirstOrDefault(t => t.CardLevel == mallcard.CardLevel) : null;

            //        var hascard = await mallCardRepo.GetAsync(t => t.MallID == m && t.UID == mallcard.UID && t.Status == Status.Normal && t.IsBindUser == true, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
            //        if (hascard != null)
            //        {
            //            hascard.Address = mallcard.Address;
            //            hascard.ApplyTime = mallcard.ApplyTime;
            //            hascard.Birthday = mallcard.Birthday;
            //            //mallcard.Mobile = 
            //            hascard.UserName = mallcard.UserName;
            //            hascard.CardLevel = memecc != null ? memecc.CardLevel : 0;
            //            hascard.CardTypeID = memecc != null ? memecc.ID : 0;
            //            hascard.CardTitle = memecc != null ? memecc.Title : "";
            //            hascard.RefID = mallcard.RefID;
            //            hascard.CardNo = mallcard.CardNo;
            //            hascard.Bonus = mallcard.Bonus;
            //            hascard.TotalBonus = mallcard.TotalBonus;
            //            await mallCardRepo.UpdateOneAsync(t => t.ID == hascard.ID, hascard);
            //        }
            //    }
            //}
        }

        /// <summary>
        /// 生成mallcoo 会员卡
        /// </summary>
        /// <param name="mallcard"></param>
        /// <returns></returns>
        public async Task InsertMallCard(MallCard mallcard)
        {
            //redis 分布式锁判断

            //var islock = await OpenCardDistributionLock.Instance.LockTake(mallcard.ProjectType, mallcard.UID);
            //if (!islock)
            //{
            //    mallcard.IsActive = true;
            //}
            try
            {
                //写入db
                await mallCardRepo.InsertAsync(mallcard, WriteConcern.Acknowledged);
            }
            catch { }
        }

        /// <summary>
        /// 集团生成用户中心会员
        /// </summary>
        /// <param name="mallcard"></param>
        /// <returns></returns>
        public async Task InsertGroupMallCard(MallCard mallcarduse)
        {
            MallCard mallcard = ModelConverter.ConvertObject<MallCard, MallCard>(mallcarduse);
            var mallobj = await mallRepo.GetAsync(g => g.ID == mallcard.MallID && g.Status == Status.Normal);
            if (mallobj == null) return;

            var mallcardMemberConfig = await memberCardConfigRepo.GetAsync(g => g.ID == mallcard.CardTypeID);
            var mallCardCardLevel = (mallcardMemberConfig?.CardLevel ?? CardLevel.Level0);

            //会员池
            List<long> listMallIdList = new List<long>();
            var userBusinessBonusPool = await userBusinessPoolRepo.GetAsync(t => t.GroupID == mallobj.GroupID && t.IDList.Contains(mallobj.ID) && (t.BusinessType == Enum.BusinessType.MemberPool || t.BusinessType == Enum.BusinessType.MemberBonusPool) && t.Status == Status.Normal);
            if (userBusinessBonusPool != null && userBusinessBonusPool.IDList != null && userBusinessBonusPool.IDList.Count > 0)
            {
                listMallIdList = userBusinessBonusPool.IDList;
            }

            //var malllist = await mallRepo.GetListAsync(g => g.SubGroupID == mallobj.SubGroupID && g.Status == Status.Normal, includeFieldExp: p => new { p.ID });

            if (listMallIdList?.Count > 0)
            {
                //List<long> listMallID = malllist.Select(s => s.ID).ToList();
                //projectconfig.IDList.Remove(mallcard.MallID);
                foreach (var m in listMallIdList)
                {
                    if (mallcard != null)
                    {
                        mallcard.MallID = m;
                        if (m == mallcard.MallID)
                        {
                            mallcard.IsActive = false;
                            mallcard.IsBindCard = false;
                        }
                        else
                        {
                            mallcard.IsActive = true;
                            mallcard.IsBindCard = true;
                        }

                        mallcard.UpdateTime = DateTime.Now;


                        // var membercardconfig = await memberCardConfigRepo.GetAsync(t => t.MallID == mallcard.MallID && t.CardLevel == mallcard.CardLevel && t.Status == Status.Normal);
                        var membercardconfig = await memberCardConfigRepo.GetAsync(t => t.MallID == mallcard.MallID && t.CardLevel == mallCardCardLevel && t.Status == Status.Normal);
                        if (membercardconfig != null)
                        {
                            mallcard.CardTypeID = membercardconfig.ID;
                            mallcard.CardTitle = membercardconfig.Title;
                            // await mallCardRepo.InsertAsync(mallcard);
                            await mallCardRepo.UpdateOneAsync(t => t.MallID == mallcard.MallID && t.UID == mallcard.UID && t.Status == Status.Normal && t.IsBindUser == true, mallcard, isUpsert: true, writeConcern: WriteConcern.Acknowledged);
                        }
                    }
                }

                //// await mallCardRepo.UpdateOneAsync(t => t.MallID == mallcard.MallID && t.UID == mallcard.UID && t.Status == Status.Normal && t.IsBindUser == true, mallcard, isUpsert: true, writeConcern: WriteConcern.Acknowledged);
                //var projectconfig = await projectConfigRepo.GetAsync(t => t.IDList.Contains(mallcard.MallID));
                //if (projectconfig != null && projectconfig.IsGroupMember)
                //{
                //    //projectconfig.IDList.Remove(mallcard.MallID);
                //    foreach (var m in projectconfig.IDList)
                //    {
                //        if (mallcard != null)
                //        {
                //            mallcard.MallID = m;
                //            mallcard.IsActive = true;
                //            mallcard.IsBindCard = true;
                //            mallcard.UpdateTime = DateTime.Now;
                //            var membercardconfig = await memberCardConfigRepo.GetAsync(t => t.MallID == mallcard.MallID && t.CardLevel == mallcard.CardLevel && t.Status == Status.Normal);
                //            if (membercardconfig != null)
                //            {
                //                mallcard.CardTypeID = membercardconfig.ID;
                //                mallcard.CardTitle = membercardconfig.Title;
                //                // await mallCardRepo.InsertAsync(mallcard);
                //                await mallCardRepo.UpdateOneAsync(t => t.MallID == mallcard.MallID && t.UID == mallcard.UID && t.Status == Status.Normal && t.IsBindUser == true, mallcard, isUpsert: true, writeConcern: WriteConcern.Acknowledged);
                //            }
                //        }
                //    }
                //}

            }
        }

        /// <summary>
        /// 返回回滚积分类型
        /// </summary>
        /// <returns></returns>
        public BonusAction? GetRollBackBonusAction(BonusAction bonusAction)
        {
            switch (bonusAction)
            {
                case BonusAction.Cost:
                    return BonusAction.Cost_Return;
                //case BonusAction.Manual:
                //    return BonusAction.Cost_Return;
                //case BonusAction.Game:
                //    return BonusAction.Cost_Return;
                //case BonusAction.Lottery:
                //    return BonusAction.Cost_Return;
                //case BonusAction.SignIn:
                //    return BonusAction.Cost_Return;
                //case BonusAction.Activity:
                //    return BonusAction.Cost_Return;
                //case BonusAction.Groupon:
                //    return BonusAction.Cost_Return;
                //case BonusAction.NewUser:
                //    return BonusAction.Cost_Return;
                //case BonusAction.MobileVeryCode:
                //    return BonusAction.Cost_Return;
                //case BonusAction.PersonInfo:
                //    return BonusAction.Cost_Return;
                //case BonusAction.Question:
                //    return BonusAction.Cost_Return;
                //case BonusAction.ReserveSeat:
                //    return BonusAction.Cost_Return;
                //case BonusAction.Order:
                //    return BonusAction.Cost_Return;
                //case BonusAction.LineUp:
                //    return BonusAction.Cost_Return;
                //case BonusAction.Comment:
                //    return BonusAction.Cost_Return;
                //case BonusAction.UseCoupon:
                //    return BonusAction.Cost_Return;
                //case BonusAction.UseGrouponCoupon:
                //    return BonusAction.Cost_Return;
                //case BonusAction.GiftReturn:
                //    return BonusAction.Cost_Return;
                //case BonusAction.FullGift:
                //    return BonusAction.Cost_Return;
                case BonusAction.PromotionReward:
                    return BonusAction.PromotionReward_Return;
                //case BonusAction.MemberRights:
                //    return BonusAction.Cost_Return;
                //case BonusAction.TaskReward:
                //    return BonusAction.Cost_Return;
                //case BonusAction.SignIn_ForOther:
                //    return BonusAction.Cost_Return;
                //case BonusAction.MergeMallCard:
                //    return BonusAction.Cost_Return;
                case BonusAction.Gift_Redu:
                    return BonusAction.GiftReturn;
                case BonusAction.Product_Redu:
                    return BonusAction.Product_Redu_Return;
                case BonusAction.Activity_Redu:
                    return BonusAction.Activity_Redu_Return;
                //case BonusAction.Game_Redu:
                //    return BonusAction.Cost_Return;
                //case BonusAction.ParkCoupon_Redu:
                //    return BonusAction.Cost_Return;
                //case BonusAction.CashCoupon_Redu:
                //    return BonusAction.Cost_Return;
                case BonusAction.MovieTicket_Redu:
                    return BonusAction.MovieTicket_Redu_Return;
                //case BonusAction.ProductReservation_Redu:
                //    return BonusAction.Cost_Return;
                //case BonusAction.ServiceReservation_Redu:
                //    return BonusAction.Cost_Return;
                case BonusAction.ParkFee_Redu:
                    return BonusAction.ParkFee_Redu_Return;
                case BonusAction.Groupon_Redu:
                    return BonusAction.Groupon_Redu_Return;
                //case BonusAction.Auction_Redu:
                //    return BonusAction.Cost_Return;
                //case BonusAction.Lottery_Redu:
                //    return BonusAction.Cost_Return;
                //case BonusAction.BonusClear_Redu:
                //    return BonusAction.Cost_Return;
                case BonusAction.FullGift_Redu:
                    return BonusAction.FullGift_Redu_Return;
                //case BonusAction.Cost_Rede:
                //    return BonusAction.Cost_Return;
                case BonusAction.ResBookingSeat_Redu:
                    return BonusAction.ResBookingSeat_Redu_Return;
                case BonusAction.ResQueue_Redu:
                    return BonusAction.ResQueue_Redu_Return;
                case BonusAction.ParkFeeMianmi_Redu:
                    return BonusAction.ParkFeeMianmi_Redu_Return;
                //case BonusAction.BonusCoupon_Redu:
                //    return BonusAction.Cost_Return;
                case BonusAction.Tmall_Redu:
                    return BonusAction.Tmall_Redu_Return;
                case BonusAction.BookParking:
                    return BonusAction.BookParking_Return;
                case BonusAction.BookParkingExtend:
                    return BonusAction.BookParkingExtend_Return;
                case BonusAction.MallcooGold:
                    return BonusAction.MallcooGold_Return;
                case BonusAction.MallcooGold_Redu:
                    return BonusAction.MallcooGold_Redu_Return;
                case BonusAction.SmartVend_Redu:
                    return BonusAction.SmartVend_Redu_Return;
                case BonusAction.SmartVend_Deduction:
                    return BonusAction.SmartVend_Deduction_Return;
                case BonusAction.GoodsLease_Redu:
                    return BonusAction.GoodsLease_Redu_Return;
                case BonusAction.AliPayPVC:
                    return BonusAction.AliPayPVC_Return;
                case BonusAction.Others:
                    return BonusAction.Others;
                case BonusAction.Cost_Rede:
                    return BonusAction.Cost_Rede_Return;
                case BonusAction.Game:
                    return BonusAction.Game_Return;
                case BonusAction.Game_Redu:
                    return BonusAction.Game_Redu_Return;
            }
            return null;
        }

        /// <summary>
        /// 查询用户-根据OpenID
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="openID"></param>
        /// <param name="snsType"></param>
        /// <returns></returns>
        public async Task<User> GetUserByOpenID(long mallID, string openID, SNSType snsType)
        {
            User user = null;
            var userSNSInfo = await userSNSInfoRepo.GetAsync(t => t.OauthID == openID
                  && t.MallID == mallID
                  && t.SNSEnum == snsType
                  && t.Status == Status.Normal);

            if (userSNSInfo == null)
            {
                return user;
            }

            var projectconfig = await projectConfigRepo.GetAsync(t => t.IDList.Contains(mallID) && t.Status == Status.Normal);
            if (projectconfig == null)
            {
                return user;
            }

            user = await userRepo.GetAsync(x => x.ProjectType == projectconfig.ID && x.ID == userSNSInfo.UserID && x.Status == Status.Normal);
            return user;
        }

        /// <summary>
        /// 修改集团会员卡等级-会员工具批量调整等级使用
        /// </summary>
        /// <param name="mallCard"></param>
        /// <param name="memberCardConfig"></param>
        /// <param name="curMemberCardConfig"></param>
        /// <returns></returns>
        public async Task UpdateGroupMallCardLevel(MallCard mallCard, MemberCardConfig memberCardConfig, MemberCardConfig curMemberCardConfig, bool isCreateGradeRecord = false)
        {
            var mall = await mallRepo.GetAsync(t => t.ID == mallCard.MallID && t.Status == Status.Normal);
            if (mall == null) return;

            #region 修改用户中心会员等级
            List<MallCard> mallCardList = new List<MallCard>();
            var mallCardCardLevel = (memberCardConfig?.CardLevel ?? Mc.ClientUser.Enum.CardLevel.Level0);
            //会员池
            var userBusinessPool = await userBusinessPoolRepo.GetAsync(t => t.GroupID == mall.GroupID && t.IDList.Contains(mall.ID) && (t.BusinessType == Enum.BusinessType.MemberPool || t.BusinessType == Enum.BusinessType.MemberBonusPool) && t.Status == Status.Normal);
            if (userBusinessPool == null || userBusinessPool.IDList == null || userBusinessPool.IDList.Count == 0)
            {
                mallCardList.Add(mallCard);
            }
            else
            {
                mallCardList = await mallCardRepo.GetListAsync(t => userBusinessPool.IDList.Contains(t.MallID) && t.UID == mallCard.UID && t.IsBindUser == true && t.Status == Status.Normal, includeFieldExp: t => new { t.ID, t.MallID, t.UID });
            }

            if (mallCardList == null || mallCardList.Count == 0)
            {
                return;
            }

            //同步会员池会员属性
            var listMallID = mallCardList.Select(t => t.MallID);
            var mcclist = await memberCardConfigRepo.GetListAsync(t => listMallID.Contains(t.MallID.Value) && t.CardLevel == mallCardCardLevel && t.Status == Status.Normal);
            if (mcclist == null || mcclist.Count == 0)
            {
                return;
            }

            foreach (var mallCardItem in mallCardList)
            {
                var mcConfig = mcclist.FirstOrDefault(t => t.MallID == mallCardItem.MallID && t.CardLevel == mallCardCardLevel);
                if (mcConfig == null)
                {
                    continue;
                }

                await mallCardRepo.FindOneAndUpdateAsync(t => t.ID == mallCardItem.ID, MallCardRepo.Update
                    .Set(t => t.CardTypeID, mcConfig.ID)
                    .Set(t => t.CardTitle, mcConfig.Title)
                    .Set(t => t.UpdateTime, DateTime.Now));
            }

            if (isCreateGradeRecord)
            {
                //记录变更日志
                //生成升级记录
                var graderecord = new GradeRecord();

                graderecord.CardTypeBeforeID = curMemberCardConfig.ID;
                graderecord.TitleBefore = curMemberCardConfig.Title;
                graderecord.CardTypeAfterID = memberCardConfig.ID;
                graderecord.TitleAfter = memberCardConfig.Title;
                graderecord.CardNo = mallCard.CardNo;
                graderecord.MallCardID = mallCard.ID;
                graderecord.MallID = mallCard.MallID;
                graderecord.TriggerMallID = mallCard.MallID;
                graderecord.Mobile = mallCard.Mobile;
                graderecord.UserID = mallCard.UID;
                graderecord.GradeChangeType = GradeChangeType.ManualAdjust;
                if ((int)memberCardConfig.CardLevel > (int)curMemberCardConfig.CardLevel)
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

            }
            #endregion
        }

        public async Task<Entity.Task.ChangeMobileBusTask> GetChangeMobileBusTaskByMobile(long mallid, string mobile)
        {
            var projectConfig = await projectConfigRepo.GetAsync(t => t.IDList.Contains(mallid));

            if (projectConfig == null)
            {
                return null;
            }

            List<ProcessState> processesList = new List<ProcessState>() { ProcessState.NotProcess, ProcessState.Processing };

            var task = await changeMobileBusTaskRepo.GetAsync(t => t.NewMobile == mobile && projectConfig.IDList.Contains(t.MallID) && processesList.Contains(t.ProcessState));

            return task;
        }

        public async Task<Entity.Task.ChangeMobileBusTask> GetChangeMobileBusTaskByUserID(long mallid, long userID)
        {
            var projectConfig = await projectConfigRepo.GetAsync(t => t.IDList.Contains(mallid));

            if (projectConfig == null)
            {
                return null;
            }
            List<ProcessState> processesList = new List<ProcessState>() { ProcessState.NotProcess, ProcessState.Processing };
            var task = await changeMobileBusTaskRepo.GetAsync(t => t.UserID == userID && projectConfig.IDList.Contains(t.MallID) && processesList.Contains(t.ProcessState));

            return task;
        }
    }
}
