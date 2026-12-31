
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using MallCoo.Framework.MongoDB;
using Mc.ClientUser.Business;
using Mc.ClientUser.Business.BonusTacticCenter;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Entity.Bonus;
using Mc.ClientUser.Entity.CheckIn;
using Mc.ClientUser.Entity.Statistics;
using Mc.ClientUser.Entity.Task;
using Mc.ClientUser.Enum;
using Mc.ClientUser.MQ;
using Mc.ClientUser.Repository;
using Mc.ClientUser.Service.ContractModel;
using Mc.ClientUser.ThirdPartAgent;
using Mc.ClientUser.Util;
using Mc.Mall.Code;
using Mc.Mall.Entity;
using Mc.Mall.Enum;
using Mc.Mall.PPEntity;
using Mc.MVip.Contract.Model;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;
using MongoDB.Repository;

namespace Mc.ClientUser.Service
{

    public class TestService
    {
        public static BonusClearRuleRepo bonusClearRuleRepo
        {
            get
            {
                return RepositoryContainer.Resolve<BonusClearRuleRepo>();
            }
        }

        public static UserBonusClearHistoryRepo userBonusClearHistoryRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserBonusClearHistoryRepo>();
            }
        }

        public static User_PPRepo user_PPRepo
        {
            get
            {
                return RepositoryContainer.Resolve<User_PPRepo>();
            }
        }
        public static MallCard_PPRepo mallCard_PPRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCard_PPRepo>();
            }
        }
        public static UserRepo userRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserRepo>();
            }
        }
        public static UserSNSInfoRepo userSNSInfoRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserSNSInfoRepo>();
            }
        }
        public static MallCardRepo mallCardRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardRepo>();
            }
        }
        public static AddMemberRepo addMemberRepo
        {
            get
            {
                return RepositoryContainer.Resolve<AddMemberRepo>();
            }
        }
        public static BonusHistoryUserRepo bonusHistoryUserRepo
        {
            get
            {
                return RepositoryContainer.Resolve<BonusHistoryUserRepo>();
            }
        }
        public static WxUserInfoRepo wxUserInfoRepo
        {
            get
            {
                return RepositoryContainer.Resolve<WxUserInfoRepo>();
            }
        }
        public static ProjectConfigRepo projectConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ProjectConfigRepo>();
            }
        }
        //public static AppSetting_Repo appSetting_Repo
        //{

        //    get
        //    {
        //        return RepositoryContainer.Resolve<AppSetting_Repo>();
        //    }
        //}

        public static MemberCardConfigRepo memberCardConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MemberCardConfigRepo>();
            }
        }
        public static UserSNSInfo_PPRepo userSNSInfo_PPRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserSNSInfo_PPRepo>();
            }
        }

        public static UserInfoRepo userInfoRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserInfoRepo>();
            }
        }

        public static UserBac_PPRepo userBac_PPRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserBac_PPRepo>();
            }
        }
        public static SwapLogRepo swapLogRepo
        {
            get
            {
                return RepositoryContainer.Resolve<SwapLogRepo>();
            }
        }

        public static MemberCardConfig_PPRepo memberCardConfig_PPRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MemberCardConfig_PPRepo>();
            }
        }

        public static UserDataSourceRepo userDataSourceRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserDataSourceRepo>();
            }
        }
        public static CheckinRewardRepo checkinRewardRepo
        {
            get
            {
                return RepositoryContainer.Resolve<CheckinRewardRepo>();
            }
        }
        public static UserCouponRepo userCouponRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserCouponRepo>();
            }
        }
        public static CheckinRepo checkinRepo
        {
            get
            {
                return RepositoryContainer.Resolve<CheckinRepo>();
            }
        }

        private static CheckinActivityRepo checkinActivityRepo
        {
            get
            {
                return RepositoryContainer.Resolve<CheckinActivityRepo>();
            }
        }

        private static ConsBonusHistoryRepo consBonusHistoryRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ConsBonusHistoryRepo>();
            }
        }

        private static UserBonusStaticByMonthRepo userBonusStaticByMonthRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserBonusStaticByMonthRepo>();
            }
        }

        private static UserConsumeStaticByMonthRepo userConsumeStaticByMonthRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserConsumeStaticByMonthRepo>();
            }
        }
        private static MallCardSettingRepo mallCardSettingRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardSettingRepo>();
            }
        }
        public static CheckinCheckRepo checkinCheckRepo
        {
            get
            {
                return RepositoryContainer.Resolve<CheckinCheckRepo>();
            }
        }
        public static CheckinCheck2Repo checkinCheck2Repo
        {
            get
            {
                return RepositoryContainer.Resolve<CheckinCheck2Repo>();
            }
        }

        public static CheckinCheck3Repo checkinCheck3Repo
        {
            get
            {
                return RepositoryContainer.Resolve<CheckinCheck3Repo>();
            }
        }

        private static MallRepo mallRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallRepo>();
            }
        }

        private static ReturnBonusRuleRepo returnBonusRuleRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ReturnBonusRuleRepo>();
            }
        }
        public static CheckinRecordRepo checkinRecordRepo
        {
            get
            {
                return RepositoryContainer.Resolve<CheckinRecordRepo>();
            }
        }
        private static ConsumeJoinBonusTestRepo consumeJoinBonusTestRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ConsumeJoinBonusTestRepo>();
            }
        }
        private static ConsumeRepo consumeRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ConsumeRepo>();
            }
        }
        private static MallConfigRepo mallConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallConfigRepo>();
            }
        }
        private static PosTicketBonusRepo posTicketBonusRepo
        {
            get
            {
                return RepositoryContainer.Resolve<PosTicketBonusRepo>();
            }
        }
        private static EventBusTaskRepo eventBusTaskRepo
        {
            get
            {
                return RepositoryContainer.Resolve<EventBusTaskRepo>();
            }
        }
        private static CsTicketBonusRepo csTicketBonusRepo
        {
            get
            {
                return RepositoryContainer.Resolve<CsTicketBonusRepo>();
            }
        }
        private static MallCardSNSRepo mallCardSNSRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardSNSRepo>();
            }
        }
        private static MallFaceRepo mallFaceRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallFaceRepo>();
            }
        }
        private static MallBaseFaceRepo mallBaseFaceRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallBaseFaceRepo>();
            }
        }

        private static ReceiptVerifyTaskRepo receiptVerifyTaskRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ReceiptVerifyTaskRepo>();
            }
        }
        private static ReceiptVerifyRecordRepo receiptVerifyRecordRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ReceiptVerifyRecordRepo>();
            }
        }
        private static TestRepo testRepo
        {
            get
            {
                return RepositoryContainer.Resolve<TestRepo>();
            }
        }
        private static WXOpenidAndMimiRepo wXOpenidAndMimiRepo
        {
            get
            {
                return RepositoryContainer.Resolve<WXOpenidAndMimiRepo>();
            }
        }
        private static UserinformationRepo userinformationRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserinformationRepo>();
            }
        }
        private static DouyinUserSNSInfoRepo douyinUserSNSInfoRepo
        {
            get
            {
                return RepositoryContainer.Resolve<DouyinUserSNSInfoRepo>();
            }
        }

        private static MallCardFieldsSettingRepo mallCardFieldsSettingRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardFieldsSettingRepo>();
            }
        }
        private static UserAgreementConfigRepo userAgreementConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserAgreementConfigRepo>();
            }
        }
        private static UserAgreementRepo userAgreementRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserAgreementRepo>();
            }
        }

        private static UserGiftPackageRepo userGiftPackageRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserGiftPackageRepo>();
            }
        }

        private static GroupUserGiftPackageRepo groupUserGiftPackageRepo
        {
            get
            {
                return RepositoryContainer.Resolve<GroupUserGiftPackageRepo>();
            }
        }
        private static GroupBonusHistoryUserRepo groupBonusHistoryUserRepo
        {
            get
            {
                return RepositoryContainer.Resolve<GroupBonusHistoryUserRepo>();
            }
        }
        private static MallGroupRepo mallGroupRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallGroupRepo>();
            }
        }
        private static MallSubGroupRepo mallSubGroupRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallSubGroupRepo>();
            }
        }
        private static ConsumePromotionRepo consumePromotionRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ConsumePromotionRepo>();
            }
        }

        private static ConsumePayRepo consumePayRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ConsumePayRepo>();
            }
        }

        private static RVShopRuleConfigRepo rvShopRuleConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<RVShopRuleConfigRepo>();
            }
        }

        private static RVBaseQuickReplyRepo rvBaseQuickReplyRepo
        {
            get
            {
                return RepositoryContainer.Resolve<RVBaseQuickReplyRepo>();
            }
        }

        private static RVMallQuickReplyRepo rvMallQuickReplyRepo
        {
            get
            {
                return RepositoryContainer.Resolve<RVMallQuickReplyRepo>();
            }
        }
        private static ShopRepo shopRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ShopRepo>();
            }
        }


        private static ConsBonusAuditBaseErrorTypeRepo consBonusAuditBaseErrorTypeRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ConsBonusAuditBaseErrorTypeRepo>();
            }
        }

        private static UserBusinessPoolRepo userBusinessPoolRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserBusinessPoolRepo>();
            }
        }
        private static MallCardUpdateTaskRepo mallCardUpdateTaskRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardUpdateTaskRepo>();
            }

        }

        private static ChangeUserStatusHistoryRepo changeUserStatusHistoryRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ChangeUserStatusHistoryRepo>();
            }

        }

        private static MemberCardConfigSNSRepo memberCardConfigSNSRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MemberCardConfigSNSRepo>();
            }

        }

        private static AlipayUserInfoRepo aliUserInfoRepo
        {
            get
            {
                return RepositoryContainer.Resolve<AlipayUserInfoRepo>();
            }
        }

        private static WxMemberUserSNSInfoRepo wxMemberUserSNSInfoRepo
        {
            get
            {
                return RepositoryContainer.Resolve<WxMemberUserSNSInfoRepo>();
            }
        }
        
        private static MallCardDistributeRecordRepo mallCardDistributeRecordRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardDistributeRecordRepo>();
            }
        }




        public static async Task UserClear(long mallID, string mobile, bool isClearAll = false)
        {
            if (isClearAll && mallID > 10000)
            {
                var usersns = await userSNSInfoRepo.DeleteManyAsync(t => t.MallID == mallID);
                await addMemberRepo.DeleteManyAsync(t => t.MallID == mallID);
                await mallCardRepo.DeleteManyAsync(t => t.MallID == mallID);
                var userlist = await userRepo.GetListAsync(t => t.MallID == mallID);
                foreach (var u in userlist)
                {
                    await UserAuthService.LoginOut(u.Token);
                }

                await userRepo.DeleteManyAsync(t => t.MallID == mallID);
                await wxUserInfoRepo.DeleteManyAsync(t => t.MallID == mallID);
            }
            else
            {
                var projectconfig = await projectConfigRepo.GetAsync(t => t.IDList.Contains(mallID));
                var user = await userRepo.GetAsync(t => t.ProjectType == projectconfig.ID && t.Mobile == mobile && t.Status == Mall.Enum.Status.Normal);
                if (user != null)
                {
                    var usersns = await userSNSInfoRepo.GetAsync(t => t.MallID == mallID && t.UserID == user.ID && t.Status == Mall.Enum.Status.Normal);
                    await addMemberRepo.DeleteManyAsync(t => t.MallID == mallID && t.UID == user.ID);
                    await mallCardRepo.DeleteManyAsync(t => t.MallID == mallID && t.UID == user.ID);
                    await userSNSInfoRepo.DeleteManyAsync(t => t.MallID == mallID && t.UserID == user.ID);
                    await userRepo.DeleteManyAsync(t => t.MallID == mallID && t.Mobile == mobile);
                    if (usersns != null)
                    {
                        await wxUserInfoRepo.DeleteOneAsync(t => t.Openid == usersns.OauthID);
                        await userSNSInfoRepo.DeleteManyAsync(t => t.MallID == mallID && t.OauthID == usersns.OauthID);
                        await wXOpenidAndMimiRepo.DeleteOneAsync(t => t.OpenID == usersns.OauthID);
                    }
                    await UserAuthService.LoginOut(user.Token);
                }

            }
        }
        /// <summary>
        /// 会员卡刷
        /// </summary>
        /// <returns></returns>

        public static async Task SwatMallCardAll()
        {
            await Business.SwatMallCard.SwatMallCardAll();
        }
        /// <summary>
        /// user刷
        /// </summary>
        /// <returns></returns>
        public static async Task SwatUserAll()
        {
            await addMemberRepo.UpdateManyAsync(t => t.SyncState == SyncState.Fail, AddMemberRepo.Update.Set("SyncState", SyncState.Success));
        }
        /// <summary>
        /// 积分历史记录刷
        /// </summary>
        /// <returns></returns>
        public static async Task SwatUserBonusHistory()
        {
            var alllist = await bonusHistoryUserRepo.GetListAsync();
            foreach (var l in alllist)
            {
                var mallcard = await mallCardRepo.GetAsync(t => t.UID == l.UserID);
                if (mallcard != null)
                {
                    l.MallCardID = mallcard.ID;
                    await bonusHistoryUserRepo.UpdateOneAsync(t => t.ID == l.ID, BonusHistoryUserRepo.Update.Set("MallCardID", l.MallCardID));
                }
            }
        }
        /// <summary>
        /// ProjectConfig刷
        /// </summary>
        /// <returns></returns>
        public static async Task SwatProjectConfig()
        {
            //var kv= new KeyValuePair<long, long>(3, 15045),
            //Dictionary<long, long> IDList = new Dictionary<long, long>();
            //IDList.Add(3, 15045);
            //IDList.Add(5, 15046);
            //IDList.Add(7, 15047);
            //IDList.Add(9, 15048);
            //IDList.Add(11, 15049);
            //IDList.Add(13, 15050);
            //IDList.Add(15, 15051);
            //IDList.Add(1002, 15052);
            //IDList.Add(1004, 15053);
            //IDList.Add(1006, 15054);
            //IDList.Add(1008, 15055);
            //IDList.Add(1010, 15056);
            //IDList.Add(1012, 15057);
            //IDList.Add(1014, 15058);
            //IDList.Add(1016, 15059);
            //IDList.Add(1018, 15060);
            //IDList.Add(1020, 15061);
            List<long> IDList = new List<long>();

            IDList.Add(10023);
            IDList.Add(10024);
            IDList.Add(10025);
            IDList.Add(10026);
            IDList.Add(10027);
            IDList.Add(10050);
            foreach (var id in IDList)
            {
                await userRepo.UpdateManyAsync(t => t.MallID == id, UserRepo.Update.Set("ProjectType", 15047));
                await mallCardRepo.UpdateManyAsync(t => t.MallID == id, MallCardRepo.Update.Set("ProjectType", 15047));
                await userSNSInfoRepo.UpdateManyAsync(t => t.MallID == id, UserSNSInfoRepo.Update.Set("ProjectType", 15047));
                await addMemberRepo.UpdateManyAsync(t => t.MallID == id, AddMemberRepo.Update.Set("ProjectType", 15047));

                //登出用户
                var userlist = await userRepo.GetListAsync(t => t.MallID == id);
                if (userlist != null && userlist.Count > 0)
                {
                    foreach (var u in userlist)
                    {
                        await Mc.ClientUser.Business.UserBusniess.RemoveToken(u.Token);
                    }

                }
            }
        }



        #region 项目版User  Mallcard 会员数据导入标准版
        //
        //1、备份User表数据到UserBac_PP表
        //
        //2、刷User表数据到到标准版MallID,刷被处理的User所关联的MallCard 到标准版MallID,刷userSNSInfo 到标准版MallID
        //
        //3、有问题回滚 UserBac_PP到User表
        //
        //

        /// <summary>
        /// 备份User表数据到UserBac_PP表
        /// </summary>
        /// <param name="fromMallID"></param>
        /// <returns></returns>
        public static async Task SwatBackUpUser(long fromMallID)
        {

            //List<UserBac_PP> userbackpplist = new List<UserBac_PP>();
            //var appsetting = await appSetting_Repo.GetAsync(t => t.IDList.Contains(fromMallID));
            //var swapuserlist = await user_PPRepo.GetListAsync(t => t.UserPwd.Any(up => up.Type == appsetting.ProjectType) && t.Status == Mall.Enum.Status.Normal);
            //if (swapuserlist != null && swapuserlist.Count > 0)
            //{
            //    foreach (var user in swapuserlist)
            //    {
            //        var userbacpp = ModelConverter.ConvertObject<User_PP, UserBac_PP>(user);
            //        userbackpplist.Add(userbacpp);
            //    }
            //}

            //if (userbackpplist != null && userbackpplist.Count > 0)
            //{
            //    List<UserBac_PP> pplist = new List<UserBac_PP>();
            //    foreach (var d in userbackpplist)
            //    {
            //        pplist.Add(d);
            //        if (pplist.Count > 10000)
            //        {
            //            await userBac_PPRepo.InsertBatchAsync(pplist);
            //            pplist.Clear();
            //        }
            //    }
            //    if (pplist.Count > 0)
            //    {
            //        await userBac_PPRepo.InsertBatchAsync(pplist);
            //        pplist.Clear();
            //    }

            //}
        }

        /// <summary>
        /// 项目版商场切换到标准版商场
        /// </summary>
        /// <param name="fromMallID"></param>
        /// <param name="toMallID"></param>
        /// <returns></returns>
        public static async Task TaskSwatUserAndMallCard(long fromMallID, long toMallID, bool isMallCard = true, bool isUseWX = false, bool isoff = false, bool isUser = true)
        {

            ////存在问题需要优化的地方
            ////1、user手机号 和mallcard上手机号不同

            //Console.WriteLine("开始执行");

            //DateTime stTime = DateTime.Now;

            //LinkedList<SwapLog> swaplogList = new LinkedList<SwapLog>();
            //var projectconfig = await projectConfigRepo.GetAsync(t => t.IDList.Contains(toMallID));
            //var appsetting = await appSetting_Repo.GetAsync(t => t.IDList.Contains(fromMallID));
            //string l = "";
            ////user处理
            ////手机号过滤
            //Dictionary<string, long> usermobilelist = new Dictionary<string, long>();
            //var mobilelist = (await userRepo.GetListAsync(t => projectconfig.IDList.Contains(t.MallID) && t.Status == Mall.Enum.Status.Normal && t.Mobile != null && t.Mobile != "", includeFieldExp: x => new { x.Mobile, x.ID })).ToList();

            //foreach (var t in mobilelist)
            //{
            //    if (!usermobilelist.ContainsKey(t.Mobile))
            //    {
            //        usermobilelist.Add(t.Mobile, t.ID);
            //    }
            //}
            //int curUserN = 0;
            //if (isUser)
            //{
            //    var swapuserlist = (await user_PPRepo.GetListAsync(t => t.UserPwd.Any(up => up.Type == appsetting.ProjectType && up.Mobile != "" && up.Mobile != null) && t.Status == Mall.Enum.Status.Normal)).OrderByDescending(t => t.UpdateTime).ToList();
            //    var swapuserinfolist = await userSNSInfo_PPRepo.GetListAsync(t => t.MallID == fromMallID && t.Status == Mall.Enum.Status.Normal);


            //    LinkedList<Mall.Entity.User> newuserlist = new LinkedList<Mall.Entity.User>();
            //    LinkedList<UserSNSInfo> newusersnsinfolist = new LinkedList<UserSNSInfo>();
            //    int errnum = 0;
            //    l = "需要处理的user数据条数" + swapuserlist.Count;
            //    Console.WriteLine(l);
            //    swaplogList.AddLast(new SwapLog() { MallID = fromMallID, ToMallID = toMallID, Message = l });

            //    l = "需要处理的usersnsinfo数据条数" + swapuserinfolist.Count;
            //    Console.WriteLine(l);
            //    swaplogList.AddLast(new SwapLog() { MallID = fromMallID, ToMallID = toMallID, Message = l });


            //    if (swapuserlist != null && swapuserlist.Count > 0)
            //    {
            //        foreach (var swapuser in swapuserlist)
            //        {
            //            curUserN++;
            //            l = "处理第" + curUserN + "条用户数据";
            //            Console.WriteLine(l);

            //            Mc.Mall.PPEntity.UserPwd userpwd = swapuser.UserPwd.FirstOrDefault(s => s.Type == appsetting.ProjectType);
            //            if (userpwd != null)
            //            {
            //                //测试环境创建新用户
            //                if (!isoff)
            //                {
            //                    if (!string.IsNullOrWhiteSpace(userpwd.Mobile) && !usermobilelist.ContainsKey(userpwd.Mobile))
            //                    {
            //                        //用户处理
            //                        Mall.Entity.User user = new Mall.Entity.User()
            //                        {
            //                            ID = await userRepo.CreateIncIDAsync(),
            //                            Avatar = userpwd.Avatar,
            //                            CreateTime = userpwd.CreateTime,
            //                            MallcooNo = swapuser.MallcooNo,
            //                            MallID = toMallID,
            //                            MobileVerStatus = string.IsNullOrEmpty(swapuser.Mobile) ? Mall.Enum.MobileVerStatus.UnAuthenticate : Mall.Enum.MobileVerStatus.Authenticated,
            //                            NickName = userpwd.NickName,
            //                            ProjectType = projectconfig.ID,
            //                            Mobile = userpwd.Mobile,
            //                            Pwd = userpwd.Pwd,
            //                            PPUID = swapuser.ID,
            //                            DataSource = swapuser.Source,

            //                        };
            //                        newuserlist.AddLast(user);
            //                        //微信
            //                        if (swapuserinfolist != null)
            //                        {
            //                            var userinfopp = swapuserinfolist.FirstOrDefault(t => t.UserID == swapuser.ID);
            //                            if (userinfopp != null)
            //                            {
            //                                UserSNSInfo userinfo = new UserSNSInfo()
            //                                {
            //                                    APPID = userinfopp.WeixinID,
            //                                    AccessToken = userinfopp.AccessToken,
            //                                    MallID = toMallID,
            //                                    OauthID = userinfopp.OauthID,
            //                                    ProjectType = projectconfig.ID,
            //                                    RefreshToken = userinfopp.RefreshToken,
            //                                    SNSEnum = userinfopp.SNSEnum,
            //                                    UserID = user.ID,
            //                                    UserID_Bac = user.ID,
            //                                    Code = userinfopp.Code,

            //                                };
            //                                newusersnsinfolist.AddLast(userinfo);
            //                            }
            //                        }
            //                        usermobilelist.Add(userpwd.Mobile, user.ID);
            //                    }
            //                    else
            //                    {
            //                        errnum++;

            //                        l = "UserID:" + swapuser.ID + ",手机:" + userpwd.Mobile + ",已经存在该手机号注册的用户";
            //                        Console.WriteLine(l);
            //                        swaplogList.AddLast(new SwapLog() { MallID = fromMallID, ToMallID = toMallID, Message = l });
            //                    }
            //                }
            //                //生产环境
            //                else
            //                {
            //                    if (!string.IsNullOrWhiteSpace(userpwd.Mobile) && !usermobilelist.ContainsKey(userpwd.Mobile))
            //                    {

            //                        Mall.Entity.User user = new Mall.Entity.User()
            //                        {
            //                            ID = swapuser.ID,
            //                            Avatar = userpwd.Avatar,
            //                            //CreateTime = userpwd.CreateTime,
            //                            MallcooNo = swapuser.MallcooNo,
            //                            MallID = toMallID,
            //                            MobileVerStatus = string.IsNullOrEmpty(swapuser.Mobile) ? Mall.Enum.MobileVerStatus.UnAuthenticate : Mall.Enum.MobileVerStatus.Authenticated,
            //                            NickName = userpwd.NickName,
            //                            ProjectType = projectconfig.ID,
            //                            Mobile = userpwd.Mobile,
            //                            Pwd = userpwd.Pwd,
            //                            PPUID = swapuser.ID,
            //                            DataSource = swapuser.Source
            //                        };

            //                        newuserlist.AddLast(user);
            //                        usermobilelist.Add(userpwd.Mobile, user.ID);
            //                        await userRepo.UpdateOneAsync(t => t.ID == user.ID, UserRepo.Update.Set("Avatar", user.Avatar).
            //                            Set("MallcooNo", user.MallcooNo).
            //                            Set("MallID", user.MallID).
            //                            Set("MobileVerStatus", user.MobileVerStatus).
            //                            Set("NickName", user.NickName).
            //                            Set("ProjectType", user.ProjectType).
            //                            Set("Mobile", user.Mobile).
            //                            Set("Pwd", user.Pwd).
            //                            Set("DataSource", user.DataSource));

            //                        if (swapuserinfolist != null)
            //                        {
            //                            var userinfopp = swapuserinfolist.FirstOrDefault(t => t.UserID == swapuser.ID);
            //                            if (userinfopp != null)
            //                            {
            //                                UserSNSInfo userinfo = new UserSNSInfo()
            //                                {
            //                                    APPID = userinfopp.WeixinID,
            //                                    AccessToken = userinfopp.AccessToken,
            //                                    MallID = toMallID,
            //                                    OauthID = userinfopp.OauthID,
            //                                    ProjectType = projectconfig.ID,
            //                                    RefreshToken = userinfopp.RefreshToken,
            //                                    SNSEnum = userinfopp.SNSEnum,
            //                                    UserID = user.ID,
            //                                    UserID_Bac = user.ID,
            //                                    Code = userinfopp.Code
            //                                };
            //                                newusersnsinfolist.AddLast(userinfo);
            //                            }
            //                        }

            //                    }
            //                    else
            //                    {
            //                        errnum++;
            //                        l = "UserID:" + swapuser.ID + ",手机:" + userpwd.Mobile + ",已经存在该手机号注册的用户";
            //                        Console.WriteLine(l);
            //                        swaplogList.AddLast(new SwapLog() { MallID = fromMallID, ToMallID = toMallID, Message = l });
            //                        // Loger.GetInstance.LogInfo("UserID:" + swapuser.ID + ",手机:" + userpwd.Mobile + ",已经存在该手机号注册的用户", consoleDate: false);
            //                    }
            //                }
            //            }


            //        }
            //        l = "用户导入数据条数" + newuserlist.Count;
            //        Console.WriteLine(l);
            //        swaplogList.AddLast(new SwapLog() { MallID = fromMallID, ToMallID = toMallID, Message = l });

            //        l = "用户问题数据抛弃条数" + errnum;
            //        Console.WriteLine(l);
            //        swaplogList.AddLast(new SwapLog() { MallID = fromMallID, ToMallID = toMallID, Message = l });
            //        if (!isoff && newuserlist.Count > 0)
            //        {
            //            LinkedList<User> pplist = new LinkedList<User>();
            //            foreach (var d in newuserlist)
            //            {
            //                pplist.AddLast(d);
            //                if (pplist.Count > 10000)
            //                {
            //                    await userRepo.InsertBatchAsync(pplist);
            //                    pplist.Clear();
            //                }
            //            }
            //            if (pplist.Count > 0)
            //            {
            //                await userRepo.InsertBatchAsync(pplist);
            //                pplist.Clear();
            //            }
            //            //await userRepo.InsertBatchAsync(newuserlist);
            //        }
            //        if (newusersnsinfolist.Count > 0)
            //        {
            //            LinkedList<UserSNSInfo> pplist = new LinkedList<UserSNSInfo>();
            //            foreach (var d in newusersnsinfolist)
            //            {
            //                pplist.AddLast(d);
            //                if (pplist.Count > 10000)
            //                {
            //                    await userSNSInfoRepo.InsertBatchAsync(pplist);
            //                    pplist.Clear();
            //                }
            //            }
            //            if (pplist.Count > 0)
            //            {
            //                await userSNSInfoRepo.InsertBatchAsync(pplist);
            //                pplist.Clear();
            //            }
            //            //await userSNSInfoRepo.InsertBatchAsync(newusersnsinfolist);
            //        }
            //    }
            //}

            //if (isMallCard)
            //{
            //    //Loger.GetInstance.LogInfo("-----------------------------------------------", consoleDate: false);
            //    //Loger.GetInstance.LogInfo("-----------------------------------------------", consoleDate: false);
            //    //Loger.GetInstance.LogInfo("-------------------会员处理-----------------------", consoleDate: false);
            //    //Loger.GetInstance.LogInfo("-----------------------------------------------", consoleDate: false);
            //    //Loger.GetInstance.LogInfo("-----------------------------------------------", consoleDate: false);
            //    l = "-------------------会员处理---------------------- ";
            //    Console.WriteLine(l);
            //    swaplogList.AddLast(new SwapLog() { MallID = fromMallID, ToMallID = toMallID, Message = l });
            //    //会员卡处理
            //    var carderrnum = 0;
            //    var membercardconfiglist = await memberCardConfigRepo.GetListAsync(t => t.MallID == toMallID && t.Status == Mall.Enum.Status.Normal);
            //    var cardnolisttemp = (await mallCardRepo.GetListAsync(t => t.MallID == toMallID && t.Status == Mall.Enum.Status.Normal && t.IsBindUser == true, includeFieldExp: x => new { x.RefID })).Select(t => t.RefID).ToList();

            //    Dictionary<string, string> cardnolist = new Dictionary<string, string>();
            //    foreach (var t in cardnolisttemp)
            //    {
            //        if (!string.IsNullOrEmpty(t))
            //        {
            //            if (!cardnolist.ContainsKey(t))
            //            {
            //                cardnolist.Add(t, t);
            //            }
            //        }
            //    }

            //    var swapmembercardlist = (await memberCardConfig_PPRepo.GetListAsync(t => t.MallID == fromMallID && t.Status == Mall.Enum.Status.Normal)).ToList();
            //    var swapmallcardlist = (await mallCard_PPRepo.GetListAsync(t => t.MallID == fromMallID && t.Mobile != null && t.Mobile != "" && t.Status == Mall.Enum.Status.Normal)).ToList();

            //    l = "需要处理的mallcard数据条数" + swapmallcardlist.Count;
            //    Console.WriteLine(l);
            //    swaplogList.AddLast(new SwapLog() { MallID = fromMallID, ToMallID = toMallID, Message = l });


            //    curUserN = 0;
            //    if (swapmallcardlist != null && swapmallcardlist.Count > 0)
            //    {
            //        LinkedList<Entity.MallCard> mallcardlist = new LinkedList<Entity.MallCard>();
            //        foreach (var smc in swapmallcardlist)
            //        {

            //            curUserN++;
            //            l = "处理第" + curUserN + "条会员数据";
            //            Console.WriteLine(l);


            //            if (string.IsNullOrWhiteSpace(smc.CardID))
            //            {
            //                smc.CardID = smc.CardNo;
            //            }

            //            long newuid = 0;

            //            //User user = null;
            //            if (usermobilelist.ContainsKey(smc.Mobile))
            //            {
            //                newuid = usermobilelist[smc.Mobile];
            //            }

            //            //user = newuserlist.FirstOrDefault(t => t.Mobile == smc.Mobile);
            //            //if (user == null)
            //            //{
            //            //    swapuserlist.FirstOrDefault(t => t.ID == smc.UID);
            //            //}


            //            //if (string.IsNullOrEmpty(smc.CardType) && smc.CardTypeID.HasValue == false && string.IsNullOrEmpty(smc.CardGrade) && string.IsNullOrEmpty(smc.VipGrade))
            //            //{

            //            //    //smc.CardType = "缤纷卡(临时卡)";

            //            //    carderrnum++;
            //            //    l = "ID:" + smc.ID + ",UserID:" + smc.UID + ",CardNo" + smc.CardNo + ",1.0卡等级中不存在该卡等级---------";
            //            //    Console.WriteLine(l);
            //            //    swaplogList.AddLast(new SwapLog() { MallID = fromMallID, ToMallID = toMallID, Message = l });
            //            //    // continue;
            //            //}

            //            MemberCardConfig membercardconfig = null;
            //            string code = "";


            //            string cardtitle = "";

            //            if (!string.IsNullOrEmpty(smc.CardType))
            //            {
            //                cardtitle = smc.CardType;
            //            }
            //            else if (!string.IsNullOrEmpty(smc.CardGrade))
            //            {
            //                cardtitle = smc.CardGrade;
            //            }
            //            else if (!string.IsNullOrEmpty(smc.VipGrade))
            //            {
            //                cardtitle = smc.VipGrade;
            //            }

            //            if (!string.IsNullOrEmpty(cardtitle))
            //            {
            //                var mcard = swapmembercardlist.FirstOrDefault(t => t.Title == cardtitle);
            //                if (mcard != null)
            //                {
            //                    cardtitle = mcard.Title;
            //                }
            //            }
            //            //else if (smc.CardTypeID.HasValue)
            //            //{
            //            //    var mcard = swapmembercardlist.FirstOrDefault(t => t.ID == smc.CardTypeID.Value);
            //            //    if (mcard != null)
            //            //    {
            //            //        code = mcard.Code;
            //            //    }
            //            //}

            //            //if (string.IsNullOrEmpty(cardtitle))
            //            //{
            //            //    carderrnum++;
            //            //    l = "ID:" + smc.ID + ",UserID:" + smc.UID + ",CardNo" + smc.CardNo + ",1.0卡等级中不存在该卡等级*******";
            //            //    Console.WriteLine(l);
            //            //    swaplogList.AddLast(new SwapLog() { MallID = fromMallID, ToMallID = toMallID, Message = l });
            //            //    continue;
            //            //}
            //            if (string.IsNullOrEmpty(cardtitle))
            //            {
            //                membercardconfig = membercardconfiglist.OrderBy(t => t.CardLevel).ToList().FirstOrDefault();
            //            }
            //            else
            //            {
            //                membercardconfig = membercardconfiglist.FirstOrDefault(t => t.Title == cardtitle);
            //                if (membercardconfig == null)
            //                {
            //                    membercardconfig = membercardconfig = membercardconfiglist.OrderBy(t => t.CardLevel).ToList().FirstOrDefault();
            //                }
            //            }
            //            //membercardconfig = membercardconfiglist.OrderBy(t => t.CardLevel).ToList().FirstOrDefault(t => t.Title == cardtitle);

            //            if (newuid == 0)
            //            {
            //                carderrnum++;
            //                l = "ID:" + smc.ID + ",UserID:" + smc.UID + ",CardNo:" + smc.CardNo + ",CardType:" + smc.CardType + ",卡关联的user手机号因为已存在没有导入,或者卡关联的用户不存在或已删除";
            //                Console.WriteLine(l);
            //                swaplogList.AddLast(new SwapLog() { MallID = fromMallID, ToMallID = toMallID, Message = l, Mobile = smc.Mobile, Bonus = smc.Bonus });
            //                //Loger.GetInstance.LogInfo(, consoleDate: false);
            //            }
            //            //else if (user.Mobile != smc.Mobile)
            //            //{
            //            //    carderrnum++;
            //            //    l = "ID:" + smc.ID + ",UserID:" + smc.UID + ",User.Mobile:" + user.Mobile + ",MallCard.Mobile:" + smc.Mobile + ",CardNo:" + smc.CardNo + ",CardType:" + smc.CardType + ",user表上存储的Mobile和MallCard上的Mobile不同";
            //            //    Console.WriteLine(l);
            //            //    swaplogList.AddLast(new SwapLog() { MallID = fromMallID, ToMallID = toMallID, Message = l });
            //            //}
            //            else if (membercardconfig == null)
            //            {
            //                carderrnum++;
            //                l = "ID:" + smc.ID + ",UserID:" + smc.UID + ",CardNo" + smc.CardNo + ",Code:" + code + ",2.0卡等级中不存在该卡代码";
            //                Console.WriteLine(l);
            //                swaplogList.AddLast(new SwapLog() { MallID = fromMallID, ToMallID = toMallID, Message = l });
            //                //Loger.GetInstance.LogInfo("ID:" + smc.ID + ",UserID:" + smc.UID + ",CardNo" + smc.CardNo + ",CardType:" + smc.CardType + ",2.0卡等级中不存在该卡等级", consoleDate: false);
            //            }
            //            else if (string.IsNullOrWhiteSpace(smc.CardID))
            //            {
            //                carderrnum++;
            //                l = "ID:" + smc.ID + ",UserID:" + smc.UID + ",CardNo" + smc.CardNo + ",CardType:" + smc.CardType + ",CardID为空未关联到第三方会员系统";
            //                Console.WriteLine(l);
            //                swaplogList.AddLast(new SwapLog() { MallID = fromMallID, ToMallID = toMallID, Message = l });
            //                //Loger.GetInstance.LogInfo("ID:" + smc.ID + ",UserID:" + smc.UID + ",CardNo" + smc.CardNo + ",CardType:" + smc.CardType + ",CardID为空未关联到第三方会员系统", consoleDate: false);
            //            }
            //            else if (cardnolist.ContainsKey(smc.CardID))
            //            {
            //                carderrnum++;
            //                l = "ID:" + smc.ID + ",UserID:" + smc.UID + ",CardNo" + smc.CardNo + ",CardType:" + smc.CardType + ",2.0中已经存在该卡ID" + smc.CardID;
            //                Console.WriteLine(l);
            //                swaplogList.AddLast(new SwapLog() { MallID = fromMallID, ToMallID = toMallID, Message = l });
            //                Loger.GetInstance.LogInfo("ID:" + smc.ID + ",UserID:" + smc.UID + ",CardNo" + smc.CardNo + ",CardType:" + smc.CardType + ",2.0中已经存在该卡ID" + smc.CardID);
            //            }
            //            else
            //            {
            //                Entity.MallCard mallcard = new Entity.MallCard()
            //                {
            //                    Address = smc.Address,
            //                    ApplyTime = smc.ApplyTime,
            //                    Birthday = smc.Birthday,
            //                    Bonus = smc.Bonus,
            //                    TotalBonus = smc.TotalBonus,
            //                    Gender = smc.Gender,
            //                    IDNum = smc.IDCard,
            //                    ProjectType = projectconfig.ID,
            //                    Mobile = smc.Mobile,
            //                    RefID = smc.CardID,
            //                    MallID = toMallID,
            //                    UserName = smc.UserName,
            //                    UID = newuid,
            //                    CardNo = smc.CardNo,
            //                    //CardLevel = membercardconfig.CardLevel,
            //                    CardTitle = membercardconfig.Title,
            //                    CardTypeID = membercardconfig.ID,
            //                    IsBindUser = true,
            //                    IsBindCard = !string.IsNullOrWhiteSpace(smc.Creator) && smc.Creator.Trim().ToLower() == "vipbind" ? true : false,
            //                    CreateTime = smc.CreateTime,
            //                    DataSource = smc.DataSource
            //                };
            //                mallcardlist.AddLast(mallcard);
            //                cardnolist.Add(smc.CardID, smc.CardID);
            //            }
            //        }
            //        if (mallcardlist.Count > 0)
            //        {
            //            LinkedList<MallCard> pplist = new LinkedList<MallCard>();
            //            foreach (var d in mallcardlist)
            //            {
            //                pplist.AddLast(d);
            //                if (pplist.Count > 10000)
            //                {
            //                    await mallCardRepo.InsertBatchAsync(pplist);
            //                    pplist.Clear();
            //                }
            //            }
            //            if (pplist.Count > 0)
            //            {
            //                await mallCardRepo.InsertBatchAsync(pplist);
            //                pplist.Clear();
            //            }
            //            //await mallCardRepo.InsertBatchAsync(mallcardlist);
            //        }
            //        //Loger.GetInstance.LogInfo("---------------------------------------", consoleDate: false);
            //        //Loger.GetInstance.LogInfo("---------------------------------------", consoleDate: false);
            //        //Loger.GetInstance.LogInfo("---------------------------------------", consoleDate: false);
            //        //Loger.GetInstance.LogInfo("---------------------------------------", consoleDate: false);
            //        l = "会员导入数据条数" + mallcardlist.Count;
            //        Console.WriteLine(l);
            //        swaplogList.AddLast(new SwapLog() { MallID = fromMallID, ToMallID = toMallID, Message = l });
            //        l = "会员问题数据抛弃条数" + carderrnum;
            //        Console.WriteLine(l);
            //        swaplogList.AddLast(new SwapLog() { MallID = fromMallID, ToMallID = toMallID, Message = l });
            //    }
            //}
            //if (swaplogList.Count > 0)
            //{
            //    LinkedList<SwapLog> ll = new LinkedList<SwapLog>();
            //    foreach (var sl in swaplogList)
            //    {
            //        ll.AddLast(sl);
            //        if (ll.Count > 10000)
            //        {
            //            await swapLogRepo.InsertBatchAsync(ll);
            //            ll.Clear();
            //        }
            //    }
            //    if (ll.Count > 0)
            //    {
            //        await swapLogRepo.InsertBatchAsync(ll);
            //        ll.Clear();
            //    }
            //}

            //DateTime endTime = DateTime.Now;
            //var sptime = endTime - stTime;
            //Console.WriteLine("耗时" + sptime.TotalMinutes);
            //Console.WriteLine("OVER");
            //Console.ReadLine();
        }


        /// <summary>
        /// 项目版商场切换到标准版商场
        /// </summary>
        /// <param name="fromMallID"></param>
        /// <param name="toMallID"></param>
        /// <returns></returns>
        public static async Task TaskSwatUserAndMallCard2(long fromMallID, long toMallID, bool isMallCard = true, bool isUseWX = false, bool isoff = false, bool isUser = true)
        {


            ////存在问题需要优化的地方
            ////1、user手机号 和mallcard上手机号不同

            //Console.WriteLine("开始执行");

            //DateTime stTime = DateTime.Now;

            //LinkedList<SwapLog> swaplogList = new LinkedList<SwapLog>();
            //var projectconfig = await projectConfigRepo.GetAsync(t => t.IDList.Contains(toMallID));
            //var appsetting = await appSetting_Repo.GetAsync(t => t.IDList.Contains(fromMallID));
            //string l = "";
            ////user处理
            ////手机号过滤
            //Dictionary<string, long> usermobilelist = new Dictionary<string, long>();
            //var mobilelist = (await userRepo.GetListAsync(t => projectconfig.IDList.Contains(t.MallID) && t.Status == Mall.Enum.Status.Normal && t.Mobile != null && t.Mobile != "", includeFieldExp: x => new { x.Mobile, x.ID, x.PPUID })).ToList();

            //foreach (var t in mobilelist)
            //{
            //    if (!usermobilelist.ContainsKey(t.Mobile))
            //    {
            //        usermobilelist.Add(t.Mobile, t.ID);
            //    }
            //}

            //var maxPPUID = mobilelist.OrderByDescending(t => t.PPUID).FirstOrDefault().PPUID;
            //int curUserN = 0;
            //if (isUser)
            //{
            //    var swapuserlist = (await user_PPRepo.GetListAsync(t => t.UserPwd.Any(up => up.Type == appsetting.ProjectType && up.Mobile != "" && up.Mobile != null) && t.Status == Mall.Enum.Status.Normal && t.ID > maxPPUID)).OrderByDescending(t => t.UpdateTime).ToList();
            //    var swapuserinfolist = await userSNSInfo_PPRepo.GetListAsync(t => t.MallID == fromMallID && t.Status == Mall.Enum.Status.Normal);


            //    LinkedList<Mall.Entity.User> newuserlist = new LinkedList<Mall.Entity.User>();
            //    LinkedList<UserSNSInfo> newusersnsinfolist = new LinkedList<UserSNSInfo>();
            //    int errnum = 0;
            //    l = "需要处理的user数据条数" + swapuserlist.Count;
            //    Console.WriteLine(l);
            //    swaplogList.AddLast(new SwapLog() { MallID = fromMallID, ToMallID = toMallID, Message = l });

            //    l = "需要处理的usersnsinfo数据条数" + swapuserinfolist.Count;
            //    Console.WriteLine(l);
            //    swaplogList.AddLast(new SwapLog() { MallID = fromMallID, ToMallID = toMallID, Message = l });


            //    if (swapuserlist != null && swapuserlist.Count > 0)
            //    {
            //        foreach (var swapuser in swapuserlist)
            //        {
            //            curUserN++;
            //            l = "处理第" + curUserN + "条用户数据";
            //            Console.WriteLine(l);

            //            Mc.Mall.PPEntity.UserPwd userpwd = swapuser.UserPwd.FirstOrDefault(s => s.Type == appsetting.ProjectType);
            //            if (userpwd != null)
            //            {
            //                //测试环境创建新用户
            //                if (!isoff)
            //                {
            //                    if (!string.IsNullOrWhiteSpace(userpwd.Mobile) && !usermobilelist.ContainsKey(userpwd.Mobile))
            //                    {
            //                        //用户处理
            //                        Mall.Entity.User user = new Mall.Entity.User()
            //                        {
            //                            ID = await userRepo.CreateIncIDAsync(),
            //                            Avatar = userpwd.Avatar,
            //                            CreateTime = userpwd.CreateTime,
            //                            MallcooNo = swapuser.MallcooNo,
            //                            MallID = toMallID,
            //                            MobileVerStatus = string.IsNullOrEmpty(swapuser.Mobile) ? Mall.Enum.MobileVerStatus.UnAuthenticate : Mall.Enum.MobileVerStatus.Authenticated,
            //                            NickName = userpwd.NickName,
            //                            ProjectType = projectconfig.ID,
            //                            Mobile = userpwd.Mobile,
            //                            Pwd = userpwd.Pwd,
            //                            PPUID = swapuser.ID,
            //                            DataSource = swapuser.Source,

            //                        };
            //                        newuserlist.AddLast(user);
            //                        //微信
            //                        if (swapuserinfolist != null)
            //                        {
            //                            var userinfopp = swapuserinfolist.FirstOrDefault(t => t.UserID == swapuser.ID);
            //                            if (userinfopp != null)
            //                            {
            //                                UserSNSInfo userinfo = new UserSNSInfo()
            //                                {
            //                                    APPID = userinfopp.WeixinID,
            //                                    AccessToken = userinfopp.AccessToken,
            //                                    MallID = toMallID,
            //                                    OauthID = userinfopp.OauthID,
            //                                    ProjectType = projectconfig.ID,
            //                                    RefreshToken = userinfopp.RefreshToken,
            //                                    SNSEnum = userinfopp.SNSEnum,
            //                                    UserID = user.ID,
            //                                    UserID_Bac = user.ID,
            //                                    Code = userinfopp.Code,

            //                                };
            //                                newusersnsinfolist.AddLast(userinfo);
            //                            }
            //                        }
            //                        usermobilelist.Add(userpwd.Mobile, user.ID);
            //                    }
            //                    else
            //                    {
            //                        errnum++;
            //                        l = "UserID:" + swapuser.ID + ",手机:" + userpwd.Mobile + ",已经存在该手机号注册的用户";
            //                        Console.WriteLine(l);
            //                        swaplogList.AddLast(new SwapLog() { MallID = fromMallID, ToMallID = toMallID, Message = l });
            //                    }
            //                }
            //            }
            //        }
            //        l = "用户导入数据条数" + newuserlist.Count;
            //        Console.WriteLine(l);
            //        swaplogList.AddLast(new SwapLog() { MallID = fromMallID, ToMallID = toMallID, Message = l });

            //        l = "用户问题数据抛弃条数" + errnum;
            //        Console.WriteLine(l);
            //        swaplogList.AddLast(new SwapLog() { MallID = fromMallID, ToMallID = toMallID, Message = l });
            //        if (!isoff && newuserlist.Count > 0)
            //        {
            //            LinkedList<User> pplist = new LinkedList<User>();
            //            foreach (var d in newuserlist)
            //            {
            //                pplist.AddLast(d);
            //                if (pplist.Count > 10000)
            //                {
            //                    await userRepo.InsertBatchAsync(pplist);
            //                    pplist.Clear();
            //                }
            //            }
            //            if (pplist.Count > 0)
            //            {
            //                await userRepo.InsertBatchAsync(pplist);
            //                pplist.Clear();
            //            }
            //        }
            //        if (newusersnsinfolist.Count > 0)
            //        {
            //            LinkedList<UserSNSInfo> pplist = new LinkedList<UserSNSInfo>();
            //            foreach (var d in newusersnsinfolist)
            //            {
            //                pplist.AddLast(d);
            //                if (pplist.Count > 10000)
            //                {
            //                    await userSNSInfoRepo.InsertBatchAsync(pplist);
            //                    pplist.Clear();
            //                }
            //            }
            //            if (pplist.Count > 0)
            //            {
            //                await userSNSInfoRepo.InsertBatchAsync(pplist);
            //                pplist.Clear();
            //            }
            //        }
            //    }
            //}

            //if (isMallCard)
            //{
            //    l = "-------------------会员处理---------------------- ";
            //    Console.WriteLine(l);
            //    swaplogList.AddLast(new SwapLog() { MallID = fromMallID, ToMallID = toMallID, Message = l });
            //    //会员卡处理
            //    var carderrnum = 0;
            //    var membercardconfiglist = await memberCardConfigRepo.GetListAsync(t => t.MallID == toMallID && t.Status == Mall.Enum.Status.Normal);
            //    var cardnolisttemp = (await mallCardRepo.GetListAsync(t => t.MallID == toMallID && t.Status == Mall.Enum.Status.Normal && t.IsBindUser == true, includeFieldExp: x => new { x.RefID })).Select(t => t.RefID).ToList();

            //    Dictionary<string, string> cardnolist = new Dictionary<string, string>();
            //    foreach (var t in cardnolisttemp)
            //    {
            //        if (!string.IsNullOrEmpty(t))
            //        {
            //            if (!cardnolist.ContainsKey(t))
            //            {
            //                cardnolist.Add(t, t);
            //            }
            //        }
            //    }
            //    var swapmembercardlist = (await memberCardConfig_PPRepo.GetListAsync(t => t.MallID == fromMallID && t.Status == Mall.Enum.Status.Normal)).ToList();
            //    var swapmallcardlist = (await mallCard_PPRepo.GetListAsync(t => t.MallID == fromMallID && t.Mobile != null && t.Mobile != "" && t.Status == Mall.Enum.Status.Normal)).ToList();

            //    l = "需要处理的mallcard数据条数" + swapmallcardlist.Count;
            //    Console.WriteLine(l);
            //    swaplogList.AddLast(new SwapLog() { MallID = fromMallID, ToMallID = toMallID, Message = l });
            //    curUserN = 0;
            //    if (swapmallcardlist != null && swapmallcardlist.Count > 0)
            //    {
            //        LinkedList<Entity.MallCard> mallcardlist = new LinkedList<Entity.MallCard>();
            //        foreach (var smc in swapmallcardlist)
            //        {

            //            curUserN++;
            //            l = "处理第" + curUserN + "条会员数据";
            //            Console.WriteLine(l);


            //            if (string.IsNullOrWhiteSpace(smc.CardID))
            //            {
            //                smc.CardID = smc.CardNo;
            //            }

            //            long newuid = 0;

            //            //User user = null;
            //            if (usermobilelist.ContainsKey(smc.Mobile))
            //            {
            //                newuid = usermobilelist[smc.Mobile];
            //            }
            //            MemberCardConfig membercardconfig = null;
            //            string code = "";
            //            string cardtitle = "";

            //            if (!string.IsNullOrEmpty(smc.CardType))
            //            {
            //                cardtitle = smc.CardType;
            //            }
            //            else if (!string.IsNullOrEmpty(smc.CardGrade))
            //            {
            //                cardtitle = smc.CardGrade;
            //            }
            //            else if (!string.IsNullOrEmpty(smc.VipGrade))
            //            {
            //                cardtitle = smc.VipGrade;
            //            }

            //            if (!string.IsNullOrEmpty(cardtitle))
            //            {
            //                var mcard = swapmembercardlist.FirstOrDefault(t => t.Title == cardtitle);
            //                if (mcard != null)
            //                {
            //                    cardtitle = mcard.Title;
            //                }
            //            }
            //            if (string.IsNullOrEmpty(cardtitle))
            //            {
            //                membercardconfig = membercardconfiglist.OrderBy(t => t.CardLevel).ToList().FirstOrDefault();
            //            }
            //            else
            //            {
            //                membercardconfig = membercardconfiglist.FirstOrDefault(t => t.Title == cardtitle);
            //                if (membercardconfig == null)
            //                {
            //                    membercardconfig = membercardconfig = membercardconfiglist.OrderBy(t => t.CardLevel).ToList().FirstOrDefault();
            //                }
            //            }
            //            if (newuid == 0)
            //            {
            //                carderrnum++;
            //                l = "ID:" + smc.ID + ",UserID:" + smc.UID + ",CardNo:" + smc.CardNo + ",CardType:" + smc.CardType + ",卡关联的user手机号因为已存在没有导入,或者卡关联的用户不存在或已删除";
            //                Console.WriteLine(l);
            //                swaplogList.AddLast(new SwapLog() { MallID = fromMallID, ToMallID = toMallID, Message = l, Mobile = smc.Mobile, Bonus = smc.Bonus });
            //                //Loger.GetInstance.LogInfo(, consoleDate: false);
            //            }
            //            else if (membercardconfig == null)
            //            {
            //                carderrnum++;
            //                l = "ID:" + smc.ID + ",UserID:" + smc.UID + ",CardNo" + smc.CardNo + ",Code:" + code + ",2.0卡等级中不存在该卡代码";
            //                Console.WriteLine(l);
            //                swaplogList.AddLast(new SwapLog() { MallID = fromMallID, ToMallID = toMallID, Message = l });
            //            }
            //            else if (string.IsNullOrWhiteSpace(smc.CardID))
            //            {
            //                carderrnum++;
            //                l = "ID:" + smc.ID + ",UserID:" + smc.UID + ",CardNo" + smc.CardNo + ",CardType:" + smc.CardType + ",CardID为空未关联到第三方会员系统";
            //                Console.WriteLine(l);
            //                swaplogList.AddLast(new SwapLog() { MallID = fromMallID, ToMallID = toMallID, Message = l });
            //            }
            //            else if (cardnolist.ContainsKey(smc.CardID))
            //            {
            //                carderrnum++;
            //                l = "ID:" + smc.ID + ",UserID:" + smc.UID + ",CardNo" + smc.CardNo + ",CardType:" + smc.CardType + ",2.0中已经存在该卡ID" + smc.CardID;
            //                Console.WriteLine(l);
            //                swaplogList.AddLast(new SwapLog() { MallID = fromMallID, ToMallID = toMallID, Message = l });
            //                Loger.GetInstance.LogInfo("ID:" + smc.ID + ",UserID:" + smc.UID + ",CardNo" + smc.CardNo + ",CardType:" + smc.CardType + ",2.0中已经存在该卡ID" + smc.CardID);
            //            }
            //            else
            //            {
            //                Entity.MallCard mallcard = new Entity.MallCard()
            //                {
            //                    Address = smc.Address,
            //                    ApplyTime = smc.ApplyTime,
            //                    Birthday = smc.Birthday,
            //                    Bonus = smc.Bonus,
            //                    TotalBonus = smc.TotalBonus,
            //                    Gender = smc.Gender,
            //                    IDNum = smc.IDCard,
            //                    ProjectType = projectconfig.ID,
            //                    Mobile = smc.Mobile,
            //                    RefID = smc.CardID,
            //                    MallID = toMallID,
            //                    UserName = smc.UserName,
            //                    UID = newuid,
            //                    CardNo = smc.CardNo,
            //                    //CardLevel = membercardconfig.CardLevel,
            //                    CardTitle = membercardconfig.Title,
            //                    CardTypeID = membercardconfig.ID,
            //                    IsBindUser = true,
            //                    IsBindCard = !string.IsNullOrWhiteSpace(smc.Creator) && smc.Creator.Trim().ToLower() == "vipbind" ? true : false,
            //                    CreateTime = smc.CreateTime,
            //                    DataSource = smc.DataSource
            //                };
            //                mallcardlist.AddLast(mallcard);
            //                cardnolist.Add(smc.CardID, smc.CardID);
            //            }
            //        }
            //        if (mallcardlist.Count > 0)
            //        {
            //            LinkedList<MallCard> pplist = new LinkedList<MallCard>();
            //            foreach (var d in mallcardlist)
            //            {
            //                pplist.AddLast(d);
            //                if (pplist.Count > 10000)
            //                {
            //                    await mallCardRepo.InsertBatchAsync(pplist);
            //                    pplist.Clear();
            //                }
            //            }
            //            if (pplist.Count > 0)
            //            {
            //                await mallCardRepo.InsertBatchAsync(pplist);
            //                pplist.Clear();
            //            }
            //        }
            //        l = "会员导入数据条数" + mallcardlist.Count;
            //        Console.WriteLine(l);
            //        swaplogList.AddLast(new SwapLog() { MallID = fromMallID, ToMallID = toMallID, Message = l });
            //        l = "会员问题数据抛弃条数" + carderrnum;
            //        Console.WriteLine(l);
            //        swaplogList.AddLast(new SwapLog() { MallID = fromMallID, ToMallID = toMallID, Message = l });
            //    }
            //}
            //if (swaplogList.Count > 0)
            //{
            //    LinkedList<SwapLog> ll = new LinkedList<SwapLog>();
            //    foreach (var sl in swaplogList)
            //    {
            //        ll.AddLast(sl);
            //        if (ll.Count > 10000)
            //        {
            //            await swapLogRepo.InsertBatchAsync(ll);
            //            ll.Clear();
            //        }
            //    }
            //    if (ll.Count > 0)
            //    {
            //        await swapLogRepo.InsertBatchAsync(ll);
            //        ll.Clear();
            //    }
            //}
            //DateTime endTime = DateTime.Now;
            //var sptime = endTime - stTime;
            //Console.WriteLine("耗时" + sptime.TotalMinutes);
            //Console.WriteLine("OVER");
            //Console.ReadLine();
        }


        /// <summary>
        /// 回滚Userbac_PP 到 User
        /// </summary>
        /// <param name="formMallID"></param>
        /// <returns></returns>
        public static async Task CancleSwatUser(long fromMallID)
        {
            //List<User_PP> userpplist = new List<User_PP>();
            //var appsetting = await appSetting_Repo.GetAsync(t => t.IDList.Contains(fromMallID));
            //var swapuserlist = await userBac_PPRepo.GetListAsync(t => t.UserPwd.Any(up => up.Type == appsetting.ProjectType) && t.Status == Mall.Enum.Status.Normal);
            //if (swapuserlist != null && swapuserlist.Count > 0)
            //{
            //    foreach (var userbackpp in swapuserlist)
            //    {
            //        var userpp = ModelConverter.ConvertObject<UserBac_PP, User_PP>(userbackpp);
            //        userpplist.Add(userpp);
            //    }
            //}
            //if (userpplist != null && userpplist.Count > 0)
            //{
            //    foreach (var user in userpplist)
            //    {
            //        await user_PPRepo.UpdateOneAsync(t => t.ID == user.ID, user);
            //    }
            //}
        }
        #endregion

        /// <summary>
        /// 刷新MallCard表上的用户信息到UserInfo
        /// </summary>
        /// <returns></returns>
        public static async Task SwapMallCardToUserInfo(long mallID)
        {
            var mallcardlist = await mallCardRepo.GetListAsync(t => t.Status == Mall.Enum.Status.Normal && t.MallID == mallID && t.IsBindUser == true);
            if (mallcardlist != null && mallcardlist.Count > 0)
            {
                List<UserInfo> userinfolist = new List<UserInfo>();
                foreach (var mallcard in mallcardlist)
                {
                    var userinfo = new UserInfo()
                    {
                        UID = mallcard.UID,
                        Address = mallcard.Address,
                        Birthday = mallcard.Birthday,
                        Business = mallcard.Business,
                        Gender = mallcard.Gender,
                        UserName = mallcard.UserName,
                        IDNum = mallcard.IDNum,
                        Remark1 = mallcard.XingYUNCardNO
                    };
                    userinfolist.Add(userinfo);
                }
                if (userinfolist.Count > 0)
                {
                    await userInfoRepo.InsertBatchAsync(userinfolist);
                }

            }
        }


        public static async Task DeleteUser(long mallid)
        {
            // await userRepo.DeleteManyAsync(t => t.MallID == 10027 && t.PPUID > 0);
            //DateTime dt = new DateTime(2016, 12, 1);
            //var ss=await mallCardRepo.GetListAsync(t => t.MallID == 10010 && t.CreateTime < dt);
            ///await mallCardRepo.DeleteManyAsync(t => t.MallID == 10027 && t.CreateTime < dt);
            //await swapLogRepo.DeleteManyAsync(t => t.ToMallID == 10024);
            // await userRepo.DeleteManyAsync(t => t.MallID == 10087 && t.ID > 11244062);
            //await mallCardRepo.DeleteManyAsync(t => t.MallID == 10087 && t.ID > 2750349);
        }
        public static async Task DeleteUserAndMallCard()
        {
            var mallcardlist = await mallCardRepo.GetListAsync(t => t.MallID == 10087 && t.Status == Mall.Enum.Status.Normal);
            if (mallcardlist != null)
            {
                foreach (var mc in mallcardlist)
                {
                    var ex = await userRepo.ExistsAsync(t => t.ID == mc.UID);
                    if (!ex)
                    {
                        mc.Status = Mall.Enum.Status.Deleted;
                        await mallCardRepo.UpdateOneAsync(t => t.ID == mc.ID, MallCardRepo.Update.Set("Status", Mall.Enum.Status.Deleted));
                    }
                }
            }

        }

        public static async Task DeleteUserBacPP(long mallid)
        {
            //var appsetting = await appSetting_Repo.GetAsync(t => t.IDList.Contains(mallid));

            //await userBac_PPRepo.DeleteManyAsync(t => t.UserPwd.Any(up => up.Type == appsetting.ProjectType));
        }

        public static async Task GetUsers()
        {
            var projectconfig = await projectConfigRepo.GetAsync(t => t.IDList.Contains(10023));

            var userlist = (await userRepo.GetListAsync(t => t.ProjectType == projectconfig.ID)).OrderByDescending(t => t.MallID).ToList();

            Dictionary<string, string> dic = new Dictionary<string, string>();
            LinkedList<string> dicOut = new LinkedList<string>();
            LinkedList<SwapLog> swaplogList = new LinkedList<SwapLog>();
            foreach (var u in userlist)
            {
                if (!string.IsNullOrWhiteSpace(u.Mobile))
                {

                    if (!dic.ContainsKey(u.Mobile))
                    {
                        dic.Add(u.Mobile, u.MallID.ToString());
                    }
                    else
                    {
                        dicOut.AddLast(u.Mobile);

                        //swaplogList.AddLast(new SwapLog() { ToMallID = 9999, Message = u.Mobile });
                    }
                }
            }
            foreach (var m in dicOut)
            {
                var userpp64 = await userRepo.GetAsync(t => t.MallID == 10064 && t.Mobile == m);
                var userpp = await userRepo.GetAsync(t => t.MallID == 10023 && t.Mobile == m);
                if (userpp != null)
                {
                    var mallcard = await mallCardRepo.GetAsync(t => t.MallID == 10023 && t.UID == userpp.ID);
                    if (mallcard != null)
                    {
                        if (userpp64 != null)
                        {
                            mallcard.UID = userpp64.ID;
                            await mallCardRepo.UpdateOneAsync(t => t.ID == mallcard.ID, MallCardRepo.Update.Set("UID", mallcard.UID));
                        }
                    }
                }
                await userRepo.DeleteOneAsync(t => t.ID == userpp.ID && t.MallID == 10023);
            }

            // var swapmallcardlist = (await mallCard_PPRepo.GetListAsync(t => t.MallID == 46 && t.Status == Mall.Enum.Status.Normal && dicOut.Contains(t.Mobile))).ToList();



            //if (swaplogList.Count > 0)
            //{
            //    LinkedList<SwapLog> ll = new LinkedList<SwapLog>();
            //    foreach (var sl in swaplogList)
            //    {
            //        ll.AddLast(sl);
            //        if (ll.Count > 10000)
            //        {
            //            await swapLogRepo.InsertBatchAsync(ll);
            //            ll.Clear();
            //        }
            //    }
            //    if (ll.Count > 0)
            //    {
            //        await swapLogRepo.InsertBatchAsync(ll);
            //        ll.Clear();
            //    }
            //}
            //Console.WriteLine(dic.Count());
            //Console.WriteLine(dicOut.Count());
            Console.WriteLine("ok");
            Console.ReadLine();
        }

        public static async Task DeleteErrMallCard()
        {
            LinkedList<SwapLog> swaplogList = new LinkedList<SwapLog>();
            LinkedList<string> dicOut = new LinkedList<string>();
            var mallcardlist = await mallCardRepo.GetListAsync(t => t.MallID == 10023);
            var projectconfig = await projectConfigRepo.GetAsync(t => t.IDList.Contains(10023));
            var userlist = (await userRepo.GetListAsync(t => t.ProjectType == projectconfig.ID, includeFieldExp: t => new { t.ID, t.Mobile })).ToList();
            Dictionary<long, string> mobilelist = new Dictionary<long, string>();
            foreach (var u in userlist)
            {
                if (!string.IsNullOrWhiteSpace(u.Mobile) && !mobilelist.ContainsValue(u.Mobile))
                {
                    mobilelist.Add(u.ID, u.Mobile);
                }
            }
            if (mallcardlist != null)
            {
                foreach (var mc in mallcardlist)
                {
                    if (mobilelist.ContainsKey(mc.UID))
                    {
                        var mobile = mobilelist[mc.UID];

                        if (mobile != mc.Mobile)
                        {
                            Console.WriteLine("手机号不同" + mc.Mobile);
                            dicOut.AddLast(mc.Mobile);
                            swaplogList.AddLast(new SwapLog() { ToMallID = 9998, Message = mc.UID + "," + mc.Mobile });
                            await mallCardRepo.DeleteOneAsync(t => t.ID == mc.ID);

                        }
                    }
                    else
                    {
                        Console.WriteLine("MallCard关联用户不存在" + mc.Mobile);
                        swaplogList.AddLast(new SwapLog() { ToMallID = 9998, Message = mc.UID + "," + mc.Mobile });
                        await mallCardRepo.DeleteOneAsync(t => t.ID == mc.ID);
                    }

                }
            }

            if (swaplogList.Count > 0)
            {
                LinkedList<SwapLog> ll = new LinkedList<SwapLog>();
                foreach (var sl in swaplogList)
                {
                    ll.AddLast(sl);
                    if (ll.Count > 10000)
                    {
                        await swapLogRepo.InsertBatchAsync(ll);
                        ll.Clear();
                    }
                }
                if (ll.Count > 0)
                {
                    await swapLogRepo.InsertBatchAsync(ll);
                    ll.Clear();
                }
            }
            Console.WriteLine(dicOut.Count());
        }

        public static async Task SwapPlatForm10054()
        {
            await addMemberRepo.UpdateManyAsync(t => t.SyncState == SyncState.Processing && t.SyncMessage != "", AddMemberRepo.Update.Set("SyncState", SyncState.Fail));
            // await userRepo.UpdateManyAsync(t => t.MallID == 10054, UserRepo.Update.Set("PlatForm", 1));
            //await addMemberRepo.UpdateManyAsync(t => t.SyncMessage.Contains("code:0,message:System.NullReferenceException"), AddMemberRepo.Update.Set("SyncState", SyncState.Fail).Set("SyncTimes", 5));
        }
        /// <summary>
        /// 烟台大悦城会员更新
        /// </summary>
        /// <returns></returns>
        public static async Task Swap10028()
        {
            //var membercardconfiglist = await memberCardConfigRepo.GetListAsync(t => t.MallID == 10028);

            var addmemberlist = await addMemberRepo.GetListAsync(t => t.MallID == 10028);
            var projectconfig = await projectConfigRepo.GetAsync(t => t.IDList.Contains(10028));

            var mallcardlist = await mallCardRepo.GetListAsync(t => t.MallID == 10028 && t.Status == Mall.Enum.Status.Normal, includeFieldExp: t => new { t.MallID, t.Mobile, t.ID });
            if (mallcardlist != null && mallcardlist.Count > 0)
            {
                foreach (var c in mallcardlist)
                {
                    //var user = await userRepo.GetAsync(t => t.ProjectType == projectconfig.ID && t.Mobile == c.Mobile);
                    // var userinfo = await userInfoRepo.GetAsync(t => t.UID == user.ID);
                    var addmember = addmemberlist.FirstOrDefault(t => t.MallCardID == c.ID);
                    //c.DataSource = addmember != null ? addmember.DataSource : Mall.Enum.DataSource.IOS;
                    c.ProjectType = projectconfig.ID;
                    c.IsBindCard = addmember != null && !string.IsNullOrEmpty(addmember.RefID) ? true : false;
                    //var res = MallCardHelper.MallCardOutSideHelper.QueryUser(c.MallID, queryType: MallCardHelper.QueryType.Mobile, query: c.Mobile);
                    //if (res.m == 1)
                    //{
                    //    //var memecc = membercardconfiglist.FirstOrDefault(t => t.Code == res.d.VipGrade);
                    //c.RefID = res.d.CardNo;
                    //    c.CardNo = res.d.DisplayCardNo;
                    //    //c.CardLevel = memecc != null ? memecc.CardLevel : 0;
                    //    //c.CardTypeID = memecc != null ? memecc.ID : 0;
                    //    //c.CardTitle = memecc != null ? memecc.Title : "";
                    //    c.UpdateTime = DateTime.Now;
                    //    c.CreateTime = addmember != null ? addmember.UpdateTime : DateTime.Now;
                    //    c.ApplyTime = addmember != null ? addmember.UpdateTime : DateTime.Now;
                    //    //c.UID = user.ID;
                    //    c.Bonus = res.d.Bonus;
                    //    //c.TotalBonus=res.d.
                    //    //if (userinfo != null)
                    //    //{
                    //    //    c.UserName = userinfo.UserName;

                    //    //}
                    //}

                    await mallCardRepo.UpdateOneAsync(t => t.ID == c.ID, MallCardRepo.Update.Set("ProjectType", c.ProjectType).Set("IsBindCard", c.IsBindCard));
                    //Set("CardNo", c.CardNo).
                    //Set("CardLevel", c.CardLevel).
                    //Set("CardTypeID", c.CardTypeID).
                    //Set("CardTitle", c.CardTitle).
                    //Set("UpdateTime", c.UpdateTime).
                    //Set("CreateTime", c.CreateTime).
                    //Set("ApplyTime", c.ApplyTime).
                    //Set("UID", c.UID).
                    //Set("Bonus", c.Bonus));
                }
            }
        }
        /// <summary>
        /// 用户和会员datasource 处理
        /// </summary>
        /// <returns></returns>
        public static async Task UserAndMallCardDataSource()
        {
            int count = 0;
            int count1 = 0;
            var mallcardsettinglist = await mallCardSettingRepo.GetListAsync(t => t.MallID > 10000);
            if (mallcardsettinglist != null && mallcardsettinglist.Count > 0)
            {
                foreach (var mcs in mallcardsettinglist)
                {
                    var userlist = await userRepo.GetListAsync(t => t.MallID == mcs.MallID && t.DataSource == null);
                    var mallcardlist = await mallCardRepo.GetListAsync(t => t.MallID == mcs.MallID && t.DataSource == null);
                    if (userlist != null && userlist.Count > 0)
                    {
                        foreach (var user in userlist)
                        {
                            user.DataSource = Mall.Enum.DataSource.Weixin;
                            await userRepo.UpdateOneAsync(t => t.ID == user.ID, UserRepo.Update.Set("DataSource", user.DataSource));
                            count++;
                        }
                    }
                    if (mallcardlist != null && mallcardlist.Count > 0)
                    {
                        foreach (var mallcard in mallcardlist)
                        {
                            mallcard.DataSource = Mall.Enum.DataSource.Weixin;
                            await mallCardRepo.UpdateOneAsync(t => t.ID == mallcard.ID, MallCardRepo.Update.Set("DataSource", mallcard.DataSource));
                            count1++;
                        }
                    }
                }
            }
            Console.WriteLine("user数据处理" + count);
            Console.WriteLine("mallcard数据处理" + count1);
        }

        public static async Task HePingSwat()
        {
            var userlist = await userRepo.GetListAsync(t => t.MallID == 10064 && t.ProjectType == 15047 && !string.IsNullOrEmpty(t.Mobile));
            foreach (var u in userlist)
            {
                var userlisthas = await userRepo.GetListAsync(t => t.ProjectType == 15047 && t.Mobile == u.Mobile && t.Status != Mall.Enum.Status.Deleted);
                if (userlisthas != null && userlisthas.Count > 1)
                {
                    //await swapLogRepo.InsertAsync(new SwapLog() { MallID = 10064, Message = userlisthas.FirstOrDefault().Mobile });
                    var userheping = userlisthas.FirstOrDefault(t => t.MallID == 10064);
                    var userother = userlisthas.FirstOrDefault(t => t.MallID != 10064);
                    if (userheping != null && userother != null)
                    {
                        await mallCardRepo.UpdateManyAsync(t => t.UID == userheping.ID, MallCardRepo.Update.Set("UID", userother.ID));
                        await userSNSInfoRepo.UpdateManyAsync(t => t.UserID == userheping.ID, UserSNSInfoRepo.Update.Set("UserID", userother.ID));
                    }
                    await userRepo.UpdateOneAsync(t => t.ID == userheping.ID, UserRepo.Update.Set("Status", Mall.Enum.Status.Deleted));
                }
            }
        }

        public static async Task SwatWxUser()
        {
            await userRepo.UpdateManyAsync(t => t.MallID == 10010 && t.DataSource == null, UserRepo.Update.Set("DataSource", Mall.Enum.DataSource.Weixin));
            await userRepo.UpdateManyAsync(t => t.MallID == 10095 && t.DataSource == null, UserRepo.Update.Set("DataSource", Mall.Enum.DataSource.Weixin));
            await mallCardRepo.UpdateManyAsync(t => t.MallID == 10010 && (t.DataSource == null || t.DataSource == 0), MallCardRepo.Update.Set("DataSource", Mall.Enum.DataSource.Weixin));
        }

        public static async Task SwapCheckinReward()
        {
            var usercouponlist = await userCouponRepo.GetListAsync();
            if (usercouponlist != null && usercouponlist.Count > 0)
            {
                foreach (var usercoupon in usercouponlist)
                {
                    var sDate = usercoupon.CreateTime.Date;
                    var eDate = sDate.AddDays(1);

                    var checkinreward = await checkinRewardRepo.GetAsync(t => t.MallID == usercoupon.MallID && t.UID == usercoupon.UserID && t.CreateTime >= sDate && t.CreateTime < eDate);
                    if (checkinreward != null)
                    {
                        usercoupon.RefID = checkinreward.ID.ToString();
                        await userCouponRepo.UpdateOneAsync(t => t.ID == usercoupon.ID, UserCouponRepo.Update.Set("RefID", usercoupon.RefID));
                    }
                }
            }

            await checkinRewardRepo.UpdateManyAsync(t => t.CardVoucherID != 0, CheckinRewardRepo.Update.Set("RewardType", 2));

            await checkinRewardRepo.UpdateManyAsync(t => t.CardVoucherID == 0, CheckinRewardRepo.Update.Set("RewardType", 1));
        }

        public static async Task UPdateCheckIn()
        {
            await checkinActivityRepo.UpdateManyAsync(t => t.MallID > 0, CheckinActivityRepo.Update.Set(t => t.IsOpenCheckin, true).Set(t => t.EffectEndTime, DateTime.Now.Date.AddYears(1)));
        }

        ///// <summary>
        ///// 更新用户累计消费金额
        ///// </summary>
        ///// <param name="mallID"></param>
        ///// <returns></returns>
        //public static async Task UPdateMallCardUserTotalConsume(long mallID)
        //{
        //    List<MallCard> mcList = new List<MallCard>();
        //    if (mallID>0)
        //    {
        //        //获取会员卡
        //        mcList = await mallCardRepo.GetListAsync(t => t.MallID == mallID && t.Status == Mall.Enum.Status.Normal && t.IsBindUser == true);
        //    }
        //    else
        //    {
        //        //获取会员卡
        //        mcList = await mallCardRepo.GetListAsync(t => t.Status == Mall.Enum.Status.Normal && t.IsBindUser == true);
        //    }

        //    if (mcList != null && mcList.Count > 0)
        //    {
        //        foreach (var item in mcList)
        //        {
        //            var bhList = await consBonusHistoryRepo.GetListAsync(t => t.UserID == item.UID && t.MallID == item.MallID  && t.Amount > 0, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred, includeFieldExp: t => new { t.Amount });
        //            double amountTotal = (bhList != null && bhList.Count > 0 ? bhList.Sum(t => t.Amount) : 0);

        //            await mallCardRepo.FindOneAndUpdateAsync(t => t.MallID == item.MallID && t.UID == item.UID && t.Status == Mall.Enum.Status.Normal && t.IsBindUser == true, MallCardRepo.Update.Set("TotalConsume", amountTotal));
        //        }
        //    }
        //}

        /// <summary>
        /// 更新用户累计消费金额
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public static async Task UPdateMallCardUserTotalConsume(long mallID)
        {
            var bhList = await consBonusHistoryRepo.GetListAsync(t => t.Amount > 0, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
            var bhGroupList = bhList.GroupBy(t => new { t.MallID, t.UserID }).Select(x => new { x.Key.MallID, x.Key.UserID, AmountTotal = x.Sum(t => t.Amount) }).ToList();
            if (mallID > 0)
            {
                bhGroupList = bhGroupList.Where(t => t.MallID == mallID).ToList();
            }

            if (bhGroupList != null && bhGroupList.Count > 0)
            {
                foreach (var item in bhGroupList)
                {
                    await mallCardRepo.FindOneAndUpdateAsync(t => t.MallID == item.MallID && t.UID == item.UserID && t.Status == Mall.Enum.Status.Normal && t.IsBindUser == true, MallCardRepo.Update.Set("TotalConsume", item.AmountTotal));
                }
            }
        }

        /// <summary>
        /// 根据MallID更新用户积分月度统计(MallID=null更新所有商场)
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public static async Task UpdateUserBonusStaticByMonthByMallID(long mallID)
        {
            List<BonusHistoryUser> bhList = new List<BonusHistoryUser>();
            if (mallID > 0)
            {
                bhList = await bonusHistoryUserRepo.GetListAsync(t => t.MallID == mallID && t.RealBonus > 0, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
                await userBonusStaticByMonthRepo.DeleteManyAsync(t => t.MallID == mallID);
            }
            else
            {
                bhList = await bonusHistoryUserRepo.GetListAsync(t => t.RealBonus > 0, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
                await userBonusStaticByMonthRepo.DeleteManyAsync(t => t.MallID > 0);
            }

            if (bhList != null && bhList.Count > 0)
            {
                DateTime currentTime = DateTime.Now;
                //当月月初（1号）
                DateTime currentMonth = currentTime.Date.AddDays(1 - currentTime.Day);
                //去重后的会员积分变更历史集合
                var bhGroupList = bhList.GroupBy(t => new { t.MallID, t.UserID }).Select(t => new { t.Key.MallID, t.Key.UserID, StartTime = t.Min(x => x.CreateTime) }).ToList();
                if (bhGroupList != null && bhGroupList.Count > 0)
                {
                    foreach (var item in bhGroupList)
                    {
                        //月度开始结束时间
                        DateTime startTime = item.StartTime.Date.AddDays(1 - item.StartTime.Day);
                        DateTime endTime = startTime.AddMonths(1).AddMilliseconds(-1);
                        do
                        {
                            if (startTime < currentMonth)
                            {
                                //获取会员积分变更历史
                                var list = await bonusHistoryUserRepo.GetListAsync(t => t.UserID == item.UserID && t.MallID == item.MallID && t.CreateTime >= startTime && t.CreateTime <= endTime && t.RealBonus > 0, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred, includeFieldExp: t => new { t.RealBonus });
                                double bonusTotal = (list != null && list.Count > 0 ? list.Sum(t => t.RealBonus) : 0);

                                //获取会员积分月度统计
                                var userBonusStatic = await userBonusStaticByMonthRepo.GetAsync(t => t.MallID == item.MallID && t.UserID == item.UserID && t.StaticMonth >= startTime && t.StaticMonth < endTime);
                                if (userBonusStatic == null)
                                {
                                    if (bonusTotal > 0)
                                    {
                                        UserBonusStaticByMonth ubEntity = new UserBonusStaticByMonth()
                                        {
                                            MallID = item.MallID,
                                            UserID = item.UserID,
                                            StaticMonth = startTime,
                                            TotalBonus = bonusTotal
                                        };
                                        //创建用户月度积分记录
                                        await userBonusStaticByMonthRepo.InsertAsync(ubEntity);
                                    }
                                }
                                else
                                {
                                    //修改用户月度积分记录
                                    await userBonusStaticByMonthRepo.FindOneAndUpdateAsync(t => t.ID == userBonusStatic.ID, UserBonusStaticByMonthRepo.Update.Set(t => t.TotalBonus, bonusTotal));
                                }

                                startTime = startTime.AddMonths(1);
                                endTime = endTime.AddMonths(1);
                            }

                        } while (startTime < currentMonth);
                    }
                }
            }
        }

        /// <summary>
        /// 根据MallID更新用户消费月度统计(MallID=null更新所有商场)
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public static async Task UpdateUserConsumeStaticByMonthByMallID(long mallID)
        {
            List<ConsBonusHistory> bhList = new List<ConsBonusHistory>();
            if (mallID > 0)
            {
                bhList = await consBonusHistoryRepo.GetListAsync(t => t.MallID == mallID && t.RealAmount > 0, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
                await userConsumeStaticByMonthRepo.DeleteManyAsync(t => t.MallID == mallID);
            }
            else
            {
                bhList = await consBonusHistoryRepo.GetListAsync(t => t.RealAmount > 0, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
                await userConsumeStaticByMonthRepo.DeleteManyAsync(t => t.MallID > 0);
            }

            if (bhList != null && bhList.Count > 0)
            {
                DateTime currentTime = DateTime.Now;
                //当前月（1号）
                DateTime currentMonth = currentTime.Date.AddDays(1 - currentTime.Day);
                //去重后的消费积分历史集合
                var bhGroupList = bhList.GroupBy(t => new { t.MallID, t.UserID }).Select(t => new { t.Key.MallID, t.Key.UserID, StartTime = t.Min(x => x.CreateTime) }).ToList();
                if (bhGroupList != null && bhGroupList.Count > 0)
                {
                    foreach (var item in bhGroupList)
                    {
                        DateTime startTime = item.StartTime.Date.AddDays(1 - item.StartTime.Day);
                        DateTime endTime = startTime.AddMonths(1).AddMilliseconds(-1);
                        do
                        {
                            if (startTime < currentMonth)
                            {
                                //获取会员消费积分历史
                                var list = await consBonusHistoryRepo.GetListAsync(t => t.UserID == item.UserID && t.MallID == item.MallID && t.CreateTime >= startTime && t.CreateTime <= endTime && t.RealAmount > 0, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred, includeFieldExp: t => new { t.RealAmount });
                                double amountTotal = (list != null && list.Count > 0 ? list.Sum(t => t.RealAmount) : 0);

                                //计算本月有过积分或消费的用户
                                var userConsumeStatic = await userConsumeStaticByMonthRepo.GetAsync(t => t.MallID == item.MallID && t.UserID == item.UserID && t.StaticMonth >= startTime && t.StaticMonth < endTime);
                                if (userConsumeStatic == null)
                                {
                                    if (amountTotal > 0)
                                    {
                                        UserConsumeStaticByMonth ucEntity = new UserConsumeStaticByMonth()
                                        {
                                            MallID = item.MallID,
                                            UserID = item.UserID,
                                            StaticMonth = startTime,
                                            TotalBonus = amountTotal
                                        };
                                        //创建用户月度消费记录
                                        await userConsumeStaticByMonthRepo.InsertAsync(ucEntity);
                                    }
                                }
                                else
                                {
                                    //修改用户月度消费记录
                                    await userConsumeStaticByMonthRepo.FindOneAndUpdateAsync(t => t.ID == userConsumeStatic.ID, UserConsumeStaticByMonthRepo.Update.Set(t => t.TotalBonus, amountTotal));
                                }

                                startTime = startTime.AddMonths(1);
                                endTime = endTime.AddMonths(1);
                            }

                        } while (startTime < currentMonth);
                    }
                }
            }
        }

        public static async Task<long> GetUserTest()
        {
            var ss = await userRepo.GetListAsync(t => t.MallID == 10023, sortExp: t => t.ID, sortType: SortType.Descending, limit: 1000);

            var lastid = ss[ss.Count - 1].ID;

            var ss2 = await userRepo.GetListAsync(t => t.MallID == 10023 && t.ID < lastid, sortExp: t => t.ID, sortType: SortType.Descending, limit: 1000);
            return ss2.Count;
        }

        public static async Task CheckinCheck()
        {
            await checkinCheckRepo.DeleteManyAsync(t => t.ID > 0);
            List<CheckinCheck> checkinchecklist = new List<Entity.CheckIn.CheckinCheck>();
            List<long> mallids = new List<long>() { 10028, 10027, 10023 };
            var checkinlist = await checkinRepo.GetListAsync(t => mallids.Contains(t.MallID));
            if (checkinlist != null && checkinlist.Count > 0)
            {
                var useridlist = checkinlist.Select(t => t.UID).Distinct().ToList();
                foreach (var uid in useridlist)
                {
                    var user = await userRepo.GetAsync(t => t.ID == uid);
                    //var mallcardlist = await mallCardRepo.GetListAsync(t => t.UID == uid && t.IsBindUser == true,includeFieldExp:t=>new { t.MallID,t.UID,t.bo });
                    var usercklist = await checkinRepo.GetListAsync(t => t.UID == uid);
                    var userckrewardlist = await checkinRewardRepo.GetListAsync(t => t.UID == uid);
                    var sums = usercklist.GroupBy(t => new { t.MillisecondsTime, t.UID, t.MallID }).Select(g => new { k = g.Key, c = g.Count() }).Where(t => t.c > 1).ToList();
                    foreach (var s in sums)
                    {
                        var clist = usercklist.Where(t => t.MallID == s.k.MallID && t.UID == s.k.UID && t.MillisecondsTime == s.k.MillisecondsTime).ToList();
                        if (clist != null && clist.Count > 0)
                        {
                            var clrlist = userckrewardlist.Where(t => clist.Select(m => m.ID).ToList().Contains(t.CheckInID)).ToList();
                            double? gb = 0;
                            if (clrlist != null && clrlist.Count > 0)
                            {
                                gb = clrlist.Sum(t => t.Points);
                            }
                            checkinchecklist.Add(new Entity.CheckIn.CheckinCheck()
                            {
                                MallID = s.k.MallID,
                                UID = s.k.UID,
                                Time = s.k.MillisecondsTime.ToString(),
                                Count = s.c,
                                Mobile = user == null ? "" : user.Mobile,
                                GetBonus = gb.HasValue ? gb.Value : 0,
                                MoreBonus = (gb.HasValue ? gb.Value : 0) / s.c
                            });
                        }
                    }
                }
            }
            await checkinCheckRepo.InsertBatchAsync(checkinchecklist);
        }

        public static async Task ChekkinCheck2()
        {
            await checkinCheck3Repo.DeleteManyAsync(t => t.ID > 0);

            //List<long> mallids = new List<long>() { 10028, 10027, 10023 };
            //var checkinlist = await checkinRepo.GetListAsync(t => mallids.Contains(t.MallID));
            //var useridlist = checkinlist.Select(t => t.UID).Distinct().ToList();
            //Console.WriteLine("玩签到人数:" + useridlist.Count);

            List<CheckinCheck3> checkincheck3list = new List<Entity.CheckIn.CheckinCheck3>();
            var list = await checkinCheckRepo.GetListAsync(t => t.GetBonus > 0);
            var sums = list.GroupBy(t => new { t.UID, t.Mobile, t.MallID }).Select(t => new { k = t.Key, c = t.Count(), TotalBonus = t.Sum(s => s.MoreBonus), Bonus = t.Sum(s => s.GetBonus) }).ToList();
            Console.WriteLine("超签人数:" + sums.Count);

            foreach (var s in sums)
            {
                checkincheck3list.Add(new Entity.CheckIn.CheckinCheck3()
                {
                    MallID = s.k.MallID,
                    UID = s.k.UID,
                    //Time = s.k.MillisecondsTime.ToString(),
                    Count = s.c,
                    Mobile = s.k.Mobile,
                    Bonus = s.Bonus,
                    TotalBonus = s.TotalBonus
                });
            }
            await checkinCheck3Repo.InsertBatchAsync(checkincheck3list);
        }

        /// <summary>
        /// 消费积分历史记录&用户积分历史记录刷数据（RealAmount&RealBonus）
        /// </summary>
        /// <returns></returns>
        public static async Task RefreshConsBonusAndUserBonusData()
        {
            long count = await consBonusHistoryRepo.GetCountByRefreshData();
            int pagesize = 10000;
            if (count > 0)
            {
                int pagecount = Convert.ToInt32(Math.Ceiling(Convert.ToDouble(count) / pagesize));
                var list = await consBonusHistoryRepo.GetListByRefreshData(pageSize: pagesize);
                if (list != null && list.Count > 0)
                {
                    foreach (var item in list)
                    {
                        await consBonusHistoryRepo.FindOneAndUpdateAsync(t => t.ID == item.ID, ConsBonusHistoryRepo.Update.Set(x => x.RealBonus, item.Bonus).Set(x => x.RealAmount, item.Amount));
                    }

                    var tempid = list[list.Count - 1].ID;
                    for (int i = 1; i < pagecount; i++)
                    {
                        var _list = await consBonusHistoryRepo.GetListByRefreshData(pageSize: pagesize, id: tempid);
                        if (_list != null && _list.Count > 0)
                        {
                            tempid = _list[_list.Count - 1].ID;
                            foreach (var item in _list)
                            {
                                await consBonusHistoryRepo.FindOneAndUpdateAsync(t => t.ID == item.ID, ConsBonusHistoryRepo.Update.Set(x => x.RealBonus, item.Bonus).Set(x => x.RealAmount, item.Amount));
                            }
                        }
                    }
                }
            }

            long bonusCount = await bonusHistoryUserRepo.GetCountByRefreshData();
            if (bonusCount > 0)
            {
                int pagecount = Convert.ToInt32(Math.Ceiling(Convert.ToDouble(bonusCount) / pagesize));
                var list = await bonusHistoryUserRepo.GetListByRefreshData(pageSize: pagesize);
                if (list != null && list.Count > 0)
                {
                    foreach (var item in list)
                    {
                        await bonusHistoryUserRepo.FindOneAndUpdateAsync(t => t.ID == item.ID, BonusHistoryUserRepo.Update.Set(x => x.RealBonus, item.Bonus));
                    }

                    var tempid = list[list.Count - 1].ID;
                    for (int i = 1; i < pagecount; i++)
                    {
                        var _list = await bonusHistoryUserRepo.GetListByRefreshData(pageSize: pagesize, id: tempid);
                        if (_list != null && _list.Count > 0)
                        {
                            tempid = _list[_list.Count - 1].ID;
                            foreach (var item in _list)
                            {
                                await bonusHistoryUserRepo.FindOneAndUpdateAsync(t => t.ID == item.ID, BonusHistoryUserRepo.Update.Set(x => x.RealBonus, item.Bonus));
                            }
                        }
                    }
                }
            }
        }
        public static async Task SwapCheckInRecord(long mallID)
        {
            return;
            var limit = 10000;
            long id = 0;
            int count = 0;
            List<Checkin> checkinlist = new List<Checkin>();
            List<CheckInRecord> checkinrecordlist = new List<CheckInRecord>();
            do
            {
                checkinrecordlist.Clear();
                checkinlist.Clear();
                if (mallID != 0)
                {
                    checkinlist = await checkinRepo.GetListAsync(t => t.MallID == mallID && t.ID > id, limit: limit, sortExp: x => x.ID, sortType: SortType.Ascending);
                }
                else
                {
                    checkinlist = await checkinRepo.GetListAsync(t => t.ID > id, limit: limit, sortExp: x => x.ID, sortType: SortType.Ascending);
                }
                count = checkinlist.Count();
                if (count == 0)
                {
                    break;
                }
                id = (checkinlist.OrderByDescending(t => t.ID).FirstOrDefault()).ID;

                foreach (var checkin in checkinlist)
                {
                    var user = await userRepo.GetAsync(t => t.ID == checkin.UID);
                    var mallcard = await mallCardRepo.GetAsync(t => t.MallID == checkin.MallID && t.UID == checkin.UID && t.Status == Mall.Enum.Status.Normal && t.IsBindUser == true);

                    var checkInRecord = new CheckInRecord()
                    {
                        CardNo = mallcard != null ? mallcard.CardNo : "",
                        CheckInID = checkin.ID,
                        CheckinTime = checkin.CheckinTime,
                        MallID = checkin.MallID,
                        Mobile = mallcard != null ? mallcard.Mobile : "",
                        UID = checkin.UID,
                        NickName = user != null ? user.NickName : "",
                        ContinuousDayCount = 0,
                    };
                    var checkinreward = await checkinRewardRepo.GetAsync(t => t.CheckInID == checkin.ID);
                    if (checkinreward != null)
                    {
                        checkInRecord.RewardType = checkinreward.RewardType;
                        if (checkinreward.RewardType == Mall.Enum.RewardType.Bonus)
                        {
                            checkInRecord.Points = checkinreward.Points;
                        }
                        else if (checkinreward.RewardType == Mall.Enum.RewardType.CardVoucher)
                        {
                            var usercoupon = await userCouponRepo.GetAsync(t => t.RefID == checkinreward.ID.ToString());
                            checkInRecord.CardVoucherID = checkinreward.CardVoucherID;
                            checkInRecord.CouponCount = usercoupon != null ? "1" : "0";
                            checkInRecord.CouponRewardTitle = "券(" + usercoupon.CouponID + ")";
                            checkInRecord.GetStatus = usercoupon != null ? (usercoupon.CouponIsGet ? 1 : 2) : 3;
                        }
                        else if (checkinreward.RewardType == Mall.Enum.RewardType.Lottery)
                        {
                            checkInRecord.LotteryID = checkinreward.LotteryID;
                            checkInRecord.LotteryCount = checkinreward.LotteryCount;
                            checkInRecord.LotteryName = checkinreward.LotteryName;
                        }
                    }
                    checkinrecordlist.Add(checkInRecord);

                }
                if (checkinrecordlist.Count > 0)
                {
                    await checkinRecordRepo.InsertBatchAsync(checkinrecordlist);
                }
            }
            while (count > 0);

            Console.WriteLine("over");
        }

        public static async Task SwapCheckinRecord2()
        {
            DateTime dt = new DateTime(2017, 4, 11);
            DateTime dte = new DateTime(2017, 4, 12);
            var cir = await checkinRecordRepo.GetListAsync(t => t.CheckinTime > dt && t.CheckinTime < dte);
            if (cir != null && cir.Count > 0)
            {
                var list = cir.GroupBy(t => new { t.CheckInID }).Select(x => new { x.Key.CheckInID, Count = x.Count() }).ToList().Where(t => t.Count > 1).ToList();
                if (list != null && list.Count > 0)
                {
                    foreach (var c in list)
                    {
                        var cirlist = await checkinRecordRepo.GetListAsync(t => t.CheckInID == c.CheckInID);
                        if (cirlist != null && cirlist.Count > 0)
                        {
                            foreach (var a in cirlist)
                            {
                                if (a.ContinuousDayCount == 0)
                                {
                                    await checkinRecordRepo.DeleteOneAsync(t => t.ID == a.ID);
                                }
                            }
                        }
                    }
                }
            }
        }

        /// <summary>
        /// 根据现有商场批量添加退货退积分规则数据
        /// </summary>
        /// <returns></returns>
        public static async Task RefreshInsertReturnBonusRuleData()
        {
            var mallList = await mallRepo.GetListAsync(t => t.ID > 0 && t.Status == Mall.Enum.Status.Normal);
            if (mallList != null && mallList.Count > 0)
            {
                List<ReturnBonusRule> rblist = new List<ReturnBonusRule>();
                foreach (var item in mallList)
                {
                    var returnBonusRule = await returnBonusRuleRepo.GetAsync(t => t.MallID == item.ID && t.Status == Mall.Enum.Status.Normal);
                    if (returnBonusRule != null)
                        continue;

                    ReturnBonusRule entity = new ReturnBonusRule()
                    {
                        MallID = item.ID,
                    };

                    rblist.Add(entity);
                }

                if (rblist != null & rblist.Count > 0)
                {
                    await returnBonusRuleRepo.InsertBatchAsync(rblist);
                }
            }
        }
        public static async Task SwapGender()
        {
            await userInfoRepo.UpdateManyAsync(t => t.Gender == Mc.Mall.Enum.GenderType.Unknown, UserInfoRepo.Update.Set("Gender", Mc.Mall.Enum.GenderType.Female));
        }

        public static async Task RefreshInsertBonusHistoryUserData()
        {
            List<ConsumeJoinBonusTest> cjbList = new List<ConsumeJoinBonusTest>();
            int pagesize = 10000;
            long consCount = await consBonusHistoryRepo.GetCountByRefreshData();
            if (consCount > 0)
            {
                int pagecount = Convert.ToInt32(Math.Ceiling(Convert.ToDouble(consCount) / pagesize));
                var list = await consBonusHistoryRepo.GetListByRefreshData(pageSize: pagesize);
                if (list != null && list.Count > 0)
                {
                    foreach (var item in list)
                    {
                        if (!string.IsNullOrEmpty(item.TradeID) || !string.IsNullOrEmpty(item.TradeSerialNo))
                        {
                            DateTime startTime = item.CreateTime.Date;
                            DateTime endTime = startTime.AddDays(1).AddMilliseconds(-1);
                            try
                            {
                                var bonus = await bonusHistoryUserRepo.FindOneAndUpdateAsync(t => t.BonusAction == BonusAction.Cost && t.MallID == item.MallID && t.UserID == item.UserID && (t.RefID == item.TradeID || t.RefID == item.TradeSerialNo) && t.Bonus == item.Bonus && t.CreateTime >= startTime && t.CreateTime <= endTime, BonusHistoryUserRepo.Update.Set(t => t.CalculateTime, item.TradeTime.Value));
                                if (bonus == null)
                                {
                                    ConsumeJoinBonusTest entity = new ConsumeJoinBonusTest()
                                    {
                                        ConsumeBonusID = item.ID,
                                        ConsumeDateTime = item.CreateTime
                                    };

                                    cjbList.Add(entity);
                                }
                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine("关联异常消费ID:{0},异常信息:{1}", item.ID, ex.Message);
                            }
                        }
                        else
                        {
                            ConsumeJoinBonusTest entity = new ConsumeJoinBonusTest()
                            {
                                ConsumeBonusID = item.ID,
                                ConsumeDateTime = item.CreateTime
                            };

                            cjbList.Add(entity);
                        }

                    }
                    var tempid = list[list.Count - 1].ID;
                    for (int i = 1; i < pagecount; i++)
                    {
                        var _list = await consBonusHistoryRepo.GetListByRefreshData(pageSize: pagesize, id: tempid);
                        if (_list != null && _list.Count > 0)
                        {
                            tempid = _list[_list.Count - 1].ID;
                            foreach (var item in _list)
                            {
                                if (!string.IsNullOrEmpty(item.TradeID) || !string.IsNullOrEmpty(item.TradeSerialNo))
                                {
                                    DateTime startTime = item.CreateTime.Date;
                                    DateTime endTime = startTime.AddDays(1).AddMilliseconds(-1);
                                    try
                                    {
                                        var bonus = await bonusHistoryUserRepo.FindOneAndUpdateAsync(t => t.BonusAction == BonusAction.Cost && t.MallID == item.MallID && t.UserID == item.UserID && (t.RefID == item.TradeID || t.RefID == item.TradeSerialNo) && t.Bonus == item.Bonus && t.CreateTime >= startTime && t.CreateTime <= endTime, BonusHistoryUserRepo.Update.Set(t => t.CalculateTime, item.TradeTime.Value));
                                        if (bonus == null)
                                        {
                                            ConsumeJoinBonusTest entity = new ConsumeJoinBonusTest()
                                            {
                                                ConsumeBonusID = item.ID,
                                                ConsumeDateTime = item.CreateTime
                                            };

                                            cjbList.Add(entity);
                                        }
                                    }
                                    catch (Exception ex)
                                    {
                                        Console.WriteLine("关联异常消费ID:{0},异常信息:{1}", item.ID, ex.Message);
                                    }
                                }
                                else
                                {
                                    ConsumeJoinBonusTest entity = new ConsumeJoinBonusTest()
                                    {
                                        ConsumeBonusID = item.ID,
                                        ConsumeDateTime = item.CreateTime
                                    };

                                    cjbList.Add(entity);
                                }
                            }
                        }
                    }
                }
            }

            if (cjbList != null && cjbList.Count > 0)
                await consumeJoinBonusTestRepo.InsertBatchAsync(cjbList);

            long bonusCount = await bonusHistoryUserRepo.CountAsync(t => t.BonusAction != BonusAction.Cost && t.CreateTime >= Convert.ToDateTime("2017-6-1 00:00:00"));
            if (bonusCount > 0)
            {
                int pagecount = Convert.ToInt32(Math.Ceiling(Convert.ToDouble(bonusCount) / pagesize));
                var list = await bonusHistoryUserRepo.GetListAsync(t => t.BonusAction != BonusAction.Cost && t.CreateTime >= Convert.ToDateTime("2017-6-1 00:00:00"), null, sortExp: t => t.ID, sortType: SortType.Descending, limit: pagesize);
                if (list != null && list.Count > 0)
                {
                    foreach (var item in list)
                    {
                        await bonusHistoryUserRepo.FindOneAndUpdateAsync(t => t.ID == item.ID, BonusHistoryUserRepo.Update.Set(t => t.CalculateTime, item.CreateTime));
                    }

                    var tempid = list[list.Count - 1].ID;
                    for (int i = 1; i < pagecount; i++)
                    {
                        var _list = await bonusHistoryUserRepo.GetListAsync(t => t.BonusAction != BonusAction.Cost && t.CreateTime >= Convert.ToDateTime("2017-6-1 00:00:00") && t.ID < tempid, null, sortExp: t => t.ID, sortType: SortType.Descending, limit: pagesize);
                        if (_list != null && _list.Count > 0)
                        {
                            tempid = _list[_list.Count - 1].ID;
                            foreach (var item in _list)
                            {
                                await bonusHistoryUserRepo.FindOneAndUpdateAsync(t => t.ID == item.ID, BonusHistoryUserRepo.Update.Set(t => t.CalculateTime, item.CreateTime));
                            }
                        }
                    }
                }
            }
            //int pagesize = 10000;
            //long bonusCount = await bonusHistoryUserRepo.GetCount();
            //if (bonusCount > 0)
            //{
            //    int pagecount = Convert.ToInt32(Math.Ceiling(Convert.ToDouble(bonusCount) / pagesize));
            //    var list = await bonusHistoryUserRepo.GetListExport(pageSize: pagesize);
            //    if (list != null && list.Count > 0)
            //    {
            //        foreach (var item in list)
            //        {
            //            await bonusHistoryUserRepo.FindOneAndUpdateAsync(t => t.ID == item.ID, BonusHistoryUserRepo.Update.Set(x => x.CalculateTime, item.CreateTime));
            //        }

            //        var tempid = list[list.Count - 1].ID;
            //        for (int i = 1; i < pagecount; i++)
            //        {
            //            var _list = await bonusHistoryUserRepo.GetListExport(pageSize: pagesize, id: tempid);
            //            if (_list != null && _list.Count > 0)
            //            {
            //                tempid = _list[_list.Count - 1].ID;
            //                foreach (var item in _list)
            //                {
            //                    await bonusHistoryUserRepo.FindOneAndUpdateAsync(t => t.ID == item.ID, BonusHistoryUserRepo.Update.Set(x => x.CalculateTime, item.CreateTime));
            //                }
            //            }
            //        }
            //    }
            //}
        }
        public static async Task SwapRepeatUser()
        {
            Console.WriteLine("Start");
            DateTime dt = DateTime.Parse("2017-05-27 05:00:00");
            var mallcardlist = await mallCardRepo.GetListAsync(t => t.CreateTime > dt && t.Status == Mall.Enum.Status.Normal);
            if (mallcardlist != null)
            {
                var list = mallcardlist.GroupBy(t => new { t.MallID, t.Mobile }).Select(g => new { k = g.Key, c = g.Count() }).Where(t => t.c > 1).ToList();
                Console.WriteLine(list.Count());

                if (list.Count > 0)
                {
                    LinkedList<SwapLog> ll = new LinkedList<SwapLog>();
                    foreach (var sl in list)
                    {
                        ll.AddLast(new SwapLog() { ToMallID = 11111111, MallID = sl.k.MallID, Message = sl.k.Mobile });
                        if (ll.Count > 10000)
                        {
                            await swapLogRepo.InsertBatchAsync(ll);
                            ll.Clear();
                        }
                    }
                    if (ll.Count > 0)
                    {
                        await swapLogRepo.InsertBatchAsync(ll);
                        ll.Clear();
                    }
                }

            };
            Console.WriteLine("Over");
        }
        public static async Task Swap10255CardNO()
        {
            var mallcardlist = await mallCardRepo.GetListAsync(t => t.MallID == 10255 && t.IsBindUser == true && t.Status == Mall.Enum.Status.Normal);
            if (mallcardlist != null && mallcardlist.Count > 0)
            {
                foreach (var c in mallcardlist)
                {
                    if (c.CardNo.StartsWith("2017") && c.CardNo.Length == 12)
                    {
                        c.CardNo = "201700" + c.CardNo.Substring(4);
                        await mallCardRepo.UpdateOneAsync(t => t.ID == c.ID, MallCardRepo.Update.Set("CardNo", c.CardNo));
                    }
                }
            }
            Console.WriteLine("Over");
        }
        public static async Task Swap10190MallCard()
        {
            var mallcardlist = await mallCardRepo.GetListAsync(t => t.MallID == 10190 && t.IsBindUser == true && t.Status == Mall.Enum.Status.Normal);
            if (mallcardlist != null && mallcardlist.Count > 0)
            {
                foreach (var c in mallcardlist)
                {
                    c.CreateTime = c.ApplyTime;
                    await mallCardRepo.UpdateOneAsync(t => t.ID == c.ID, MallCardRepo.Update.Set("CreateTime", c.CreateTime));
                }
            }
        }

        public static async Task MallCardTest()
        {
            var mallcard = new MallCard();
            mallcard.ID = 250;
            mallcard.MallID = 10002;
            mallcard.CardNo = "111";
            await mallCardRepo.InsertAsync(mallcard);
            Console.WriteLine(mallcard.ID);
        }
        /// <summary>
        /// 刷消费数据
        /// </summary>
        /// <returns></returns>
        public static async Task SwapConsume()
        {
            long id = 0;
            List<Entity.Consumes.Consume> consumelist = new List<Entity.Consumes.Consume>();
            do
            {
                var list = await consBonusHistoryRepo.GetListAsync(filterExp: t => t.ID > id, sortExp: t => t.ID, limit: 10000);
                if (list != null)
                {
                    id = list.OrderBy(t => t.ID).LastOrDefault().ID;
                    foreach (var cons in list)
                    {
                        var consume = new Entity.Consumes.Consume()
                        {
                            Amount = cons.Amount,
                            ConsBonusOrigin = cons.ConsBonusOrigin,
                            DeviceID = cons.DeviceID,
                            TradeID = cons.TradeID,
                            IsComplate = true,
                            MallID = cons.MallID,
                            ShopID = cons.ShopID.HasValue ? cons.ShopID.Value : 0,
                            ShopCode = cons.ShopCode,
                            TradeSerialNo = cons.TradeSerialNo,
                            TradeNO = cons.TradeNo,
                            TradeTime = cons.TradeTime,
                            UserID = cons.UserID,
                            Desc = cons.Desc,
                        };
                        switch (cons.ConsBonusOrigin)
                        {
                            case ConsBonusOrigin.AliPay:
                                consume.Channel = 5;
                                break;
                            case ConsBonusOrigin.BigPos:
                                consume.Channel = 4;
                                break;
                            case ConsBonusOrigin.CRM:
                                consume.Channel = 6;
                                break;
                            case ConsBonusOrigin.CRMRecord:
                                consume.Channel = 4;
                                break;
                            case ConsBonusOrigin.PaPay:
                                consume.Channel = 1;
                                break;
                            case ConsBonusOrigin.PhotoBonus:
                                consume.Channel = 4;
                                break;
                            case ConsBonusOrigin.Pos:
                                consume.Channel = 2;
                                break;
                            case ConsBonusOrigin.PosBox:
                                consume.Channel = 3;
                                break;
                        }
                        consumelist.Add(consume);
                    }
                    await consumeRepo.InsertBatchAsync(consumelist);
                    consumelist.Clear();
                }
                else
                {
                    break;
                }
            }
            while (true);
        }

        public static async Task RefreshMallConfigBonusData()
        {
            List<PosTicketBonusData> list = new List<PosTicketBonusData>()
            {
                new PosTicketBonusData()
                {
                    Name="消费金额",
                    ShowName="消费金额",
                    IsRequired=true,
                    IsShow=true
                },
                new PosTicketBonusData()
                {
                    Name="消费时间",
                    ShowName="消费时间",
                    IsRequired=true,
                    IsShow=true
                },
                new PosTicketBonusData()
                {
                    Name="消费商户",
                    ShowName="消费商户",
                    IsRequired=true,
                    IsShow=true
                },
                new PosTicketBonusData()
                {
                    Name="POS机号",
                    ShowName="POS机号",
                    IsRequired=false,
                    IsShow=true
                },
                new PosTicketBonusData()
                {
                    Name="交易单号",
                    ShowName="交易单号",
                    IsRequired=false,
                    IsShow=true
                }

            };

            await mallConfigRepo.UpdateManyAsync(t => t.ID > 0, MallConfigRepo.Update.Set(t => t.PosTicketBonusDataList, list).Set(t => t.PosTicketBonusBottomDesc, "您填写的资料越全,审批速度越快哟").Set(t => t.PhotoNumber, 2));
        }

        public static async Task RefreshPosTicketBonusPhoto()
        {
            long id = 0;
            do
            {
                var bonusList = await posTicketBonusRepo.GetListAsync(filterExp: t => t.ID > id, sortExp: t => t.ID, sortType: SortType.Ascending, limit: 10000);
                if (bonusList == null || bonusList.Count == 0)
                    break;
                id = bonusList.OrderBy(t => t.ID).LastOrDefault().ID;
                foreach (var item in bonusList)
                {
                    List<string> list = new List<string>();
                    list.Add(item.PosTicketPhoto);
                    await posTicketBonusRepo.FindOneAndUpdateAsync(t => t.ID == item.ID, PosTicketBonusRepo.Update.Set(t => t.PosTicketPhotoList, list));
                }
            } while (true);

        }

        public static async Task SwapHaixinRefID(long mallid)
        {
            var mallcardlist = await mallCardRepo.GetListAsync(t => t.MallID == mallid && t.IsBindUser == true && t.Status == Mall.Enum.Status.Normal);
            if (mallcardlist != null && mallcardlist.Count > 0)
            {
                foreach (var c in mallcardlist)
                {
                    await mallCardRepo.UpdateOneAsync(t => t.ID == c.ID, MallCardRepo.Update.Set("RefID", c.CardNo));
                }
            }
            Console.WriteLine("Over");
        }

        public static async Task LoginOut12777()
        {
            //await userSNSInfoRepo.DeleteManyAsync(t => t.MallID == 12777);
            var userliset = await userRepo.GetListAsync(t => t.MallID == 12777, includeFieldExp: t => new { t.ID, t.Token });
            foreach (var u in userliset)
            {
                try
                {
                    await UserAuthService.LoginOut(u.Token);
                }
                catch (Exception ex) { }
            }
        }

        public static async Task LoginOutBugMall20250224()
        {
            var mallIds = new List<long>() { 13026, 11526, 12623 };
            //await userSNSInfoRepo.DeleteManyAsync(t => t.MallID == 12777);
            var startTime = new DateTime(2025, 1, 9);
            foreach (var mallId in mallIds)
            {
                var userliset = await userRepo.GetListAsync(t => t.MallID == mallId && t.CreateTime > startTime, includeFieldExp: t => new { t.ID, t.Token });
                foreach (var u in userliset)
                {
                    try
                    {
                        await UserAuthService.LoginOut(u.Token);
                    }
                    catch (Exception ex)
                    {
                    }
                }
            }

            mallIds = new List<long>() { 12885, 10540,11041,11275,12947,12949,12951,12953 };
            startTime = new DateTime(2025, 2, 7);
            foreach (var mallId in mallIds)
            {
                var userliset = await userRepo.GetListAsync(t => t.MallID == mallId && t.CreateTime > startTime, includeFieldExp: t => new { t.ID, t.Token });
                foreach (var u in userliset)
                {
                    try
                    {
                        await UserAuthService.LoginOut(u.Token);
                    }
                    catch (Exception ex)
                    {
                    }
                }
            }
        }
        
        public static async Task FillUserIdBugMall20250305()
        {
            var endTime = new DateTime(2025, 2, 25);
            
            var mallIds = new List<long>() { 13026, 11526, 12623 };
            //await userSNSInfoRepo.DeleteManyAsync(t => t.MallID == 12777);
            var startTime = new DateTime(2025, 1, 9);
            foreach (var mallId in mallIds)
            {
                var userliset = await userRepo.GetListAsync(t => t.MallID == mallId && t.CreateTime > startTime && t.CreateTime < endTime, includeFieldExp: t => new { t.ID, t.Mobile, t.Status });
                foreach (var u in userliset)
                {
                    await UpdateWxMemberUserSNSInfoAndRemoveMallCardSNSAsync(mallId, u);
                }
            }

            mallIds = new List<long>() { 12885, 10540,11041,11275,12947,12949,12951,12953 };
            startTime = new DateTime(2025, 2, 7);
            foreach (var mallId in mallIds)
            {
                var userliset = await userRepo.GetListAsync(t => t.MallID == mallId && t.CreateTime > startTime && t.CreateTime < endTime, includeFieldExp: t => new { t.ID, t.Mobile, t.Status });
                foreach (var u in userliset)
                {
                    await UpdateWxMemberUserSNSInfoAndRemoveMallCardSNSAsync(mallId, u);
                }
            }
        }

        private static async Task UpdateWxMemberUserSNSInfoAndRemoveMallCardSNSAsync(long mallId, User u)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(u.Mobile) || u.Status != Status.Normal)
                {
                    return;
                }

                if (await wxMemberUserSNSInfoRepo.ExistsAsync(x => x.Mobile == u.Mobile && x.UserID == 0 && x.MallID == mallId && x.Status == Mall.Enum.Status.Normal))
                {
                    await wxMemberUserSNSInfoRepo.UpdateOneAsync(x => x.Mobile == u.Mobile && x.UserID == 0 && x.MallID == mallId && x.Status == Mall.Enum.Status.Normal, x => x.Set(f => f.UserID, u.ID));
                    
                    await mallCardSNSRepo.UpdateOneAsync(t => t.UserID == u.ID && t.MallID == mallId && t.Status == Mall.Enum.Status.Normal && t.SNSType == Mall.Enum.SNSType.WeiXin,
                        MallCardSNSRepo.Update.Set(t => t.Status, Mall.Enum.Status.Deleted).Set(t => t.UpdateTime, DateTime.Now));
                }
            }
            catch (Exception ex)
            {
            }
        }

        public static async Task FixUserIdBugMeiTuan20250410()
        {
            var mallIds = new List<long>() { 11960, 12893 };
            // 查询MallCardDistributeRecord
            var records = await mallCardDistributeRecordRepo.GetListAsync(x => mallIds.Contains(x.MallID));
            if (records != null && records.Count > 0)
            {
                foreach (var record in records)
                {
                    var user = await userRepo.GetAsync(x => x.ID == record.UserID);
                    if (user == null || user.Status == Mall.Enum.Status.Deleted || string.IsNullOrWhiteSpace(user.Mobile))
                    {
                        continue;
                    }

                    var users = await userRepo.GetListAsync(t => t.ProjectType == user.ProjectType && t.Mobile == user.Mobile);
                    if (users == null || users.Count < 2)
                    {
                        continue;
                    }

                    var otherUser = users.FirstOrDefault(x => x.ID != user.ID);
                    if (otherUser == null || otherUser.ID >= user.ID)
                    {
                        continue;
                    }

                    // 变更UserSNSInfo
                    await userSNSInfoRepo.UpdateOneAsync(x => x.UserID == user.ID && (x.SNSEnum == SNSType.MeiTuanByMT || x.SNSEnum == SNSType.MeiTuanByDP), x => x.Set(f => f.UserID, otherUser.ID).Set(f => f.UpdateTime, DateTime.Now));
                    // 变更MallCardDistributeRecord
                    await mallCardDistributeRecordRepo.UpdateOneAsync(x => x.UserID == user.ID && x.MallID == user.MallID, x => x.Set(f => f.UserID, otherUser.ID).Set(f => f.UserID_Bac, user.ID).Set(f => f.UpdateTime, DateTime.Now));
                    // 删除User
                    await UserAuthService.LoginOut(user.Token);
                    await userRepo.UpdateOneAsync(x => x.ID == user.ID, x => x.Set(f => f.Status, Mall.Enum.Status.Deleted).Set(f => f.Updator, "sj_merge_meituan").Set(f => f.LogicID, user.ID).Set(f => f.UpdateTime, DateTime.Now));
                }
            }
        }

        //private static user10214Repo _user10214Repo
        //{
        //    get
        //    {
        //        return RepositoryContainer.Resolve<user10214Repo>();
        //    }

        //}
        //public static async Task Re10214()
        //{
        //    List<UserSNSInfo> usersnsinfoList = new List<UserSNSInfo>();
        //    var user10214list = await _user10214Repo.GetListAsync(t => t.MallID == 10214);

        //    foreach (var u in user10214list)
        //    {
        //        usersnsinfoList.Add(new Entity.UserSNSInfo()
        //        {
        //            OauthID = u.OauthID,
        //            MallID = u.MallID,
        //            UserID = u.UserID,
        //            UserID_Bac = u.UserID_Bac,
        //            APPID = u.APPID,
        //            ProjectType = u.ProjectType,
        //            SNSEnum = Mall.Enum.SNSType.WeiXin,
        //            AccessToken = u.AccessToken,
        //            Code = u.Code,
        //            CreateTime = u.CreateTime,
        //            MallName = u.MallName,
        //            RefreshToken = u.RefreshToken,
        //            Status = u.Status,
        //            UnionID = u.UnionID,
        //            UpdateTime = u.UpdateTime,
        //            Verified = u.Verified
        //        });
        //    }

        //    if (usersnsinfoList.Count > 0)
        //    {
        //        LinkedList<UserSNSInfo> ll = new LinkedList<UserSNSInfo>();
        //        foreach (var sl in usersnsinfoList)
        //        {
        //            ll.AddLast(sl);
        //            if (ll.Count > 10000)
        //            {
        //                await userSNSInfoRepo.InsertBatchAsync(ll);
        //                ll.Clear();
        //            }
        //        }
        //        if (ll.Count > 0)
        //        {
        //            await userSNSInfoRepo.InsertBatchAsync(ll);
        //            ll.Clear();
        //        }
        //    }
        //}

        public static async Task SwapPosTicketBonus(string mallidstr)
        {
            var mallidlist = mallidstr.Split(',');

            var ids = mallidlist.Select(t => long.Parse(t)).ToList();

            //if (mallidlist != null && mallidlist.Length > 0)
            //{
            //    foreach (var m in mallidlist)
            //    {
            //        long mallid = 0;
            //        if (long.TryParse(m, out mallid))
            //        {
            //            var list = await posTicketBonusRepo.GetListAsync(t => t.MallID == mallid && t.Status == Mall.Enum.PosTicketBonusStatus.WaitApprove);
            //            foreach (var l in list)
            //            {
            //                //consBonusHistoryRepo.GetAsync(t=>t.MallID==l.MallID && t.ShopID==l.ShopID && t.Amount==l.Amount && t.TradeSerialNo==l.)
            //            }
            //        }

            //    }
            //}
            var list = await posTicketBonusRepo.GetListAsync(t => t.Status == Mall.Enum.PosTicketBonusStatus.WaitApprove && ids.Contains(t.MallID), includeFieldExp: t => new { t.MallID, t.UID, t.ID });
            //var bhGroupList = bhList.GroupBy(t => new { t.MallID, t.UserID }).Select(x => new { x.Key.MallID, x.Key.UserID, AmountTotal = x.Sum(t => t.Amount) }).ToList();
            var glist = list.GroupBy(t => new { t.MallID, t.UID }).Select(x => new { x.Key.MallID, x.Key.UID, c = x.Count() }).ToList();

            var a = glist.Count(t => t.c > 1);
            var b = glist.Count(t => t.c == 1);

            Console.WriteLine("大于1个的" + a);
            Console.WriteLine("等于1个的" + b);

            var temp = glist.Where(t => t.c == 1).ToList();
            foreach (var t in temp)
            {
                var ptb = await posTicketBonusRepo.GetAsync(s => s.MallID == t.MallID && s.UID == t.UID && s.Status == Mall.Enum.PosTicketBonusStatus.WaitApprove);
                if (ptb != null)
                {
                    var conlist = await consBonusHistoryRepo.GetListAsync(s => s.MallID == s.MallID && s.UserID == t.UID && s.CreateTime >= ptb.CreateTime && s.BonusAction == BonusAction.Cost && s.ConsBonusOrigin == ConsBonusOrigin.PhotoBonus);


                }
            }
        }

        public static async Task SwapMallcard10295()
        {
            //await mallCardRepo.UpdateManyAsync(t => t.MallID == 10295, MallCardRepo.Update.Set("Status", Mall.Enum.Status.Deleted));
        }
        public static async Task SwapMallCard10507(long cardid)
        {
            //await mallCardRepo.UpdateManyAsync(t => t.MallID == 10507 && string.IsNullOrEmpty(t.Mobile), MallCardRepo.Update.Set("Status", Mall.Enum.Status.Deleted));
            //var mallcardlist = await mallCardRepo.GetListAsync(t => t.MallID == 10507 && t.Status == Mall.Enum.Status.Normal);
            //foreach (var m in mallcardlist)
            //{
            //    if (m.CardNo.Length > 8)
            //    {
            //        m.CardNo = m.CardNo.Substring(0, 1) + m.CardNo.Substring(2);
            //        await mallCardRepo.UpdateOneAsync(t => t.ID == m.ID, MallCardRepo.Update.Set("CardNo", m.CardNo));
            //    }
            //}
            await mallCardRepo.UpdateOneAsync(t => t.ID == cardid, MallCardRepo.Update.Set("Status", Mall.Enum.Status.Deleted));
        }
        /// <summary>
        /// 积分清零问题数据重算
        /// </summary>
        /// <returns></returns>
        public static async Task SwapClearBonus()
        {
            Console.WriteLine("刷新2017-6-1 至 2017-6-6问题数据");
            DateTime dst = new DateTime(2017, 6, 1);
            DateTime det = new DateTime(2017, 6, 6);
            var mslist = await mallCardSettingRepo.GetListAsync(t => t.IsThirdCRM == false, includeFieldExp: s => new { s.MallID });
            foreach (var ms in mslist)
            {
                var bhulist = await bonusHistoryUserRepo.GetListAsync(t => t.MallID == ms.MallID && t.CreateTime >= dst && t.CreateTime < det, includeFieldExp: s => new { s.ID, s.BonusTime, s.CalculateTime, s.CreateTime });
                Console.WriteLine(ms.MallID + ":" + bhulist.Count);

                foreach (var b in bhulist)
                {
                    if (b.BonusAction == BonusAction.Cost)
                    {
                        await bonusHistoryUserRepo.UpdateOneAsync(t => t.ID == b.ID, BonusHistoryUserRepo.Update.Set("CalculateTime", b.BonusTime));
                    }
                    else
                    {
                        await bonusHistoryUserRepo.UpdateOneAsync(t => t.ID == b.ID, BonusHistoryUserRepo.Update.Set("CalculateTime", b.CreateTime));
                    }
                }
            }
            return;

            //Console.WriteLine("还原10255用户积分,删除错误的积分清零数据,积分变更记录");
            ////更新10255用户积分问题
            //DateTime dt = DateTime.Parse("0001-01-01 08:00:00");
            //var uidlist = (await bonusHistoryUserRepo.GetListAsync(t => t.MallID == mallid && t.CalculateTime == dt, includeFieldExp: s => new { s.UserID })).Select(t => t.UserID).Distinct().ToList();

            //Console.WriteLine("10255问题UID总数" + uidlist.Count);
            //DateTime d1 = new DateTime(2017, 12, 30);
            //foreach (var u in uidlist)
            //{
            //    var uch = await userBonusClearHistoryRepo.GetAsync(t => t.MallID == mallid && t.UserID == u && t.createTime > d1);
            //    if (uch != null)
            //    {
            //        if (uch.ClearBonus != 0)
            //        {
            //            var update = MallCardRepo.Update.Inc(x => x.Bonus, Math.Abs(uch.ClearBonus));
            //            await mallCardRepo.UpdateOneAsync(t => t.MallID == mallid && t.UID == u && t.Status == Mall.Enum.Status.Normal && t.IsBindUser == true, update: update);
            //            //dba备份
            //            await userBonusClearHistoryRepo.DeleteOneAsync(t => t.ID == uch.ID);
            //            await bonusHistoryUserRepo.UpdateOneAsync(t => t.MallID == mallid && t.UserID == u && t.BonusAction == BonusAction.BonusClear_Redu && t.CreateTime > d1, BonusHistoryUserRepo.Update.Set("Status", Mall.Enum.Status.Deleted));

            //        }
            //    }
            //}
            //System.Threading.Thread.Sleep(10000);


            //Console.WriteLine("刷新2017-6-1 至 2017-6-6问题数据");
            //DateTime dst = new DateTime(2017, 6, 1);
            //DateTime det = new DateTime(2017, 6, 6);
            //var mslist = await mallCardSettingRepo.GetListAsync(t => t.IsThirdCRM == false, includeFieldExp: s => new { s.MallID });
            //foreach (var ms in mslist)
            //{
            //    var bhulist = await bonusHistoryUserRepo.GetListAsync(t => t.MallID == ms.MallID && t.CreateTime >= dst && t.CreateTime < det, includeFieldExp: s => new { s.ID, s.BonusTime, s.CalculateTime,s.CreateTime });
            //    Console.WriteLine(ms.MallID + ":" + bhulist.Count);

            //    foreach (var b in bhulist)
            //    {
            //        if (b.BonusAction == BonusAction.Cost)
            //        {
            //            await bonusHistoryUserRepo.UpdateOneAsync(t => t.ID == b.ID, BonusHistoryUserRepo.Update.Set("CalculateTime", b.BonusTime));
            //        }
            //        else
            //        {
            //            await bonusHistoryUserRepo.UpdateOneAsync(t => t.ID == b.ID, BonusHistoryUserRepo.Update.Set("CalculateTime", b.CreateTime));
            //        }
            //    }
            //}
            //System.Threading.Thread.Sleep(10000);

            //Console.WriteLine("10255 积分清零数据重算");
            //await UserBonusClearJob(uidlist, mallid);
            //Console.WriteLine("10255 积分清零数据重算完成");

            ////屏蔽消息发送
            ////屏蔽升降级触发

            ////还原新生成的积分清零时间到2017-12-31 00:14:58 
            //System.Threading.Thread.Sleep(10000);
            //Console.WriteLine("10255 新生成的积分清零变更记录时间更新");
            //DateTime dtupdate = DateTime.Parse("2017-12-31 00:14:58");
            //await bonusHistoryUserRepo.UpdateOneAsync(t => t.MallID == mallid && t.BonusAction == BonusAction.BonusClear_Redu && t.CreateTime > d1 && t.Status == Mall.Enum.Status.Normal, BonusHistoryUserRepo.Update.Set("CalculateTime", dtupdate).Set("CreateTime", dtupdate).Set("UpdateTime", dtupdate));
            //Console.WriteLine("全部操作完成");
        }
        //触发积分重算
        public static async Task UserBonusClearJob(List<long> uidlist, long mallid)
        {
            DateTime currentTime = DateTime.Parse("2017-12-31 12:00:00");
            //if (currentTime < currentTime.Date.AddHours(2))
            //    return;

            //积分清零集合
            var clearRuleList = await bonusClearRuleRepo.GetListAsync(t => t.MallID == mallid);
            if (clearRuleList == null || clearRuleList.Count == 0)
                return;

            foreach (var item in clearRuleList)
            {
                var mallCardSetting = await mallCardSettingRepo.GetAsync(t => t.MallID == item.MallID);
                if (mallCardSetting == null || mallCardSetting.IsThirdCRM == true)
                    continue;

                if ((item.ClearTime.Month == currentTime.Month && item.ClearTime.Day == currentTime.Day) || (item.ClearTime.Month == 2 && item.ClearTime.Month == currentTime.Month && item.ClearTime.Day == 29 && currentTime.Day == 28))
                {
                    var days = item.ClearEndTime.Day;
                    if (item.ClearEndTime.Month == 2 && item.ClearEndTime.Day == 29)
                    {
                        if ((currentTime.Year % 4 == 0 && currentTime.Year % 100 != 0) || currentTime.Year % 400 == 0)
                        {

                        }
                        else
                        {
                            days = 28;
                        }
                    }
                    DateTime date = new DateTime(currentTime.Year, item.ClearEndTime.Month, days);
                    DateTime clearEndTime = date.Date.AddYears(-(int)item.ClearYear);

                    //long mcid = 0;
                    //do
                    //{
                    var mallcardlist = await mallCardRepo.GetListAsync(filterExp: t => t.MallID == item.MallID && t.IsBindUser == true && t.Status == Mall.Enum.Status.Normal && uidlist.Contains(t.UID), sortExp: t => t.ID, sortType: SortType.Ascending);
                    if (mallcardlist == null || mallcardlist.Count == 0)
                        break;

                    //mcid = mallcardlist.OrderBy(t => t.ID).LastOrDefault().ID;
                    foreach (var mc in mallcardlist)
                    {
                        Mc.ClientUser.Service.ContractModel.BonusClearRequest request = new Mc.ClientUser.Service.ContractModel.BonusClearRequest()
                        {
                            MallID = mc.MallID,
                            UserID = mc.UID,
                            BonusClearRuleID = item.ID,
                            ClearEndTime = clearEndTime,
                            Bonus = mc.Bonus,
                            IsClear = true
                        };

                        await BonusService.BonusClear(request);
                    }
                    //} while (true);

                }
            }
        }

        public static async Task TaskEBTest()
        {

            await csTicketBonusRepo.FindOneAndUpdateAsync(t => t.CsTicketBonusIncNo == 10000001 && t.MallID == 10139, CsTicketBonusRepo.Update
                             .Set(nameof(CsTicketBonus.VerifyMsg), "")
                             .Set(nameof(CsTicketBonus.Status), Mall.Enum.PosTicketBonusStatus.Approving)
                             .Set(nameof(CsTicketBonus.VerifyTime), MongoDB.Bson.BsonNull.Value));
            //int i = 0;
            //do
            //{
            //    //加入任务列表
            //    EventBusTask ebtEntity = new EventBusTask()
            //    {
            //        RefID = 1,
            //        ProcessState = ProcessState.NotProcess,
            //        BusinessType = 10,
            //        BusinessChannel = 1,
            //        MallID = 10008
            //    };
            //    i++;
            //    await eventBusTaskRepo.InsertAsync(ebtEntity);
            //} while (i < 100000);
        }

        public static async Task RefreshCsTicketCteateTime()
        {
            var list = await csTicketBonusRepo.GetListAsync();
            if (list != null && list.Count > 0)
            {
                foreach (var item in list)
                {
                    await csTicketBonusRepo.UpdateOneAsync(t => t.ID == item.ID, CsTicketBonusRepo.Update.Set(t => t.CreateTime, item.ApprovedTime).Set(t => t.VerifyTime, item.ApprovedTime));
                }
            }
        }

        public static async Task RefreshMallCard10302()
        {
            var mallcardlist = await mallCardRepo.GetListAsync(t => t.MallID == 10302, includeFieldExp: t => new { t.ID, t.CardNo });
            if (mallcardlist != null)
            {
                foreach (var m in mallcardlist)
                {
                    if (m.CardNo.Length == 14)
                    {
                        await mallCardRepo.DeleteOneAsync(t => t.ID == m.ID);
                    }
                }
            }

        }

        public static async Task RefreshNewUserBonus10190()
        {
            long mallID = 10190;

            DateTime ds = DateTime.Parse("2018-04-06 15:50:00");
            DateTime de = DateTime.Parse("2018-04-06 20:00:00");
            var uidlist = await mallCardRepo.GetListAsync(t => t.MallID == mallID && t.Status == Mall.Enum.Status.Normal && t.IsBindUser == true && t.CreateTime > ds && t.CreateTime < de, includeFieldExp: t => new { t.UID });

            if (uidlist != null && uidlist.Count > 0)
            {
                Console.WriteLine("number:" + uidlist.Count);

                foreach (var u in uidlist)
                {
                    //新用户积分奖励
                    var super = await Business.BonusTacticCenter.BonusTacticFactary.HandlerFactory(mallID, BonusAction.NewUser);
                    BonusTacticContext context = new BonusTacticContext(super);
                    var result = await context.BonusTactic(mallID, 0, u.UID, BonusAction.NewUser, u.UID.ToString(), 0, 0, "", null, "新用户奖励积分");
                    Console.WriteLine(result.Code + "----" + result.Message);
                }
            }

        }

        public static async Task RefreshMallConfigPosTicketBonusData()
        {
            var list = await mallConfigRepo.GetListAsync();

            if (list != null && list.Count > 0)
            {
                foreach (var item in list)
                {
                    if (item.PosTicketBonusDataList != null && item.PosTicketBonusDataList.Count > 0)
                    {
                        var obj = item.PosTicketBonusDataList.FirstOrDefault(t => t.Name == "支付方式");
                        if (obj == null)
                        {
                            item.PosTicketBonusDataList.Add(new PosTicketBonusData()
                            {
                                Name = "支付方式",
                                ShowName = "支付方式",
                                IsRequired = false,
                                IsShow = false
                            });

                            await mallConfigRepo.FindOneAndUpdateAsync(t => t.ID == item.ID, MallConfigRepo.Update.Set(t => t.PosTicketBonusDataList, item.PosTicketBonusDataList));
                        }
                    }
                }
            }
        }

        public static async Task RefreshMallCard10592()
        {
            var swapmallcardlist = (await mallCard_PPRepo.GetListAsync(t => t.MallID == 10592 && t.Mobile != null && t.Mobile != "" && t.Status == Mall.Enum.Status.Normal)).ToList();
            if (swapmallcardlist != null && swapmallcardlist.Count > 0)
            {
                LinkedList<Entity.MallCard> mallcardlist = new LinkedList<Entity.MallCard>();
                foreach (var smc in swapmallcardlist)
                {
                    await mallCardRepo.UpdateOneAsync(t => t.MallID == 10592 && t.CreateTime == smc.CreateTime && t.RefID == smc.CardID && t.CardNo == smc.CardNo, MallCardRepo.Update.Set("Status", Mall.Enum.Status.Deleted));

                }
            }
        }

        public static async Task RefreshMallCardRefID(long mallid)
        {
            //调用3rd的商场基准人脸识别接口
            var baseFace = MallCardHelper.MallCardOutSideHelper.MatchFaceId(new MVip.Contract.Param.MatchFaceIdParam() { MallID = 10886, pictures = new List<string>() { "https://i.imgur.com/KDXYAzP.jpg" } });
            if (baseFace.Code == 1)
            {

            }

            var mallcardlist = await mallCardRepo.GetListAsync(t => t.MallID == mallid);
            if (mallcardlist != null && mallcardlist.Count > 0)
            {
                foreach (var m in mallcardlist)
                {
                    if (!string.IsNullOrEmpty(m.Mobile))
                    {
                        try
                        {
                            var res = MallCardHelper.MallCardOutSideHelper.QueryUser(new MVip.Contract.Param.QueryMemberParam()
                            {
                                MallID = mallid,
                                QueryType = MVip.Code.Enum.QueryType.Mobile,
                                Query = m.Mobile
                            });
                            if (res != null && res.Code == 1 && res.Data != null)
                            {
                                var mmc = res.Data;
                                m.RefID = mmc.CardNo;
                                //await mallCardRepo.UpdateOneAsync(t => t.ID == m.ID, MallCardRepo.Update.Set("RefID", m.RefID));
                            }
                        }
                        catch
                        {
                            var res = MallCardHelper.MallCardOutSideHelper.QueryUser(new MVip.Contract.Param.QueryMemberParam()
                            {
                                MallID = mallid,
                                QueryType = MVip.Code.Enum.QueryType.Mobile,
                                Query = m.Mobile
                            });
                            if (res != null && res.Code == 1 && res.Data != null)
                            {
                                var mmc = res.Data;
                                m.RefID = mmc.CardNo;
                                //await mallCardRepo.UpdateOneAsync(t => t.ID == m.ID, MallCardRepo.Update.Set("RefID", m.RefID));
                            }
                        }

                    }
                }
            }

        }

        #region 线下crm切线上crm相关
        public static async Task RefreshCRMToOnline()
        {
            long groupid = 4;
            long projectid = 15687;
            //var mallcardlistcrm1 = sqltomongo.MongoHelp.GetMallCardList(0);
            var malllist = sqltomongo.MongoHelp.GetMallIDList(groupid);
            var mallidlist = malllist.Select(t => t.RefID).ToList();
            var crmmallidlist = malllist.Select(t => t._id).ToList();

            Dictionary<long, long> malliddic = new Dictionary<long, long>();
            malllist.ForEach(t => malliddic.Add(t._id, t.RefID));

            var membercardconfiglist = await memberCardConfigRepo.GetListAsync(t => mallidlist.Contains(t.MallID.Value) && t.IsDefault == true && t.Status == Mall.Enum.Status.Normal);



            LinkedList<Mall.Entity.User> newuserlist = new LinkedList<Mall.Entity.User>();
            LinkedList<UserSNSInfo> newusersnsinfolist = new LinkedList<UserSNSInfo>();
            LinkedList<UserInfo> userInfolist = new LinkedList<UserInfo>();
            LinkedList<Entity.MallCard> mallcardlist = new LinkedList<Entity.MallCard>();

            var projectconfig = await projectConfigRepo.GetAsync(t => t.ID == projectid);
            if (projectconfig == null)
            {
                Console.WriteLine(1);
                return;
            }
            //user处理
            //手机号过滤
            Dictionary<string, long> usermobilelist = new Dictionary<string, long>();
            var mobilelist = (await userRepo.GetListAsync(t => projectconfig.IDList.Contains(t.MallID) && t.Status == Mall.Enum.Status.Normal && t.Mobile != null && t.Mobile != "", includeFieldExp: x => new { x.Mobile, x.ID })).ToList();
            foreach (var t in mobilelist)
            {
                if (!usermobilelist.ContainsKey(t.Mobile))
                {
                    usermobilelist.Add(t.Mobile, t.ID);
                }
            }
            int num = 0;
            foreach (var m in crmmallidlist)
            {
                //if (m == 37)
                //{
                //    continue;
                //}
                var mallid = m;
                Console.WriteLine(m);
                long inc = 0;
                bool isgo = true;
                do
                {
                    newuserlist.Clear();
                    userInfolist.Clear();
                    mallcardlist.Clear();

                    var mallcardlistcrm = sqltomongo.MongoHelp.GetMallCardList(mallid, inc);
                    if (mallcardlistcrm != null && mallcardlistcrm.Count > 0)
                    {
                        inc = mallcardlistcrm.LastOrDefault()._id;

                        foreach (var um in mallcardlistcrm)
                        {
                            long onlinemallid = 0;
                            onlinemallid = malliddic[um.MallID];
                            //var usercrm = sqltomongo.MongoHelp.GetUser(um.UserID);
                            //user,usersnsinfo 处理
                            if (!string.IsNullOrWhiteSpace(um.Mobile) && !usermobilelist.ContainsKey(um.Mobile))
                            {
                                Console.WriteLine(um.Mobile);
                                //用户处理   
                                Mall.Entity.User user = new Mall.Entity.User()
                                {
                                    ID = await userRepo.CreateIncIDAsync(),
                                    //MallcooNo = "Mallcoo" + Guid.NewGuid().ToString().Replace("-", "").Substring(8, 5),
                                    MallID = onlinemallid,
                                    MobileVerStatus = string.IsNullOrEmpty(um.Mobile) ? Mall.Enum.MobileVerStatus.UnAuthenticate : Mall.Enum.MobileVerStatus.Authenticated,
                                    NickName = "Mall" + Mc.ClientUser.Util.Common.GetStringRandom(8),//"Mallcoo" + Guid.NewGuid().ToString().Replace("-", "").Substring(8, 5),
                                    ProjectType = projectconfig.ID,
                                    Mobile = um.Mobile,
                                    //Pwd = !string.IsNullOrWhiteSpace(um.PWD) ? Common.StrToMd5(um.PWD) : "",
                                    //PPUID = um.ID,
                                    //DataSource = DataSource.Weixin,

                                };
                                newuserlist.AddLast(user);

                                //用户信息
                                UserInfo userinfo = new UserInfo()
                                {
                                    UID = user.ID,
                                    //UserName = usercrm.NickName,
                                };
                                userInfolist.AddLast(userinfo);
                                usermobilelist.Add(um.Mobile, user.ID);
                            }
                            //mallcard处理
                            long newuid = 0;
                            //User user = null;
                            if (usermobilelist.ContainsKey(um.Mobile))
                            {
                                newuid = usermobilelist[um.Mobile];
                            }
                            else
                            {
                                continue;
                            }

                            var membercardconfig = membercardconfiglist.FirstOrDefault(t => t.MallID == onlinemallid);
                            if (membercardconfig == null)
                            {
                                continue;
                            }
                            try
                            {
                                //Console.WriteLine("a");
                                var oldmallcard = await mallCardRepo.GetAsync(t => t.MallID == onlinemallid && t.UID == newuid && t.Status == Mall.Enum.Status.Normal && t.IsBindUser == true, includeFieldExp: t => new { t.ID });
                                if (oldmallcard != null)
                                {
                                    var upd = MallCardRepo.Update.Set("RefID", um.UserID.ToString());//.Set("Bonus", um.Bonus);
                                    await mallCardRepo.UpdateOneAsync(t => t.ID == oldmallcard.ID, upd);
                                }
                                else
                                {
                                    Entity.MallCard mallcard = new Entity.MallCard()
                                    {
                                        Bonus = um.Bonus,
                                        ProjectType = projectconfig.ID,
                                        Mobile = um.Mobile,
                                        RefID = um.UserID.ToString(),
                                        MallID = onlinemallid,
                                        UID = newuid,
                                        CardNo = um.CardNo,
                                        //CardLevel = membercardconfig.CardLevel,
                                        CardTitle = membercardconfig.Title,
                                        CardTypeID = membercardconfig.ID,
                                        IsBindUser = true,
                                        IsBindCard = true,
                                        CreateTime = um.CreateTime,
                                        ApplyTime = um.CreateTime,
                                    };
                                    mallcardlist.AddLast(mallcard);
                                }
                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine(ex.Message);
                            }
                        }

                        if (newuserlist != null && newuserlist.Count > 0)
                        {
                            try
                            {
                                await userRepo.InsertBatchAsync(newuserlist);
                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine(ex.Message);
                            }
                        }
                        if (userInfolist != null && userInfolist.Count > 0)
                        {
                            try
                            {
                                await userInfoRepo.InsertBatchAsync(userInfolist);
                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine(ex.Message);
                            }

                        }
                        if (mallcardlist != null && mallcardlist.Count > 0)
                        {
                            try
                            {
                                await mallCardRepo.InsertBatchAsync(mallcardlist);
                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine(ex.Message);
                            }
                        }
                    }
                    else
                    {
                        isgo = false;
                    }
                    Console.WriteLine(num);
                    num++;
                }
                while (isgo);
            }
        }

        public static async Task RefreshCRMToOnlineCreateTime(long subGroupID = 4)
        {
            var projectconfig = await projectConfigRepo.GetAsync(t => t.ID == 15687);
            Dictionary<string, long> usermobilelist = new Dictionary<string, long>();
            var mobilelist = (await userRepo.GetListAsync(t => projectconfig.IDList.Contains(t.MallID) && t.Status == Mall.Enum.Status.Normal && t.Mobile != null && t.Mobile != "", includeFieldExp: x => new { x.Mobile, x.ID })).ToList();
            foreach (var t in mobilelist)
            {
                if (!usermobilelist.ContainsKey(t.Mobile))
                {
                    usermobilelist.Add(t.Mobile, t.ID);
                }
            }
            var malllist = sqltomongo.MongoHelp.GetMallIDList(subGroupID);
            var mallidlist = malllist.Select(t => t._id).ToList();
            foreach (var m in mallidlist)
            {
                if (m == 37)
                {
                    continue;
                }
                var mallid = m;
                Console.WriteLine(m);
                long inc = 0;
                bool isgo = true;
                do
                {
                    var mallcardlistcrm = sqltomongo.MongoHelp.GetMallCardList(mallid, inc);
                    if (mallcardlistcrm != null && mallcardlistcrm.Count > 0)
                    {
                        inc = mallcardlistcrm.LastOrDefault()._id;
                        foreach (var um in mallcardlistcrm)
                        {
                            if (um.Mobile.Contains(" "))
                            {
                                Console.WriteLine(um.Mobile);
                                sqltomongo.MongoHelp.UpdateCRMUserAndMallCardMobile(um.UserID, um.Mobile.Trim());
                            }
                            if (usermobilelist.Keys.Contains(um.Mobile.Trim()))
                            {
                                await mallCardRepo.UpdateManyAsync(t => t.UID == usermobilelist[um.Mobile.Trim()], MallCardRepo.Update.Set("ApplyTime", um.CreateTime).Set("CardNo", um.CardNo));
                            }
                        }
                    }
                    else
                    {
                        isgo = false;
                    }
                }
                while (isgo);
            }
        }
        /// <summary>
        /// 重复会员清洗
        /// </summary>
        /// <returns></returns>
        public static async Task RepeatMallcardClear()
        {
            var malllist = sqltomongo.MongoHelp.GetMallIDList(4);
            var onlinemallidlist = malllist.Select(t => t.RefID).ToList();
            //DateTime dtStart = DateTime.Parse("2018-08-17 00:00:00");
            DateTime dtEnd = DateTime.Parse("2018-08-17 23:59:59");
            foreach (var mid in onlinemallidlist)
            {
                var mallid = mid;
                var mallcardlist = await mallCardRepo.GetListAsync(t => t.MallID == mallid && t.Status == Mall.Enum.Status.Normal && t.IsBindUser == true && t.CreateTime < dtEnd, includeFieldExp: t => new { t.MallID, t.ID, t.Mobile, t.UID });
                if (mallcardlist != null && mallcardlist.Count > 0)
                {
                    var mallcardgroupby = mallcardlist.GroupBy(t => new { t.UID, t.Mobile }).Select(t => new { t.Key.UID, t.Key.Mobile, count = t.Count() }).Where(t => t.count > 1).ToList();
                    if (mallcardgroupby != null && mallcardgroupby.Count > 0)
                    {
                        Console.WriteLine(mallcardgroupby.Count);
                        //Console.WriteLine(mallcardgroupby.FirstOrDefault().Mobile);

                        foreach (var mc in mallcardgroupby)
                        {
                            var mcl = mallcardlist.Where(t => t.Mobile == mc.Mobile && t.UID == mc.UID).ToList();
                            if (mcl != null && mcl.Count > 0)
                            {
                                var isfirst = true;
                                foreach (var m in mcl)
                                {
                                    if (isfirst)
                                    {
                                        isfirst = false;
                                    }
                                    else
                                    {
                                        await mallCardRepo.UpdateOneAsync(t => t.ID == m.ID, MallCardRepo.Update.Set("Status", -1));
                                    }
                                }

                            }
                        }
                    }
                }
            }

        }
        /// <summary>
        /// 线下手机号重复按与线下绑定的清理
        /// </summary>
        /// <returns></returns>
        public static async Task ClearRepeatUnderLineCRM()
        {
            var malllist = sqltomongo.MongoHelp.GetMallIDList(4);
            var mallidlist = malllist.Select(t => t._id).ToList();
            var onlinemallidlist = malllist.Select(t => t.RefID).ToList();
            Dictionary<long, long> malliddic = new Dictionary<long, long>();
            malllist.ForEach(t => malliddic.Add(t._id, t.RefID));
            foreach (var mid in mallidlist)
            {
                if (mid == 37)
                {
                    continue;
                }
                Console.WriteLine(mid);
                // var mallid = malliddic[mid];
                var mallid = mid;
                var onlinemallid = malliddic[mid];

                var list = sqltomongo.MongoHelp.GetMobileRepeatMallCard(mallid);
                if (list != null && list.Count > 0)
                {
                    Console.WriteLine(list.Count);
                    Console.WriteLine(list.FirstOrDefault().Mobile);

                    foreach (var m in list)
                    {
                        var mallCard = await mallCardRepo.GetAsync(t => t.MallID == onlinemallid && t.Mobile == m.Mobile && t.IsBindUser == true && t.Status == Mall.Enum.Status.Normal);
                        if (mallCard != null)
                        {
                            sqltomongo.MongoHelp.UpdateCRMMallCard(mallid, mallCard.Mobile, mallCard.CardNo);
                        }
                        //break;
                    }
                }
            }
        }
        /// <summary>
        /// 重复会员清洗2
        /// </summary>
        /// <returns></returns>
        public static async Task RepeatMallcardClear2()
        {
            var malllist = sqltomongo.MongoHelp.GetMallIDList(4);
            var mallidlist = malllist.Select(t => t._id).ToList();
            var onlinemallidlist = malllist.Select(t => t.RefID).ToList();
            Dictionary<long, long> malliddic = new Dictionary<long, long>();
            malllist.ForEach(t => malliddic.Add(t._id, t.RefID));

            foreach (var mid in mallidlist)
            {
                if (mid == 37)
                {
                    continue;
                }
                Console.WriteLine(mid);
                var mallid = malliddic[mid];

                var mallcardlist = await mallCardRepo.GetListAsync(t => t.MallID == mallid && t.Status == Mall.Enum.Status.Normal && t.IsBindUser == true, includeFieldExp: t => new { t.MallID, t.ID, t.Mobile, t.UID, t.RefID });
                if (mallcardlist != null && mallcardlist.Count > 0)
                {
                    List<MallCard> newmallcardlist = new List<MallCard>();
                    mallcardlist.ForEach(t => newmallcardlist.Add(new MallCard() { MallID = t.MallID, Mobile = t.Mobile.Trim(), UID = t.UID, ID = t.ID }));
                    var mallcardgroupby = newmallcardlist.GroupBy(t => new { t.MallID, t.Mobile }).Select(t => new { t.Key.MallID, t.Key.Mobile, count = t.Count() }).Where(t => t.count > 1).ToList();
                    if (mallcardgroupby != null && mallcardgroupby.Count > 0)
                    {
                        Console.WriteLine(mallcardgroupby.Count);
                        Console.WriteLine(mallcardgroupby.FirstOrDefault().Mobile);

                        foreach (var mc in mallcardgroupby)
                        {
                            var mcl = newmallcardlist.Where(t => t.Mobile == mc.Mobile && t.MallID == mc.MallID).ToList();
                            if (mcl != null && mcl.Count > 0)
                            {
                                var isfirst = true;
                                foreach (var m in mcl)
                                {
                                    if (isfirst)
                                    {
                                        isfirst = false;
                                        await mallCardRepo.UpdateOneAsync(t => t.ID == m.ID, MallCardRepo.Update.Set("Mobile", m.Mobile));
                                        await userRepo.UpdateOneAsync(t => t.ID == m.UID, UserRepo.Update.Set("Mobile", m.Mobile));
                                        long refid = 0;
                                        if (long.TryParse(m.RefID, out refid))
                                        {
                                            sqltomongo.MongoHelp.UpdateCRMUserAndMallCardMobile(refid, m.Mobile);
                                        }
                                    }
                                    else
                                    {
                                        await mallCardRepo.UpdateOneAsync(t => t.ID == m.ID, MallCardRepo.Update.Set("Status", -1));
                                        await userRepo.UpdateOneAsync(t => t.ID == m.UID, UserRepo.Update.Set("Status", -1));
                                    }
                                }

                            }
                        }
                    }
                    var mobilemclist = mallcardlist.Where(t => t.Mobile.Contains("mobile")).ToList();
                    if (mobilemclist != null && mobilemclist.Count > 0)
                    {
                        foreach (var mc in mobilemclist)
                        {
                            long uid = 0;
                            if (long.TryParse(mc.RefID, out uid))
                            {
                                var crmmc = sqltomongo.MongoHelp.GetCRMMallCardByRefID(mid, uid);
                                if (crmmc != null)
                                {
                                    var clearmc = mobilemclist.Where(t => t.MallID == mc.MallID && t.Mobile != crmmc.Mobile && t.RefID == crmmc.UserID.ToString()).ToList();
                                    if (clearmc != null && clearmc.Count > 0)
                                    {
                                        foreach (var cmc in clearmc)
                                        {
                                            await mallCardRepo.DeleteOneAsync(t => t.ID == cmc.ID);
                                            await userRepo.DeleteOneAsync(t => t.ID == cmc.UID);
                                        }

                                    }
                                }
                            }
                        }
                    }



                }
            }
        }
        /// <summary>
        /// 清除线上无效会员
        /// </summary>
        /// <returns></returns>
        public static async Task ClearNotExsistMallCard()
        {
            var malllist = sqltomongo.MongoHelp.GetMallIDList(4);
            var mallidlist = malllist.Select(t => t._id).ToList();
            var onlinemallidlist = malllist.Select(t => t.RefID).ToList();
            Dictionary<long, long> malliddic = new Dictionary<long, long>();
            malllist.ForEach(t => malliddic.Add(t._id, t.RefID));

            foreach (var mid in mallidlist)
            {
                //if (mid == 37)
                //{
                //    continue;
                //}
                Console.WriteLine(mid);
                var mallid = malliddic[mid];
                await mallCardRepo.UpdateManyAsync(t => t.MallID == mallid && t.Status == Mall.Enum.Status.Normal && t.IsBindUser == true && t.CardNo == "", MallCardRepo.Update.Set("Status", -1));
            }

        }
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public static async Task RecoverUser()
        {
            var malllist = sqltomongo.MongoHelp.GetMallIDList(4);
            var mallidlist = malllist.Select(t => t._id).ToList();
            var onlinemallidlist = malllist.Select(t => t.RefID).ToList();
            Dictionary<long, long> malliddic = new Dictionary<long, long>();
            malllist.ForEach(t => malliddic.Add(t._id, t.RefID));

            foreach (var mid in mallidlist)
            {
                Console.WriteLine(mid);
                var mallid = malliddic[mid];
                var mclist = await mallCardRepo.GetListAsync(t => t.MallID == mallid && t.Status == Mall.Enum.Status.Normal && t.IsBindUser == true, includeFieldExp: t => new { t.MallID, t.UID, t.Mobile });
                if (mclist != null && mclist.Count > 0)
                {
                    foreach (var m in mclist)
                    {
                        var userlist = await userRepo.GetListAsync(t => t.ID == m.UID);
                        if (userlist != null && userlist.Count > 0)
                        {
                            if (userlist.Where(t => t.Status == Mall.Enum.Status.Normal).ToList().Count > 0)
                            {

                            }
                            else
                            {

                                var user = userlist.FirstOrDefault();
                                if (user != null)
                                {
                                    Console.WriteLine(user.Mobile);
                                    await userRepo.UpdateOneAsync(t => t.ID == user.ID, UserRepo.Update.Set("Status", 1));
                                }
                            }
                        }
                    }
                }
            }

        }

        public static async Task RefreshRepeatMallCard()
        {
            DateTime dt = DateTime.Now;
            //var projectconfig = await projectConfigRepo.GetAsync(t => t.ID == 15687);
            var cardlist = await mallCardRepo.GetListAsync(t => t.MallID == 10653 && t.Status == Mall.Enum.Status.Normal && t.IsBindUser == true, includeFieldExp: x => new { x.ID, x.Status, x.MallID, x.UID, x.IsBindUser });
            var list = cardlist.GroupBy(t => new { t.MallID, t.UID, t.Status, t.IsBindUser }).
                Select(t => new { t.Key.MallID, t.Key.UID, t.Key.Status, t.Key.IsBindUser, count = t.Count() }).ToList();
            var clist = list.Where(t => t.count > 1).ToList();

            foreach (var c in list)
            {
                var mlist = await mallCardRepo.GetListAsync(t => t.MallID == c.MallID && t.UID == c.UID && t.Status == c.Status && t.IsBindUser == c.IsBindUser);
                if (mlist != null && mlist.Count > 0)
                {
                    mlist.RemoveAt(0);
                    await mallCardRepo.UpdateManyAsync(t => mlist.Select(s => s.ID).ToList().Contains(t.ID), MallCardRepo.Update.Set("Status", -1).Set("UpdateTime", dt));
                }
            }
        }

        public static async Task RefreshCreateTime()
        {
            DateTime sttime = DateTime.Parse("2018-08-17 09:48:12");
            DateTime sttime1 = DateTime.Parse("2018-07-02");
            DateTime updatetime = DateTime.Now;
            var projectconfig = await projectConfigRepo.GetAsync(t => t.ID == 15687);
            if (projectconfig != null && projectconfig.IDList != null && projectconfig.IDList.Count > 0)
            {
                foreach (var mid in projectconfig.IDList)
                {
                    Console.WriteLine(mid);
                    var mclist = await mallCardRepo.GetListAsync(t => t.MallID == mid && t.Status == Mall.Enum.Status.Normal && t.UpdateTime >= sttime && t.ApplyTime <= sttime1, includeFieldExp: t => new { t.ID, t.CreateTime, t.ApplyTime });
                    if (mclist != null && mclist.Count > 0)
                    {
                        foreach (var m in mclist)
                        {
                            await mallCardRepo.UpdateOneAsync(t => t.ID == m.ID, MallCardRepo.Update.Set("IsBindCard", true).Set("IsBindUser", true));
                        }
                    }
                }
            }
        }
        /// <summary>
        /// 新城线上积分处理
        /// </summary>
        /// <returns></returns>
        public static async Task RefreshXCBonus()
        {
            await RefreshXCBonusOne();
            //var crmmallcard1 = sqltomongo.MongoHelp.GetMallCard(4929454);
            //if (crmmallcard1 != null)
            //{
            //    Console.WriteLine(crmmallcard1._id);
            //}
            //else
            //{
            //    Console.WriteLine("underline is null");
            //}
            //return;

        }
        private static async Task RefreshXCBonusOne()
        {
            int num = 0;
            var now = DateTime.Now;
            DateTime st = DateTime.Parse("2018-09-09 22:53:19");
            DateTime uptime = DateTime.Parse("2018-08-17 12:00:00");
            var projectconfig = await projectConfigRepo.GetAsync(t => t.ID == 15687);
            if (projectconfig == null)
            {
                Console.WriteLine(1);
                return;
            }
            Dictionary<long, string> diclist = new Dictionary<long, string>();
            //var mobilelist = (await userRepo.GetListAsync(t => projectconfig.IDList.Contains(t.MallID) && t.Status == Mall.Enum.Status.Normal && t.Mobile != null && t.Mobile != "", includeFieldExp: x => new { x.Mobile, x.ID })).ToList();

            var malcardlist = (await mallCardRepo.GetListAsync(t => projectconfig.IDList.Contains(t.MallID) && t.Bonus != 0 && t.UpdateTime > uptime && t.Status == Mall.Enum.Status.Normal && t.IsBindUser == true, includeFieldExp: t => new { t.UID, t.RefID }));
            foreach (var t in malcardlist)
            {
                if (!diclist.ContainsKey(t.UID))
                {
                    diclist.Add(t.UID, t.RefID);
                }
            }
            Console.WriteLine("count:" + diclist.Count);

            foreach (var t in diclist.Keys)
            {
                Console.WriteLine(num++);
                double downbonus = 0;
                var bhulist = await bonusHistoryUserRepo.GetListAsync(s => s.UserID == t && s.CreateTime > st && s.Status == Mall.Enum.Status.Normal);
                if (bhulist != null && bhulist.Count > 0)
                {
                    downbonus = bhulist.Sum(a => a.Bonus);
                }
                var refid = diclist[t];
                if (!string.IsNullOrEmpty(refid))
                {
                    long crmuid = 0;
                    if (long.TryParse(refid, out crmuid))
                    {
                        Console.WriteLine("refid" + crmuid);
                        var crmmallcard = sqltomongo.MongoHelp.GetMallCard(crmuid);
                        if (crmmallcard != null)
                        {
                            var sumbonus = crmmallcard.Bonus + downbonus;
                            Console.WriteLine("uid_" + t + "bonus_" + sumbonus);
                            await mallCardRepo.UpdateManyAsync(a => a.UID == t && a.Status == Mall.Enum.Status.Normal && a.IsBindUser == true, MallCardRepo.Update.Set("Bonus", sumbonus).Set("UpdateTime", now));
                        }
                        else
                        {
                            Console.WriteLine("underline is null");
                        }
                    }
                }

            }
        }
        #endregion

        #region 非集团商场切集团商场(用户,会员,积分)

        #endregion
        /// <summary>
        /// 杭州大悦城、燕子矶花园城
        /// 1、单商场重复用户以集团的用户为主,重复手机对应的用户以及其他业务数据（券等）丢掉。
        ///2、会员不变,积分不变,积分历史记录不变。
        /// </summary>
        /// <returns></returns>

        public static async Task Refresh10669(long mallid, string basemallid)
        {
            List<long> mastermallidlist = new List<long>();// { 10486, 10757, 10748, 10747, 10750, 10820, 10822 };
            long projectType = 15530;
            var midlist = basemallid.Split(',');
            foreach (var m in midlist)
            {
                mastermallidlist.Add(long.Parse(m));
            }
            Console.WriteLine("count" + mastermallidlist.Count);





            //long mastermallid = 10724;

            var hduserlist1 = (await userRepo.GetListAsync(t => t.MallID == mallid && t.Mobile.Contains("out"), includeFieldExp: x => new { x.Mobile, x.ID })).ToList();
            if (hduserlist1 != null && hduserlist1.Count > 0)
            {
                foreach (var u in hduserlist1)
                {
                    var mobile = u.Mobile.Replace("_out", "");
                    var mobileok = (await userRepo.GetAsync(t => mastermallidlist.Contains(t.MallID) && t.Status == Mall.Enum.Status.Normal && t.Mobile == mobile, includeFieldExp: x => new { x.Mobile, x.ID }));
                    //用户
                    if (mobileok != null)
                    {
                        Console.WriteLine(mobileok.Mobile);
                        await userRepo.UpdateOneAsync(t => t.ID == u.ID, UserRepo.Update.Set("PPUID", mobileok.ID));
                    }

                }
            }
            return;
            //if (hduserlist1 != null && hduserlist1.Count > 0)
            //{
            //    foreach (var u in hduserlist1)
            //    {
            //        if (u.Mobile.Contains("_out"))
            //        {
            //            Console.WriteLine(u.Mobile);
            //            await userSNSInfoRepo.UpdateManyAsync(t => t.MallID == mallid && t.UserID == u.ID, UserSNSInfoRepo.Update.Set("Status", -1));
            //            await UserAuthService.LoginOut(u.Token);
            //        }
            //    }
            //}
            //return;
            //Console.WriteLine("start");
            DateTime now = DateTime.Now;
            int count = 0;
            var projectconfig = await projectConfigRepo.GetAsync(t => t.ID == projectType);
            if (projectconfig == null)
            {
                return;
            }
            //手机号过滤
            Dictionary<string, long> usermobilelist = new Dictionary<string, long>();
            var mobilelist = (await userRepo.GetListAsync(t => mastermallidlist.Contains(t.MallID) && t.Status == Mall.Enum.Status.Normal && t.Mobile != null && t.Mobile != "", includeFieldExp: x => new { x.Mobile, x.ID })).ToList();
            foreach (var t in mobilelist)
            {
                if (!usermobilelist.ContainsKey(t.Mobile))
                {
                    usermobilelist.Add(t.Mobile, t.ID);
                }
            }
            var hduserlist = (await userRepo.GetListAsync(t => t.MallID == mallid && t.Status == Mall.Enum.Status.Normal && t.Mobile != null && t.Mobile != "", includeFieldExp: x => new { x.Mobile, x.ID, x.Token })).ToList();
            if (hduserlist != null && hduserlist.Count > 0)
            {
                int num = 0;
                foreach (var u in hduserlist)
                {
                    num++;
                    count++;
                    if (num == 1000)
                    {
                        num = 0;
                        Console.WriteLine(count + DateTime.Now.ToString());
                    }
                    //Console.WriteLine(u.Mobile);
                    if (!usermobilelist.ContainsKey(u.Mobile))
                    {
                        //用户
                        await userRepo.UpdateOneAsync(t => t.ID == u.ID, UserRepo.Update.Set("ProjectType", projectType).Set("UpdateTime", now));
                        //会员
                        await mallCardRepo.UpdateManyAsync(t => t.MallID == mallid && t.UID == u.ID, MallCardRepo.Update.Set("ProjectType", projectType).Set("UpdateTime", now));
                        //usersnsinfo
                        await userSNSInfoRepo.UpdateManyAsync(t => t.MallID == mallid && t.UserID == u.ID, UserSNSInfoRepo.Update.Set("ProjectType", projectType).Set("UpdateTime", now));
                    }
                    else
                    {
                        //用户
                        await userRepo.UpdateOneAsync(t => t.ID == u.ID, UserRepo.Update.Set("ProjectType", projectType).Set("Mobile", u.Mobile + "_out").Set("UpdateTime", now));
                        //会员
                        await mallCardRepo.UpdateManyAsync(t => t.MallID == mallid && t.UID == u.ID, MallCardRepo.Update.Set("ProjectType", projectType).Set("Mobile", u.Mobile + "_out").Set("UpdateTime", now));
                        await userSNSInfoRepo.UpdateManyAsync(t => t.MallID == mallid && t.UserID == u.ID, UserSNSInfoRepo.Update.Set("Status", -1).Set("UpdateTime", now));
                        await UserAuthService.LoginOut(u.Token);
                    }
                }
            }
        }

        public static async Task RemoveOpenID(long mallid, string mobile)
        {
            var projectconfig = await projectConfigRepo.GetAsync(t => t.IDList.Contains(mallid));
            if (projectconfig != null)
            {
                var user = await userRepo.GetAsync(t => projectconfig.IDList.Contains(t.MallID) && t.Mobile == mobile && t.Status == Mall.Enum.Status.Normal);
                if (user != null)
                {
                    await userSNSInfoRepo.DeleteManyAsync(t => t.MallID == mallid && t.UserID == user.ID);
                }
            }
        }
        public static async Task TokenCheck(string oldtoken)
        {
            var authToken = await Cache.UserTokenCache.Instance.GetAsync(oldtoken);
            if (authToken != null)
            {
                Console.WriteLine(authToken.Token);
                Console.WriteLine(authToken.CreateTime);
                Console.WriteLine(authToken.ProjectType);
                Console.WriteLine(authToken.IsTimeOut() ? "过期" : "正常");
            }
            else
            {
                Console.WriteLine("token不存在");
            }
        }

        public static async Task RefreshEventBusTask()
        {
            await eventBusTaskRepo.UpdateManyAsync(t => t.MallID == 10026 && t.ProcessState == ProcessState.Fail && t.CreateTime > DateTime.Parse("2018-09-15"), EventBusTaskRepo.Update.Set("ProcessState", 4).Set("RunNumber", 0));
        }
        /// <summary>
        /// 刷新新城会员激活状态
        /// </summary>
        /// <returns></returns>
        public static async Task RefreshXinchengActive()
        {
            //var malllist = sqltomongo.MongoHelp.GetMallIDList(1);
            DateTime st = DateTime.Parse("2019-01-01");
            DateTime up = DateTime.Now;
            Dictionary<long, MallCard> diclist = new Dictionary<long, MallCard>();
            var projectconfig = await projectConfigRepo.GetAsync(t => t.ID == 15687);
            if (projectconfig != null && projectconfig.IDList != null && projectconfig.IDList.Count > 0)
            {
                var mclist = await mallCardRepo.GetListAsync(t => projectconfig.IDList.Contains(t.MallID) && t.Status == Mall.Enum.Status.Normal && t.IsBindUser == true && t.CreateTime > st, includeFieldExp: t => new { t.ID, t.MallID, t.UID, t.IsActive, t.CreateTime, t.RefID });
                foreach (var f in mclist)
                {
                    if (!diclist.Keys.Contains(f.UID))
                    {
                        diclist.Add(f.UID, f);
                    }
                }
                var list = mclist.GroupBy(t => new { t.UID }).Select(t => new { t.Key.UID, count = t.Count() }).ToList();
                var clist = list.Where(t => t.count == 1).ToList();
                Console.WriteLine(clist.Count);
                foreach (var c in clist)
                {
                    var mclistone = diclist[c.UID];
                    if (mclistone != null && mclistone.IsActive == true)
                    {
                        await mallCardRepo.UpdateOneAsync(t => t.ID == mclistone.ID, MallCardRepo.Update.Set("IsActive", false).Set("IsBindCard", false).Set("UpdateTime", up));
                    }
                }
            }
        }
        /// <summary>
        /// 刷新深万UserSNSInfo
        /// </summary>
        /// <returns></returns>
        public static async Task RefreshShenWanSNS(bool isdelete = false)
        {
            long mallid = 10258;
            var usersnsinfolist = await userSNSInfoRepo.GetListAsync(t => t.MallID == mallid && t.Status == Mall.Enum.Status.Normal && t.SNSEnum == Mall.Enum.SNSType.WeiXin, includeFieldExp: t => new { t.UserID });
            if (usersnsinfolist != null && usersnsinfolist.Count > 0)
            {
                foreach (var usns in usersnsinfolist)
                {
                    var user = await userRepo.GetAsync(t => t.ID == usns.UserID, includeFieldExp: t => new { t.Token });
                    await UserAuthService.LoginOut(user.Token);
                }
                return;
                //var sums = list.GroupBy(t => new { t.UID, t.Mobile, t.MallID }).Select(t => new { k = t.Key, c = t.Count(), TotalBonus = t.Sum(s => s.MoreBonus), Bonus = t.Sum(s => s.GetBonus) }).ToList();
                var list = usersnsinfolist.GroupBy(t => new { t.OauthID }).Select(t => new { OauthID = t.Key.OauthID, count = t.Count() }).ToList();
                var selectlist = list.Where(t => t.count > 1).ToList();
                if (selectlist != null && selectlist.Count() > 0)
                {
                    Console.WriteLine(selectlist.Count());
                    if (isdelete)
                    {
                        var delelist = selectlist.Select(t => t.OauthID).ToList();
                        await userSNSInfoRepo.DeleteManyAsync(t => t.MallID == mallid && delelist.Contains(t.OauthID));
                    }
                }

            }
        }

        public static async Task<double> GetClearBonusSum()
        {
            var sum = (await userBonusClearHistoryRepo.GetListAsync(t => t.MallID == 10248, t => new { t.ClearBonus })).Sum(t => t.ClearBonus);
            return sum;
        }
        /// <summary>
        /// 刷新重复的手机号
        /// </summary>
        /// <returns></returns>
        public static async Task RefreshRepeatMobile()
        {
            var mobilelist = sqltomongo.MongoHelp.GetMobileBIList();
            if (mobilelist != null && mobilelist.Count > 0)
            {
                Console.WriteLine(mobilelist.Count);
                foreach (var m in mobilelist)
                {
                    var userlist = (await userRepo.GetListAsync(t => t.MallID == m.mallid && t.Mobile == m.mobile.ToString() && t.Status == Mall.Enum.Status.Normal));
                    if (userlist != null && userlist.Count > 0)
                    {
                        var aa = userlist.GroupBy(t => new { t.MallID, t.Mobile }).Select(t => new { t.Key.MallID, t.Key.Mobile, count = t.Count() }).Where(t => t.count > 1).ToList();
                        if (aa != null && aa.Count > 0)
                        {
                            foreach (var u in aa)
                            {
                                var orderu = userlist.Where(t => t.MallID == u.MallID && t.Mobile == u.Mobile).OrderBy(t => t.UpdateTime).ToList();
                                await UserAuthService.LoginOut(orderu.FirstOrDefault().Token);
                                await userRepo.UpdateOneAsync(t => t.ID == orderu.FirstOrDefault().ID, UserRepo.Update.Set("Status", -1).Set("UpdateTime", DateTime.Now));
                                await mallCardRepo.UpdateOneAsync(t => t.UID == orderu.FirstOrDefault().ID, MallCardRepo.Update.Set("Status", -1).Set("UpdateTime", DateTime.Now));
                            }
                        }
                    }
                }
            }
            else
            {
                Console.WriteLine("null");
            }
        }

        /// <summary>
        /// 刷北美新天地被清除的积分
        /// </summary>
        /// <returns></returns>
        public static async Task RefreshBeiMeiBonus()
        {
            List<long> mobileList = new List<long>() { 13120000002, 19933333314, 19933333313, 19933333312 };
            List<string> newMobileList = mobileList.ConvertAll<string>(x => x.ToString());
            List<long> userList = new List<long>() { 1193599, 1266407, 1266379 };
            DateTime datetime = DateTime.Parse("2016-12-31 00:00:00");
            var bonusList = await bonusHistoryUserRepo.GetListAsync(t => t.MallID == 10008 && userList.Contains(t.UserID) && t.BonusAction == BonusAction.BonusClear_Redu);
            if (bonusList != null && bonusList.Count > 0)
            {
                foreach (var item in bonusList)
                {
                    if (!newMobileList.Contains(item.Mobile))
                    {
                        var mallcard = await mallCardRepo.FindOneAndUpdateAsync(t => t.MallID == item.MallID && t.Mobile == item.Mobile && t.Status == Mall.Enum.Status.Normal && t.IsBindUser == true, MallCardRepo.Update.Inc(t => t.Bonus, Math.Abs(item.Bonus)).Set(t => t.UpdateTime, DateTime.Now.Date));
                        if (mallcard != null)
                        {
                            await bonusHistoryUserRepo.FindOneAndUpdateAsync(t => t.ID == item.ID, BonusHistoryUserRepo.Update.Set(t => t.Status, Mall.Enum.Status.Deleted).Set(t => t.UpdateTime, DateTime.Now.Date));
                            await userBonusClearHistoryRepo.FindOneAndDeleteAsync(t => t.MallID == item.MallID && t.UserID == mallcard.UID && t.ClearTime == datetime);
                            //2017-12-31 00:00:00

                        }
                    }
                    else
                    {
                        await bonusHistoryUserRepo.FindOneAndUpdateAsync(t => t.ID == item.ID, BonusHistoryUserRepo.Update.Set(t => t.Status, Mall.Enum.Status.Deleted).Set(t => t.UpdateTime, DateTime.Now.Date));
                        await userBonusClearHistoryRepo.FindOneAndDeleteAsync(t => t.MallID == item.MallID && t.UserID == item.UserID && t.ClearTime == datetime);
                    }
                }
            }
        }

        public static async Task Swap10923()
        {
            await userRepo.UpdateManyAsync(t => t.MallID == 10923, update: UserRepo.Update.Set("ProjectType", 15952));
            await mallCardRepo.UpdateManyAsync(t => t.MallID == 10923, update: MallCardRepo.Update.Set("ProjectType", 15952));
        }
        /// <summary>
        /// 2019-04-28,紧急发布积分返还
        /// </summary>
        /// <returns></returns>
        public static async Task SwapBonus()
        {
            List<long> IDList = new List<long>() {
                49828512,
                49828194,
                49828090,
                49827848,
                49827462,
                49826657,
                49826287,
                49825660,
                49824160,
                49823322,
                49822912,
                49819317,
                49819316,
            };
            var bhulist = await bonusHistoryUserRepo.GetListAsync(t => IDList.Contains(t.ID) && t.Bonus < 0 && (t.BonusAction == BonusAction.Gift_Redu || t.BonusAction == BonusAction.Activity_Redu || t.BonusAction == BonusAction.ParkFee_Redu || t.BonusAction == BonusAction.Lottery_Redu));
            Console.WriteLine(bhulist.Count);
            if (bhulist != null && bhulist.Count > 0)
            {
                DateTime dtnow = DateTime.Now;
                Console.WriteLine(dtnow.ToString());
                foreach (var b in bhulist)
                {
                    BonusAction bac = BonusAction.Activity;
                    string reason = "";

                    if (b.BonusAction == BonusAction.Gift_Redu)
                    {
                        bac = BonusAction.Others;
                        reason = "礼品兑换积分退还";
                    }
                    else if (b.BonusAction == BonusAction.Activity_Redu)
                    {
                        bac = BonusAction.Activity_Redu_Return;
                        reason = "积分参加活动退还";
                    }
                    else if (b.BonusAction == BonusAction.ParkFee_Redu)
                    {
                        bac = BonusAction.ParkFee_Redu_Return;
                        reason = "积分抵停车费退还";
                    }
                    else if (b.BonusAction == BonusAction.Lottery_Redu)
                    {
                        bac = BonusAction.Others;
                        reason = "抽奖积分兑换退还";
                    }
                    if (!string.IsNullOrEmpty(reason))
                    {
                        var res = await BonusService.ModifyVipBonus(new BonusPostRequest()
                        {
                            MallID = b.MallID,
                            Bonus = Math.Abs(b.Bonus),
                            BonusTime = dtnow,
                            UserID = b.UserID,
                            Reason = reason,
                            RefID = b.RefID,
                            BonusAction = bac,
                        });
                        Console.WriteLine(res.Code + res.Message);
                    }

                }
            }

        }
        /// <summary>
        /// 天猫积分刷
        /// </summary>
        /// <returns></returns>
        public static async Task SwapTMallCard()
        {
            var mallid = 11078;
            List<long> uidlist = new List<long>();
            uidlist.Add(60691985);
            uidlist.Add(60662547);
            uidlist.Add(60662311);
            uidlist.Add(60661556);
            uidlist.Add(60703565);
            uidlist.Add(60661556);
            uidlist.Add(60661556);

            var mallcardsnslist = await mallCardSNSRepo.GetListAsync(t => t.MallID == mallid && t.SNSType == Mall.Enum.SNSType.TMall && t.Status == Mall.Enum.Status.Normal);
            Console.WriteLine(mallcardsnslist.Count);
            if (mallcardsnslist != null && mallcardsnslist.Count > 0)
            {

                foreach (var mcs in mallcardsnslist)
                {
                    Console.WriteLine(mcs.UserID);
                    await MallCardSNSTaskBusiness.AddTask(new Entity.Task.MallCardSNSTask() { UserID = mcs.UserID, Act = 2, MallID = mcs.MallID });
                }
            }
        }
        public static async Task Delete10367()
        {
            await userRepo.UpdateManyAsync(t => t.MallID == 10244 && t.Status == Mall.Enum.Status.Deleted && t.Mobile != null && t.Mobile != "", UserRepo.Update.Set("Status", Mc.Mall.Enum.Status.Normal).Set("UpdateTime", DateTime.Now));
            //await mallCardRepo.UpdateManyAsync(t => t.MallID == 10367 && t.Status == Mall.Enum.Status.Freezed, MallCardRepo.Update.Set("Status", Mall.Enum.Status.Deleted));
        }

        public static async Task SwapMallCardSetting()
        {
            await mallCardSettingRepo.UpdateManyAsync(t => t.IsThirdCRM == true, MallCardSettingRepo.Update.Set("CRMType", 2));
        }

        /// <summary>
        /// 新天地小程序积分合并错误
        /// </summary>
        /// <returns></returns>
        public static async Task SwapxtdBonus()
        {
            DateTime dt = DateTime.Parse("2019-06-13");
            var blist = await bonusHistoryUserRepo.GetListAsync(t => t.MallID == 10743 && t.BonusAction == BonusAction.MergeMallCard && t.CreateTime < dt);
            if (blist != null)
            {
                Console.WriteLine("total:" + blist.Count);
                var reduce = "会员合并,减少积分";
                var add = "会员合并,增加积分";
                var bhulist = blist.Where(t => t.Desc == add).ToList();
                if (bhulist != null && bhulist.Count > 0)
                {
                    Console.WriteLine("total_add:" + bhulist.Count);
                    foreach (var b in bhulist)
                    {
                        Console.WriteLine(b.ID);
                        var dolist = blist.Where(t => t.CardNo == b.CardNo).ToList();

                        var reduceBonus = dolist.Where(t => t.Desc == reduce).FirstOrDefault();
                        var addBonus = dolist.Where(t => t.Desc == add).FirstOrDefault();

                        if (reduceBonus == null || addBonus == null)
                        {
                            continue;
                        }

                        var reduceMallCard = await mallCardRepo.GetAsync(t => t.UID == reduceBonus.UserID && t.Status == Mall.Enum.Status.Normal && t.IsBindUser == true);
                        if (reduceMallCard == null)
                        {
                            Console.WriteLine("reducemallcard is null" + reduceMallCard.ID);
                            continue;
                        }
                        reduceBonus.CardNo = reduceMallCard.CardNo;
                        reduceBonus.OpenCardNo = reduceMallCard.RefID;
                        reduceBonus.Mobile = reduceMallCard.Mobile;

                        addBonus.Bonus = -reduceBonus.Bonus;

                        await bonusHistoryUserRepo.UpdateOneAsync(t => t.ID == reduceBonus.ID, BonusHistoryUserRepo.Update.Set("CardNo", reduceBonus.CardNo).Set("OpenCardNo", reduceBonus.OpenCardNo).Set("Mobile", reduceBonus.Mobile));
                        await bonusHistoryUserRepo.UpdateOneAsync(t => t.ID == addBonus.ID, BonusHistoryUserRepo.Update.Set("Bonus", addBonus.Bonus));

                    }
                }
            }
        }
        /// <summary>
        /// 新天地小程序积分合并错误返还
        /// </summary>
        /// <returns></returns>
        public static async Task SwapxtdBonusReturn()
        {
            DateTime dt = DateTime.Parse("2019-06-13");
            var blist = await bonusHistoryUserRepo.GetListAsync(t => t.MallID == 10743 && t.BonusAction == BonusAction.MergeMallCard && t.CreateTime < dt);
            if (blist != null)
            {
                var orderblist = blist.OrderBy(t => t.ID).ToList();
                int num = 0;
                for (var i = 0; i < orderblist.Count; i++)
                {
                    num++;
                    if (num == 2)
                    {
                        var reduce = orderblist[i - 1];
                        var add = orderblist[i];
                        await bonusHistoryUserRepo.UpdateOneAsync(t => t.MallID == reduce.MallID && t.UserID == reduce.UserID && t.BonusAction == BonusAction.Others && t.Desc == "会员合并,积分返还会原账户", BonusHistoryUserRepo.Update.Set("Desc", "会员合并,积分返还原账户"));
                        await bonusHistoryUserRepo.UpdateOneAsync(t => t.MallID == add.MallID && t.UserID == add.UserID && t.BonusAction == BonusAction.Others && t.Desc == "会员合并,积分返还会原账户", BonusHistoryUserRepo.Update.Set("Desc", "会员合并,积分返还原账户"));
                        num = 0;
                        Console.WriteLine(reduce.ID);
                        Console.WriteLine(add.ID);
                        continue;
                        if (reduce.ID != 54076817)
                        {
                            var addRequest = new BonusPostRequest()
                            {
                                MallID = reduce.MallID,
                                Bonus = -reduce.Bonus,
                                BonusAction = BonusAction.Others,
                                BonusTime = DateTime.Now,
                                UserID = reduce.UserID,
                                RefID = add.UserID + "_" + reduce.UserID,
                                Reason = "会员合并,积分返还原账户"
                            };
                            await BonusService.ModifyVipBonus(addRequest);
                        }
                        if (reduce.ID != 54076819)
                        {
                            var reduceRequest = new BonusPostRequest()
                            {
                                MallID = add.MallID,
                                Bonus = -add.Bonus,
                                BonusAction = BonusAction.Others,
                                BonusTime = DateTime.Now,
                                UserID = add.UserID,
                                RefID = reduce.UserID + "_" + add.UserID,
                                Reason = "会员合并,积分返还原账户"
                            };
                            await BonusService.ModifyVipBonus(reduceRequest);
                        }
                        num = 0;
                        Console.WriteLine(reduce.ID);
                        Console.WriteLine(add.ID);

                        //break;
                    }
                }
            }
        }

        public static async Task SwapxtdBonusReturn2(long aid, long rid)
        {
            var rducebhu = await bonusHistoryUserRepo.GetAsync(t => t.ID == rid);
            var addbhu = await bonusHistoryUserRepo.GetAsync(t => t.ID == aid);
            double reducebonus = 0;
            var addmallcard = await mallCardRepo.GetAsync(t => t.UID == addbhu.UserID && t.Status == Mall.Enum.Status.Normal && t.IsBindUser == true);
            if (addmallcard.Bonus >= addbhu.Bonus)
            {
                reducebonus = addbhu.Bonus;
            }
            else
            {
                reducebonus = addmallcard.Bonus;
            }
            var reduceRequest = new BonusPostRequest()
            {
                MallID = addbhu.MallID,
                Bonus = -reducebonus,
                BonusAction = BonusAction.Others,
                BonusTime = DateTime.Now,
                UserID = addbhu.UserID,
                RefID = rducebhu.UserID + "_" + addbhu.UserID,
                Reason = "会员合并,积分返还原账户"
            };
            await BonusService.ModifyVipBonus(reduceRequest);

            //if (reducebonus - addbhu.Bonus != 0)
            //{
            //    var reduceRequest1 = new BonusPostRequest()
            //    {
            //        MallID = rducebhu.MallID,
            //        Bonus = reducebonus - addbhu.Bonus,
            //        BonusAction = BonusAction.Others,
            //        BonusTime = DateTime.Now,
            //        UserID = rducebhu.UserID,
            //        RefID = rducebhu.UserID + "_" + addbhu.UserID + "_return",
            //        Reason = "会员合并,积分返还原账户调整"
            //    };
            //    await BonusService.ModifyVipBonus(reduceRequest1);
            //}
        }
        /// <summary>
        /// 长沙ifs数据检查
        /// </summary>
        /// <returns></returns>
        public static async Task CheckIFS()
        {
            var mallid = 10118;
            //var userlist = await userRepo.GetListAsync(t => t.MallID == mallid && t.Status == Mall.Enum.Status.Normal, includeFieldExp: t => new { t.ID, t.Mobile });
            var mallcardlist = await mallCardRepo.GetListAsync(t => t.MallID == mallid && t.Status == Mall.Enum.Status.Normal && t.IsBindUser == true, includeFieldExp: t => new { t.ID, t.Mobile, t.UID });
            var errmclist = mallcardlist.GroupBy(t => new { t.Mobile, t.MallID }).Select(x => new { x.Key.Mobile, ct = x.Count() }).Where(t => t.ct > 1).ToList();
            foreach (var e in errmclist)
            {
                Console.WriteLine(e.Mobile);
            }

            //Console.WriteLine("dic total:" + diclist.Count);
            //foreach (var u in userlist)
            //{
            //    if (diclist.Keys.Contains(u.ID))
            //    {
            //        var mobile = diclist[u.ID];
            //        if (u.Mobile != mobile)
            //        {
            //            Console.WriteLine(u.ID + "---" + u.Mobile);
            //        }
            //    }
            //}
        }

        public static async Task RefreshPosTicketBonus11139()
        {
            var list = await posTicketBonusRepo.GetListAsync(t => t.MallID == 10435 && t.DelStatus == Mall.Enum.Status.Normal && t.Status == Mall.Enum.PosTicketBonusStatus.Approved, null, sortExp: x => x.ID, sortType: SortType.Descending, limit: 10000);
            if (list != null && list.Count > 0)
            {
                foreach (var item in list)
                {
                    PosTicketBonus entity = new PosTicketBonus()
                    {
                        MallID = 11139,
                        MallName = "拍照积分测试商场-勿动",
                        UID = 63565564,
                        Mobile = "18900000001",
                        PosTicketPhotoList = item.PosTicketPhotoList
                    };
                    await posTicketBonusRepo.InsertAsync(entity);
                }
            }
        }

        public static async Task addReceiptDiscernTask11139()
        {
            long stid = 31785424;
            long endid = 31908518;

            long idstart = stid;
            do
            {

                var listre = await eventBusTaskRepo.GetListAsync(t => t.BusinessType == 4 && t.MallID == 10435 && t.ProcessState == ProcessState.Fail && t.CreateTime >= DateTime.Parse("2019-07-21 17:36:50") && t.CreateTime < DateTime.Parse("2019-07-22 17:18:00") && t.ID > stid, sortExp: t => t.ID, sortType: SortType.Ascending, limit: 5);
                if (listre != null && listre.Count > 0)
                {
                    idstart = listre.LastOrDefault().ID;
                }
                else
                {
                    break;
                }
                foreach (var s in listre)
                {
                    Console.WriteLine(s.ID);
                    await eventBusTaskRepo.UpdateOneAsync(t => t.ID == s.ID, EventBusTaskRepo.Update.Set("RunNumber", 0).Set("ProcessState", ProcessState.NotProcess));
                }
                System.Threading.Thread.Sleep(10000);
            }
            while (true);
            return;
            var list = await posTicketBonusRepo.GetListAsync(t => t.MallID == 11139 && t.DelStatus == Mall.Enum.Status.Normal);
            if (list != null && list.Count > 0)
            {
                foreach (var item in list)
                {
                    //写入异步任务 (小票识别任务)
                    await eventBusTaskRepo.InsertAsync(new Entity.Task.EventBusTask()
                    {
                        RefID = item.ID,
                        MallID = item.MallID,
                        BusinessType = 4,
                        BusinessChannel = 1
                    });
                }
            }
        }

        /// <summary>
        /// 刷人脸错误绑定数据
        /// </summary>
        /// <returns></returns>
        public static async Task RefreshMallFace10229()
        {
            //2019-07-03 19:51:17
            DateTime endTime = Convert.ToDateTime("2019-07-04 00:00:00");
            var mallFaceList = await mallFaceRepo.GetListAsync(t => t.MallID == 10229 && t.CreateTime <= endTime && t.Status == Mall.Enum.Status.Normal);
            Console.WriteLine("MallFaceList Count：" + mallFaceList.Count);
            var baseFaceIDList = mallFaceList.Select(t => new { t.BaseFaceID, t.FaceImg }).ToList();
            Console.WriteLine("BaseFaceIDList Group Count：" + mallFaceList.Count);
            List<string> errorList = new List<string>();
            int successNember = 0;
            if (baseFaceIDList != null && baseFaceIDList.Count > 0)
            {
                foreach (var item in baseFaceIDList)
                {
                    try
                    {
                        var matchFace = MallCardHelper.MallCardOutSideHelper.MatchFaceId(new MVip.Contract.Param.MatchFaceIdParam() { MallID = 10229, pictures = new List<string>() { item.FaceImg } });
                        if (matchFace != null && matchFace.Code == 1)
                        {
                            if (matchFace.Data != null && !string.IsNullOrEmpty(matchFace.Data.BaseFaceID))
                            {
                                successNember = successNember + 1;
                                Console.WriteLine("Success");
                                await mallFaceRepo.FindOneAndUpdateAsync(t => t.MallID == 10229 && t.BaseFaceID == item.BaseFaceID && t.FaceID == item.BaseFaceID, MallFaceRepo.Update.Set(t => t.BaseFaceID, matchFace.Data.BaseFaceID).Set(t => t.FaceID, matchFace.Data.BaseFaceID));
                                await mallFaceRepo.FindOneAndUpdateAsync(t => t.MallID == 10229 && t.BaseFaceID == item.BaseFaceID && t.FaceID != item.BaseFaceID, MallFaceRepo.Update.Set(t => t.BaseFaceID, matchFace.Data.BaseFaceID));
                                await mallBaseFaceRepo.FindOneAndUpdateAsync(t => t.MallID == 10229 && t.BaseFaceID == item.BaseFaceID, MallBaseFaceRepo.Update.Set(t => t.BaseFaceID, matchFace.Data.BaseFaceID));
                            }
                        }
                        else
                        {
                            errorList.Add(item.BaseFaceID);
                            Console.WriteLine("Error: " + matchFace + "BaseFaceID :" + item.BaseFaceID);
                            //Console.WriteLine("Error; " + item.BaseFaceID + " Code：" + matchFace.Code + " Message：" + matchFace.Message);
                        }
                    }
                    catch (Exception ex)
                    {
                        throw ex;
                        Console.WriteLine("系统异常：" + ex.Message);
                    }
                }
            }

            Console.WriteLine("Success Count：" + successNember);
            Console.WriteLine("Error BaseFaceID List：" + errorList);
            Console.WriteLine("Over");
        }

        /// <summary>
        /// 刷拍照积分 IsMcOutSource 字段 商场 11139
        /// </summary>
        /// <returns></returns>
        public static async Task RefreshPTBonusIsMcOutSource11139()
        {
            await posTicketBonusRepo.UpdateManyAsync(t => t.MallID == 11139 && t.DelStatus == Mall.Enum.Status.Normal, PosTicketBonusRepo.Update.Set(t => t.IsMcOutSource, true));
        }

        public static async Task RefreshReceiptVerifyTask()
        {
            var taskList = await receiptVerifyTaskRepo.GetListAsync(t => t.ID > 0);
            Console.WriteLine("TaskList Count：" + taskList.Count);
            var groupList = taskList.GroupBy(t => t.RefID).Where(t => t.Count() > 1).Select(t => t.Key).ToList();
            Console.WriteLine("Group Task Count：" + groupList.Count);
            int updateTaskNumber = 0;
            foreach (var item in groupList)
            {
                Console.WriteLine("PosTicketBonusID：" + item);
                var tasks = await receiptVerifyTaskRepo.GetListAsync(t => t.RefID == item, sortExp: t => t.ID, sortType: SortType.Ascending, readPreference: ReadPreference.PrimaryPreferred);
                if (tasks != null && tasks.Count == 2)
                {
                    await receiptVerifyTaskRepo.FindOneAndDeleteAsync(t => t.ID == tasks[1].ID, writeConcern: WriteConcern.Acknowledged);
                    await receiptVerifyRecordRepo.UpdateManyAsync(t => t.PosTicketBonusID == item && (t.ReceiptVerifyStatus == ReceiptVerifyStatus.Approved || t.ReceiptVerifyStatus == ReceiptVerifyStatus.Reject), ReceiptVerifyRecordRepo.Update.Set(t => t.TaskNO, tasks[0].TaskNO), writeConcern: WriteConcern.Acknowledged);
                    var rvRecordCount = await receiptVerifyRecordRepo.CountAsync(t => t.PosTicketBonusID == item && (t.ReceiptVerifyStatus == ReceiptVerifyStatus.Approved || t.ReceiptVerifyStatus == ReceiptVerifyStatus.Reject), readPreference: ReadPreference.PrimaryPreferred);
                    await receiptVerifyTaskRepo.FindOneAndUpdateAsync(t => t.ID == tasks[0].ID, ReceiptVerifyTaskRepo.Update.Set("ReceiptVerifyNumber", rvRecordCount).Set("SyncTimes", 0).Set("LockSate", 0).Set("RunNumber", 0).Set("SyncState", SyncState.Processing));
                    updateTaskNumber++;
                }
            }
            Console.WriteLine("Update Task Count：" + updateTaskNumber);
            Console.WriteLine("Over");
        }

        public static async Task InsertText(long mallID)
        {
            for (int i = 150; i < 250; i++)
            {
                var test = await testRepo.GetAsync(t => t.MallID == i, readPreference: ReadPreference.PrimaryPreferred);
                if (test == null)
                {
                    await testRepo.InsertAsync(new Entity.Test() { MallID = i });
                }

                var test1 = await testRepo.GetAsync(t => t.MallID == i, readPreference: ReadPreference.PrimaryPreferred);
                if (test1 == null)
                {
                    await testRepo.InsertAsync(new Entity.Test() { MallID = i });
                }
            }
        }
        /// <summary>
        /// 天猫会员清洗
        /// </summary>
        /// <returns></returns>
        public static async Task RefreshTmall()
        {
            var tmallSum = 0;
            bool isover = true;
            long _id = 0;
            List<long> mallidlst = new List<long>() { 10024, 10057, 11147 };
            //await mallCardSNSRepo.UpdateManyAsync(t => mallidlst.Contains(t.MallID) && t.Status == Mall.Enum.Status.Deleted, MallCardSNSRepo.Update.Set("Status", Mc.Mall.Enum.Status.Normal));
            //return;
            do
            {
                var mallcardsnslist = await mallCardSNSRepo.GetListAsync(t => mallidlst.Contains(t.MallID) && t.UserID > 0 && t.SNSType == Mall.Enum.SNSType.TMall && t.ID > _id && t.Status == Mall.Enum.Status.Normal, includeFieldExp: t => new { t.UserID, t.RefID, t.MallID }, sortExp: t => t.ID, sortType: SortType.Ascending, limit: 1000, hint: "MallID_-1_UserID_-1_SNSType_-1");
                if (mallcardsnslist != null && mallcardsnslist.Count > 0)
                {
                    Console.WriteLine(mallcardsnslist.Count);
                    _id = mallcardsnslist.Last().ID;

                    foreach (var m in mallcardsnslist)
                    {
                        var usersnsinfo = await userSNSInfoRepo.GetAsync(t => t.MallID == m.MallID && t.UserID == m.UserID && t.OauthID == m.RefID && t.SNSEnum != Mall.Enum.SNSType.TMall && t.Status == Mall.Enum.Status.Normal);
                        if (usersnsinfo != null)
                        {
                            await mallCardSNSRepo.UpdateOneAsync(t => t.ID == m.ID, MallCardSNSRepo.Update.Set("Status", Mc.Mall.Enum.Status.Deleted).Set("UpdateTime", DateTime.Now));
                            tmallSum++;
                        }
                    }
                }
                else
                {
                    isover = false;
                }

            } while (isover);
            Console.WriteLine("tmall mallcard sum:" + tmallSum);
        }
        /// mini小程序openid处理
        /// </summary>
        /// <returns></returns>
        public static async Task RefreshMini()
        {
            long mallid = 10008;
            var usilist = await userSNSInfoRepo.GetListAsync(t => t.MallID == mallid && t.Status == Mall.Enum.Status.Normal && t.SNSEnum == Mall.Enum.SNSType.WeChatMiniProgram, includeFieldExp: t => new { t.ID, t.MallID, t.UserID });
            if (usilist != null && usilist.Count > 0)
            {
                foreach (var u in usilist)
                {
                    var haswx = await userSNSInfoRepo.ExistsAsync(t => t.MallID == u.MallID && t.UserID == u.UserID && t.Status == Mall.Enum.Status.Normal && t.SNSEnum == Mall.Enum.SNSType.WeiXin);
                    if (!haswx)
                    {
                        var user = await userRepo.GetAsync(t => t.ID == u.UserID);
                        if (user != null)
                        {
                            await UserAuthService.LoginOut(user.Token);
                            await userSNSInfoRepo.UpdateOneAsync(t => t.ID == u.ID, UserSNSInfoRepo.Update.Set("Status", Mall.Enum.Status.Deleted));
                        }
                    }
                }
            }
        }

        public static async Task RefreshMallcardSNS()
        {
            List<long> mallidlst = new List<long>() { 10024, 10057, 11147 };
            var mallcardsnslist = await mallCardSNSRepo.GetListAsync(t => mallidlst.Contains(t.MallID) && t.SNSType == Mall.Enum.SNSType.TMall && t.Status == Mall.Enum.Status.Normal, includeFieldExp: t => new { t.MallID, t.UserID });

            if (mallcardsnslist != null && mallcardsnslist.Count > 0)
            {
                foreach (var msns in mallcardsnslist)
                {
                    #region 触发通知第三方平台积分变更
                    //await CRMSubject.MallCardNotify(new MallCardNotifyRequest() { Act = 2, UserID = userID, MallID = mallID, Bonus = res.Data.GetBonus, RefID = refid });
                    await MallCardSNSTaskBusiness.AddTask(new Entity.Task.MallCardSNSTask() { Act = 2, UserID = msns.UserID, MallID = msns.MallID });
                    #endregion
                }
            }
        }

        public static async Task<string> RefreshDouyinMallCardSNS(long mallID = 0)
        {
            int total = 0, inserted = 0, skipExists = 0, skipNoMallCard = 0;
            long _id = 0;
            bool isover = true;
            var snsType = Mall.Enum.SNSType.DouyinByLaike;

            do
            {
                var list = await douyinUserSNSInfoRepo.GetListAsync(
                    t => t.Status == Mall.Enum.Status.Normal && t.ID > _id
                         && (mallID == 0 || t.MallID == mallID),
                    includeFieldExp: t => new { t.ID, t.UserID, t.OpenId, t.MallID },
                    sortExp: t => t.ID, sortType: SortType.Ascending,
                    limit: 1000);

                if (list != null && list.Count > 0)
                {
                    _id = list.Last().ID;
                    foreach (var item in list)
                    {
                        total++;
                        var existing = await mallCardSNSRepo.GetAsync(item.MallID, item.UserID, snsType);
                        if (existing != null)
                        {
                            skipExists++;
                            continue;
                        }
                        var mallCard = await mallCardRepo.GetAsync(
                            t => t.MallID == item.MallID && t.UID == item.UserID
                                 && t.IsBindUser == true && t.Status == Mall.Enum.Status.Normal,
                            includeFieldExp: t => new { t.ID });
                        if (mallCard == null)
                        {
                            skipNoMallCard++;
                            continue;
                        }
                        await mallCardSNSRepo.InsertAsync(new MallCardSNS()
                        {
                            RefID = item.OpenId,
                            MallID = item.MallID,
                            UserID = item.UserID,
                            OpenID = item.OpenId,
                            SNSType = snsType,
                        });
                        inserted++;
                    }
                }
                else { isover = false; }
            } while (isover);

            var msg = $"Total:{total}, Inserted:{inserted}, Skipped(Exists):{skipExists}, Skipped(NoMallCard):{skipNoMallCard}";
            Console.WriteLine(msg);
            return msg;
        }

        public static async Task RefreshUserAndMallCardBy10345()
        {
            DateTime updateTime = Convert.ToDateTime("2019-09-04 00:00:00");
            //DateTime date = Convert.ToDateTime("2019-09-04 00:00:00");
            var userList = await userRepo.GetListAsync(t => t.MallID == 10345 && t.Status == Mall.Enum.Status.Normal, includeFieldExp: t => new { t.ID, t.Mobile, t.Token });
            if (userList == null || userList.Count == 0)
            {
                Console.WriteLine("UserList Is Not Data");
                return;
            }
            Console.WriteLine("User Count：" + userList.Count);
            var groupList = userList.GroupBy(t => t.Mobile).Where(t => t.Count() > 1).Select(t => t.Key).ToList();
            Console.WriteLine("Group User Count：" + groupList.Count);
            int updateUserNumber = 0;
            foreach (var item in groupList)
            {
                Console.WriteLine("User Mobile：" + item);
                var users = userList.Where(t => t.Mobile == item).OrderByDescending(t => t.ID).ToList();
                if (users != null && users.Count >= 2)
                {
                    var user = users[0];
                    users = users.Where(t => t.ID != user.ID).ToList();

                    foreach (var u in users)
                    {
                        await userSNSInfoRepo.FindOneAndUpdateAsync(t => t.MallID == 10345 && t.UserID == u.ID && t.Status == Mall.Enum.Status.Normal, UserSNSInfoRepo.Update.Set(t => t.Status, Mall.Enum.Status.Deleted).Set(t => t.UpdateTime, updateTime));
                        await userRepo.FindOneAndUpdateAsync(t => t.ID == u.ID, UserRepo.Update.Set(t => t.Status, Mall.Enum.Status.Deleted).Set(t => t.UpdateTime, updateTime).Set(t => t.Updator, "MallCoo"));
                        await mallCardRepo.UpdateManyAsync(t => t.UID == u.ID, MallCardRepo.Update.Set(t => t.Status, Mall.Enum.Status.Deleted).Set(t => t.UpdateTime, updateTime).Set(t => t.Updator, "MallCoo"));
                        await UserAuthService.LoginOut(u.Token);
                    }

                    updateUserNumber++;
                }
            }

            var mallcardList = await mallCardRepo.GetListAsync(t => t.MallID == 10345 && t.Status == Mall.Enum.Status.Normal && t.IsBindUser, includeFieldExp: t => new { t.ID, t.UID, t.Mobile });
            if (mallcardList == null || mallcardList.Count == 0)
            {
                Console.WriteLine("MallCardList Is Not Data");
                return;
            }
            Console.WriteLine("MallCard Count：" + mallcardList.Count);
            var mallCardGroupList = mallcardList.GroupBy(t => t.Mobile).Where(t => t.Count() > 1).Select(t => t.Key).ToList();
            Console.WriteLine("Group MallCard Count：" + mallCardGroupList.Count);
            int updateMallCardNumber = 0;
            foreach (var item in mallCardGroupList)
            {
                Console.WriteLine("MallCard Mobile：" + item);
                var mallCards = mallcardList.Where(t => t.Mobile == item).OrderByDescending(t => t.ID).ToList();
                if (mallCards != null && mallCards.Count >= 2)
                {
                    var mallCard = mallCards[0];
                    mallCards = mallCards.Where(t => t.ID != mallCard.ID).ToList();

                    foreach (var m in mallCards)
                    {
                        await mallCardRepo.FindOneAndUpdateAsync(t => t.ID == m.ID, MallCardRepo.Update.Set(t => t.Status, Mall.Enum.Status.Deleted).Set(t => t.UpdateTime, updateTime).Set(t => t.Updator, "MallCoo"));
                    }

                    updateMallCardNumber++;
                }
            }

            Console.WriteLine("Delete User Count：" + updateUserNumber);
            Console.WriteLine("Delete MallCard Count" + updateMallCardNumber);
            Console.WriteLine("Over");
        }
        public static async Task Refreshyintai()
        {
            var pc = await projectConfigRepo.GetAsync(t => t.IDList.Contains(10863));
            if (pc != null)
            {
                await userRepo.UpdateManyAsync(t => t.MallID == 10863 && t.ProjectType != pc.ID, UserRepo.Update.Set("ProjectType", pc.ID));
                await mallCardRepo.UpdateManyAsync(t => t.MallID == 10863 && t.ProjectType != pc.ID, MallCardRepo.Update.Set("ProjectType", pc.ID));
            }
        }

        /// <summary>
        /// 删除OpenID为字符串null的数据并登出用户
        /// </summary>
        /// <returns></returns>
        public static async Task RefreshOpenIDIsNullUserSNSInfo()
        {
            var usilist = await userSNSInfoRepo.GetListAsync(t => t.OauthID == "null" && t.Status == Mall.Enum.Status.Normal, includeFieldExp: t => new { t.ID, t.MallID, t.UserID });
            Console.WriteLine("UserSNSInfo Count：" + usilist.Count);
            if (usilist != null && usilist.Count > 0)
            {
                foreach (var u in usilist)
                {
                    var user = await userRepo.GetAsync(t => t.ID == u.UserID && t.Status == Mall.Enum.Status.Normal, readPreference: ReadPreference.PrimaryPreferred);
                    if (user != null)
                    {
                        await UserAuthService.LoginOut(user.Token);
                        await userSNSInfoRepo.UpdateOneAsync(t => t.ID == u.ID, UserSNSInfoRepo.Update.Set(t => t.Status, Mall.Enum.Status.Deleted));
                    }
                }
            }

            var wxOpenidAndMimiList = await wXOpenidAndMimiRepo.GetListAsync(t => t.OpenID == "null" && t.Status == Mall.Enum.Status.Normal);
            Console.WriteLine("WXOpenIDAndMimi OpenID Count：" + wxOpenidAndMimiList.Count);
            if (wxOpenidAndMimiList != null && wxOpenidAndMimiList.Count > 0)
            {
                var idList = wxOpenidAndMimiList.Select(t => t.ID).ToList();
                await wXOpenidAndMimiRepo.UpdateManyAsync(t => idList.Contains(t.ID), WXOpenidAndMimiRepo.Update.Set(t => t.Status, Mall.Enum.Status.Deleted));
            }

            var wxMimiOpenIDList = await wXOpenidAndMimiRepo.GetListAsync(t => t.MiniOpenID == "null" && t.Status == Mall.Enum.Status.Normal);
            Console.WriteLine("WXOpenIDAndMimi MiniOpenID Count：" + wxMimiOpenIDList.Count);
            if (wxMimiOpenIDList != null && wxMimiOpenIDList.Count > 0)
            {
                foreach (var item in wxMimiOpenIDList)
                {
                    var userSNSInfo = await userSNSInfoRepo.GetAsync(t => t.OauthID == item.OpenID && t.Status == Mall.Enum.Status.Normal, includeFieldExp: t => new { t.ID, t.MallID, t.UserID });
                    if (userSNSInfo != null)
                    {
                        var user = await userRepo.GetAsync(t => t.ID == userSNSInfo.UserID && t.Status == Mall.Enum.Status.Normal, readPreference: ReadPreference.PrimaryPreferred);
                        if (user != null)
                        {
                            await UserAuthService.LoginOut(user.Token);
                            await userSNSInfoRepo.UpdateOneAsync(t => t.ID == userSNSInfo.ID, UserSNSInfoRepo.Update.Set(t => t.Status, Mall.Enum.Status.Deleted));
                        }
                    }
                }

                var idList = wxMimiOpenIDList.Select(t => t.ID).ToList();
                await wXOpenidAndMimiRepo.UpdateManyAsync(t => idList.Contains(t.ID), WXOpenidAndMimiRepo.Update.Set(t => t.Status, Mall.Enum.Status.Deleted));
            }

            Console.WriteLine("Over");
        }
        public static async Task Check11115()
        {
            var mclist = await mallCardRepo.GetListAsync(t => t.MallID == 10863 && t.Status == Mall.Enum.Status.Normal && t.IsBindUser == true, includeFieldExp: t => new { t.ID, t.Mobile, t.UpdateTime });
            //var bhGroupList = bhList.GroupBy(t => new { t.MallID, t.UserID }).Select(x => new { x.Key.MallID, x.Key.UserID, AmountTotal = x.Sum(t => t.Amount) }).ToList();
            var groupmclist = mclist.GroupBy(t => new { t.Mobile }).Select(x => new { x.Key.Mobile, count = x.Count() });
            var list = groupmclist.Where(t => t.count > 1).ToList();
            Console.WriteLine("Count:" + list.Count);
            list.ForEach(t => Console.WriteLine(t.Mobile));

        }

        public static async Task RefreshConsumeBonusBy11196()
        {
            DateTime startTime = Convert.ToDateTime("2019-10-30 10:22:00");
            DateTime endTime = Convert.ToDateTime("2019-10-30 14:32:30");
            Console.WriteLine("Start");
            await consBonusHistoryRepo.DeleteManyAsync(t => t.MallID == 11196 && t.CreateTime >= startTime && t.CreateTime <= endTime);
            var consumeList = await consumeRepo.GetListAsync(t => t.MallID == 11196 && t.CreateTime >= startTime && t.CreateTime <= endTime);
            Console.WriteLine("Consume Count：" + consumeList.Count);
            if (consumeList != null && consumeList.Count > 0)
            {
                foreach (var item in consumeList)
                {
                    var eventbt = await eventBusTaskRepo.GetAsync(t => t.MallID == item.MallID && t.RefID == item.ID);
                    if (eventbt == null)
                    {
                        //加入任务列表
                        EventBusTask ebtEntity = new EventBusTask()
                        {
                            RefID = item.ID,
                            ExternalRefID = item.RefID,
                            ProcessState = ProcessState.NotProcess,
                            BusinessType = 1,
                            BusinessChannel = item.ConsBonusOrigin.GetValue(),
                            MallID = item.MallID,
                        };

                        await eventBusTaskRepo.InsertAsync(ebtEntity);
                    }
                }
            }

            Console.WriteLine("Over");
        }
        public static async Task YinTai()
        {
            var pc = await projectConfigRepo.GetAsync(t => t.ID == 15798);
            var mallidlist = pc.IDList;
            foreach (var m in mallidlist)
            {
                Console.WriteLine("start mallid:" + m);
                var maclist = await mallCardRepo.GetListAsync(t => t.MallID == m && t.IsBindUser == true && t.Status == Mall.Enum.Status.Normal, includeFieldExp: t => new { t.Mobile, t.ID });
                //var bhGroupList = bhList.GroupBy(t => new { t.MallID, t.UserID }).Select(t => new { t.Key.MallID, t.Key.UserID, StartTime = t.Min(x => x.CreateTime) }).ToList();
                var gmclist = maclist.GroupBy(t => new { t.Mobile }).Select(t => new { m = t.Key.Mobile, c = t.Count() });
                var listmc = gmclist.Where(t => t.c > 1).ToList();
                Console.WriteLine("num sum:" + listmc.Count());
                foreach (var l in listmc)
                {
                    Console.WriteLine(l.m);
                    var selectmc = maclist.Where(t => t.Mobile == l.m).ToList();
                    if (selectmc != null && selectmc.Count > 1)
                    {
                        for (var i = 1; i < selectmc.Count; i++)
                        {
                            Console.WriteLine("delete mallcardid:" + selectmc[i].ID);
                            await mallCardRepo.UpdateOneAsync(t => t.ID == selectmc[i].ID, MallCardRepo.Update.Set("Status", Mall.Enum.Status.Deleted).Set("UpdateTime", DateTime.Now).Set("Updator", "qbupdate"));
                        }
                    }
                }
            }

            //var jsonStr = "[{\"Mobile\":\"15968120678\",\"MallID\":11115},{\"Mobile\":\"13936626970\",\"MallID\":11198},{\"Mobile\":\"18767156570\",\"MallID\":11117},{\"Mobile\":\"15158133176\",\"MallID\":11117},{\"Mobile\":\"18003604470\",\"MallID\":11115},{\"Mobile\":\"18846138333\",\"MallID\":11198},{\"Mobile\":\"17605330267\",\"MallID\":11194},{\"Mobile\":\"18686999210\",\"MallID\":11198},{\"Mobile\":\"13858106622\",\"MallID\":11117},{\"Mobile\":\"13588308858\",\"MallID\":11209},{\"Mobile\":\"15005732339\",\"MallID\":11117},{\"Mobile\":\"15068616098\",\"MallID\":11198},{\"Mobile\":\"15858156549\",\"MallID\":11198},{\"Mobile\":\"15046529197\",\"MallID\":11198},{\"Mobile\":\"13206686158\",\"MallID\":11198},{\"Mobile\":\"15355478501\",\"MallID\":11115},{\"Mobile\":\"18930615162\",\"MallID\":11198},{\"Mobile\":\"18545860666\",\"MallID\":11198},{\"Mobile\":\"13958141319\",\"MallID\":11115},{\"Mobile\":\"18910182382\",\"MallID\":11198},{\"Mobile\":\"13566051383\",\"MallID\":11209},{\"Mobile\":\"13805886084\",\"MallID\":11115},{\"Mobile\":\"13780015180\",\"MallID\":11117},{\"Mobile\":\"15658150126\",\"MallID\":11117},{\"Mobile\":\"18645029269\",\"MallID\":11198},{\"Mobile\":\"15304632888\",\"MallID\":11198},{\"Mobile\":\"18858271037\",\"MallID\":11117},{\"Mobile\":\"15858255132\",\"MallID\":11213},{\"Mobile\":\"13738168977\",\"MallID\":11115},{\"Mobile\":\"15168173190\",\"MallID\":11196},{\"Mobile\":\"13738669037\",\"MallID\":11115},{\"Mobile\":\"15068189065\",\"MallID\":11117},{\"Mobile\":\"18745101001\",\"MallID\":11194},{\"Mobile\":\"15990195777\",\"MallID\":11117},{\"Mobile\":\"18745000480\",\"MallID\":11198},{\"Mobile\":\"18768120797\",\"MallID\":11194},{\"Mobile\":\"18961350780\",\"MallID\":11198},{\"Mobile\":\"13858030550\",\"MallID\":11117},{\"Mobile\":\"18003604470\",\"MallID\":11198},{\"Mobile\":\"13069725345\",\"MallID\":11117},{\"Mobile\":\"18258878155\",\"MallID\":11117},{\"Mobile\":\"13780015180\",\"MallID\":11196},{\"Mobile\":\"15858156549\",\"MallID\":11194},{\"Mobile\":\"13606539526\",\"MallID\":11117},{\"Mobile\":\"13067713916\",\"MallID\":11115},{\"Mobile\":\"18745719800\",\"MallID\":11198},{\"Mobile\":\"15925656775\",\"MallID\":11117},{\"Mobile\":\"17614629583\",\"MallID\":11198},{\"Mobile\":\"18201896962\",\"MallID\":11194},{\"Mobile\":\"13845066946\",\"MallID\":11198},{\"Mobile\":\"13738669037\",\"MallID\":10863},{\"Mobile\":\"17788582003\",\"MallID\":11117},{\"Mobile\":\"13820366916\",\"MallID\":11115},{\"Mobile\":\"18892662892\",\"MallID\":11194},{\"Mobile\":\"18757476695\",\"MallID\":11115},{\"Mobile\":\"13163652236\",\"MallID\":11198},{\"Mobile\":\"18094577398\",\"MallID\":11196},{\"Mobile\":\"13936665834\",\"MallID\":11198},{\"Mobile\":\"18945671349\",\"MallID\":11198},{\"Mobile\":\"13836030433\",\"MallID\":11198},{\"Mobile\":\"13661668772\",\"MallID\":11213},{\"Mobile\":\"13206655592\",\"MallID\":11198},{\"Mobile\":\"13868069360\",\"MallID\":11117},{\"Mobile\":\"18845162631\",\"MallID\":11198},{\"Mobile\":\"18057166902\",\"MallID\":11196},{\"Mobile\":\"13766822526\",\"MallID\":11198},{\"Mobile\":\"13820366916\",\"MallID\":11209},{\"Mobile\":\"15168173391\",\"MallID\":11115},{\"Mobile\":\"15804514208\",\"MallID\":11198},{\"Mobile\":\"18757476695\",\"MallID\":11209},{\"Mobile\":\"18758486165\",\"MallID\":11115},{\"Mobile\":\"13845106313\",\"MallID\":11198},{\"Mobile\":\"18957163927\",\"MallID\":11202},{\"Mobile\":\"13735509265\",\"MallID\":11117},{\"Mobile\":\"18145692928\",\"MallID\":11198},{\"Mobile\":\"13836106884\",\"MallID\":11198},{\"Mobile\":\"13588311125\",\"MallID\":11117},{\"Mobile\":\"15888811165\",\"MallID\":11117},{\"Mobile\":\"13777563375\",\"MallID\":11117},{\"Mobile\":\"13758273730\",\"MallID\":11117},{\"Mobile\":\"18606430820\",\"MallID\":11202},{\"Mobile\":\"15958844102\",\"MallID\":11209},{\"Mobile\":\"15004699958\",\"MallID\":11198},{\"Mobile\":\"18249131888\",\"MallID\":11117},{\"Mobile\":\"18846127124\",\"MallID\":11198},{\"Mobile\":\"13796016660\",\"MallID\":11198},{\"Mobile\":\"13606812111\",\"MallID\":11117},{\"Mobile\":\"15858234885\",\"MallID\":11117},{\"Mobile\":\"13777256836\",\"MallID\":11115},{\"Mobile\":\"13735814307\",\"MallID\":11117},{\"Mobile\":\"15945170565\",\"MallID\":11198},{\"Mobile\":\"15846009376\",\"MallID\":11198},{\"Mobile\":\"17303666056\",\"MallID\":11198},{\"Mobile\":\"18006601616\",\"MallID\":11117},{\"Mobile\":\"18606430820\",\"MallID\":11209},{\"Mobile\":\"18545548451\",\"MallID\":11198},{\"Mobile\":\"15158182285\",\"MallID\":11117},{\"Mobile\":\"18888709293\",\"MallID\":11204},{\"Mobile\":\"13758129897\",\"MallID\":11117},{\"Mobile\":\"13968089328\",\"MallID\":11117},{\"Mobile\":\"18042487673\",\"MallID\":11117},{\"Mobile\":\"13633612344\",\"MallID\":11198},{\"Mobile\":\"18202731091\",\"MallID\":11117},{\"Mobile\":\"13456709623\",\"MallID\":11198},{\"Mobile\":\"13895786119\",\"MallID\":11198},{\"Mobile\":\"18686869872\",\"MallID\":11198},{\"Mobile\":\"13206666818\",\"MallID\":11198},{\"Mobile\":\"13285902015\",\"MallID\":11115},{\"Mobile\":\"13857465782\",\"MallID\":11196},{\"Mobile\":\"13884351210\",\"MallID\":11117},{\"Mobile\":\"15858509877\",\"MallID\":11204},{\"Mobile\":\"13735810063\",\"MallID\":11117},{\"Mobile\":\"13718308301\",\"MallID\":11117},{\"Mobile\":\"13936696735\",\"MallID\":11198},{\"Mobile\":\"15869132151\",\"MallID\":11117},{\"Mobile\":\"13967130605\",\"MallID\":11117},{\"Mobile\":\"15268833604\",\"MallID\":11117},{\"Mobile\":\"15840958178\",\"MallID\":11198}]";
            //var mallcardlist = Newtonsoft.Json.JsonConvert.DeserializeObject<List<MallCard>>(jsonStr);
            //foreach (var m in mallcardlist)
            //{
            //    var mclist = await mallCardRepo.GetListAsync(t => t.MallID == m.MallID && t.Mobile == m.Mobile && t.Status == Mall.Enum.Status.Normal && t.IsBindUser == true);
            //    if (mclist != null && mclist.Count > 1)
            //    {
            //        for (var i = 1; i < mclist.Count; i++)
            //        {
            //            Console.WriteLine("delete mallcardid:" + mclist[i].ID);
            //            await mallCardRepo.UpdateOneAsync(t => t.ID == mclist[i].ID, MallCardRepo.Update.Set("Status", Mall.Enum.Status.Deleted).Set("UpdateTime", DateTime.Now).Set("Updator", "qbupdate"));
            //        }
            //    }
            //}


            // await mallCardRepo.UpdateManyAsync(t => t.MallID == 11198 && t.IsActive == false, MallCardRepo.Update.Set("IsBindCard", false).Set("UpdateTime", DateTime.Now).Set("Updator", "qbupdate"));
        }
        /// <summary>
        /// 身份证刷
        /// </summary>
        /// <returns></returns>
        public static async Task SwapIDNum()
        {

        }

        public static async Task RefreshIDNum()
        {
            long idstart = 0;
            long idend = 1000;
            bool isgo = true;
            do
            {
                var userinfolist = await userInfoRepo.GetListAsync(t => t.ID > idstart && t.ID < idend && t.Status == Mall.Enum.Status.Normal);
                if (userinfolist != null && userinfolist.Count > 0)
                {
                    List<UserInformation> ulist = new List<UserInformation>();
                    foreach (var u in userinfolist)
                    {
                        if (string.IsNullOrEmpty(u.IDNum))
                        {
                            continue;
                        }
                        UserInformation uim = ModelConverter.ConvertObject<UserInfo, UserInformation>(u);
                        if (uim != null)
                        {
                            uim.IDNum = Common.WyDesEncrypt(uim.IDNum, Common.DesKey);
                            ulist.Add(uim);
                        }
                    }
                    if (ulist.Count > 0)
                    {
                        await userinformationRepo.InsertBatchAsync(ulist);
                    }
                }
                else if (idstart > 58835854)
                {
                    isgo = false;
                }
                idstart = idend + 1;
                idend = idend + 1000;
                Console.WriteLine(idstart);
            } while (isgo);
        }

        public static async Task RefreshChengzhou()
        {
            var strCardNo = "202388883220,202388884471,202388881623,202300007416,202388883276,202388884140,202300001733,202388883492,202300007890,202300011826,202388881539,202300003813,202388883299,202300002205,202388884461,202300012514,202388883130,202388882761,202300012816,202388881174,202388884944,202300012354,202300002612,202388880289,202388883643,202388884843,202388880327,202300007817,202388881527,202388882076,202300001966,202300002534,202388880299,202388883452,202300010785,202388881293,202388880728,202300004409,202388883770,202300007898,202300001193,202388883506,202388881805,202388880166,202388883690,202300007175,202388881723,202300001880,202300012995,202300002976,202300012527,202388883924,202388881816,202300010519,202388880154,202300010462,202388881876,202388883649,202388884219,202300000643,202300012318,202388882248,202300001945,202300011964,202388882082,202388880032,202388884088,202300002908,202388880201,202388883744,202300001799,202388880535,202388881492,202300009342,202300010504,202388884205,202388882396,202388881288,202388880294,202300012945,202300011834,202388884961,202388882630,202300001955,202300011587,202388880278,202300002811,202300009902,202300008784,202300007985,202300002701,202388882893,202300011708,202388884578,202300002966,202388882792,202300003424,202388884406,202388884519,202388881675,202388883039,202300008188,202388883919,202388884452,202300010150,202388883414,202300000770,202388880588,202300011748,202300002670,202388883273,202300010254,202388881498,202388883375,202388882569,202388881302,202388883461,202300002634,202300010547,202300004184,202388884833,202388880389,202388882644,202300002940,202388880332,202388883409,202388880122,202388883330,202388883318,202300004309,202388883360,202388882216,202388882899,202300009296,202388881456,202300002519,202388884513,202300010880,202388883471,202300011437,202300012918,202388882764,202300007046,202300007850,202388882647,202300004844,202388883408,202300010187,202300012535,202388881658,202300012398,202388882928,202300002878,202300012362,202388880079,202388881944,202388881168,202388882624,202300002695,202388882767,202300010592,202388882448,202300002817,202300012280,202388884620,202300013024,202300009093,202388882963,202300012435,202300010567,202388882179,202300010257,202300002923,202388884094,202300002478,202300011501,202388884442,202300002542,202300002957,202388881899,202388881420,202388882848,202388881256,202388881628,202300012473,202300011849,202388881017,202388883323,202388884065,202388884749,202388881050,202300002588,202388880148,202388882362,202388884733,202300011761,202388880109,202300012925,202388883684,202388884502,202388884999,202388884039,202388883347,202300010501,202388880497,202300002868,202300012495,202300011383,202388880502,202300011954,202388884859,202388881903,202388882258,202388881240,202388882745,202300010573,202388881407,202300012432,202388882910,202388882602,202388883835,202388883735,202388884007,202388883024,202300010980,202388882270,202388881374,202300003179,202300002988,202388880493,202300004937,202388882514,202388882857,202388884427,202300007992,202300011396,202388881327,202388883366,202300002998,202388880056,202300004216,202388882641,202300004548,202388883556,202388883696,202388880337,202388884827,202300012489,202388882391,202388883543,202388884652,202388883282,202388883619,202300002853,202388884681,202388883586,202388880027,202300011994,202388883417,202300007875,202388881685,202300001478,202388884755,202388883105,202388882520,202300004893,202388880486,202388884545,202388881030,202388883945,202388884635,202388880440,202300011893,202388882459,202300010238,202388883995,202388884070,202300000705,202300012265,202300004640,202300007836,202388882245,202300009310,202388880702,202388883000,202300011490,202300013036,202388884103,202300002854,202388882443,202388883750,202300010285,202300011766,202300001867,202300012271,202388882351,202388884056,202388882096,202388881171,202300002749,202388883850,202388884530,202300010525,202300012467,202388881324,202300010633,202388883540,202300013066,202300004217,202388882079,202300010468,202300010314,202300004555,202388883954,202300012864,202300012556,202388883512,202300002473,202388884990,202300001059,202300011825,202388883834,202300012885,202300012391,202388880411,202388882697,202300010645,202300013050,202300004228,202300002768,202388883783,202388880073,202300010480,202388880383,202388882363,202300012530,202388880553,202300011803,202388880780,202388882287,202300012813,202388882101,202388882613,202388881802,202300011809,202300012825,202388881939,202300012273,202388881086,202388883061,202300012564,202388880222,202388883528,202300002469,202300010378,202388884656,202388880395,202388883767,202300012397,202388884528,202388882292,202300009999,202388880292,202300010527,202388882229,202388883253,202388882158,202300010234,202388880135,202300002599,202388883718,202300003993,202388880078,202300011607,202388881281,202300010570,202388883602,202388881414,202388883832,202388883294,202300004323,202388882832,202300012288,202300011937,202388884012,202388882111,202388883215,202388884439,202388881845,202300010490,202388883019,202388883180,202388882552,202300003847,202300002920,202388883846,202388882347,202388880237,202388883396,202300012511,202300001597,202388882267,202300013030,202388882654,202300011185,202300010561,202388882326,202388882087,202388884025,202388884640,202300000648,202388883118,202300002896,202388884422,202388882523,202300002513,202388884768,202388882279,202300010516,202388883139,202388880018,202300002435,202300012377,202388883613,202300002842,202388882740,202388883167,202388883547,202300013044,202388884922,202300002731,202388881614,202388880348,202300012858,202388881083,202388880505,202388883693,202388881532,202388882237,202388884846,202300012976,202300002715,202300002412,202300012361,202388880012,202388880215,202300010289,202388882798,202388883331,202388882807,202388884980,202388882726,202300012483,202388883466,202300010682,202388884917,202388882574,202300012304,202388880044,202300008836,202388884657,202388880246,202300012503,202300012844,202388884077,202300002897,202300004532,202388881100,202388880021,202388884725,202388881451,202388881025,202300001999,202388882698,202388884976,202300011558,202388880386,202300004143,202300001390,202388883877,202388884985,202388880225,202300001924,202388884316,202388882580,202300008545,202300010265,202388881917,202300001654,202300011874,202300002658,202388883334,202300002552,202388880577,202300009739,202300003637,202388881553,202388882904,202388880459,202300004345,202388880422,202300008116,202300002687,202300011428,202388882789,202300012587,202300002508,202388884071,202388882616,202388882851,202388884581,202300013072,202388882891,202388883975,202388883090,202388880321,202388883210,202388882811,202300002806,202388882635,202300010483,202300012256,202300007208,202388880266,202388882780,202388883256,202388884784,202300011899,202388882234,202300004253,202300000023,202388880064,202388884874,202300012537,202388881319,202388882295,202300012896,202300001456,202300004647,202388882004,202388880471,202388884665,202388881114,202300002860,202388881307,202300004677,202388880523,202300012965,202388883212,202388881471,202388880097,202388883827,202388882330,202300011818,202388882962,202388882434,202388884991,202300010214,202300002742,202388880087,202300011639,202388884747,202388880357,202388882608,202388882106,202388882464,202388883136,202388882360,202300012310,202388884375,202388884600,202300013053,202388882881,202388881097,202388884537,202300012890,202388880400,202388881970,202388883792,202388884731,202388882500,202300012987,202300002972,202388883305,202388880111,202388881151,202300011812,202300011875,202300010580,202388882374,202300001411,202388884151,202388883871,202300013039,202388884704,202388883147,202388884041,202300003682,202388880546,202388882338,202388883034,202388880591,202388882871,202300011980,202300010505,202300012921,202388884415,202300000558,202388881870,202388883232,202300012574,202388881203,202300013982,202300002185,202300011610,202300002417,202300002884,202388883075,202388880117,202300002712,202388880437,202300000624,202388881891,202300002945,202300011970,202388884964,202388882321,202300011387,202300011831,202300011451,202300009544,202388884710,202300011493,202388883820,202300012220,202388884142,202388880240,202300012443,202388881071,202388882862,202388883749,202300010286,202300011767,202388884608,202300000767,202388883003,202388880555,202388883338,202300004701,202388884524,202388883482,202388883994,202388882284,202300012907,202300001825,202300002706,202300002363,202388880275,202388881521,202388883702,202388883155,202300012207,202388881427,202388884111,202388881916,202388884851,202300009542,202300007675,202300002622,202388880340,202388882324,202388882208,202300003639,202388884090,202388884505,202388881732,202388880537,202300010837,202388884940,202300011109,202388882794,202388882944,202300012910,202388882281,202300010133,202388882467,202300010347,202300001949,202300003717,202388881180,202300002952,202300008942,202300011583,202388883089,202300002605,202388880474,202388884664,202300011199,202300010715,202388884967,202388882414,202388881931,202388880586,202388883736,202388882870,202300004129,202388881287,202388882897,202300002268,202388884764,202388884511,202388881698,202388882686,202388881810,202300007036,202388882019,202300011977,202388880061,202300007605,202388884643,206600310704,202388883532,202388884847,202388882298,202300007759,202388880351,202300002629,202300010552,202388882665,202300001932,202300010408,202388883814,202388880574,202300002558,202388884687,202388881360,202388880480,202300012380,202388882835,202388884614,202388881811,202388883476,202388884510,202300011407,202300002521,202388880447,202388884567,202388881009,202300012904,202300004657,202388881094,202388883537,202388884046,202300003879,202300012847,202388884477,202300002722,202300002874,202300013033,202388884911,202388883179,202388883371,202300010868,202388882731,202388881354,202388884955,202388881217,202300002912,202388882508,202300002487,202388881330,202300011806,202300009627,202300003492,202388883246,202388880001,202300011912,202388882980,202388882142,202388880070,202388883362,202388880380,202300003901,202300002951,202300009618,202388882236,202388880333,202388880822,202388881391,202388884353,202388880013,202300012254,202388880444,202388884021,202300011604,202388883580,202388880369,202388884806,202300010229,202300002594,202388884902,202300012230,202300009606,202388882332,202300001744,202300010212,202388880568,202388881974,202300004046,202388882477,202388884147,202388884981,202300010477,202300009612,202388884124,202388882883,202300004817,202300010536,202300012892,202300001450,202300012384,202300002981,202388881142,202300002740,202388883107,202300012424,202300012913,202300004724,202300001053,202300001517,202300010173,202300011929,202300012274,202388881152,202388881463,202300009704,202388883046,202300011814,202300003867,202300011509,202388882714,202300002529,202300000030,202388883008,202388884736,202388884603,202388881068,202388883043,202300002848,202388884243,202300007921,202300010419,202388881231,202300001920,202388882997,202300009440,202388883882,202300001287,202388884482,202388883188,202300004073,202388883568,202388883651,202300012868,202388881143,202388882222,202300002406,202388881879,202300010456,202388882109,202388881442,202300009042,202388883989,202300004709,202300004376,202300000882,202388884617,202388882119,202388883597,202388882868,202388881226,202388881365,202388883049,202388881062,202388884135,202300011878,202388880251,202300012208,202388884338,202300007499,202300002865,202300011840,202300012597,202300001962,202388884048,202388883369,202388882131,202388882703,202388884536,202300011770,202388882627,202300008908,202300004742,202388880143,202300001526,202388882948,202388881341,202300010945,202300010510,202300010058,202388882171,202388881055,202388882908,202300011940,202388884473,202388882808,202388882468,202300012306,202388882663,202300008598,202300010249,202388883274,202388880115,202388883327,202300011780,202388883535,202300004285,202388880436,202388883558,202300009626,202300007053,202300012418,202300011434,202300003166,202388881952,202300002851,202300010856,202300012933,202388884683,202300002800,202300004150,202388881295,202388883529,202388882582,202300013031,202388884708,202300010416,202388884418,202300007831,202300011574,202388884132,202300002949,202300003735,202388881818,202300012529,202388882939,202300012812,202388880363,202300011910,202388884583,202388882522,202388881105,202388881548,202388883308,202300012833,202388882734,202300011445,202388882184,202300010585,202388881914,202388882482,202388882802,202300004137,202388882418,202300011961,202388880441,202388881516,202300012476,202388882145,202388884216,202300010677,202300002603,202300004646,202388880488,202388883485,202300001054,202388882497,202388884004,202300013025,202300010277,202388880961,202388882913,202388880453,202388880155,202388883681,202300011365,202300007882,202300010921,202300008886,202388884662,202300001940,202300000933,202300011197,202388882660,202300012480,202388883868,202300012455,202300010474,202300012331,202388884268,202388883534,202388883986,202300011921,202388884746,202388883235,202300012579,202388881865,202388883913,202388880314,202388881696,202300011991,202300002484,202388882826,202300003257,202300000907,202388884948,202388881988,202388884888,202388881351,202388883501,202388883287,202388882583,202300002788,202300010733,202388883229,202388880342,202388883385,202300002451,202388882886,202388883791,202300008956,202388884838,202300012893,202300012405,202300013075,202300012912,202388881385,202388881821,202300010073,202300012522,202388881335,202300003347,202388880482,202300000238,202300002561,202388881771,202388882966,202388883761,202388882843,202388882476,202300010712,202388882993,202388882199,202300001414,202300002544,202388883160,202388881188,202388882073,202300008999,202300001194,202300011540,202300007822,202300012882,202388884165,202300001990,202388880284,202388884675,202388881020,202388882509,202300013842,202300009662,202300003185,202388882273,202388883428,202388881808,202300010818,202388881375,202300007065,202388883424,202388881345,202300011611,202388881173,202300010446,202388881452,202388880288,202300001474,202388880118,202300012903,202300003881,202388883781,202300000620,202300004214,202388884936,202388883872,202300004105,202300012862,202388883956,202300012956,202388883379,202388882257,202300012303,202388880043,202300012843,202388881402,202388883033,202300003100,202388883836,202388883298,202300002898,202388882754,202388884523,202388880153,202300002688,202388881331,202388884698,202388880309,202388884019,20180000920350,202300012872,202300002365,202388882634,202300010484,202300008120,202300011575,202300000802,202388881251,202300002875,202388883878,202300011452,202388880406,202300012460,202300012219,202300001092,202388882839,202300004401,202388881722,202300002660,202300002852,202388880241,202388882730,202388881108,202388883004,202300012994,202388884607,202388883748,202388884886,202388884782,202388884931,202300012883,202300007827,202388884533,202300004649,202300001469,202388880142,202388883081,202388883916,202388883124,202300007304,202388882496,202388883741,202388880095,202388884488,202388881366,202300011820,202388882382,202300002791,202300001941,202300010487,202300002862,202300012201,202388884788,202388881132,202388882242,202388883119,202388882896,202388880355,202300002831,202388883138,202300007857,202388880552,202300003311,202300003840,202300012372,202388882438,202300002929,202388881968,202388883288,202388882657,202300007639,202388884563,202388880403,202388881854,202388880343,202388880255,202300012419,202388884754,202300011913,202300012389,202300002707,202388882304,202388884930,202388882769,202388882636,202388881896,202300012459,202388882971,202388884263,202388884156,202388884315,202300010498,202300003696,202388881199,202300012505,202300001709,202388881273,202300001166,202388882190,202300004586,202388883589,202388884850,202300004341,202300002820,202300002597,202388881377,202388884414,202300001589,202388884945,202300002883,202388884678,202300007693,202388882989,202388884934,202300012325,202300000108,202388881267,202300002946,202300011846,202388882318,202388880180,202300010492,202300002796,202300000778,202300002918,202300009421,202388881279,202388884223,202388884821,202300010271,202388880100,202300009758,202300011935,202300010310,202388882778,202388881885,202388883774,202300011901,202388884118,202388881321,202388880408,202388883983,202388882293,202388883317,202388883713,202388882093,202388881457,202300010453,202388882356,202388883344,202300001904,202300000883,202388883598,202388884818,202388881063,202388883888,202300010934,202300009426,202388881246,202388882252,202388880038,202388881113,202388884549,202300007940,202300002649,202388883949,202300012452,202388881082,202388881183,202388882088,202300004464,202388881098,202388881838,202388883939,202388883204,202388883969,202300004643,202388884014,202300012260,202388881386,202300010243,202388882165,202388881336,202300007016,202300007802,202388883843,202300010582,202300009412,202388883902,202388884108,202388883764,202300002785,202388884716,202388880677,202300002728,202388883631,202388884429,202300012565,202388880189,202300002759,202388884639,202388882885,202300001951,202300002955,202300001454,202388882688,202388882146,202388882110,202388882894,202388883140,202388883413,202388883990,202388883845,202388882825,202388880031,202388883502,202388880536,202388882378,202388884447,202388880170,202300004391,202300012225,202388882268,202388882801,202388884565,202300010732,202388880435,202300011903,202388881187,202388882645,202300001961,202388883985,202388884535,202300001983,202300007823,202300013893,202388884022,202388884881,202388881697,202300012517,202388883427,202388882274,202388882765,202388881370,202388882914,202388884073,202388882498,202388884618,202388880017,202300011877,202388883050,202388881364,202388883149,202388883810,202300011198,202300010255,202300001101,202388882976,202300011841,202388880233,202300010548,202388883254,202388883383,202388884872,202388880199,202300007725,202388880123,202300002718,202388883853,202300012580,202300003584,202388884743,202388884059,202388884409,202300007971,202388880559,202388883429,202388884182,202388880264,202388882683,202300004366,202388884719,202388882589,202300002970,202300011933,202388882118,202388883829,202388881469,202300010425,202388881928,202300012838,202388883680,202388884198,202300012939,202388880252,202388883166,202388880469,202388884331,202300010355,202300013045,202388880521,202388883626,202388880231,202388883214,202388883052,202388884970,202300001956,202300013051,202300011601,202388882543,202300012312,202300008992,202300001788,202300009866,202300010919,202300004116,202388882299,202300007101,202300007980,202300011693,202300002965,202388882610,202300007252,202388883574,202300010599,202300002681,202388882669,202388882462,202388882124,202300012989,202388882203,202388882502,202388882823,202388880033,202388881934,202388881211,202300004564,202388882376,202388882737,202388883435,202300010218,20180000693149,202300010362,202388883793,202300000944,202300002267,202300012957,202388882315,202388882409,202388883955,202300004171,202300012861,202300010493,202300002797,202388881511,202300011457,202388882388,202388882173,202388884236,202300007195,202300002673,202300003105,202300000728,202388881693,202388883910,202388883662,202300011433,202300001549,202388884000,202388882099,202388884757,202388882211,202388881397,202300012981,202388882136,202388884161,202300008066,202300012877,202388884935,202388883780,202388883199,202388882423,202388881088,202300002623,202300010558,202300000986,202300011941,202388881234,202300010414,202388881480,202388880532,202300012366,202388880477,202388881983,202388884083,202300003232,202300010129,202388882368,202300012810,202388881380,202388882937,202388882755,202388884771,202388880131,202300012871,202388883113,202388882692,202300002763,202300002450,202300011582,202300004065,202388883390,202300010275,202300013023,202388882590,202300012281,202388884197,202300012434,202388882433,202300010256,202388880567,202300002648,202388883950,202388883625,202388882889,202388882530,202388881886,202388884781,202388881320,202300010452,202388881134,202300011605,202300010281,202388882204,202300012509,202300000940,202300003000,202300010502,202300002928,202388880190,202300007638,202300002869,202300010563,202388882398,202388880659,202388882544,202300013052,202300010328,202300001957,202300004078,202388884787,202300001431,202388884540,202300007975,202300004644,202300002894,202388882300,202388881314,202388881837,202388884750,202388881387,202300001052,202388883133,202388883667,202300002565,202388881157,202388882103,202388883864,202388881400,202300002890,202300012546,202388883207,202300010653,202300011398,202388880412,202300012315,202300013048,202388884431,202388883063,202388880047,202388883176,202388880397,202300010222,202388881804,202388882371,202300010579,202300001307,202388881074,202300009734,202388880106,202300012241,202300010434,202300007319,202300007086,202300010589,202300012924,202300010232,202388883563,202300012251,202388881394,202300004654,202388881827,202300012533,202388882231,202388883779,202388881843,202388884437,202300010553,202388882193,202388883015,202388880425,202300010350,202388884326,202388884097,202388881583,202388883279,202388883891,202388883677,202300012841,202300011730,202300012383,202388882491,202388883325,202388883942,202300009814,202300001291,202388883205,202300009324,202300001787,202388881894,202388883665,202300002568,202388884776,202300011613,202388882856,202388881275,202388881462,202388882878,202388884849,202388882426,202300002400,202300002871,202388880514,202388884916,202388881965,202388881200,202388882933,202388881322,202388880198,202300012465,202388881657,202300000142,202388884647,202388881428,202388882455,202388883125,202388882680,202388880271,202300002822,202388884412,202388882956,202300010297,202388880368,202388882619,202300011472,202300002446,202388880219,202388881949,202300001056,202388880549,202388883893,202300011884,202388882383,202300004461,202388882607,202388884899,202388883055,202300007163,202300002537,202300007949,202388884252,202300002475,202388881979,202300010413,202388882001,202388884099,202388883925,202388883420,202300001008,202388883110,202388881048,202388883722,202388880360,202388881448,202388881953,202300008288,202388883974,202300012874,202300010539,202300001764,202388883785,202300010482,202388880186,202388881857,202300002533,202388883526,202300001928,202300002467,202300008565,202388882013,202300012827,202300002553,202300012930,202300011811,202388881937,202300002439,202388882156,202388884177,202388881043,202300000477,202300010829,202300002692,202388881136,202300002447,202388884632,202388882290,202388881007,202300001472,202388883403,202300004569,202300011565,202300011898,202300004877,202388881194,202388883252,202388882783,202388884777,202300012449,202300002652,202388880227,202388881627,202300002737,202388882666,202300011999,202388880041,202388882550,202388883755,202388882385,202300012936,202388883035,202388884491,202300004097,202300003608,202388882594,202300002968,202300003123,202300001891,202388883339,202388884525,202388884670,202388882756,202300003493,202388880449,202388884017,202300001425,202388881012,202300001275,202300009838,202388883944,202388881644,202388884861,202388884029,202388884791,202300009607,202388883182,202300010321,202388881424,202300012562,202300002639,202388883960,202388880512,202388880223,202388882488,202300000964,202388883027,202300010266,202388881963,202300010870,202388883897,202388883689,202388882341,202388883840,202388882505,202300012992,202388882600,202388881347,202388883661,202388882453,202300012414,202388883096,202388880137,202388881871,202388883356,202300011609,202300011857,202300012901,202388880410,202388883930,202388880196,202300002999,202388884867,202300012593,202300009621,202388883196,202388881077,202388880354,202388883217,202300002859,202300012486,202388880526,202388880466,202300003850,202388883162,202388883391,202300001325,202388880594,202300004357,202300008649,202388882834,202388884155,202388882972,202388881087,202388880185,202300012561,202388883959,202388884104,202300013035,202388882487,202388882342,202388884498,202388882442,202388883688,202388882189,202300012506,202300010053,202388882599,202388884729,202388880105,202300002567,202388883996,202388884526,202300011614,202300000859,202388884622,202388882104,202388881834,202300010540,202300012545,202300001426,202388881425,202388884052,202300012205,202300001738,202300012485,202388883400,202388880179,202388883816,202388880572,202300002919,202388884042,202300000783,202388881111,202300009422,202300008654,202300004986,202388882833,202300010270,202388880138,202388881346,202388882352,202388884178,202388880075,202300002987,202388880446,202300002960,202388883404,202388884977,202300011858,202388883197,202388881193,202300012326,202388883778,202300011572,202388882232,202300003782,202300012371,202300003642,202300002547,202300010843,202300012224,202388884649,202388880563,202388883823,202300003875,202300008407,202388884908,202388884853,202388880053,202300002620,202388882717,202300012852,202388881182,202388881902,202388880375,202388881255,202388880065,202300002760,202388882689,202300012970,202388881316,202388881032,202300001453,202300002983,202300011907,202388880598,202300012343,202388881163,202388883241,202300012584,202388882750,202388882942,202300001502,202300001908,202300002503,202300011985,202300009792,202388881542,202388884692,202300009603,202300001142,202388883495,202388884996,202388884799,202388881245,202300010405,202388881908,202388883809,202388880232,202388884468,202300011975,202388881437,202388880059,202388881123,202388883936,202300010915,202300002609,202388884882,202388883856,202388884762,202388881371,202300002698,202300010595,202388883025,202300011410,202388881010,202388881398,202388881835,202388881308,202388881524,202388882243,202300011890,202388883803,202300010524,202388883131,202388882461,202300002684,202388884068,202388883249,202388881955,202300012267,202388883862,202300012504,202388882445,202388884499,202388880108,202388881110,202388880188,202388881296,202300011518,202388881922,202300003859,202388883174,202388881005,202300011859,202300012899,202300010619,202388881829,202300012591,202300010317,202388883659,202388884179,202300000210,202388881206,202388882094,202300001848,202300004120,202388880102,202388881145,202300010190,202300004351,202300012996,202388880182,202388882810,202388884476,202300012447,202388881075,202388882723,202388883800,202300012307,202388880039,202300012217,202388881514,202388882306,202300009141,202300001423,202388884542,202300010541,202300012313,202388884863,202388883267,202300003760,202388884193,202300007871,202388881156,202388881138,202300000864,202388884623,202388883434,202300012932,202388882339,202388883608,202388883687,202300010436,202388883838,202388882125,202300012990,202300001863,202300002289,202300012954,202300012458,202388884433,202300001408,202388883221,202388884154,202388884558,202300007611,202388882015,202300004652,202388881392,202300001470,202300002617,202300002881,202388883401,202388882890,202388884115,202388883559,202388881888,202300002690,202300010587,202300002423,202300002526,202388883848,202388882517,202388881135,202300010208,202388884493,202388880163,202388882333,202388884892,202388881218,202300012237,202388884082,202388881476,202388881925,202388882489,202300008655,202300002967,202300002654,202300012558,202388884552,202388880500,202388883753,202388880468,202388884810,202300004089,202388884500,202388884727,202388880424,202300011927,202300010282,202300007628,202300009592,202300004167,202388883222,202300002531,202388882565,202388884106,202388882260,202388881966,202388880046,202300007581,202388884842,202300012390,202388884541,202388882305,202388883074,202388882770,202300003759,202388881893,202300001770,202388880074,202388883782,202300013049,202388882244,202300012814,202388882163,202388884624,202300007290,202388880164,202388882384,202388882831,202388881146,202300010431,202388881926,202388880101,202388882874,202388884551,202300012446,202388882809,202300002921,202388883752,202388883799,202300012985,202388880293,202300012900,202300011800,202388882291,202388881393,202300004651,202300001471,202388882784,202300012324,202388883099,202300010586,202388882955,202388880773,202300000438,202300001568,202388882350,202388882518,202300010296,202300002984,202388884741,202300002596,202300002693,202388880140,202388882685,202388882153,202388883654,202388882450,202388881883,202388883191,202300003886,202388882887,202388881537,202388882706,202388881826,202388882930,202388881911,202300010357,202300002789,202388882718,202300007942,202388883070,202300004197,202388882417,202300012553,202300013022,202300010272,202300004128,202388884695,202300009428,202300001098,202388883443,202300000714,202388882797,202388883729,202300010245,202388881051,202388880306,202388882167,202388883159,202388883710,202300001790,202388882545,202388884126,202300010655,202300009857,202388880283,202300002891,202300002931,202388882010,202300010422,202388880430,202388883030,202388882588,202300011948,202300011511,202388883460,202388880191,202388883226,202388884485,202388884430,202388882821,202300007805,202388884504,202388883682,202388884951,202388881270,202300010221,202300002887,202388881646,202388882814,202300012548,202388884928,202388882542,202388883200,202300002828,202388880257,202300011870,202388883092,202300000563,202388880149,202300007289,202300002745,202388880092,202388882369,202300001156,202300010224,202388882959,202300001312,202388880205,202300011764,202300007353,202388882503,202300004168,202300007403,202300010496,202388883796,202388884105,202300002934,202388882566,202300007717,202388883978,202388881027,202300011283,202388883928,202300002805,202388884589,202300013068,202300011896,202300007840,202388884466,202388882349,202388881815,202388883479,202388883098,202300009695,202388884358,202300000695,202388883354,202300012500,202300007897,202300012839,202388882431,202388883675,202300009746,202388883876,202388883469,202388883514,202300000772,202300010352,202388880569,202388882253,202388883357,202300000684,202300012413,202388880312,202300010469,202300013059,202388881671,202388883931,202388883078,202388884096,202388882250,202300002480,202300008287,202388881080,202300012450,202388883947,202388880177,202388882116,202300002969,202300011208,202388881930,202300004908,202388882528,202300002980,202388883576,202300002679,202388884401,202300001051,202300010596,202388883668,202300002833,202388881824,202388882671,202388881418,202300011885,202300012472,202388881641,202388881037,202388883762,202388882561,202388881197,202388884561,202388884157,202388882712,202388883961,202388880402,202388882122,202388883841,202388882866,202388884091,202300010441,202300011759,202300004572,202388884233,202388883437,202388883904,202300009414,202300001149,202388881946,202388880443,202388883315,202388883240,202388881040,202300007973,202300010231,202300007844,202388880394,202388883772,202388881089,202300002876,202388883981,202300007754,202388881389,202388883014,202300007515,202388884547,202300001422,202388884904,202300011934,202388884717,202300012282,202300001897,202300002905,202300012941,202388884820,202300001370,202388883678,202300012836,202388882380,202300010565,202388883500,202300013147,202300007282,202388880146,202300002590,202388880260,202388883262,202300010345,202388883937,202388881840,202300012386,202300001429,202300002606,202300003862,202388882264,202300012301,202300010364,202388883523,202300012569,202388884001,202300011931,202300003222,202300012830,202388884814,202300001299,202300012927,202300012508,202388884997,202388884328,202388883013,202300002861,202300012233,202300010273,202300010426,202388884903,202388883889,202388882329,202388883562,202388883239,202388882090,202300002421,202388883314,202300011603,202388882353,202388884183,202300012823,202300007974,202300002694,202300002595,202300012327,202300002778,202388884119,202300013064,202300011120,202300003888,202388881884,202300010470,202300001455,202388884532,202388883079,202300002464,202300011949,202388882587,202388884311,202300000936,202300002930,202300010423,202388881496,202300002528,202300010111,202300007804,202388884998,202300011876,202388883438,202388881271,202300001302,202388880173,202388882609,202388884345,202300007854,202388880305,202388883669,202388884402,202388882775,202388882923,202300012889,202300004642,202300012544,202300010659,202300011845,202388882974,202388884555,202388881299,202300002736,202300004020,202388882471,202300010251,202300012213,202300002839,202300010062,202388881057,202388880160,202388883592,202300007068,202388881344,202388883423,202388882951,202300010823,202300002961,202300010447,202300010292,202300009667,202300011918,202388880007,202300011773,202300001475,202300010639,202300002769,202388881264,202388884644,202388881191,202300012951,202388882840,202388882485,202300011182,202388882651,202388882187,202300009787,202388882130,202388884697,202300010298,202388881445,202388883865,202300012346,202388884018,202388882225,202300007989,202388884420,202300011294,202300007834,202300012967,202300008940,202388881250,202388881177,202300012226,202300010421,202388884036,202388882652,202388880520,202388883884,202300011832,202300007807,202300002486,202300012249,202388883742,202388884889,202300002911,202388881349,202388884234,202388883905,202388884244,202388882182,202388880235,202300002408,202300000718,202300004906,202388882220,202300009307,202388884770,202300008143,202300010518,202388883157,202388883709,202300004066,202300004827,202300000655,202388884374,202388881518,202300013056,202388882981,202300002699,202300012407,202388883271,202300008837,202388884924,202300004023,202300010358,202300010545,202388882991,202388883463,202300011838,202388882911,202388884076,202388880483,202388883595,202388881060,202388881782,202300003708,202300001373,202388884133,202300011919,202388881863,202388883237,202300009665,202388883084,202300011873,202388883473,202300001522,202388884801,202300012518,202300002938,202388881186,202300010533,202300012880,202388881022,202388883077,202300012804,202388884674,202300002713,202300002756,202388884575,202388880371,202388883715,202388884407,202388884184,202388883122,202300010312,202388884120,202388884594,202388884168,202300010532,202300009931,202388882818,202300011864,202388881002,202388881976,202388883756,202300011505,202388880036,202388883550,202300002637,202388881850,202388880510,202300008640,202388880485,202300010427,202388881547,202300009760,202300012498,202388884241,202300012262,202388883321,202300010307,202388881160,202388883185,202300012600,202388882774,202300010475,202388881897,202388882850,202388881313,202300001264,202388883202,202300002814,202300004641,202388883967,202300012408,202388881497,202388880050,202388883885,202300007670,202388883633,202300002866,202300002645,202388881856,202300004954,202300009696,202388881465,202300002514,202388881439,202388882795,202388883244,202388880213,202388880595,202300000716,202300012340,202388880262,202388881679,202300010517,202388882466,202300012909,202300012428,202300011585,202300008945,202300002761,202388882629,202300004072,202300000974,202300009616,202300002604,202388884671,202388884171,202388882148,202300012973,202300008749,202388884852,202300001915,202300004382,202388881972,202300012227,202388882968,202388882996,202388883458,202300010443,202388882901,202300012368,202388883504,202388880009,202388882512,202300012258,202388884802,202388883474,202300004729,202388882763,202300002775,202300002995,202388880392,202388881185,202388884424,202300007763,202300002714,202300011771,202388880329,202300012979,202388884166,202388882134,202300004027,202388881673,202388883808,202388883549,202388884923,202388881115,202300013041,202300011507,202300012211,202388884663,202300002927,202300001418,202300012963,202388882975,202388884258,202388883464,202300010713,202388883594,202300002903,202388880544,202300004130,202300009602,202388880158,202388883193,202300012596,202300010471,202388882529,202388883933,202300009945,202300012463,202300010530,202300011862,202300010274,202388881225,202300011216,202388882432,202300004124,202388881282,202300002845,202300003843,202388882553,202300000923,202388882198,202388881848,202388882772,202300010331,202388883187,202300002994,202300011887,202388883788,202300010669,202300001213,202300002893,202388881958,202300000865,202300008911,202388881162,202388883727,202388880258,202388884188,202388883670,202388884893,202300002973,202300001861,202300010439,202300012244,202388880583,202388882346,202388882958,202388883397,202300001151,202300012510,202388882008,202388881195,202388880562,202388883173,202388881116,202388884855,202388880052,202388880515,202388883066,202300012853,202388883541,202300010559,202300012850,202300004142,202388880194,202388884831,202300012572,202388882967,202388884601,202388881107,202388883010,202300012369,202388881468,202388880171,202300009403,202388881066,202388883440,202388882525,202388884580,202388880489,202300011905,202300003415,202300002515,202388881877,202388883987,202300012427,202388881333,202388884454,202388881823,202388883037,202300009615,202388880377,202300002991,202388884172,202388883807,202300002636,202300007514,202388883629,202388884615,202300000731,202300002559,202388881363,202388883497,202300007884,202388880216,202300002757,202300007209,202300004727,202300010512,202388884460,202388881339,202388882642,202388882705,202300012978,202388884167,202300011772,202388880120,202388883821,202388883349,202300004088,202300002723,202388882420,202300012279,202300011515,202388880030,202300011932,202388883583,202388880938,202300012341,202388881961,202300013081,202388883243,202388884517,202300004706,202388881054,202388882748,202388883917,202300002834,202388884050,202300000007,202300002813,202300012972,202388884421,202300011412,202300012210,202300002481,202300001938,202388882842,202388882400,202388882310,202388881851,202300001416,202388884834,202388884006,202388880419,202300003587,202300009601,202388882437,202300002672,202388880157,202388880249,202300011880,202300010215,202300011677,202388880543,202300013895,202388882214,202388884574,202300004935,202300012359,202388884884,202388880084,202300003180,202388881369,202388884185,202388883911,202388880391,202300001959,202388883552,202388881534,202388881122,202388884875,202388880286,202300001998,202388881674,202300001210,202300007820,202300011418,202300009177,202388884651,202388883285,202300001918,202300011187,202300013028,202388883457,202300012492,202388884484,202300001386,202300011993,202388880202,202388884947,202388884815,202300002666,202300012436,202388883041,202300002545,202300001594,202300009786,202300002846,202300011447,202388882732,202388881440,202300012807,202300012524,202388882085,202388880067,202388882147,202388881841,202388880280,202388882691,202388880126,202300002926,202388884040,202388881910,202388882007,202388884797,202300013042,202388882658,202388882571,202388881304,202300012856,202388884470,202388884445,202300011987,202388884905,202300003325,202300002904,202300012375,202300011359,202388882738,202300002840,202300001736,202300010889,202300004551,202388881454,202300012577,202388880374,202300012821,202388883426,202388884785,202300004477,202388883259,202300011536,202388884121,202300012540,202388884267,202300007813,202388883536,202388884676,202388882075,202388882787,202300013070,202388884507,206600456326,202300009298,202388884570,202300010119,202388883154,202388884495,202388883895,202388880547,202388884010,202388882598,202388884891,202300010697,202300002733,202388880530,202388880350,202300001412,202300010411,202300008586,202388882662,202300013038,202388884920,202388882844,202300004012,202300012550,202388882813,202388880763,202300000971,202388883387,202300002766,202388881522,202388883991,202388884521,202388882940,202388883921,202388884700,202388880600,202300012345,202300002747,202388880487,202300012586,202388881873,202388880167,202300010226,202300011443,202300002799,202388884605,202388884897,202300012365,202388881554,202388881941,202300009591,202388882424,202300008458,202388880582,202300010115,202388883584,202388881726,202300012438,202300011817,202300007152,202388884448,202300002664,202388880169,202388882377,202388884037,202300010260,202300011945,202388884713,202300004389,202388883141,202388884566,202300011035,202388883455,202300002725,202388883069,202300001374,202388883966,202300002954,202300003890,202388880415,202388884971,202388880318,202388881018,202388883087,202388882406,202388880128,202300004295,202388884878,202300010304,202300011426,202300012805,202388883673,202388880418,202388883738,202300003593,202300002902,202388884074,202388880541,202300001743,202388882178,202300004028,202300011951,202388882412,202388884968,202300012960,202388882312,202300004486,202300003884,202388884377,202300002774,202388881261,202300002454,202300011904,202388884974,202300007083,202388884572,202388884062,202300010450,202300012819,202388884803,202388884458,202388882357,202300011881,202388884826,202388883032,202388883605,202388880103,202388884009,202388880349,202300012559,202300011843,202300010696,202388883002,202300012216,202388884102,202388881905,202388880757,202388882987,202388881832,202300000635,202300002455,202300011549,202300010952,202388881342,202388883908,202300010014,202300012818,202388881372,202388882759,202388883721,202388881868,202300004325,202300001598,202388881276,202388881725,202388881558,202388883747,202300011829,202388881862,202388884436,202388882425,202300012845,202300002720,202300010403,202388882016,202300012392,202300010544,202388883111,202388880319,202300012869,202388881523,202300002449,202300008933,202388883806,202388884637,202300004051,202300010521,202388884196,202388882677,202388884699,202388883922,202300003483,202388882223,202388882853,202388883449,202300004660,202388884138,202388880244,202388884496,202300008034,202388880589,202300002899,202388880481,202300010433,202388881477,202388881541,202300011982,202388882411,202300001413,202388882313,202300012481,202388884858,202300010410,202388881982,202388882700,202388882537,202388880058,202388883364,202300004526,202388884044,202388881695,202300010507,202300010237,202388882272,202388884759,202300010445,202388881449,202388884634,202388880005,202300000698,202300011442,202388881069,202300002661,202300012364,202388880301,202388884829,202300011942,202300004397,202388882838,202388884034,202300008482,202300012969,202388883647,202388880439,202300011966,202388880382,202300008098,202388881328,202388884522,202388881443,202300010459,202388880599,202300002748,202300012268,202388880548,202388883494,202300012430,202300002556,202300012238,202388882604,202388884612,202300000871,202300012298,202300003095,202388882597,202300002734,202300009265,202300002631,202388883148,202388884702,202300011956,202388884919,202300002710,202388884163,202388881189,202388882639,202388883421,202388884463,202300002825,202300001539,202388881045,202388882953,202388881205,202388882859,202388880494,202388880238,202388882729,202300010227,202300004094,202388884950,202388883170,202300002489,202388884606,202388882970,202300002625,202300009579,202388883280,202300012223,202388881232,202388882567,202388884654,202300011856,202300008350,202388880129,202300002808,202388882144,202388881647,202300012549,202388883361,202388884866,202388882633,202388883156,202388883336,202300010122,202300011431,202388883248,202388882791,202388884938,202388880093,202388882743,202300002837,202388881358,202388884689,202388882873,202300012378,202388880183,202388883468,202388881301,202388881621,202300010550,202300001930,202388882576,202388881513,202388883378,202300007814,202388882138,202300012983,202300000148,202300002771,202300001964,202300010320,202388880388,202388881813,202388880272,202388883022,202388884508,202388883998,202300009675,202388883234,202300002523,202300011473,202300011916,202388882209,202388882185,202388884141,202388880534,202300001320,202388881942,202300000009,202388882863,202388883005,202388882879,202388880025,202300000758,202388880335,202300012487,202388883454,202388880433,202300002472,202300011184,202388882483,202300001921,202300010263,202300002367,202388881031,202388883072,202300002704,202388882694,202388880277,202388884220,202388882978,202300001943,202300012905,202300000617,202300001476,202388883484,202300004689,202300002510,202300002405,202388880308,202388882162,202388884191,202388882672,202388882365,202300011805,202388883571,202300007285,202388882615,202388884621,202388880004,202300011638,202388882228,202388884544,202388880134,202300012887,202300011852,202388882540,202388884127,202388883265,202300012204,202388884051,202388882711,202300002873,202388881120,202388881237,202388883769,202388882564,202300002932,202388880243,202300007176,202388884497,202388884807,202388883606,202300012444,202388883302,202388881154,202388881460,202388884609,202300011925,202388882678,202388883127,202388880311,202300007842,202388880366,202388880076,202388883980,202388881650,202300008060,202388883644,202388881890,202300002539,202388884150,202388884705,202388883380,202388881977,202388882746,202300011043,202388881923,202388881474,202388883296,202388882113,202388884898,202300012285,202388884724,202388880024,202300001564,202388882760,202388883663,202388883023,202300004322,202388882858,202300002448,202388884943,202388880217,202388881326,202300002801,202388882988,202388881396,202388881008,202300011258,202300002885,202388883198,202300011971,202388881265,202388883465,202388881298,202300004174,202388884703,202388884918,202388882573,202300007193,202388880159,202388883491,202300011460,202300010574,202388882836,202388883734,202388884078,202388881381,202300012809,202388883481,202388882367,202388881684,202300007876,202388884939,202388880002,202300002807,202300012966,202388882812,202388883976,202388884546,202388883703,202300003905,202388882247,202300010557,202388883451,202388884963,202300011830,202300004147,202388884035,202300008494,202388883283,202388883771,202388880165,202388884682,202300001671,202388883505,202388884084,202300003628,202300012815,202388884509,202388882269,202300012513,202300010955,202388881812,202388882513,202300013947,202388882212,202388881202,202300010293,202300002425,202300012878,202388884162,202300007993,202300002770,202388884379,202388881624,202300002630,202388882316,202388884966,202388881241,202300010250,202300012212,202300008599,202388881508,202300001933,202388883545,202300011955,202388882337,202300012431,202388882744,202388884139,202300000729,202300010126,202388883418,202300012526,202388883923,202300008115,202388882519,202300007833,202388883071,202300011894,202300012317,202300002764,202388881292,202300002721,202300010264,202388882650,202388882579,202388883143,202300000967,202388883691,202388883394,202388880531,202300003226,202300010287,202300009743,202388881436,202300000008,202300012330,202388884592,202388884032,202300013057,202388881004,202300012898,202300000828,202300002754,202300002985,202388882217,202300011924,202300007206,202300002958,202388884516,202300012411,202388881038,202300007847,202388883656,202388882151,202388882829,202388883293,202388882916,202388881150,202300001359,202300002564,202388883441,202300012499,202300001128,202388884993,202388883758,202300008912,202388882002,202388883012,202388883515,20190001483042,202388882720,202388880175,202300012551,202388883260,202388884598,202388882984,202300012541,202388884295,202388881315,202388882922,202300007780,202388884673,202388882405,202388884539,202388880085,202388884626,202388883859,202388882108,202388881882,202388884403,202300004958,202300010280,202388883307,202388884231,202300001297,202388884812,202300012832,202388881268,202388882266,202388883826,202388882559,202300002458,202388882397,202388884159,202300010564,202388883521,202388882327,202300011837,202388883963,202388883228,202300002643,202388884416,202388884462,202300010506,202388884568,202388881137,202300011917,202300003174,202388884758,202388883538,202300007815,202388882699,202300002711,202300001460,202388882077,202300011554,202388883365,202388881125,202300007457,202388884556,202388882408,202388884658,202300003851,202388882845,202300010494,202300013040,202300012502,202388880247,202300002838,202388884726,202388880416,202388882226,202300013071,202388882852,202300012347,202300004292,202388881446,202388884072,202388882617,202300012588,202388880274,202388883114,202300012401,202388881029,202388880132,202300007987,202388881178,202388883389,202300001946,202388880499,202388882999,202300002624,202388882392,202388880338,202388884478,202300012848,202388881479,202388881235,202388884956,202388881355,202388882188,202300011441,202388880028,202388881984,202300002913,202388881155,202388881552,202388883475,202388883999,202300011406,202300012922,202388882952,202388884844,202388881093,202388883326,202300001967,202388882640,202388881526,202300002735,202388884979,202300001410,202388880352,202388883059,202388880304,202300003688,202300010409,202388881058,202300002557,202300011827,202300001734,202388880022,202388884613,202300008505,202388884008,202388881538,202388880206,202300011807,202300011430,202388883993,202300001479,202388881817,202388883337,202300001813,202300010461,202388883245,202388882788,202388883209,202388884419,202300002950,202388880379,202388884636,202300012490,202300012950,202388880298,202388883178,202300011487,202300011167,202388884709,202300009036,202300007910,202388884245,202300002488,202300002440,202388880203,202388883587,202300012367,202300004074,202388883189,202300011960,202388883117,202300008785,202300012971,202388884577,202388882221,202388884451,202300008200,202388881334,202300011867,202300003284,202388884735,202300002849,202388884144,202300007153,202300012834,202300002787,202300010261,202388883286,202388884648,202388881913,202300009431,202388884983,202300011541,202388882238,202300002941,202388882986,202300012977,202388880331,202388884745,202388882215,202388884571,202388880011,202300004308,202300007849,202300007049,202388884457,202388880560,202388884514,202300011224,202388880454,202388881543,202388883596,202388880587,202300002502,202300002971,202300000881,202300001914,202388880250,202388884310,202300013043,202388884335,202388881907,202300012209,202300012454,202388881601,202388882200,202300002633,202300012479,202388883790,202300000650,202388881517,202300002993,202388882631,202388881181,202300007982,202388880127,202388880317,202300002810,202388882793,202388884767,202388881880,202388881441,202388882524,202300002407,202388881144,202300011205,202300011908,202388883672,202300012523,202300000121,202300013972,202300002483,202388880236,202388881067,202388882481,202388883965,202300012947,202388884962,202388881289,202300002726,202300010562,202388882395,202300012333,202300004205,202300002773,202300011974,202300010473,202300003883,202388883329,202388882132,202388883935,202388882816,202300010451,202388884061,202388881866,202388882799,202300010084,202388883914,202300011436,202300012820,202388884804,202388880950,202388880208,202388882867,202300013026,202388882177,202388880542,202300001742,202388883612,202388882965,202388881061,202388884691,202388882475,202300000935,202388884661,202388881244,202388883272,202300004180,202388882805,202300002732,202388881303,202300007874,202300002826,202300002686,202388880151,202300012590,202300002427,202300010463,202300012349,202388880090,202300002743,202388883102,202300002979,202388882917,202388881310,202388880324,202388881833,202388883801,202300004222,202388883223,202388880405,202388884560,202300004008,202300002782,202300010365,202300011512,202388882261,202388883432,202300009415,202388881357,202388882960,202388881214,202388882905,202388884730,202300000914,202388882127,202388882877,202388880269,202300010982,202388882621,202300002424,202300003762,202388884740,202388883716,202388881947,202388883312,202300000691,202388882931,202300007997,202300012395,202388884113,202388881126,202388882534,202388884587,202388881431,202300001974,202388883058,202388882725,202388883622,202388884554,202300007946,202388882846,202388882255,202388883815,202388880571,202300010572,202300010206,202388883446,202388882335,202388884959,202388882429,202388881147,202300010428,202300012235,202388881220,202300012998,202388882919,202388883972,202300008326,202388884129,202388881422,202300010323,202388884793,202300009439,202300010240,202388880362,202388883573,202388883724,202388883353,202388883324,202300010576,202388883899,202300009417,202300010093,202388883621,202388883509,202388884686,202300004086,202300002917,202388881559,202388881153,202300009717,202300002500,202388882202,202300011474,202300011998,202388884728,202388881859,202388880302,202388883958,202388882709,202300002628,202388880694,202388883635,202388880432,202388883544,202300002780,202388880045,202388882259,202388882536,202300012323,202300000640,202300010466,202388880310,202388881044,202388884054,202300004950,202388883310,202300002751,202388883448,202300002678,202388884823,202300010269,202300010430,202300011712,202388882596,202388880528,202388882191,202300002857,202300011497,202300011959,202388882577,202388881470,202388881149,202388883830,202388883740,202388884901,202300002844,202388882964,202300012837,202300001365,202388884817,202300010488,202388882478,202388882554,202300003844,202300012453,202388884441,202388882197,202388880501,202300007935,202388880522,202388884117,202388883775,202388884591,202300010472,202388881435,202300012595,202388881003,202300011861,202300010529,202388883934,202388882625,202388882092,202388883712,202300012581,202300007205,202388881943,202388883123,202300010228,202300012245,202388880110,202388881210,202300009708,202300007964,202388883844,202300012275,202300008385,202300001150,202388883685,202388883045,202388883029,202388881117,202388881967,202300012854,202300002642,202300004873,202388881853,202388882328,202388883067,202388882773,202388883186,202300010478,202300012385,202388881016,202300009887,202300004117,202300002429,202388884625,202388882895,202388881337,202300002830,202388884187,202388880147,202300001519,202388880096,202300011482,202388884994,202388882180,202300001745,202300010930,202388882331,202300009605,202388880470,202388884093,202388881247,202388881847,202388881081,202388883213,202300012552,202388882721,202300002863,202300012329,202388883255,202388882294,202300012400,202388884534,202300011392,202300012536,202388880200,202388883854,202388880014,202388880080,202388880265,202388880313,202388883100,202300002696,202388884410,202388884515,202300011762,202300004961,202388884734,202388882439,202300012831,202300004563,202388884952,202388884715,202300011508,202388880561,202388881196,202388884679,202388883964,202300011836,202388880221,202300004234,202300001789,202300009611,202388881184,202388882921,202388883940,202388883653,202300001215,202300012542,202388883120,202388884972,202388882107,202300002739,202300000866,202388881141,202300007865,202388882668,202388880259,202388882166,202300010242,202300010600,202300012423,202388881254,202388884026,202388882086,202300004645,202300002895,202388881317,202300012867,202300009888,202300012475,202388884170,202388881099,202300009645,202300010515,202388884520,202388884405,202300004710,202300003644,202388881549,202388884087,202300000747,202300007917,202388882735,202300010584,202388881350,202388883044,202388882584,202388881230,202300008418,202388883373,202388882419,202300011835,202388882325,202388880295,202388883881,202300012493,202388883456,202388884204,202388884641,202388880060,202388883692,202300004490,202300002608,202388880121,202388884425,202388880285,202300012881,202388883410,202388881455,202388884761,202388884941,202388882358,202300010276,202300004375,202388884136,202388884995,202388880156,202300011950,202388882661,202388884857,202300012961,202388884467,202300008963,202300011588,202300003889,202388883706,202388883386,202388881901,202388884672,202300002702,202300012894,202388884837,202388880279,202300010457,202300004898,202300012342,202388884877,202388883920,202388883040,202300001497,202388883486,202300012806,202300012911,202300012370,202388883309,202388882864,202388882902,202388881987,202388884604,202388883007,202300012512,202300010845,202300011444,202388882183,202300002663,202300002548,202388882348,202388884714,202300001919,202388880054,202300010503,202388882655,202300003871,202300010418,202388880341,202300012851,202300004133,202388881533,202388883370,202300001200,202388883382,202388881438,202300012598,202300002716,202388882702,202300009657,202388883236,202388880491,202300002413,202300012360,202388881807,202300010509,202388881340,202300004782,202388883472,202300002697,202300001524,202388883739,202300009775,202300012376,202388882120,202388881102,202300011984,202388882741,202388882570,202388883376,202300008888,202388882311,202388880506,202388880347,202300011602,202388882861,202388884354,202388884765,202300010590,202388882278,202388882354,202300002819,202300012521,202300009620,202388882531,202300012328,202300001204,202300012801,202388884531,202300002925,202388882555,202300003841,202300010485,202388884327,202388882196,202388883517,202300002540,202388884444,202300012232,202388884490,202388883890,202388881284,202388883857,202388884627,202300002411,202388880214,202300009050,202300002964,202388884063,202300002516,202388883490,202388884455,202300001512,202300007852,202388884190,202300009614,202300000663,202300004825,202300012543,202388882150,202388881015,202388882924,202300002783,202300002466,202300010499,202388880496,202388882804,202388883064,202300001856,202300012276,202388884894,202300012246,202388881209,202388880942,202388880174,202300002667,202300007933,202388884986,202388882563,202300002781,202388880048,202388884954,202300002855,202388880242,202388881272,202388882820,202300012270,202388882506,202388882906,202388883839,202300012240,202388881215,202300012420,202300011804,202300002827,202388882458,202388883863,202300012264,202300012589,202300001274,202388881013,202388884543,202300010481,202388882637,202388884792,202388882246,202300001746,202388881078,202300002538,202388883278,202388880465,202300010351,202300001324,202300004100,202388882961,202388881278,202388882492,202388880023,202388882880,202300002432,202300012234,202300003609,202300010429,202388881473,202300012923,202300007841,202388880268,202388882679,202300002821,202388883152,202300008003,202300010526,202300012466,202300007716,202388882289,202300009622,202388881889,202300010467,202388882078,202388884588,202300004220,202388884933,202300011897,202300013065,202300002872,202388883634,202388883177,202300002468,202300000965,202388883797,202300012445,202300004593,202300007593,202388882372,202300010223,202388884895,202300010284,202388883926,202388880554,202388883419,202388884016,202300011914,202388883600,202300007288,202300004112,202388881311,202388883208,202300012388,202300008294,202388883183,202300009608,202388883511,202300002738,202388880228,202300002858,202300012863,202300002653,202388881569,202300002795,202388884322,202300010491,202300012935,202388883392,202300001892,202388880099,202388883097,202388882155,202300000846,202388880365,202388881172,202388881828,202300004653,202388884529,202300002882,202300012902,202300001968,202300002457,202300004635,202388884176,202300012470,202300011969,202300012202,202388882771,202300009609,202388882674,202388881689,202388882164,202300012421,202388884668,202300002962,202388884752,202300002441,202388884586,202388884809,202300010283,202388883300,202300012243,202388881212,202300002438,202300004973,202300010205,202388883028,202300000945,202300011080,202300012984,202388880409,202388882139,202388883777,202388884869,202300004265,202388884779,202388883194,202300009623,202388882785,202300009115,202300012415,202388883153,202388884738,202388881169,202300012253,202300009423,202388884988,202300001356,202388884958,202300011823,202300012938,202300001882,202388884722,202388883952,202388884149,202300002794,202388880426,202388884685,202388882444,202388883510,202300011054,202300007360,202388884896,202300002974,202300011492,202300009709,202300011763,202388881297,202388880396,202300002935,202388881921,202388883146,202388884175,202300008335,202300002886,202300009610,202388881423,202388884864,202388880150,202388883093,202300012422,202300007870,202388880307,202388882364,202300010523,202388880448,202388883250,202388883603,202300011822,202388884494,202388884987,202300009424,202300002431,202388884900,202300001888,202388883831,202388883951,202388882254,202388880467,202388881599,202388883161,202300002476,202300011498,202300002804,202300010528,202388882140,202388883927,202300002880,202388881887,202300008130,202388884116,202388884180,202388880445,202300002986,202388884020,202300011606,202300011742,202388881224,202300012231,202388882830,202388884619,202300007301,202300000888,202300009425,202300001099,202388883887,202300002563,202300004122,202388884487,202388884309,202300004044,202300002922,202388884969,202300013058,202300009617,202300007724,202388880334,202388883151,202300000667,202300012255,202300002753,202388884181,202300007972,202300012373,202388880584,202300004946,202388882875,202300012988,202388883901,202388881269,202388882375,202388882736,202300011815,202388883610,202300002786,202388883794,202388882656,202388883825,202388883765,202388882265,202388880344,202300012457,202300002727,202300008971,202388882847,202388882884,202300011888,202388881900,202388883970,202388882404,202300012891,202300010535,202388881957,202300007015,202388884404,202388882915,202388881927,202300009774,202388884720,202300004373,202300010568,202300010210,202388881283,202388881064,202300002477,202388883011,202300010354,202388881973,202388882003,202388883053,202300002543,202388883516,202300011902,202300000012,202388884871,202300004830,202388884049,202388882646,202300002879,202300004650,202388881666,202300010199,202300012884,202300002422,202388881458,202388884744,202388880370,202388882218,202300012363,202388883316,202388882449,202388883430,202300012410,202388881039,202300010593,202388880141,202388884805,202388883306,202300010438,202388883436,202300010217,202388884145,202388882345,202300010361,202388880051,202388882560,202388883289,202388883172,202388884107,202388883630,202388884564,202388884160,202388884597,202388881257,202388884123,202388883261,202388882089,202388884423,202300007768,202300011848,202388883203,202388880414,202300007234,202388880356,202388883726,202300012261,202388880086,202300011702,202300002982,202300004715,202388880782,202388883106,202300009418,202388882370,202300001864,202300002492,202388881213,202388883837,202388880479,202388880457,202388883527,202388880696,202388882427,202388880303,202300012955,202300011385,202300003853,202388883766,202388883175,202300001290,202388881645,202388881836,202388883971,202388880384,202388884667,202388881049,202388882288,202300011432,202388883132,202300002829,202388882855,202388884015,202300002977,202300002426,202388882612,202300012840,202388884824,202300002677,202388884011,202388882595,202300012286,202388882490,202300002856,202388883624,202388881076,202300012557,202388883020,202300011958,202388881651,202300012534,202388881006,202388884527,202300011895,202300000124,202300002689,202388882157,202388884465,202388880556,202388881950,202300000848,202388882095,202300010356,202300011504,202300002479,202300003842,202388883757,202388884095,202388881975,202388883211,202388881079,202300012451,202388881306,202388880098,202300002433,202388881285,202300010566,202300012835,202388880082,202388884576,202388881133,202300010591,202388883082,202388882532,202300011900,202300009619,202388880393,202300010622,202388881001,202300012538,202388882707,202300003866,202388884486,202388883524,202300004947,202388880455,202300012986,202300012507,202300001148,202388883903,202300004570,202388883683,202388884813,202300002517,202388882796,202300013134,202388881959,202388883135,202388881052,202388882946,202300010244,202300001035,202388884125,202388883787,202388884376,202300012309,202300010476,202300010134,202388881036,202300011850,202300008232,202388882402,202300009858,202388881494,202300004381,202388882585,202300011947,202300010767,202300000741,202388881550,202300007135,202300007930,202388883503,202388884143,202300009649,202388883579,202388881383,202388883487,202300010246,202300002591,202300004428,202300011427,202388883412,202388882170,202388882777,202300011963,202388882548,202300002762,202388881253,202388881130,202388884023,202388880316,202300012866,202388883650,202388883116,202300007983,202388882558,202300011953,202300011506,202388883548,202388883870,202300002729,202300012478,202300012962,202388880346,202300002505,202388881544,202388882176,202388883615,202388882511,202300002414,202300010448,202300010291,202388882275,202388882762,202388882950,202388883341,202388883367,202300002453,202388881259,202388880330,202300011865,202300003510,202388880081,202388883851,202388882091,202388884057,202300002420,202388881166,202388882622,202388883561,202388883083,202300011439,202300012824,202388881721,202300010513,202300011978,202388881434,202300012594,202300002777,202300012461,202300010185,202388883406,202388880566,202388883165,202388884925,202300000795,202388880230,202388884146,202300010729,202388883628,202300002651,202300002506,202388881104,202300011988,202388882591,202388882494,202300004359,202388882827,202388880452,202388881223,202388883291,202388884200,202388881140,202388884013,202388881960,202300012426,202388883109,202388882945,202388884790,202388883786,202388882240,202300012975,202300010538,202388882403,202300008255,202300011851,202388882301,202300012229,202388883171,202388884110,202300000939,202388880517,202388880636,202300011382,202300002527,202388882205,202388881936,202388882440,202388881748,202388882344,202388880540,202388880224,202388883525,202388880461,202388882012,202388881236,202388881119,202388881073,202300007177,202388883898,202300001191,202300012993,202388880458,202388883751,202388883091,202388880254,202388881158,202388881447,202388884069,202300003494,202300010648,202300009822,202300002889,202388882303,202388881895,202388883264,202300009325,202388883784,202300004224,202300012316,202388883623,202388882724,202388881626,202388882194,202388883057,202388882317,202300012448,202388881978,202388884706,202300012000,202388883016,202300012842,202388883036,202300011824,202388883601,202300001062,202388884989,202300012999,202388883297,202388880593,202300009755,202300000318,202388881042,202300002598,202388883128,202300010987,202388883660,202300011608,202388883355,202388882097,202388884055,202300010620,202388881325,202388881092,202300004562,202388882533,202388884868,202300000063,202388884114,202300002576,202300000792,202388880428,202388881912,202388884443,202300002541,202388884548,202300007941,202388881222,202300002906,202388884718,202388882828,202388882592,202300011483,202300009427,202388883616,202388883499,202300012942,202388884960,202388880372,202388884742,202388884058,202388881165,202300000842,202388884631,202388881945,202300011440,202388884593,202300000059,202388883982,202388883932,202300001205,202388883405,202388881672,202388880049,202388882263,202300012228,202388882562,202388881855,202300012570,202300002644,202300007666,202388880518,202388883886,202388883632,202300009698,202388880112,202300012247,202300011930,202388882206,202388884732,202300009413,202388884232,202300012829,202388880358,202388884748,202388882527,202388882168,202300002832,202388884456,202388882465,202300012425,202300002589,202300002680,202388882239,202388882882,202388882849,202300001792,202388882302,202300011399,202300012974,202300001266,202388882710,202388884559,202300009825,202300011386,202388881858,202300002532,202388884432,202300002933,202300003695,202300011513,202388883607,202300012929,202388881356,202300011765,202300009728,202388883588,202388881047,202388880152,202300001018,202300001573,202388882161,202388884192,202388882366,202388883340,202388882673,202300007872,202388883666,202388883134,202388882227,202388880003,202300002744,202388884753,202300004639,202388882768,202388883363,202388884128,202388883802,202300007948,202388884553,202388881844,202388883163,202388884492,202388882428,202388882336,202388883445,202300012501,202388882386,202300012284,202388881221,202300012382,202388881924,202388884413,202300002691,202300001584,202300011331,202388882452,202388884357,202388881948,202388883717,202300001473,202388883979,202300012394,202388880738,202388884778,202388881432,202300004880,202300007893,202388883896,202300007300,202300001712,202300007181,202388883733,202388883590,206600401236,202388880019,202300012859,202300004175,202300002657,202388880504,202300007484,202388880529,202300004014,202388884426,202300012875,202388880325,202388882815,202300002802,202388881262,202388881529,202300013069,202388882786,202388883698,202300011972,202300002943,202388882074,202388882456,202388883478,202300012919,202388884569,202388884942,202300009420,202300007913,202300002550,202300012441,202388883332,202388882446,202388880168,202388881985,202388880478,202388880423,202388882319,202300001407,202388884984,202388883879,202300011532,202300002937,202300007998,202388884841,202300001294,202388880072,202300000807,202388882080,202388881175,202388883704,202388881687,202388883415,202388883095,202388882753,202300009249,202388881874,202300012585,202300010301,20180000638152,202300009629,202300007291,202300012826,202388882340,202300011808,202388884953,202300010225,202388881274,202388881801,202388882819,202300012991,202388880107,202300012242,202300002916,202388881564,202388884557,202300002870,202388884153,202388883957,202300002641,202300001409,202388882014,202300010401,202388883795,202300010495,202388880431,202300012547,202388881309,202300010542,202300012469,202300003694,202388883266,202388884794,202300010479,202300012314,202300004233,202300002767,202300000594,202388882460,202388882675,202388880256,202388883861,202388881956,202388882102,202388881415,202300012937,202388882430,202300004121,202300001326,202300010209,202388880550,202300008667,202388884721,202300011710,202388883875,202300007953,202388881846,202388880181,202300002655,202388884100,202300010607,202388881028,202388882934,202300011860,202300007722,202388884780,202388883560,202388882230,202300012416,202300002600,202388880136,202388884411,202388882454,202300007839,202388881170,202300002525,202300009690,202388880367,202388881962,202388884879,202388884579,202300012525,202300008176,202300004708,202388883488,202300000822,202388882776,202388883570,202300012406,202388882586,202388882653,202388884909,202300010420,202300002647,202388882393,202300012491,202388881291,202300009496,202388881551,202388883743,202388882181,202300011446,202300002665,202300007144,202388883238,202300009664,202300002520,202300004934,202388884883,202300011920,202388881338,202300010511,202388882687,202388881368,202388884512,202388884876,202388881535,202300003710,202388883258,202300011976,202300008212,202388882817,202300012879,202300011200,202300002482,202388882659,202388882557,202388880345,202300012855,202388881852,202300012477,202300012374,202388883737,202388884005,202300011986,202388884906,202388881286,202300002841,202388880248,202300002671,202300010258,202388881229,202388881971,202388882480,202388884711,202388884910,202388881290,202388884982,202388882394,202300002646,202300012948,202388880296,202300003249,202388880114,202388880580,202300010442,202388884450,202388884880,202388884628,202388880596,202300010306,202388883730,202300010454,202300001494,202388880263,202388881677,202300009445,202388882628,202300007830,202388884840,202388881034,202388882925,202300010407,202388881500,202388881243,202300010252,202388880429,202388882474,202388883520,202388880507,202300004196,202388880016,202388882601,202388883047,202300012944,202388884694,202300004191,202300009429,202388880010,202300012259,202388882800,202300012916,202300010943,202388884047,202300003885,202388883695,202300002776,202388884595,202300008995,202388882133,202388884973,202300002611,202388884926,202388880565,202388882005,202388880472,202300002924,202300004630,202300012554,202300013174,202388882195,202388883398,202388880484,202388881148,202388881472,202300008625,202300011989,202300001073,202300007207,202388883714,202388883852,202388883358,202388883655,202388882451,202300002818,202300004854,202388884873,202300010311,202300000999,202388881388,202300007752,202300002877,202388882296,202300009941,202388884848,202388884169,202300000159,202388881118,202388883348,202388881969,202388883190,202388880399,202388881084,202388883225,202388880192,202388880220,202388882713,202388883459,202388881466,202300011760,202388881935,202388883842,202388884890,202388882499,202300010220,202388880539,202388881746,202388882343,202300011813,202300012928,202388882441,202388884503,202300002668,202388883577,202300011645,202388880490,202300003006,202300012263,202388883320,202388881825,202388882670,202388882359,202300010597,202388883158,202388884538,202388881312,202388883938,202388882701,202388880326,202300011782,202300011973,202388884043,202300001965,202388881263,202388882758,202388881373,202388880801,202300010508,202388882900,202300004948,202300002676,202388884690,202300011882,202300010056,202388883611,202300000872,202388884611,202300003355,202388881478,202388883591,202388883467,202300012482,202388882410,202300012860,202300010248,202300001931,202388882143,202388884417,202388880130,202388880381,202388883805,202388884131,202300004675,202300011869,202300010120,202388883335,202388880094,202300002402,202388884937,202300013073,202388882224,202388880364,202300002511,202388881353,202388881070,202388882728,202300002915,202388883530,202300010203,202388880336,202300011828,202388882969,202388882568,202388883817,202300010181,202388881920,202388881489,202388882017,202388884707,202300001923,202300010402,202388884914,202300011528,202388883609,202300011689,202300010575,202300004334,202388882126,202388883301,202300010204,202388880513,202300002627,202388881860,202300000947,202388884915,202388883206,202388883181,202388882541,202388881525,202388884927,202300010241,202300002683,202300012531,202388881691,202388884585,202388884775,202388884751,202388884067,202300001057,202300012997,202300004984,202388884081,202388883295,202388881219,202388882192,202388883054,202388884440,202300010412,202300003845,202388882551,202388881112,202300000775,202300012308,202300002793,202300010353,202300012464,202388881091,202300009989,202388883977,202388884932,202388884870,202388883776,202300000641,202300004267,202388882535,202300010235,202388883480,202388880270,202388881814,202388883658,202388880495,202388884360,202388883847,202388880077,202388882618,202388883719,202300007204,202300000384,202388883909,202388883129,202388881692,202300002416,202300012575,202388883231,202388881869,202388882098,202388882135,202388881024,202388884045,202388881892,202388880055,202300010694,202300012484,202388882727,202388883219,202388884835,202300011844,202388883277,202388883813,202300002674,202300007299,202388884237,202300010059,202300007892,202300011981,202300003806,202388882872,202388883593,202388882603,202300010520,202300011911,202388883104,202388884582,202388883866,202300004431,202300002509,202300009628,202300010299,202300003491,202388884173,202388882979,202388882693,202388880322,202388883946,202388883648,202300002705,202300012206,202388881520,202300002990,202388884028,202300008939,202388880712,202300010201,202388882322,202300001389,202388884828,202388881918,202388883819,202388884653,202300001925,202388883333,202388881806,202388882129,202300004981,202300011768,202388882903,202388880578,202388883731,202388882219,202388881822,202300012808,202300001483,202388883988,202300002992,202388884024,202300011962,202388882084,202388883708,202300007984,202300011411,202300013027,202300011946,202388883350,202300011190,202388884112,202388881915,202388882323,202300012849,202300004141,202300003453,202300002909,202388884089,202388883168,202388880421,202388883009,202300007812,202388882733,202300010842,202388881738,202388881065,202388884816,202388884449,202388881201,202300010449,202300012357,202388882213,202388880492,202300013899,202388883425,202388883085,202388882276,202388883694,202388882018,202300007103,202388881023,202300009773,202300010360,202300011952,202388882806,202388884446,202388882415,202388882309,202300003592,202388880209,202300000730,202388884616,202300002504,202388883498,202300010072,202388882739,202388882175,202388884134,202388881362,202388884238,202300002675,202388880162,202388881412,202388884079,202300007312,202300002229,202388881101,202388882973,202300012959,202388883873,202388884978,202300013037,202300007362,202388883812,202388884659,202388881238,202300007990,202388882936,202300002614,202388883641,202388880291,202388884645,202300004213,202300003882,202300012516,202388882159,202300002356,202388883565,202300010294,202300011099,202300002419,202388882516,202300012350,202388883620,202388883508,202300007172,202388881352,202300004181,202388884085,202300002914,202300003835,202388880575,202300011996,202300012953,202388884479,202300010556,202388882389,202388883637,202300010202,202388884913,202388882649,202388883145,202388881919,202388880463,202388881491,202388883818,202300012402,202388882307,202300002765,202388881248,202388883388,202388884796,202388883268,202300013122,202388882286,202388883992,202388881378,202388884773,202388880211,202300013074,202300004897,202300012344,202388884769,202300009648,202388883578,202388882526,202300002835,202300010143,202388882943,202300002592,202388882749,202300011868,202388884518,202388880068,202300001794,202388883384,202388880378,202388880125,202388880315,202388883115,202388884712,202388881495,202300011833,202388882421,202388880339,202300010560,202388883883,202388880476,202388882865,202300003640,202300011992,202300007599,202388883906,202388883042,202300012437,202388881348,202388884506,202300012576,202300007221,202388881864,202300002758,202300002415,202388882898,202300007045,202300008997,202388884596,202388884642,202300002939,202388880119,202300002610,202300001206,202388883531,202300001992,202388880287,202300010007,202300001934,202388884856,202300010406,20190002853944,202300004189,202388881305,202388884075,202388880970,202300003328,202388881103,202300008994,202388883614,202300009430,202388881059,202388882137,202388881831,202388881026,202300002709,202388883699,202388881528,202388884030,202300004206,202300004273,202388880057,202300010006,202300012817,202388881951,202388880006,202388884633,202388881450,202300002524,202388884760,202300012573,202388881204,202300012429,202300002555,202388881056,202388884825,202300007178,202388883450,202300011527,202388881540,202388884080,202388883732,202388882314,202388884101,202388882575,202388884701,202388880320,202388881648,202388884174,202300011855,202300003756,202300001944,202388883567,202388884865,202300002989,202300012811,202388883416,202388881686,202388881819,202388882521,202300004293,202300008604,202388881277,202300010851,202300002850,202300003832,202388884887,202388883746,202388884949,202300010939,202300012488,202300002626,202388884830,202388884033,202388882484,202388883144,202300013032,202300002790,202388880035,202388880178,202388883051,202388880509,202300010731,202388880524,202300009768,202388883828,202388882493,202388880420,202300013000,202300001371,202300004125,202388884766,202388882623,202300012257,202300002444,202300012520,202388880267,202388881719,202388880139,202388881536,202300007237,202388882781,202300004648,202300012895,202388881318,202300010531,202388880407,202300012462,202300010363,202388882011,202388883763,202300012456,202388884158,202388884092,202388881208,202300010279,202300002436,202300001853,202388882373,202300010581,202388882957,202300002428,202388881159,202300002442,202300002410,202300002741,202388883489,202300013054,202388882546,202300009613,202388883711,202388883968,202300001428,202388880413,202300010537,202300002615,202388883557,202388884380,202300000154,202300010236,202388883422,202388884464,202388882210,202300009685,202388883720,202388881411,202388880161,202300002836,202388883493,202388882605,202388880207,202388882907,202300003597,202388880590,202388882990,202300002632,202300012560,202388883811,202300011957,202388883546,202300008791,202300012968,202300012393,202388882308,202300004047,202388883705,202388883269,202300002948,202388881127,202388881379,202388882285,202300008089,202388882676,202300007767,202300009630,202300007156,202388882447,202388884684,202300001323,202300012934,202388884246,202388880533,202388883393,202388882186,202300011997,202388881986,202388881294,202300010417,202300002471,202300011943,202388880066,202388880376,202388883569,202300004388,202300012404,202388883086,202388883652,202300010674,202388882983,202388883242,202300003427,202300002430,202300002512,202388880212,202300013076,202388881384,202300001055,202388882751,202388880581,202388880475,202388881106,202388883617,202388881727,202300012439,202300011816,202300011186,202388883142,202388884854,202300013029,202388880564,202388883824,202300001381,202388883230,202388884481,202388883068,202300002996,202388883551,202388880390,202388883533,202300010288,202300012578,202300003187,202388883319,202388883855,202388880144,202300002901,202300003595,202388884003,202300003053,202388883496,202300012433,202388881773,202300002562,202300002669,202300009604,202388881499,202388880401,202300002300,202300012857,202388882413,202300001415,202388882994,202300002864,202388883462,202388883867,202388881878,202300010305,202300011906,202300013112,202388882892,202388884629,202300004905,202388883038,202388884453,202300010247,202300013055,202388882547,202388884368,202300004236,202388881252,202388883088,202388881035,202388882926,202388882982,202388880281,202300012865,202388882479,202388883372,202388883822,202300009192,202300010259,202388880193,202300001387,202300010763,202300002724,202388880937,202300012248,202300011481,202388880029,202300002847,202388883439,202388880172,202300003578,202300010290,202388884763,202388880373,202388884573,202388883912,202300010944,202388884186,202388883342,202300001520,202388882949,202388881258,202388883553,202388882643,202388883076,202388882704,202388883270,202388881242,202300008871,202388880473,202388880508,202388883869,202388883519,202388881932,202388880015,202300009940,202300009355,202388884693,202388881401,202300012943,202300010424,202388883292,202300002434,202388882117,202300001902,202388882381,202388883442,202300012940,202388880427,202388882251,202388883759,202388884148,202388884550,202388884031,202300009525,202300010309,202388882927,202300012897,202388881390,202388883984,202388881090,202300009978,202388884060,202388883359,202388883915,202388882766,202300002593,202300003837,202388881933,202388881464,202300007400,202300003300,202300001859,202388882824,202388885000,202300012926,202388882841,202300003268,202388882009,202388884038,202300012566,202388883227,202388881085,202300012496,202388883522,202388882715,202300012311,202388880442,202388882241,202300002956,202300010672,202388881635,202300004790,202388884066,202388881161,202388881881,202388883322,202300010168,202388882361,202300011871,202388880008,202300012355,202300009668,202300002522,202300010641,202388883642,202300008078,202388880328,202300012980,202300012468,202300004658,202388884677,202300002613,202388880385,202300004533,202388883697,202388883554,202300002944,202388881192,202300002456,202388884152,202300010551,202388884472,202388880573,202388881904,202388882472,202300004015,202300002798,202388882664,202388884688,202388881361,202388880545,202388882174,202388882387,202300002218,202388880592,202300012381,202388882909,202388882938,202300012908,202388882283,202300004695,202388880210,202300003949,202388881875,202388884772,202388884756,202388882141,202300011965,202388881426,202388882083,202388883566,202300004063,202388881128,202388880069,202300009547,202300002535,202388882422,202300010415,202300013034,202388884912,202388882486,202300012442,202300002551,202388881072,202300001192,202300010047,202300011995,202300000768,202388882507,202300001873,202388881216,202300012876,202388883640,202388882935,202300007991,202388882638,202300002942,202300010319,202300004493,202388880387,202388881124,202300008468,202300011542,202388882538,202300002772,202300012920,202388883997,202388880273,202388882160,202300010088,202388883907,202388882457,202300002418,202300010444,202388881867,202300003136,202300010295,202300004016,202388881359,202388882742,202388880245,202300001713,202300011983,202388880020,202388883874,202300009222,202300012958,202300004176,202388884836,202300002656,202388883377,202388883275,202388882469,202388883112,202388883646,202388882695,202388881249,202388884638,202300008920,202388883483,202300001477,202388883094,202300012528,202388881329,202388882854,202300012269,202388881444,202300004092,202300001653,202300007914,202300009419,202300000760,202300002490,202388881109,202388883585,202388880204,202300002719,202388882390,202300001393,202388884480,202388880300,202388882320,202388881233,202300010262,202300012221,202388884655,202300011183,202300004394,202388882581,202388880706,202388880511,202300009396,202300010267,202388883768,202300008567,202388880398,202300010497,202300012828,202388884808,202300001304,202388881803,202300009416,202300002975,202300004340,202388881459,202388881938,202388883303,202300002685,202300010239,202388881139,202388881954,202300012348,202300002963,202300010464,202388881096,202388883943,202300012888,202388882401,202388883973,202388880133,202300010322,202300013047,202388882539,202388884438,202388883953,202388882549,202300003848,202388884098,202388882256,202388880042,202388884822,202388883676,202388883892,202300010207,202388884723,202388882114,202300011936,202388882593,202300010188,202388880451,202388881376,202300010233,202300010588,202388883313,202300002750,202388883849,202300003968,202388881872,202388882620,202300012532,202388883645,202388881649,202388884428,202388882932,202300010315,202388881266,202388881131,202388882407,202300002602,202388881033,202388881019,202300010303,202300012583,202300009874,202388881164,202388880597,202300002443,202300010167,202388881676,202388881820,202388882280,202388882941,202388883169,202388883745,202300002907,202300011990,202300001596,202388884907,202300011944,202388881493,202300002618,202388882716,202388881260,202388882020,202300011769,202388881021,202388884164,202388883639,202300002518,202388882626,202300011922,202388882510,202388883343,202388882947,202300010594,202300012917,202388881227,202300002843,202300010080,202300001144,202300007881,202300004377,202388884921,202300001939,202300004032,202300010404,202388884800,202388883760,202388883582,202300010700,202300007498,202300001308,202388882504,202300012272,202388881940,202300010437,202388881461,202388884265,202388880498,202300012563,202388880187,202388883080,202300002779,202300011521,202300002470,202388883941,202300010642,202388881095,202300001424,202300004634,202300011854,202300012886,202388882920,202388881011,202300010324,202388883804,202300011802,202388883664,202388884194,202388880091,202388883725,202388883572,202388884957,202388882334,202300010569,202388881280,202300011040,202300007896,202300009946,202388881475,202388882606,202300009745,202300012236,202388883399,202388882722,202300002536,202300000806,202388883216,202388881980,202388881515,202300010489,202388880040,202300010465,202388883195,202300010318,202300012592,202388884646,202300002823,202300002752,202300012252,202300001852,202388884053,202388883599,202388882495,202388880253,202300011821,202388881367,202300011499,202300013046,202388884332,202300000797,202388880037,202300001942,202300002792,202388883581,202300008902,202388880176,202388882995,202388882235,202388883192,202388882779,202300002717,202388880124,202300001459,202388883407,202300007824,202388881167,202300003190,202300002445,202300011923,202388884630,202388882152,202388882355,202388883026,202388882682,202300002816,202300007848,202388883657,202388880456,202388882501,202388880034,202388882123,202300011928,202300002437,202300010583,202300001298,202388884811,202388884501,202300008025,202300008686,202300003868,202300002530,202300011701,202388880516,202388883789,202300002452,202300011131,202388881419,20190003030310,202300012474,202388883575,202388882611,202388883860,202388883352,202300009059,202388883671,202388883137,202388880551,202388882463,202300002682,202300002587,202300012914,202388883164,202388881849,202388883627,202388883518,202300007551,202388882719,202300002638,202388883290,202300011212,202300012283,202300001894,202300010213,202388882379,202388884819,202388882435,202300011819,202300002755,202388883121,202388880558,202300007845,202388882684,202300010514,202388884408,202300010230,202388882277,202388880063,202388883773,202388883257,202388884783,202300011979,202388881433,202300011863,202388882929,202388880835,202300010500,202300011510,202300012300,202300002784,202388884832,202388883962,202388880603,202388884562,202388884002,202388882121,202388882876,202300012277,202388882105,202388884064,202388883728,202300007270,202300009056,202388880450,202388883351,202388883858,202300000715,202300004913,202388880088,202388884189,202300011886,202300004820,202300000824,202388881898,202388884789,202388883184,202300010335,202388883263,202300012409,202300002892,202300012387,202388880282,202388883062,202300002640,202388883224,202388881964,202388882262,202388883345,202300004009,202300010371,202300001927,202300002554,202300011810,202300010577,202300001691,202388883431,202300011926,202388882128,202300001872,202300007351,202300000913,202388884610,202300010435,202388882757,202388884669,202300002978,202388883103,202388880089,202388882614,202388883723,202388880359,202388881643,202388880323,202300007837,202300012873,202388882918,202300011853,202300002708,202300011891,202388884929,202388884862,202388880525,202300010554,202388880353,202388883218,202300012555,202300011847,202388883754,202388884860,202388882667,202300002474,202300007283,202300010571,202388882747,202300003404,202388883833,202300011723,202300010028,202300007087,202388880557,202300012250,202388884946,202388884739,202388883929,202388883539,202388880195,202300007994,202388881395,202388882782,202388883251,202300011114,202300002947,202388880438,202300003422,202300002409,202388882169,202388883411,202388881332,202388883918,202388881053,202388882282,202388881129,202388881519,202388881179,202300010349,202300003716,202300002700,202388882690,202300002812,202388884839,202388883542,202388884650,202388881228,202388880297,202300012571,202388882803,202388880519,202388880113,202300002485,202388882207,202300012278,202300000732,202388883395,202300007922,202388880538,202388883618,202300001591,202388884235,202300004005,202300002546,202388881453,202388880083,202300012519,202388881704,202300012915,202300000614,202388883368,202300011538,202300004484,202300001958,202300012803,202300011866,202388882297,202388883638,202300007821,202300010534,202388882572,202388884798,202388883374,202388881505,202300011839,202300010546,202388880585,202300011530,202300007883,202388882436,202300001372,202300002560,202300011364,202388883048,202388883686,202300012931,202300001162,202388883900,202388883433,202388884248,202388882201,202300003072,202388882708,202388884434,202388880404,202388884382,202388880462,202388883346,202388882696,202388881399,202300012203,202300011968,202388884130,202300011889,202300002580,202300002746,202300012266,202388883101,202300000863,202300011612,202388880361,202388880460,202388883674,202300011883,202388883447,202388883894,202300011938,202388882112,202300010268,202388880226,202388880527,202388883470,202388883513,202300010038,202388884475,202300012218,202388880570,202388882578,202388881830,202388880197,202388881323,202388883402,202300002616,202300012396,202388881429,202300009624,202388883700,202300013067,202388884590,202300011403,202388882681,202388883126,202300004949,202388883311,202300002959,202388883564,202388881207,202388884737,202388884975,202388884208,202388884845,202388881190,202300003703,202300002997,202300000634,202300002351,202388882954,202388881694,202300012515,202300007051,202388880218,202300011915,202388882860,202300012353,202388883031,202388882172,202388880417,202300008694,202300011144,202300010432,202388881300,202300007497,202300011842,202388880503,202388884474,202388881906,202388880883,202300012215,202388880276,202300008341,202300012403,202388884795,202300011967,202388882632,202388884027,202388882752,202300010522,202388882790,202300003439,202300010458,202300002662,202300002549,202388883060,202300012440,202388880576,202388884086,202388883880,202388883453,202388883636,202300004166,202388883281,202388882837,202388881121,202388882648,202388883150,202300010486,202388884666,202388882556,202388882249,202300010172,202388883948,202388882416,202300001421,202300002650,202300012964,202388880229,202388881929,202388881546,202300004360,202388882115,202300002507,202300012497,202388883444,202388884992,202388883679,202388884489,202388884696,202388884199,202388884885,202388882154,202388881041,202300012412,202388882888,202388882233,202300012802,202300010186,202388881198,202388884109,202388883065,202388884680,202300009285,20180000344525,202300002867,202300010440,202388880945,202388883304,202388882822,202300004955,202300007934,202300010308,202388880261,202388883108,202388880145,202388884599,202388881416,202300012599,202388881014,202300002607,202388881839,202300002815,202388882149,202388881642,202388883201,202300010455,202300012582,202388881382,202300002953,202300001947,202388881842,202388884282,202388883284,202300012949,202388884483,202300002621,202300007692,202388881467,202388880579,202388884602,202300003256,202388880234,202388884459,202388881809,202300012822,202300011438,202388880062,202388880434,202388884122,202388884786,202388883381,202300012539,202388882985,202388882473,202300010253,202388881909,202388882006,202388884469,202300007506,202300002730,202300002635,202388882399,202388882992,202300008647,202388882869,202388881545,202388882912,202300001735,202300010216,202300011879,202300012982,202300002803,202388880290,202388883328,202388880116,202300009625,202388881046,202300012417,202300011435,202388882271,202300001542,202388883477,202300002824,202388883021,202388881343,202300000858,202388882515,202388883233,202388883604,202388884137,202300007894,202300002241,202300007513,202300011939,202300002900,202300012239,202388880104,202300012379,202300010549,202388881622,202300004103,202388884965,202388880184,202388881512,202388884660,202388881239,202388883001,202300012305,202300001295,202300012870,202300002809,202388882977,202300010543,202300007988,202300002703,202300002601,202388883073,202388882081,202388881176,202388880071,202300000644,202300008473,202300011573,202300012906,202388884195,202300008861,202388884584,202300011909,202388883247,202300010302,202388884774,202388881724,202388883507,202388880239,202388880026,202388883006,202300009680,202300010555,202388882998,202300012846,202388884435,202388881861,202300012952,202300002936,202388880464";
            var cardnolist = strCardNo.Split(',');
            if (cardnolist != null && cardnolist.Count() > 0)
            {
                foreach (var cardno in cardnolist)
                {
                    var mallcard = await mallCardRepo.GetAsync(t => t.MallID == 10683 && t.CardNo == cardno && t.Status == Mall.Enum.Status.Normal && t.IsBindUser == true);
                    if (mallcard != null)
                    {
                        var res = await BonusService.ModifyVipBonus(new BonusPostRequest() { MallID = 10683, Bonus = -50, BonusAction = BonusAction.Manual, UserID = mallcard.UID, RefID = "refresh_" + mallcard.UID, Reason = "ims积分返还" });

                        Console.WriteLine(res.Code + res.Message);
                    }
                }
            }
        }

        public static async Task RefreshMallCardFieldSettings()
        {
            List<MallCardFieldsSetting> list = new List<MallCardFieldsSetting>()
            {
                new MallCardFieldsSetting(){
                    Name="Credentials",
                    OpenMallCardField=OpenMallCardField.Credentials,
                    Desc="证件",
                    Type=Mall.Enum.MallCardFieldsType.Credentials,
                    Icon="sp_mall/28/6c/ac/83-8234-42ee-9ffb-07f64a532bee.png",
                    PlaceHolder="请输入证件号",
                    MinLength=0,
                    MaxLength=0,
                    IsCard=false,
                    IsMust=false,
                    IsModify=false,
                    IsPre=true
                },
                new MallCardFieldsSetting(){
                    Name="ChildrenBirthday1",
                    OpenMallCardField=OpenMallCardField.ChildrenBirthday1,
                    Desc="子女生日1",
                    Type=Mall.Enum.MallCardFieldsType.Datepicker,
                    Icon="sp_mall/46/59/34/be-bce7-403a-bb21-fecdb5c1d0dd.png",
                    PlaceHolder="请选择子女生日",
                    MinLength=0,
                    MaxLength=0,
                    IsCard=false,
                    IsMust=false,
                    IsModify=false,
                    IsPre=true
                },
                new MallCardFieldsSetting(){
                   Name="ChildrenBirthday2",
                    OpenMallCardField=OpenMallCardField.ChildrenBirthday2,
                    Desc="子女生日2",
                    Type=Mall.Enum.MallCardFieldsType.Datepicker,
                    Icon="sp_mall/46/59/34/be-bce7-403a-bb21-fecdb5c1d0dd.png",
                    PlaceHolder="请选择子女生日",
                    MinLength=0,
                    MaxLength=0,
                    IsCard=false,
                    IsMust=false,
                    IsModify=false,
                    IsPre=true
                },
                new MallCardFieldsSetting(){
                    Name="ChildrenBirthday3",
                    OpenMallCardField=OpenMallCardField.ChildrenBirthday3,
                    Desc="子女生日3",
                    Type=Mall.Enum.MallCardFieldsType.Datepicker,
                    Icon="sp_mall/46/59/34/be-bce7-403a-bb21-fecdb5c1d0dd.png",
                    PlaceHolder="请选择子女生日",
                    MinLength=0,
                    MaxLength=0,
                    IsCard=false,
                    IsMust=false,
                    IsModify=false,
                    IsPre=true
                }
            };
            await mallCardFieldsSettingRepo.InsertBatchAsync(list);

            var mcfsList = await mallCardFieldsSettingRepo.GetListAsync(sortExp: t => t.ID, sortType: SortType.Ascending, readPreference: ReadPreference.PrimaryPreferred);
            if (mcfsList != null && mcfsList.Count > 0)
            {
                var preList = mcfsList.Where(t => t.IsPre);
                var noPreList = mcfsList.Where(t => !t.IsPre);
                int sort = 1;
                foreach (var item in preList)
                {
                    await mallCardFieldsSettingRepo.FindOneAndUpdateAsync(t => t.ID == item.ID, MallCardFieldsSettingRepo.Update.Set(t => t.Sort, sort));
                    sort = sort + 1;
                }

                foreach (var item in noPreList)
                {
                    await mallCardFieldsSettingRepo.FindOneAndUpdateAsync(t => t.ID == item.ID, MallCardFieldsSettingRepo.Update.Set(t => t.Sort, sort));
                    sort = sort + 1;
                }
            }
        }
        /// <summary>
        /// 新天地数据清洗
        /// </summary>
        /// <returns></returns>
        public static async Task XTDCheck()
        {
            var projectconfig = await projectConfigRepo.GetAsync(t => t.ID == 15798);
            long inc = 0;
            bool isgo = true;
            do
            {
                var mallcardlist = await mallCardRepo.GetListAsync(t => projectconfig.IDList.Contains(t.MallID) && t.ID > inc, sortExp: t => t.ID, sortType: SortType.Ascending, limit: 1000, includeFieldExp: t => new { t.ID, t.UID });
                if (mallcardlist == null || mallcardlist.Count == 0)
                {
                    isgo = false;
                }
                else
                {
                    inc = mallcardlist.OrderBy(t => t.ID).LastOrDefault().ID;
                    foreach (var mc in mallcardlist)
                    {
                        var ishasuser = await userRepo.ExistsAsync(t => t.ProjectType == 15798 && t.ID == mc.UID);
                        if (!ishasuser)
                        {
                            await mallCardRepo.UpdateOneAsync(t => t.ID == mc.ID, MallCardRepo.Update.Set("Status", -1).Set("UpdateTime", DateTime.Now));
                            Console.WriteLine("MallCardID" + mc.ID);
                        }
                    }
                }
                Console.WriteLine("增量：" + inc);

            } while (isgo);
        }
        public static async Task XTDNewCard()
        {
            Dictionary<long, long> mallIdGroupToCloudDic = new Dictionary<long, long>
        {
            {2,10743},
            {1,10764},
            {3,10775},
            {4,10776},
            {6,10778},
            {13,10780},
            {5,10782},
            {7,10871},
            {8,10872},
            {9,10873},
            {10,10874},
            {11,10875},
            {12,10876},
            {14,11153},
            {15,11176},
        };
            //string strjson = "[{\"Mobile\":\"18821238180\",\"MallID\":\"6\"},{\"Mobile\":\"18580650986\",\"MallID\":\"5\"},{\"Mobile\":\"13817905465\",\"MallID\":\"1\"},{\"Mobile\":\"17109324201\",\"MallID\":\"2\"},{\"Mobile\":\"15023642852\",\"MallID\":\"5\"},{\"Mobile\":\"17137366486\",\"MallID\":\"2\"},{\"Mobile\":\"18221612182\",\"MallID\":\"3\"},{\"Mobile\":\"13774203413\",\"MallID\":\"2\"},{\"Mobile\":\"18680886928\",\"MallID\":\"5\"},{\"Mobile\":\"15811728200\",\"MallID\":\"6\"},{\"Mobile\":\"17301091596\",\"MallID\":\"2\"},{\"Mobile\":\"18523388889\",\"MallID\":\"5\"},{\"Mobile\":\"13925443700\",\"MallID\":\"6\"},{\"Mobile\":\"18971299510\",\"MallID\":\"13\"},{\"Mobile\":\"13801874880\",\"MallID\":\"2\"},{\"Mobile\":\"13621466028\",\"MallID\":\"6\"},{\"Mobile\":\"18664211717\",\"MallID\":\"6\"},{\"Mobile\":\"13918119468\",\"MallID\":\"2\"},{\"Mobile\":\"13917841820\",\"MallID\":\"1\"},{\"Mobile\":\"13318335430\",\"MallID\":\"6\"},{\"Mobile\":\"13433258323\",\"MallID\":\"6\"},{\"Mobile\":\"13817023334\",\"MallID\":\"2\"},{\"Mobile\":\"18666360949\",\"MallID\":\"6\"},{\"Mobile\":\"13392793408\",\"MallID\":\"6\"},{\"Mobile\":\"13272692065\",\"MallID\":\"5\"},{\"Mobile\":\"16603052130\",\"MallID\":\"6\"},{\"Mobile\":\"15021639851\",\"MallID\":\"3\"},{\"Mobile\":\"18071745130\",\"MallID\":\"13\"},{\"Mobile\":\"13336435537\",\"MallID\":\"6\"},{\"Mobile\":\"13925911611\",\"MallID\":\"6\"},{\"Mobile\":\"13702255258\",\"MallID\":\"13\"},{\"Mobile\":\"13501704896\",\"MallID\":\"2\"},{\"Mobile\":\"13590666733\",\"MallID\":\"6\"},{\"Mobile\":\"13435429201\",\"MallID\":\"6\"},{\"Mobile\":\"13415456139\",\"MallID\":\"6\"},{\"Mobile\":\"13886074703\",\"MallID\":\"13\"},{\"Mobile\":\"13671803797\",\"MallID\":\"2\"},{\"Mobile\":\"13392241061\",\"MallID\":\"6\"},{\"Mobile\":\"13560201477\",\"MallID\":\"6\"},{\"Mobile\":\"13535799277\",\"MallID\":\"6\"},{\"Mobile\":\"15851150299\",\"MallID\":\"2\"},{\"Mobile\":\"13656001056\",\"MallID\":\"13\"},{\"Mobile\":\"13554490377\",\"MallID\":\"13\"},{\"Mobile\":\"13918609699\",\"MallID\":\"3\"},{\"Mobile\":\"13488649723\",\"MallID\":\"2\"},{\"Mobile\":\"15652002336\",\"MallID\":\"13\"},{\"Mobile\":\"13092727799\",\"MallID\":\"13\"},{\"Mobile\":\"13616198706\",\"MallID\":\"2\"},{\"Mobile\":\"61-433172091\",\"MallID\":\"13\"},{\"Mobile\":\"13331958206\",\"MallID\":\"4\"},{\"Mobile\":\"13872828849\",\"MallID\":\"13\"},{\"Mobile\":\"13918953539\",\"MallID\":\"4\"},{\"Mobile\":\"13764179306\",\"MallID\":\"3\"},{\"Mobile\":\"13672397532\",\"MallID\":\"6\"},{\"Mobile\":\"13266357415\",\"MallID\":\"6\"},{\"Mobile\":\"15871﹡﹡﹡268\",\"MallID\":\"13\"},{\"Mobile\":\"13143149995\",\"MallID\":\"6\"},{\"Mobile\":\"15011694873\",\"MallID\":\"6\"},{\"Mobile\":\"13927746846\",\"MallID\":\"6\"},{\"Mobile\":\"13671608050\",\"MallID\":\"1\"},{\"Mobile\":\"17875805926\",\"MallID\":\"6\"},{\"Mobile\":\"18344437406\",\"MallID\":\"6\"},{\"Mobile\":\"15986192372\",\"MallID\":\"1\"},{\"Mobile\":\"13250144083\",\"MallID\":\"6\"},{\"Mobile\":\"18566003413\",\"MallID\":\"6\"},{\"Mobile\":\"13420838733\",\"MallID\":\"6\"},{\"Mobile\":\"13808379976\",\"MallID\":\"5\"},{\"Mobile\":\"13916445679\",\"MallID\":\"1\"},{\"Mobile\":\"18019079306\",\"MallID\":\"2\"},{\"Mobile\":\"18001999259\",\"MallID\":\"1\"},{\"Mobile\":\"13816558863\",\"MallID\":\"2\"},{\"Mobile\":\"18652201689\",\"MallID\":\"1\"},{\"Mobile\":\"13408420684\",\"MallID\":\"2\"},{\"Mobile\":\"17521048615\",\"MallID\":\"1\"},{\"Mobile\":\"18260505688\",\"MallID\":\"1\"},{\"Mobile\":\"13166298002\",\"MallID\":\"1\"},{\"Mobile\":\"13701938217\",\"MallID\":\"1\"},{\"Mobile\":\"13681737215\",\"MallID\":\"2\"},{\"Mobile\":\"18930665919\",\"MallID\":\"2\"},{\"Mobile\":\"15216865232\",\"MallID\":\"2\"},{\"Mobile\":\"18516546380\",\"MallID\":\"2\"},{\"Mobile\":\"18626970956\",\"MallID\":\"2\"},{\"Mobile\":\"15221242095\",\"MallID\":\"2\"},{\"Mobile\":\"17321120155\",\"MallID\":\"1\"},{\"Mobile\":\"18913089546\",\"MallID\":\"1\"},{\"Mobile\":\"15998392540\",\"MallID\":\"1\"},{\"Mobile\":\"13632336327\",\"MallID\":\"6\"},{\"Mobile\":\"13622801478\",\"MallID\":\"6\"},{\"Mobile\":\"13301796380\",\"MallID\":\"2\"},{\"Mobile\":\"13601836465\",\"MallID\":\"1\"},{\"Mobile\":\"18930178261\",\"MallID\":\"2\"},{\"Mobile\":\"18021012375\",\"MallID\":\"2\"},{\"Mobile\":\"13917973164\",\"MallID\":\"2\"},{\"Mobile\":\"15221827205\",\"MallID\":\"1\"},{\"Mobile\":\"18322991101\",\"MallID\":\"1\"},{\"Mobile\":\"18500869035\",\"MallID\":\"1\"},{\"Mobile\":\"18824856612\",\"MallID\":\"6\"},{\"Mobile\":\"15900643692\",\"MallID\":\"2\"},{\"Mobile\":\"15801873597\",\"MallID\":\"1\"},{\"Mobile\":\"13827411626\",\"MallID\":\"1\"},{\"Mobile\":\"13651935198\",\"MallID\":\"3\"},{\"Mobile\":\"15921355279\",\"MallID\":\"1\"},{\"Mobile\":\"13816504994\",\"MallID\":\"4\"},{\"Mobile\":\"13818717041\",\"MallID\":\"3\"},{\"Mobile\":\"15216722829\",\"MallID\":\"1\"},{\"Mobile\":\"18983870788\",\"MallID\":\"1\"},{\"Mobile\":\"18529245918\",\"MallID\":\"1\"},{\"Mobile\":\"13564538219\",\"MallID\":\"2\"},{\"Mobile\":\"13926542269\",\"MallID\":\"1\"},{\"Mobile\":\"13816710295\",\"MallID\":\"1\"},{\"Mobile\":\"13120539870\",\"MallID\":\"1\"},{\"Mobile\":\"13630104807\",\"MallID\":\"6\"},{\"Mobile\":\"18988933320\",\"MallID\":\"6\"},{\"Mobile\":\"13917778777\",\"MallID\":\"3\"},{\"Mobile\":\"15221841743\",\"MallID\":\"1\"},{\"Mobile\":\"13248144550\",\"MallID\":\"2\"},{\"Mobile\":\"13143802300\",\"MallID\":\"6\"},{\"Mobile\":\"13916685039\",\"MallID\":\"2\"},{\"Mobile\":\"15900999149\",\"MallID\":\"2\"},{\"Mobile\":\"18016068366\",\"MallID\":\"3\"},{\"Mobile\":\"15800622088\",\"MallID\":\"2\"},{\"Mobile\":\"15009276188\",\"MallID\":\"1\"},{\"Mobile\":\"18616595595\",\"MallID\":\"1\"},{\"Mobile\":\"18939750516\",\"MallID\":\"2\"},{\"Mobile\":\"13045618940\",\"MallID\":\"2\"},{\"Mobile\":\"15221150507\",\"MallID\":\"2\"},{\"Mobile\":\"18676194880\",\"MallID\":\"6\"},{\"Mobile\":\"13450232131\",\"MallID\":\"6\"},{\"Mobile\":\"13867125094\",\"MallID\":\"1\"},{\"Mobile\":\"13764856884\",\"MallID\":\"1\"},{\"Mobile\":\"13311612720\",\"MallID\":\"2\"},{\"Mobile\":\"15618060387\",\"MallID\":\"1\"},{\"Mobile\":\"13828423412\",\"MallID\":\"6\"},{\"Mobile\":\"13594370616\",\"MallID\":\"5\"},{\"Mobile\":\"17521175220\",\"MallID\":\"2\"},{\"Mobile\":\"18621550199\",\"MallID\":\"2\"},{\"Mobile\":\"13916964702\",\"MallID\":\"4\"},{\"Mobile\":\"13062878971\",\"MallID\":\"4\"},{\"Mobile\":\"13049153686\",\"MallID\":\"6\"},{\"Mobile\":\"13636543072\",\"MallID\":\"2\"},{\"Mobile\":\"13127892068\",\"MallID\":\"3\"},{\"Mobile\":\"17692253619\",\"MallID\":\"2\"},{\"Mobile\":\"18603089009\",\"MallID\":\"6\"},{\"Mobile\":\"13172331991\",\"MallID\":\"6\"},{\"Mobile\":\"15061686211\",\"MallID\":\"2\"},{\"Mobile\":\"15381230961\",\"MallID\":\"2\"},{\"Mobile\":\"18785177210\",\"MallID\":\"6\"},{\"Mobile\":\"15976477405\",\"MallID\":\"6\"},{\"Mobile\":\"18502380340\",\"MallID\":\"5\"},{\"Mobile\":\"17052800076\",\"MallID\":\"6\"},{\"Mobile\":\"13727446245\",\"MallID\":\"6\"},{\"Mobile\":\"18013553609\",\"MallID\":\"1\"},{\"Mobile\":\"13928688933\",\"MallID\":\"6\"},{\"Mobile\":\"13761520651\",\"MallID\":\"1\"},{\"Mobile\":\"15316395987\",\"MallID\":\"1\"},{\"Mobile\":\"13917949558\",\"MallID\":\"3\"},{\"Mobile\":\"13636485972\",\"MallID\":\"1\"},{\"Mobile\":\"18262987001\",\"MallID\":\"1\"},{\"Mobile\":\"15026733037\",\"MallID\":\"1\"},{\"Mobile\":\"13062818014\",\"MallID\":\"1\"},{\"Mobile\":\"15998985757\",\"MallID\":\"5\"},{\"Mobile\":\"15123159200\",\"MallID\":\"5\"},{\"Mobile\":\"18616518726\",\"MallID\":\"3\"},{\"Mobile\":\"13575358200\",\"MallID\":\"1\"},{\"Mobile\":\"15968177766\",\"MallID\":\"1\"},{\"Mobile\":\"17783340613\",\"MallID\":\"5\"},{\"Mobile\":\"13925993819\",\"MallID\":\"6\"},{\"Mobile\":\"13917821346\",\"MallID\":\"3\"},{\"Mobile\":\"15879472513\",\"MallID\":\"1\"},{\"Mobile\":\"13062712663\",\"MallID\":\"1\"},{\"Mobile\":\"13601678769\",\"MallID\":\"1\"},{\"Mobile\":\"18375949970\",\"MallID\":\"5\"},{\"Mobile\":\"18001128568\",\"MallID\":\"3\"},{\"Mobile\":\"13361931602\",\"MallID\":\"1\"},{\"Mobile\":\"18939748735\",\"MallID\":\"3\"},{\"Mobile\":\"18680010078\",\"MallID\":\"6\"},{\"Mobile\":\"13764288298\",\"MallID\":\"3\"},{\"Mobile\":\"13817566568\",\"MallID\":\"1\"},{\"Mobile\":\"13795371621\",\"MallID\":\"3\"},{\"Mobile\":\"13560228080\",\"MallID\":\"6\"},{\"Mobile\":\"13827770605\",\"MallID\":\"6\"},{\"Mobile\":\"13679788882\",\"MallID\":\"6\"},{\"Mobile\":\"13450849549\",\"MallID\":\"6\"},{\"Mobile\":\"13727495862\",\"MallID\":\"6\"},{\"Mobile\":\"18717981178\",\"MallID\":\"3\"},{\"Mobile\":\"13542592062\",\"MallID\":\"6\"},{\"Mobile\":\"13531431831\",\"MallID\":\"6\"},{\"Mobile\":\"13916923547\",\"MallID\":\"1\"},{\"Mobile\":\"18664262235\",\"MallID\":\"6\"},{\"Mobile\":\"13524556867\",\"MallID\":\"1\"},{\"Mobile\":\"13822687923\",\"MallID\":\"6\"},{\"Mobile\":\"18602399191\",\"MallID\":\"5\"},{\"Mobile\":\"18623322333\",\"MallID\":\"5\"},{\"Mobile\":\"13112708449\",\"MallID\":\"6\"},{\"Mobile\":\"18696758958\",\"MallID\":\"5\"},{\"Mobile\":\"13212519722\",\"MallID\":\"5\"},{\"Mobile\":\"15011630931\",\"MallID\":\"6\"},{\"Mobile\":\"13816144027\",\"MallID\":\"1\"},{\"Mobile\":\"13917627512\",\"MallID\":\"1\"},{\"Mobile\":\"13108958999\",\"MallID\":\"5\"},{\"Mobile\":\"18580703233\",\"MallID\":\"5\"},{\"Mobile\":\"13128561920\",\"MallID\":\"6\"},{\"Mobile\":\"13331999595\",\"MallID\":\"3\"},{\"Mobile\":\"13817340289\",\"MallID\":\"3\"},{\"Mobile\":\"18623696900\",\"MallID\":\"5\"},{\"Mobile\":\"15202195313\",\"MallID\":\"1\"},{\"Mobile\":\"18958897158\",\"MallID\":\"1\"},{\"Mobile\":\"13618370877\",\"MallID\":\"5\"},{\"Mobile\":\"13983761999\",\"MallID\":\"5\"},{\"Mobile\":\"15921874102\",\"MallID\":\"1\"},{\"Mobile\":\"18983187274\",\"MallID\":\"5\"},{\"Mobile\":\"13657623569\",\"MallID\":\"5\"},{\"Mobile\":\"13435404421\",\"MallID\":\"6\"},{\"Mobile\":\"13118981222\",\"MallID\":\"1\"},{\"Mobile\":\"13996282367\",\"MallID\":\"5\"},{\"Mobile\":\"13331999696\",\"MallID\":\"3\"},{\"Mobile\":\"17783691420\",\"MallID\":\"5\"},{\"Mobile\":\"18623559599\",\"MallID\":\"5\"},{\"Mobile\":\"13818180371\",\"MallID\":\"3\"},{\"Mobile\":\"13564779570\",\"MallID\":\"3\"},{\"Mobile\":\"13668075066\",\"MallID\":\"5\"},{\"Mobile\":\"13122983396\",\"MallID\":\"1\"},{\"Mobile\":\"13102336869\",\"MallID\":\"5\"},{\"Mobile\":\"13917585421\",\"MallID\":\"3\"},{\"Mobile\":\"13608397813\",\"MallID\":\"5\"},{\"Mobile\":\"15310099765\",\"MallID\":\"5\"},{\"Mobile\":\"18218661005\",\"MallID\":\"6\"},{\"Mobile\":\"13617658000\",\"MallID\":\"5\"},{\"Mobile\":\"13127541798\",\"MallID\":\"1\"},{\"Mobile\":\"15980655536\",\"MallID\":\"3\"},{\"Mobile\":\"15120755388\",\"MallID\":\"6\"},{\"Mobile\":\"15921283651\",\"MallID\":\"1\"},{\"Mobile\":\"18600367398\",\"MallID\":\"1\"},{\"Mobile\":\"13450821870\",\"MallID\":\"6\"},{\"Mobile\":\"13817912234\",\"MallID\":\"3\"},{\"Mobile\":\"15800598096\",\"MallID\":\"2\"}]";
            //List<MallCard> mvlist = new List<MallCard>();
            string strjson = "[{\"Mobile\":\"18013553608\",\"MallID\":\"2\"},{\"Mobile\":\"15601928863\",\"MallID\":\"2\"}]";
            List<MallCard> mvlist = Newtonsoft.Json.JsonConvert.DeserializeObject<List<MallCard>>(strjson);
            //Dictionary<string, long> mobilelist = new Dictionary<string, long>() { };
            foreach (var m in mvlist)
            {
                var user = await userRepo.GetAsync(t => t.ProjectType == 15798 && t.Status == Status.Normal && t.Mobile == m.Mobile);
                if (user == null)
                {
                    Console.WriteLine(1);
                }


                var res = MallCardHelper.MallCardOutSideHelper.QueryUsers(new MVip.Contract.Param.QueryMemberParam()
                {
                    MallID = mallIdGroupToCloudDic[m.MallID],
                    QueryType = MVip.Code.Enum.QueryType.Mobile,
                    Query = m.Mobile,
                    BusinessType = MVip.Code.Enum.BusinessType.OpenCard
                });
                if (res != null && res.Code == 1 && res.Data != null)
                {
                    foreach (var mmc in res.Data)
                    {
                        var membercardconfiglist = await memberCardConfigRepo.GetListAsync(t => t.MallID == mallIdGroupToCloudDic[m.MallID]
                        && t.Status == Status.Normal);
                        var memecc = membercardconfiglist != null ? membercardconfiglist.FirstOrDefault(t => t.Code == mmc.VipGrade) : null;
                        var mc = new Mc.ClientUser.Entity.MallCard()
                        {
                            Address = mmc.Address,
                            ApplyTime = mmc.ApplyTime.HasValue ? mmc.ApplyTime.Value : DateTime.Now,
                            Birthday = mmc.Birthday,
                            Mobile = mmc.Mobile,
                            UserName = mmc.UserName,
                            //CardLevel = memecc != null ? memecc.CardLevel : 0,
                            CardTypeID = memecc != null ? memecc.ID : 0,
                            CardTitle = memecc != null ? memecc.Title : "",
                            RefID = mmc.CardNo,
                            CardNo = mmc.DisplayCardNo,
                            Bonus = mmc.Bonus,
                            UID = user.ID,
                            ProjectType = user.ProjectType,
                            MallID = mallIdGroupToCloudDic[m.MallID],
                            BISyncTime = DateTime.Now,
                            CreateTime = DateTime.Now,
                            Updator = "手动数据同步",
                            IsActive = false,
                            IsBindUser = true,
                            IsBindCard = false
                        };
                        await mallCardRepo.InsertAsync(mc);

                    }
                }
                else
                {
                    Console.WriteLine(3);
                }

            }

        }

        public static void TestUPde(string dateTime, int gyCondition)
        {
            //当前时间
            var current = Convert.ToDateTime("2020-5-1");// DateTime.Now;
            var gradeYearCondition = gyCondition;
            DateTime gradeTime = Convert.ToDateTime(dateTime);
            DateTime startTime = gradeTime;// Convert.ToDateTime("2018-12-04");
            DateTime endTime = DateTime.Now;
            bool isExe = true;
            int successCount = 0;
            int errCount = 0;
            int days = current.Subtract(startTime).Days;
            Console.WriteLine("Total Days:" + days);
            Console.WriteLine("Start");
            for (int i = 0; i <= days; i++)
            {
                if (i > 0)
                {
                    gradeTime = gradeTime.AddDays(1);
                }
                //gradeTime = gradeTime.AddDays(1);
                startTime = gradeTime;
                endTime = DateTime.Now;
                isExe = true;

                //当前年减去 (变更时间+配置年)的年数
                var year = current.Year - startTime.AddYears((int)gradeYearCondition).Year;
                //计算起始时间
                //if (year >= 0 && year % ((int)gradeYearCondition) == 0)
                if (year >= 0)
                {
                    var time = current.Subtract(startTime);
                    var years = time.Days / 365;

                    //计算倍数((变更时间与当前时间天数差/365)/配置年)
                    //var multiple = (current.Year - startTime.Year) / ((int)gradeYearCondition);
                    var multiple = ((current.Subtract(startTime).Days) / 365) / ((int)gradeYearCondition);
                    if (multiple == 0)
                    {
                        isExe = false;
                        errCount++;
                        Console.WriteLine("IsExe: " + isExe + "; GradeTime: " + gradeTime + "; StartTime: " + startTime + "; EndTime: " + endTime + ";ErrType:" + 1);
                        continue;
                    }
                    //起始时间(倍数增长)
                    startTime = startTime.AddYears((multiple - 1) * (int)gradeYearCondition);

                    if (multiple == 1)
                    {
                        //变更时间+配置年+限制天数<=当前时间
                        if (startTime.AddYears((int)gradeYearCondition).AddDays(30) > current)
                        //if (startTime.AddDays(MallCardUpDeConfig.restrictDays) > current)
                        {
                            isExe = false;
                            errCount++;
                            Console.WriteLine("IsExe: " + isExe + "; GradeTime: " + gradeTime + "; StartTime: " + startTime + "; EndTime: " + endTime + ";ErrType:" + 2);
                            continue;
                        }
                    }
                    else
                    {
                        //成倍增长情况下
                        //变更时间+限制天数<=当前时间
                        //if (startTime.AddYears((int)gradeYearCondition).AddDays(MallCardUpDeConfig.restrictDays) > current)
                        if (startTime.AddDays(30) > current)
                        {
                            isExe = false;
                            errCount++;
                            Console.WriteLine("IsExe: " + isExe + "; GradeTime: " + gradeTime + "; StartTime: " + startTime + "; EndTime: " + endTime + ";ErrType:" + 3);
                            continue;
                        }
                    }
                }
                else
                {
                    isExe = false;
                    errCount++;
                    Console.WriteLine("IsExe: " + isExe + "; GradeTime: " + gradeTime + "; StartTime: " + startTime + "; EndTime: " + endTime + ";ErrType:" + 4);
                    continue;
                }
                successCount++;
                endTime = startTime.AddYears((int)gradeYearCondition);
                Console.WriteLine("IsExe: " + isExe + "; GradeTime: " + gradeTime + "; StartTime: " + startTime + "; EndTime: " + endTime);
            }
            Console.WriteLine("ErrCount:" + errCount);
            Console.WriteLine("SuccessCount:" + successCount);
            Console.WriteLine("End");
        }

        public static void TestUPde1(string dateTime, int gyCondition)
        {
            //当前时间
            var current = DateTime.Now;
            var gradeYearCondition = gyCondition;
            DateTime gradeTime = Convert.ToDateTime(dateTime);
            DateTime startTime = gradeTime;// Convert.ToDateTime("2018-12-04");
            DateTime startTime1 = gradeTime;// Convert.ToDateTime("2018-12-04");
            DateTime endTime = DateTime.Now;
            bool isExe = true;
            int successCount = 0;
            int errCount = 0;
            int days = current.Subtract(startTime).Days;
            Console.WriteLine("Total Days:" + days);
            Console.WriteLine("Start");
            for (int i = 0; i <= days; i++)
            {
                if (i > 0)
                {
                    gradeTime = gradeTime.AddDays(1);
                }
                //gradeTime = gradeTime.AddDays(1);
                startTime = gradeTime;
                startTime1 = gradeTime;
                endTime = DateTime.Now;
                isExe = true;

                //当前年减去 (变更时间+配置年)的年数
                var year = current.Year - startTime.AddYears((int)gradeYearCondition).Year;
                //计算起始时间
                if (year >= 0 && year % ((int)gradeYearCondition) == 0)
                {
                    //计算倍数
                    var multiple = (current.Year - startTime.Year) / ((int)gradeYearCondition);
                    //起始时间
                    startTime = startTime.AddYears((multiple - 1) * (int)gradeYearCondition);
                    if (startTime.Month == 12 && startTime.Day >= 2 && startTime.Day <= 31)
                    {
                        startTime = Convert.ToDateTime($"{current.Year - 2}-{startTime.Month}-{startTime.Day} {startTime.Hour}:{startTime.Minute}:{startTime.Second}.{startTime.Millisecond}");
                    }
                }
                else
                {
                    isExe = false;
                    errCount++;
                    Console.WriteLine("IsExe: " + isExe + "; GradeTime: " + gradeTime + "; StartTime: " + startTime + "; EndTime: " + endTime + ";ErrType:" + 1);
                    continue;
                }

                //变更时间+配置年<=当前时间
                //if (startTime.AddYears((int)gradeYearCondition).AddDays(MallCardUpDeConfig.restrictDays) > current)
                if (startTime1.AddYears((int)gradeYearCondition).AddDays(30) > current)
                {
                    isExe = false;
                    errCount++;
                    Console.WriteLine("IsExe: " + isExe + "; GradeTime: " + gradeTime + "; StartTime: " + startTime + "; EndTime: " + endTime + ";ErrType:" + 1);
                    continue;
                }

                successCount++;
                endTime = startTime.AddYears((int)gradeYearCondition);
                Console.WriteLine("IsExe: " + isExe + "; GradeTime: " + gradeTime + "; StartTime: " + startTime + "; EndTime: " + endTime);
            }
            Console.WriteLine("ErrCount:" + errCount);
            Console.WriteLine("SuccessCount:" + successCount);
            Console.WriteLine("End");
        }

        public static void TestUPde2(string dateTime, int gyCondition)
        {
            //当前时间
            var current = DateTime.Now;
            var gradeYearCondition = gyCondition;
            DateTime gradeTime = Convert.ToDateTime(dateTime);
            DateTime startTime = gradeTime;// Convert.ToDateTime("2018-12-04");
            DateTime startTime1 = gradeTime;// Convert.ToDateTime("2018-12-04");
            DateTime endTime = DateTime.Now;
            bool isExe = true;
            int successCount = 0;
            int errCount = 0;
            int days = current.Subtract(startTime).Days;
            Console.WriteLine("Total Days:" + days);
            Console.WriteLine("Start");
            for (int i = 0; i <= days; i++)
            {
                if (i > 0)
                {
                    gradeTime = gradeTime.AddDays(1);
                }
                //gradeTime = gradeTime.AddDays(1);
                startTime = gradeTime;
                startTime1 = gradeTime;
                endTime = DateTime.Now;
                isExe = true;

                endTime = startTime.AddYears((int)gradeYearCondition).AddDays(30);
                if (endTime > current)
                {
                    isExe = false;
                    errCount++;
                    Console.WriteLine("IsExe: " + isExe + "; GradeTime: " + gradeTime + "; StartTime: " + startTime + "; EndTime: " + endTime + ";ErrType:" + 1);
                    continue;
                }

                while (true)
                {
                    if (endTime.AddYears((int)gradeYearCondition) > current)
                    {
                        break;
                    }

                    endTime = endTime.AddYears((int)gradeYearCondition);
                }

                endTime = endTime.AddDays(-30);
                startTime = endTime.AddYears(-(int)gradeYearCondition);
                successCount++;
                endTime = startTime.AddYears((int)gradeYearCondition);
                Console.WriteLine("IsExe: " + isExe + "; GradeTime: " + gradeTime + "; StartTime: " + startTime + "; EndTime: " + endTime);
            }
            Console.WriteLine("ErrCount:" + errCount);
            Console.WriteLine("SuccessCount:" + successCount);
            Console.WriteLine("End");
        }

        public static async Task SwapAvart()
        {
            long id = 80888109;
            long id2 = id - 5000;
            do
            {
                var userlist = await userRepo.GetListAsync(t => t.ID <= id && t.ID > id2, includeFieldExp: t => new { t.ID, t.Avatar });
                if (userlist != null)
                {
                    foreach (var u in userlist)
                    {
                        if (u.Avatar == "sp_mall/")
                        {
                            await userRepo.UpdateOneAsync(t => t.ID == u.ID, UserRepo.Update.Set("Avatar", ""));
                            Console.WriteLine(u.ID);
                        }
                    }
                }
                id = id - 5000;
                id2 = id2 - 5000;
            }
            while (true);
        }

        public static async Task RefreshUserAgreementConfig()
        {
            var mallCardSettingList = await mallCardSettingRepo.GetListAsync(t => t.IsDefaultUserAgreementContent);
            Console.WriteLine("MallCardSetting Count：" + mallCardSettingList.Count);
            if (mallCardSettingList == null || mallCardSettingList.Count == 0)
            {
                return;
            }
            foreach (var mc in mallCardSettingList)
            {
                await userAgreementConfigRepo.InsertAsync(new UserAgreementConfig()
                {
                    MallID = mc.MallID,
                    IsOpenUserAgreement = true
                });

                await userAgreementRepo.InsertAsync(new UserAgreement()
                {
                    MallID = mc.MallID,
                    AgreementVersionName = "用户协议默认版本",
                    AgreementName = "用户注册协议",
                    IsEnable = true,
                    IsForcedConfirmation = false,
                    AgreementContent = mc.UserAgreementContent,
                    AgreementDiyContent = mc.UserAgreementDiyDesc,
                    AgreementShowType = mc.UserAgreementVersion
                });
            }

            Console.WriteLine("Over");
        }
        /// <summary>
        /// 礼包&&集团用户积分记录刷手机号
        /// </summary>
        /// <returns></returns>
        public static async Task RefreshGiftPackageMobile1()
        {
            long gtID = 0;
            long ltID = 10000;
            long inc = 0;
            bool isgo = true;
            long exeCount = 0;
            Console.WriteLine("UserGiftPackage Start :" + DateTime.Now);
            do
            {
                var userGPList = await userGiftPackageRepo.GetListAsync(t => t.ID > gtID && t.ID <= ltID, includeFieldExp: t => new { t.ID, t.UserID });
                if (userGPList == null || userGPList.Count == 0)
                {
                    var userGP = await userGiftPackageRepo.GetAsync(t => t.ID > ltID, sortExp: t => t.ID, sortType: SortType.Ascending, includeFieldExp: t => new { t.ID, t.UserID });
                    if (userGP == null)
                    {
                        isgo = false;
                    }
                    else
                    {
                        gtID = userGP.ID;
                        ltID = gtID + 10000;
                    }
                }
                else
                {
                    gtID = ltID;
                    ltID = ltID + 10000;
                    inc = userGPList.OrderBy(t => t.ID).LastOrDefault().ID;
                    exeCount += userGPList.Count;
                    var uidList = userGPList.Select(t => t.UserID).ToList();
                    var userList = await userRepo.GetListAsync(t => uidList.Contains(t.ID), includeFieldExp: t => new { t.ID, t.Mobile });
                    if (userList != null && userList.Count > 0)
                    {
                        foreach (var gp in userGPList)
                        {
                            var user = userList.FirstOrDefault(t => t.ID == gp.UserID);
                            if (user != null)
                            {
                                await userGiftPackageRepo.UpdateOneAsync(t => t.ID == gp.ID, UserGiftPackageRepo.Update.Set(t => t.Mobile, user.Mobile));
                            }
                        }
                    }
                    Console.WriteLine("UserGiftPackage增量：" + inc);
                }

            } while (isgo);
            Console.WriteLine("UserGiftPackage End ExeCount: " + exeCount);

            gtID = 0;
            ltID = 10000;
            inc = 0;
            isgo = true;
            exeCount = 0;
            Console.WriteLine("GroupUserGiftPackage Start :" + DateTime.Now);
            do
            {
                var groupUserGPList = await groupUserGiftPackageRepo.GetListAsync(t => t.ID > gtID && t.ID <= ltID, includeFieldExp: t => new { t.ID, t.UserID });
                if (groupUserGPList == null || groupUserGPList.Count == 0)
                {
                    var groupUserGP = await groupUserGiftPackageRepo.GetAsync(t => t.ID > ltID, sortExp: t => t.ID, sortType: SortType.Ascending, includeFieldExp: t => new { t.ID, t.UserID });
                    if (groupUserGP == null)
                    {
                        isgo = false;
                    }
                    else
                    {
                        gtID = groupUserGP.ID;
                        ltID = gtID + 10000;
                    }
                }
                else
                {
                    gtID = ltID;
                    ltID = ltID + 10000;
                    inc = groupUserGPList.OrderBy(t => t.ID).LastOrDefault().ID;
                    exeCount += groupUserGPList.Count;
                    var uidList = groupUserGPList.Select(t => t.UserID).ToList();
                    var userList = await userRepo.GetListAsync(t => uidList.Contains(t.ID), includeFieldExp: t => new { t.ID, t.Mobile });
                    if (userList != null && userList.Count > 0)
                    {
                        foreach (var gp in groupUserGPList)
                        {
                            var user = userList.FirstOrDefault(t => t.ID == gp.UserID);
                            if (user != null)
                            {
                                await groupUserGiftPackageRepo.UpdateOneAsync(t => t.ID == gp.ID, GroupUserGiftPackageRepo.Update.Set(t => t.Mobile, user.Mobile));
                            }
                        }
                    }

                    Console.WriteLine("GroupUserGiftPackage增量：" + inc);
                }

            } while (isgo);
            Console.WriteLine("GroupUserGiftPackage End ExeCount: " + exeCount);

            gtID = 0;
            ltID = 10000;
            inc = 0;
            isgo = true;
            exeCount = 0;
            Console.WriteLine("GroupBonusHistoryUser Start :" + DateTime.Now);
            do
            {
                var groupBHUList = await groupBonusHistoryUserRepo.GetListAsync(t => t.ID > gtID && t.ID <= ltID, includeFieldExp: t => new { t.ID, t.UserID });
                if (groupBHUList == null || groupBHUList.Count == 0)
                {
                    var groupBHU = await groupBonusHistoryUserRepo.GetAsync(t => t.ID > ltID, sortExp: t => t.ID, sortType: SortType.Ascending, includeFieldExp: t => new { t.ID, t.UserID });
                    if (groupBHU == null)
                    {
                        isgo = false;
                    }
                    else
                    {
                        gtID = groupBHU.ID;
                        ltID = gtID + 10000;
                    }
                }
                else
                {
                    gtID = ltID;
                    ltID = ltID + 10000;
                    inc = groupBHUList.OrderBy(t => t.ID).LastOrDefault().ID;
                    exeCount += groupBHUList.Count;
                    var uidList = groupBHUList.Select(t => t.UserID).ToList();
                    var userList = await userRepo.GetListAsync(t => uidList.Contains(t.ID), includeFieldExp: t => new { t.ID, t.Mobile });
                    if (userList != null && userList.Count > 0)
                    {
                        foreach (var gp in groupBHUList)
                        {
                            var user = userList.FirstOrDefault(t => t.ID == gp.UserID);
                            if (user != null)
                            {
                                await groupBonusHistoryUserRepo.UpdateOneAsync(t => t.ID == gp.ID, GroupBonusHistoryUserRepo.Update.Set(t => t.Mobile, user.Mobile));
                            }
                        }
                    }

                    Console.WriteLine("GroupBonusHistoryUser增量：" + inc);
                }

            } while (isgo);
            Console.WriteLine("GroupBonusHistoryUser End ExeCount: " + exeCount + " End Time :" + DateTime.Now);
        }

        /// <summary>
        /// 礼包&&集团用户积分记录刷手机号(补录)
        /// </summary>
        /// <returns></returns>
        public static async Task RefreshGiftPackageMobile()
        {
            long gtID = 7482195;
            long ltID = 7482286;

            Console.WriteLine("UserGiftPackage Start :" + DateTime.Now);

            var userGPList = await userGiftPackageRepo.GetListAsync(t => t.ID > gtID && t.ID < ltID, includeFieldExp: t => new { t.ID, t.UserID });
            if (userGPList == null || userGPList.Count == 0)
            {

            }
            else
            {
                var uidList = userGPList.Select(t => t.UserID).ToList();
                var userList = await userRepo.GetListAsync(t => uidList.Contains(t.ID), includeFieldExp: t => new { t.ID, t.Mobile });
                if (userList != null && userList.Count > 0)
                {
                    foreach (var gp in userGPList)
                    {
                        var user = userList.FirstOrDefault(t => t.ID == gp.UserID);
                        if (user != null)
                        {
                            await userGiftPackageRepo.UpdateOneAsync(t => t.ID == gp.ID, UserGiftPackageRepo.Update.Set(t => t.Mobile, user.Mobile));
                        }
                    }
                }
            }


            gtID = 6443546;
            ltID = 6443609;
            Console.WriteLine("GroupUserGiftPackage Start :" + DateTime.Now);

            var groupUserGPList = await groupUserGiftPackageRepo.GetListAsync(t => t.ID > gtID && t.ID < ltID, includeFieldExp: t => new { t.ID, t.UserID });
            if (groupUserGPList == null || groupUserGPList.Count == 0)
            {

            }
            else
            {
                var uidList = groupUserGPList.Select(t => t.UserID).ToList();
                var userList = await userRepo.GetListAsync(t => uidList.Contains(t.ID), includeFieldExp: t => new { t.ID, t.Mobile });
                if (userList != null && userList.Count > 0)
                {
                    foreach (var gp in groupUserGPList)
                    {
                        var user = userList.FirstOrDefault(t => t.ID == gp.UserID);
                        if (user != null)
                        {
                            await groupUserGiftPackageRepo.UpdateOneAsync(t => t.ID == gp.ID, GroupUserGiftPackageRepo.Update.Set(t => t.Mobile, user.Mobile));
                        }
                    }
                }

            }

            gtID = 4704544;
            ltID = 4704571;

            Console.WriteLine("GroupBonusHistoryUser Start :" + DateTime.Now);

            var groupBHUList = await groupBonusHistoryUserRepo.GetListAsync(t => t.ID > gtID && t.ID <= ltID, includeFieldExp: t => new { t.ID, t.UserID });
            if (groupBHUList == null || groupBHUList.Count == 0)
            {

            }
            else
            {
                var uidList = groupBHUList.Select(t => t.UserID).ToList();
                var userList = await userRepo.GetListAsync(t => uidList.Contains(t.ID), includeFieldExp: t => new { t.ID, t.Mobile });
                if (userList != null && userList.Count > 0)
                {
                    foreach (var gp in groupBHUList)
                    {
                        var user = userList.FirstOrDefault(t => t.ID == gp.UserID);
                        if (user != null)
                        {
                            await groupBonusHistoryUserRepo.UpdateOneAsync(t => t.ID == gp.ID, GroupBonusHistoryUserRepo.Update.Set(t => t.Mobile, user.Mobile));
                        }
                    }
                }
            }

            Console.WriteLine("GroupBonusHistoryUser End ExeCount: End Time :" + DateTime.Now);
        }

        public static async Task RefreshNewUserBug()
        {
            await eventBusTaskRepo.UpdateManyAsync(t => t.BusinessType == 2 && t.ProcessState == ProcessState.Fail && t.ErrMessage == "重复提交数据" && t.CreateTime > DateTime.Parse("2020-03-11"), EventBusTaskRepo.Update.Set("ProcessState", 1).Set("RunNumber", 1));
        }

        public static async Task CheckMallSubGroupByProjectType()
        {
            var mallSubGroupList = await mallSubGroupRepo.GetListAsync(t => t.Status == Status.Normal);
            Console.WriteLine("mallSubGroup Count：" + mallSubGroupList.Count);
            if (mallSubGroupList != null && mallSubGroupList.Count > 0)
            {
                var sums = mallSubGroupList.GroupBy(t => new { t.ProjectConfigID, t.GroupID }).Select(g => new { k = g.Key, c = g.Count() }).Where(t => t.c > 1).ToList();
                Console.WriteLine("mallSubGroup Group By Count：" + sums.Count);
                if (sums != null && sums.Count > 0)
                {
                    foreach (var s in sums)
                    {
                        Console.WriteLine(" Group Count：" + s.c + ", ProjectConfigID：" + s.k.ProjectConfigID + ", GroupID：" + s.k.GroupID);
                    }
                }
            }

            Console.WriteLine("End");
        }

        /// <summary>
        /// 集团礼包&&集团用户积分记录刷集团ID&&子集团ID
        /// </summary>
        /// <returns></returns>
        public static async Task RefreshGroupGiftPackage()
        {
            long gtID = 0;
            long ltID = 10000;
            long inc = 0;
            bool isgo = true;
            long exeCount = 0;
            var mallSubGroupList = await mallSubGroupRepo.GetListAsync(t => t.Status == Status.Normal);
            Console.WriteLine("mallSubGroup Count：" + mallSubGroupList.Count);
            if (mallSubGroupList == null || mallSubGroupList.Count == 0)
            {
                Console.WriteLine("mallSubGroup Is Not Data, End");
                return;
            }

            Console.WriteLine("GroupUserGiftPackage Start :" + DateTime.Now);
            do
            {
                var groupUserGPList = await groupUserGiftPackageRepo.GetListAsync(t => t.ID > gtID && t.ID <= ltID, includeFieldExp: t => new { t.ID, t.ProjectType });
                if (groupUserGPList == null || groupUserGPList.Count == 0)
                {
                    var groupUserGP = await groupUserGiftPackageRepo.GetAsync(t => t.ID > ltID, sortExp: t => t.ID, sortType: SortType.Ascending, includeFieldExp: t => new { t.ID, t.ProjectType });
                    if (groupUserGP == null)
                    {
                        isgo = false;
                    }
                    else
                    {
                        gtID = groupUserGP.ID;
                        ltID = gtID + 10000;
                    }
                }
                else
                {
                    gtID = ltID;
                    ltID = ltID + 10000;
                    inc = groupUserGPList.OrderBy(t => t.ID).LastOrDefault().ID;
                    exeCount += groupUserGPList.Count;
                    foreach (var gp in groupUserGPList)
                    {
                        var msgList = mallSubGroupList.Where(t => t.ProjectConfigID == gp.ProjectType).ToList();
                        if (msgList != null && msgList.Count == 1)
                        {
                            await groupUserGiftPackageRepo.UpdateOneAsync(t => t.ID == gp.ID, GroupUserGiftPackageRepo.Update.Set(t => t.GroupID, msgList[0].GroupID).Set(t => t.SubGroupID, msgList[0].ID));
                        }
                    }

                    Console.WriteLine("GroupUserGiftPackage增量：" + inc);
                }

            } while (isgo);
            Console.WriteLine("GroupUserGiftPackage End ExeCount: " + exeCount);

            gtID = 0;
            ltID = 10000;
            inc = 0;
            isgo = true;
            exeCount = 0;
            Console.WriteLine("GroupBonusHistoryUser Start :" + DateTime.Now);
            do
            {
                var groupBHUList = await groupBonusHistoryUserRepo.GetListAsync(t => t.ID > gtID && t.ID <= ltID, includeFieldExp: t => new { t.ID, t.ProjectType });
                if (groupBHUList == null || groupBHUList.Count == 0)
                {
                    var groupBHU = await groupBonusHistoryUserRepo.GetAsync(t => t.ID > ltID, sortExp: t => t.ID, sortType: SortType.Ascending, includeFieldExp: t => new { t.ID, t.ProjectType });
                    if (groupBHU == null)
                    {
                        isgo = false;
                    }
                    else
                    {
                        gtID = groupBHU.ID;
                        ltID = gtID + 10000;
                    }
                }
                else
                {
                    gtID = ltID;
                    ltID = ltID + 10000;
                    inc = groupBHUList.OrderBy(t => t.ID).LastOrDefault().ID;
                    exeCount += groupBHUList.Count;

                    foreach (var gp in groupBHUList)
                    {
                        var msgList = mallSubGroupList.Where(t => t.ProjectConfigID == gp.ProjectType).ToList();
                        if (msgList != null && msgList.Count == 1)
                        {
                            await groupBonusHistoryUserRepo.UpdateOneAsync(t => t.ID == gp.ID, GroupBonusHistoryUserRepo.Update.Set(t => t.GroupID, msgList[0].GroupID).Set(t => t.SubGroupID, msgList[0].ID));
                        }
                    }

                    Console.WriteLine("GroupBonusHistoryUser增量：" + inc);
                }

            } while (isgo);
            Console.WriteLine("GroupBonusHistoryUser End ExeCount: " + exeCount + " End Time :" + DateTime.Now);
        }

        public static async Task RefreshConsumePrmAndPay()
        {
            var consPromotionList = await consumePromotionRepo.GetListAsync();
            Console.WriteLine("ConsumePromotion Count：" + consPromotionList.Count);
            if (consPromotionList != null && consPromotionList.Count > 0)
            {
                var consumeIDList = consPromotionList.Select(t => t.ConsumeID).ToList();
                var consumeList = await consumeRepo.GetListAsync(t => consumeIDList.Contains(t.ID));
                if (consumeList != null && consumeList.Count > 0)
                {
                    foreach (var item in consPromotionList)
                    {
                        var consume = consumeList.FirstOrDefault(t => t.ID == item.ConsumeID);
                        if (consume != null)
                        {
                            await consumePromotionRepo.FindOneAndUpdateAsync(t => t.ID == item.ID, ConsumePromotionRepo.Update.Set(t => t.MallID, consume.MallID));
                        }
                    }
                }
            }

            var consPayList = await consumePayRepo.GetListAsync();
            Console.WriteLine("ConsumePay Count：" + consPayList.Count);
            if (consPayList != null && consPayList.Count > 0)
            {
                var consumeIDList = consPayList.Select(t => t.ConsumeID).ToList();
                var consumeList = await consumeRepo.GetListAsync(t => consumeIDList.Contains(t.ID));
                if (consumeList != null && consumeList.Count > 0)
                {
                    foreach (var item in consPayList)
                    {
                        var consume = consumeList.FirstOrDefault(t => t.ID == item.ConsumeID);
                        if (consume != null)
                        {
                            await consumePayRepo.FindOneAndUpdateAsync(t => t.ID == item.ID, ConsumePayRepo.Update.Set(t => t.MallID, consume.MallID));
                        }
                    }
                }
            }
        }
        /// <summary>
        /// 刷小票审核记录上的小票审核类型字段值
        /// </summary>
        /// <returns></returns>
        public static async Task RefreshReceiptVerifyRecord()
        {
            long gtID = 0;
            long ltID = 10000;
            long inc = 0;
            bool isgo = true;
            long exeCount = 0;

            Console.WriteLine("ReceiptVerifyRecord Start :" + DateTime.Now);
            do
            {
                var rvRecordList = await receiptVerifyRecordRepo.GetListAsync(t => t.ID > gtID && t.ID <= ltID, includeFieldExp: t => new { t.ID, t.IsReVerify, t.IsAgainVerify });
                if (rvRecordList == null || rvRecordList.Count == 0)
                {
                    var rvRecord = await receiptVerifyRecordRepo.GetAsync(t => t.ID > ltID, sortExp: t => t.ID, sortType: SortType.Ascending, includeFieldExp: t => new { t.ID });
                    if (rvRecord == null)
                    {
                        isgo = false;
                    }
                    else
                    {
                        gtID = rvRecord.ID;
                        ltID = gtID + 10000;
                    }
                }
                else
                {
                    gtID = ltID;
                    ltID = ltID + 10000;
                    inc = rvRecordList.OrderBy(t => t.ID).LastOrDefault().ID;
                    exeCount += rvRecordList.Count;
                    foreach (var rv in rvRecordList)
                    {
                        var rvType = ReceiptVerifyType.Verify;
                        if (rv.IsReVerify)
                        {
                            rvType = ReceiptVerifyType.ReVerify;
                        }
                        else if (rv.IsAgainVerify)
                        {
                            rvType = ReceiptVerifyType.AgainVerify;
                        }

                        await receiptVerifyRecordRepo.UpdateOneAsync(t => t.ID == rv.ID, ReceiptVerifyRecordRepo.Update.Set(t => t.ReceiptVerifyType, rvType));

                    }

                    Console.WriteLine("receiptVerifyRecord增量：" + inc);
                }

            } while (isgo);
            Console.WriteLine("ReceiptVerifyRecord End ExeCount: " + exeCount);
        }
        /// <summary>
        /// 生成会员同步任务
        /// </summary>
        /// <returns></returns>
        public static async Task CreateMallCardSyncTask()
        {
            List<long> projectlist = new List<long>() { };

            foreach (var p in projectlist)
            {
                var project = await projectConfigRepo.GetAsync(t => t.ID == p, includeFieldExp: t => new { t.IDList });
                if (project != null && project.IDList.Count > 0)
                {
                    foreach (var m in project.IDList)
                    {
                        var idstart = 0;
                        var mallcardlist = await mallCardRepo.GetListAsync(t => t.MallID == m && t.ID > idstart && t.IsBindUser == true, limit: 1000, sortExp: t => t.ID, sortType: SortType.Ascending, includeFieldExp: t => new { t.MallID, t.UID });


                    }
                }
            }
        }

        /// <summary>
        /// 退货退积分规则 是否开启第三方CRM退货(线下CRM)开关
        /// </summary>
        /// <returns></returns>
        public static async Task RefreshReturnBonusRule()
        {
            var returnBonusRuleList = await returnBonusRuleRepo.GetListAsync(t => t.Status == Status.Normal);
            Console.WriteLine("ReturnBonusRule Count：" + returnBonusRuleList.Count);
            if (returnBonusRuleList?.Count > 0)
            {
                foreach (var item in returnBonusRuleList)
                {
                    await returnBonusRuleRepo.FindOneAndUpdateAsync(t => t.ID == item.ID,
                        ReturnBonusRuleRepo.Update
                        .Set(t => t.IsOpenThirdCRMReturn, item.IsOpenReturnCoupon));
                }
            }

            Console.WriteLine("Over");
        }

        public static async Task<string> Refresh10471()
        {
            //DateTime st = DateTime.Parse("2020-03-18");
            //DateTime et = DateTime.Parse("2020-04-02");

            //DateTime ct = st;
            //for (int i=0;i<=(et-st).Days; i++)
            //{
            //    ct = st.AddDays(i);
            //    await consumeRepo.UpdateManyAsync(t => t.MallID == 10471 && t.AppChannelID == "5e0038cf4ba1f22650937d8f" && t.TradeTime == ct, ConsumeRepo.Update.Set("Other", "delete"));
            //    await consBonusHistoryRepo.UpdateManyAsync(t => t.MallID == 10471 && t.AppChannelID == "5e0038cf4ba1f22650937d8f" && t.TradeTime == ct, ConsBonusHistoryRepo.Update.Set("Other", "delete"));
            //}
            var cbh = await consBonusHistoryRepo.GetListAsync(t => t.MallID == 10471 && t.Other == "delete", includeFieldExp: t => new { t.TradeID });
            if (cbh != null && cbh.Count > 0)
            {
                foreach (var c in cbh)
                {
                    await bonusHistoryUserRepo.DeleteOneAsync(t => t.MallID == 10471 && t.RefID == c.TradeID && t.BonusAction == BonusAction.Cost);
                }
            }

            await consumeRepo.DeleteManyAsync(t => t.MallID == 10471 && t.AppChannelID == "5e0038cf4ba1f22650937d8f" && t.Other == "delete");
            await consBonusHistoryRepo.DeleteManyAsync(t => t.MallID == 10471 && t.AppChannelID == "5e0038cf4ba1f22650937d8f" && t.Other == "delete");
            return "";
        }

        public static async Task RefreshUserInfo()
        {
            List<long> mallid = new List<long>() { 10229, 10435, 10553 };
            var ulist = await userRepo.GetListAsync(t => mallid.Contains(t.MallID), includeFieldExp: t => new { t.ID, t.MallID, t.ProjectType });
            foreach (var u in ulist)
            {
                await userInfoRepo.UpdateOneAsync(t => t.UID == u.ID, UserInfoRepo.Update.Set("MallID", u.MallID).Set("ProjectType", u.ProjectType));
            }


        }

        /// <summary>
        /// 猫酷众包-回复话术刷回复类型
        /// </summary>
        /// <returns></returns>
        public static async Task RefreshRVQuickReply()
        {
            List<string> replyTypeList = new List<string>() { "不可积分商户", "已过消费积分有效期", "重复积分" };
            await rvBaseQuickReplyRepo.UpdateManyAsync(t => replyTypeList.Contains(t.ReplyType), RVBaseQuickReplyRepo.Update.Set(t => t.ReplyMaxType, Enum.RVReplyMaxType.BusinessRule));
            await rvBaseQuickReplyRepo.UpdateOneAsync(t => t.ReplyType == "小票模糊、信息不全", RVBaseQuickReplyRepo.Update.Set(t => t.ReplyMaxType, Enum.RVReplyMaxType.ShootingProblems));
            await rvBaseQuickReplyRepo.UpdateOneAsync(t => t.ReplyType == "非商场单据", RVBaseQuickReplyRepo.Update.Set(t => t.ReplyMaxType, Enum.RVReplyMaxType.NotMallReceipt));
            await rvBaseQuickReplyRepo.UpdateOneAsync(t => t.ReplyType == "不可积分模版小票", RVBaseQuickReplyRepo.Update.Set(t => t.ReplyMaxType, Enum.RVReplyMaxType.MustNotBonusReceiptType));

            await rvMallQuickReplyRepo.UpdateManyAsync(t => replyTypeList.Contains(t.ReplyType) && t.IsBase, RVMallQuickReplyRepo.Update.Set(t => t.ReplyMaxType, Enum.RVReplyMaxType.BusinessRule));
            await rvMallQuickReplyRepo.UpdateManyAsync(t => t.ReplyType == "小票模糊、信息不全" && t.IsBase, RVMallQuickReplyRepo.Update.Set(t => t.ReplyMaxType, Enum.RVReplyMaxType.ShootingProblems));
            await rvMallQuickReplyRepo.UpdateManyAsync(t => t.ReplyType == "非商场单据" && t.IsBase, RVMallQuickReplyRepo.Update.Set(t => t.ReplyMaxType, Enum.RVReplyMaxType.NotMallReceipt));
            await rvMallQuickReplyRepo.UpdateManyAsync(t => t.ReplyType == "不可积分模版小票" && t.IsBase, RVMallQuickReplyRepo.Update.Set(t => t.ReplyMaxType, Enum.RVReplyMaxType.MustNotBonusReceiptType));

            await rvMallQuickReplyRepo.UpdateManyAsync(t => !t.IsBase, RVMallQuickReplyRepo.Update.Set(t => t.ReplyMaxType, Enum.RVReplyMaxType.BusinessRule));
        }

        public static async Task RefreshMallCardAndUser()
        {
            List<User> userList = new List<User>();
            List<MallCard> mallcardList = new List<MallCard>();
            List<UserInfo> userInfoList = new List<UserInfo>();
            var mobile = 13000000020;
            for (int i = 1; i < 1100000; i++)
            {
                var userid = await userRepo.CreateIncIDAsync();
                //用户处理   
                Mall.Entity.User user = new Mall.Entity.User()
                {
                    ID = userid,
                    MallID = 10359,
                    MobileVerStatus = Mall.Enum.MobileVerStatus.Authenticated,
                    NickName = "昵称" + i,
                    ProjectType = 15284,
                    Mobile = mobile.ToString(),
                    Pwd = "",
                };

                //用户信息
                UserInfo userinfo = new UserInfo()
                {
                    UID = userid,
                    UserName = "昵称" + i,
                };

                Entity.MallCard mallcard = new Entity.MallCard()
                {
                    ProjectType = 15284,
                    Mobile = mobile.ToString(),
                    MallID = 10359,
                    UserName = "昵称" + i,
                    UID = userid,
                    CardNo = "MallCoo" + i,
                    //CardLevel = membercardconfig.CardLevel,
                    CardTitle = "测试",
                    CardTypeID = 735,
                    IsBindUser = true,
                    IsBindCard = true,
                    CreateTime = DateTime.Now,
                    ApplyTime = DateTime.Now,
                };

                mobile++;
                userInfoList.Add(userinfo);
                userList.Add(user);
                mallcardList.Add(mallcard);


                if (userList.Count == 10000)
                {
                    await userRepo.InsertBatchAsync(userList);
                    userList.Clear();
                }

                if (mallcardList.Count == 10000)
                {
                    await mallCardRepo.InsertBatchAsync(mallcardList);
                    mallcardList.Clear();
                }

                if (userInfoList.Count == 10000)
                {
                    await userInfoRepo.InsertBatchAsync(userInfoList);
                    userInfoList.Clear();
                }
            }
        }

        /// <summary>
        /// 刷会员卡条形二维码配置
        /// </summary>
        /// <returns></returns>
        public static async Task RefreshMcSettingCodeDisplayMode()
        {
            var mcSettingList = await mallCardSettingRepo.GetListAsync();
            if (mcSettingList?.Count > 0)
            {
                foreach (var item in mcSettingList)
                {
                    var codeDisplayMode = item.IsDisplayDefault ? CodeDisplayMode.CardNo : CodeDisplayMode.Diy;
                    await mallCardSettingRepo.FindOneAndUpdateAsync(t => t.ID == item.ID, MallCardSettingRepo.Update
                         .Set(t => t.CodeActiveRefreshNumber, 60)
                         .Set(t => t.IsCodeRefresh, false)
                         .Set(t => t.CodeDisplayMode, codeDisplayMode));
                }
            }
        }

        /// <summary>
        /// 批量刷小票审核商户规则可积分模板编号
        /// </summary>
        /// <returns></returns>
        public static async Task RefreshRVShopRuleConfigByMallID()
        {
            Console.WriteLine("Start");
            int executeCount = 0;
            var shopList = await rvShopRuleConfigRepo.GetListAsync(t => t.MallID == 10430);
            if (shopList?.Count > 0)
            {
                foreach (var item in shopList)
                {
                    if (item.ShopCanBonusReceiptList?.Count > 0 && string.IsNullOrWhiteSpace(item.ShopCanBonusReceiptList[0].TemplateNumber))
                    {
                        item.ShopCanBonusReceiptList[0].TemplateNumber = "001";
                    }

                    await rvShopRuleConfigRepo.FindOneAndUpdateAsync(t => t.ID == item.ID, RVShopRuleConfigRepo.Update.Set(t => t.ShopCanBonusReceiptList, item.ShopCanBonusReceiptList));
                    executeCount++;
                }
            }
            Console.WriteLine("Exccute Count：" + executeCount);
            Console.WriteLine("Over");
        }

        /// <summary>
        /// 猫酷众包-回复话术新增
        /// </summary>
        /// <returns></returns>
        public static async Task InsertRVQuickReplyV1()
        {
            var baseQuickReply = await rvBaseQuickReplyRepo.GetAsync(t => t.ReplyType == "服务台积分" || t.ReplyType == "扫码积分");
            if (baseQuickReply == null)
            {
                List<Entity.OutSourcing.RVBaseQuickReply> baseQuickReplyList = new List<Entity.OutSourcing.RVBaseQuickReply>()
                {
                    new Entity.OutSourcing.RVBaseQuickReply()
                    {
                        ReplyType="服务台积分",
                        ReplyContent="该商户小票请至服务台人工积分。感谢您的理解！",
                        ReplyMaxType=RVReplyMaxType.BusinessRule
                    },
                    new Entity.OutSourcing.RVBaseQuickReply()
                    {
                        ReplyType="扫码积分",
                        ReplyContent="该商户小票已开通扫码积分,请通过扫码自助积分。感谢您的理解！",
                        ReplyMaxType=RVReplyMaxType.BusinessRule
                    }
                };
                await rvBaseQuickReplyRepo.InsertBatchAsync(baseQuickReplyList);
            }

            var mallQuickReplyList = await rvMallQuickReplyRepo.GetListAsync(t => t.IsBase, includeFieldExp: t => new { t.MallID });
            if (mallQuickReplyList?.Count > 0)
            {
                var mallList = mallQuickReplyList.Select(t => t.MallID).Distinct().ToList();
                List<Entity.OutSourcing.RVMallQuickReply> mqrList = new List<Entity.OutSourcing.RVMallQuickReply>();
                foreach (var mallID in mallList)
                {
                    var mqr1 = await rvMallQuickReplyRepo.GetAsync(t => t.MallID == mallID && t.IsBase && t.ReplyType == "服务台积分");
                    if (mqr1 == null)
                    {
                        mqrList.Add(new Entity.OutSourcing.RVMallQuickReply()
                        {
                            MallID = mallID,
                            ReplyType = "服务台积分",
                            ReplyContent = "该商户小票请至服务台人工积分。感谢您的理解！",
                            ReplyMaxType = RVReplyMaxType.BusinessRule,
                            IsBase = true
                        });
                    }
                    var mqr2 = await rvMallQuickReplyRepo.GetAsync(t => t.MallID == mallID && t.IsBase && t.ReplyType == "扫码积分");
                    if (mqr2 == null)
                    {
                        mqrList.Add(new Entity.OutSourcing.RVMallQuickReply()
                        {
                            MallID = mallID,
                            ReplyType = "扫码积分",
                            ReplyContent = "该商户小票已开通扫码积分,请通过扫码自助积分。感谢您的理解！",
                            ReplyMaxType = RVReplyMaxType.BusinessRule,
                            IsBase = true
                        });
                    }
                }

                if (mqrList?.Count > 0)
                {
                    await rvMallQuickReplyRepo.InsertBatchAsync(mqrList);
                }

            }
        }
        /// <summary>
        /// 猫酷众包-商户规则配置刷商户积分类型
        /// </summary>
        /// <returns></returns>
        public static async Task RefreshShopRuleConfigShopBonusType()
        {
            Console.WriteLine("Start");
            var shopRuleConfigList = await rvShopRuleConfigRepo.GetListAsync();
            Console.WriteLine("ShopRuleConfig Count:" + shopRuleConfigList.Count);
            int executeCount = 0;
            if (shopRuleConfigList?.Count > 0)
            {
                foreach (var item in shopRuleConfigList)
                {
                    if (item.ShopBonusType == 0)
                    {
                        var shopBonusType = item.IsParticipateBonus ? ShopBonusType.AutoBonus : ShopBonusType.NotBonus;
                        await rvShopRuleConfigRepo.FindOneAndUpdateAsync(t => t.ID == item.ID,
                            RVShopRuleConfigRepo.Update.Set(t => t.ShopBonusType, shopBonusType));

                        executeCount++;
                    }
                }
            }
            Console.WriteLine("Execute Count:" + executeCount);
            Console.WriteLine("End");
        }

        public static async Task Refresh10057()
        {
            List<string> moblelist = new List<string>() {"18901772721","13482139488","13041613246","13918365652","18616330755","18516158720","13818356515","13817184786","13162309903","13817685746","13636310118","18017760125","18217544255","13621628266","13636352441","13651682518","18964782779","13701765135","13818884655","15021533825","13262666609","18521300100","13801946781","13917462139","13621616696","17521301081","15858168542","13795297658","18001778141","13641782162","13015514775","18701933507","18916532976","15896366026","15000035737","13918111057","13052300175","13402161155","13818156828","13585974219","18916121872","18752011107","13916611462","18918038756","15902135111","15921580738","13801751469","15901821367","13621890707","18121356030","15900966308","18506137925","13681685757","18621188188","18512191016","18621313141","13359225162","15317115345","17621861672","15249919373","15921831657","13636555338","15618252201","15921503987","18310880321","17317495827","17317395978","13567358450","13917152205","15021524185","13801765155","13917125181","18217586352","13365034522","18616752913","13818326550","13671786434","15121039295","18964125263","13816324280","15221164170","13764369408","15901476871","18163225254","13501804212","13524484720","13003100345","13865628069","17625606811","13681688368","13636622758","15618966701","18056524856","15026613776","18916563976","18601613603","18117051539","13661888712","13671529037","13818474792","15921023187","13564687107","13917097557","13601835505","18801757303","13818662471","13817606658","15216633004","13818588551","18621182152","13052058085","13651988289","13564746677","13666938590","18516071344","13524632468","18645160227","18321003847","15380738787","18796606115","15827104010","18721569269","13482848335","18616878449","13818175132","13611688240","13162266650","18616988886","13641930398","13881185156","13585813317","14717772555","13816716202","18021003539","15102178109","18621618977","18930497556","18321609721","13651820341","13120730763","17701826056","13955045735","13916981117","13995961970","13501811890","18621691313","13901668885","13764949892","13764587524","13761150879","17721197776","18917825899","15901956815","18151099991","13817238527","13817974215","13795491423","13803705420","13501734320","18895658618","13501928857","15618718920","13917069834","13761827461","13524606971","15801988010","13671605056","18999516648","13482860036","18017328791","13162550880","18970623921","13770636768","15821817013","13916446887","13651768280","13817559928","13818761533","13795372660","13801843275","15201713315","15221102698","18930806868","13916257532","13386257962","18601781666","13641739128","13052093762","13122939007","13917850729","15121015593","17621159339","13636552959","13651815892","13917144966","18516526069","15000776653","17621787657","15721420896","13611897633","18621361762","18921889998","13361829896","18301730542","18552025018","13951358898","18621570726","18621803116","13661734837","18964893945","15618065370","18964138812","13916662039","13045659642","15601861610","13761819053","13816928631","18221107867","15900606662","18817984652","18019720305","13611758899","13564422317","13817785270","15921247880","13917800518","15601953997","13817204313","13681913133","18627747380","13311779102","15921828876","13916811581","17612195021","13918652020","13641622313","13585706798","13611738309","15353602828","15221211787","18516622040","13916349490","13611953866","17717569961","15821373044","18107927865","13651990101","17612707807","13564951511","13916773662","18521319428","17612181359","15601810755","18862935419","18012386066","17521230421","15921830402","18930857135","15334040500","13564557888","18602110298","13651921208","13818292747","18621319814","15821688828","13003131323","18917125001","17740800810","13564879381","13671681756","18818262257","13205178101","13668227225","18721328536","18817303997","13636378960","17621382026","15121035469","13585950357","18721218860","13917215592","13611605684","13052356332","13917621912","15267130599","18321180865","13566565627","13904474781","18783524209","18519339215","15900911929","13761602251","13636405388","13361938868","13381922783","13764537031","13818392379","13004143620","13585702517","13386086828","13524618102","13917718122","15021562539","13524683532","13761352731","18356797533","13671635667","13917333100","18117040860","13611894615","15801963064","15800872004","13482318864","13817458102","18930014560","13817391665","13916976327","13917753107","15821951290","13918105059","18918110079","13376105268","13817615855","18121518077","15692196478","15821152620","15821203450","13386106767","13564088008","15800841730","15618655571","18149703293","13585992001","13671700645","15317368837","18918585937","18627172911","18758928185","15156117751","18516583915","13817900006","13917914927","13311919139","13162566880","13641648129","18918337992","15801721557","18955560387","15000262178","13945022538","15026525397","18952435657","15221397670","15907403725","13661800519","15601660711","13761335726","13120638527","13917652494","17625342443","18516668898","13817430929","13601643632","18602187735","18918820138","13585582523","18577382796","13122000892","18019003438","18621621806","13764113830","15726896397","15827590161","15021278753","13761829068","18616991092","18779195011","13611670582","18882888819","13917650510","13938593780","13666996261","13816204916","13917279982","13818395363","13916220321","13162530528","13661699266","13817770701","15901627363","15979786299","13482676542","18017760880","13524209428","15021377278","18101871085","18621583229","13918415531","15850349195","13801766442","13761404046","13916769904","13127887775","18375331326","17717027851","13918478449","13681625165","18221857731","17717335882","13585747122"
,"15861865356"};
            Dictionary<long, string> dic = new Dictionary<long, string>();
            var mallcardlist = await mallCardRepo.GetListAsync(t => t.MallID == 10057 && moblelist.Contains(t.Mobile) && t.Status == Status.Normal, includeFieldExp: t => new { t.UID, t.Mobile });
            mallcardlist.ForEach(t => dic.Add(t.UID, t.Mobile));

            List<long> deleteuid = new List<long>();

            var userlist = await userRepo.GetListAsync(t => t.MallID == 10057 && moblelist.Contains(t.Mobile) && t.Status == Status.Normal, includeFieldExp: t => new { t.ID });
            if (userlist != null)
            {
                foreach (var u in userlist)
                {
                    if (!dic.ContainsKey(u.ID))
                    {
                        deleteuid.Add(u.ID);
                    }
                }
            }
            await userRepo.UpdateManyAsync(t => deleteuid.Contains(t.ID), UserRepo.Update.Set("Status", -1).Set("UpdateTime", DateTime.Now));
            Console.WriteLine(deleteuid.Count);
        }

        public static async Task Refresh11391()
        {
            List<long> shopIDList = new List<long>() { 1164736,1164738,1164739,1164740,1164742,1164744,1164747,1164748,1164749,1164750,1164752,1164757,1164759,1164760,1164763,1164765,1164767,1164768,1164770,1164773,1164774,1164779,1164782,1164783,1164787,1164801,1164804,1164808,1164809,1164822,1164830,1164831,1164832,1164844,1164850,1164860,1164864,1164869,1164875,1164882,1164885,1164886,1164887,1164888,1164894,1164898,1164899,1164900,1164901,1164905,1164907,1164908,1164914,1164916,1164917,1164920,1164921,1164923,1164924,1164925,1164927,1164928,1165227,1165229,1165231,1165233,1165234,1165235,1165236,1165237,1165238,1165239,1165240,1165242,1165243,1165244,1165245,1165247,1165252,1165255,1165260,1165262,1165264,1165265,1165266,1165267,1165268,1165269,1165272,1165274,1165277,1165278,1165279,1165280,1165281,1165282,1165283,1165284,1165285,1165286,1165287,1165288,1165289,1165481,1165483,1165484,1165486,1165652,1165653,1165662,1165663,1165664,1165667,1165671,1165674,1165675,1165951,1165251,1166476,1166817,1166818,1166848,1166851,1166852,1165232,1165485,1167090,1173180,1173181,1173182,1173392,1183440,1184494,1187604,1187947,1165256,1191247
};
            await shopRepo.UpdateManyAsync(t => t.MallID == 11391 && shopIDList.Contains(t.ID), ShopRepo.Update.Set("Status", 1));
            await shopRepo.UpdateManyAsync(t => t.MallID == 11391 && !shopIDList.Contains(t.ID), ShopRepo.Update.Set("Status", 0));

        }
        /// <summary>
        /// 初始化业务池
        /// </summary>
        /// <returns></returns>
        public static async Task InitUserBusinessPool()
        {
            await userBusinessPoolRepo.UpdateManyAsync(t => t.Status == Status.Freezed, UserBusinessPoolRepo.Update.Set("Status", 1));
            return;
            List<UserBusinessPool> list = new List<UserBusinessPool>();
            var msglist = await mallSubGroupRepo.GetListAsync(t => t.Status == Status.Normal);
            if (msglist != null && msglist.Count > 0)
            {
                foreach (var msg in msglist)
                {
                    List<long> midlist = new List<long>();
                    var malllist = await mallRepo.GetListAsync(t => t.SubGroupID == msg.ID, includeFieldExp: t => new { t.ID });
                    if (malllist != null && malllist.Count > 0)
                    {
                        midlist = malllist.Select(t => t.ID).ToList();
                    }
                    UserBusinessPool ubp = new UserBusinessPool()
                    {
                        GroupID = msg.GroupID,
                        BusinessType = Enum.BusinessType.MemberBonusPool,
                        Name = msg.Name,
                        IDList = midlist
                    };
                    list.Add(ubp);
                }
            }
            if (list.Count > 0)
            {
                await userBusinessPoolRepo.InsertBatchAsync(list);
            }
        }


        /// <summary>
        /// 消费积分审计基础错误类型创建
        /// </summary>
        /// <returns></returns>
        public static async Task InsertConsBonusAuditErrorTypeBase()
        {
            var list = await consBonusAuditBaseErrorTypeRepo.GetListAsync();
            if (list?.Count > 0)
            {
                return;
            }
            List<Entity.ConsBonusAuditBaseErrorType> baseList = new List<Entity.ConsBonusAuditBaseErrorType>()
            {
                new ConsBonusAuditBaseErrorType()
                {
                    Name="小票合法性错误"
                },
                new ConsBonusAuditBaseErrorType()
                {
                    Name="积分计算错误"
                },
                new ConsBonusAuditBaseErrorType()
                {
                    Name="有效期设置错误"
                },
                new ConsBonusAuditBaseErrorType()
                {
                    Name="积分通道错误"
                }
            };

            await consBonusAuditBaseErrorTypeRepo.InsertBatchAsync(baseList);
        }

        public static async Task RefreshConsBonusHistory10276()
        {
            Console.WriteLine("Start " + DateTime.Now);
            var tradeTime = Convert.ToDateTime("2019-01-01 00:00:00");
            var updTime = Convert.ToDateTime("2019-01-01 00:00:00");
            List<ConsBonusHistory> consList = new List<ConsBonusHistory>();
            for (int i = 1; i < 1100000; i++)
            {
                ClientUser.Entity.ConsBonusHistory cons = new ConsBonusHistory()
                {
                    MallID = 10276,
                    ShopID = 1002238,
                    ShopName = "UNIQLO 优衣库",
                    ShopCode = "SHC5911E151N01",
                    UserID = 2184069,
                    CardNo = "20200000001005",
                    Mobile = "13120965530",
                    CardTypeID = 538,
                    Amount = i,
                    RealAmount = i,
                    ConsRefundType = ConsRefundType.UnRefund,
                    TradeID = "consume_test_" + i,
                    TradeTime = tradeTime = tradeTime.AddSeconds(5),
                    ConsBonusOrigin = ConsBonusOrigin.PosBox,
                    BonusAction = BonusAction.Cost,
                    Bonus = i,
                    RealBonus = i,
                    UpdateTime = updTime,
                    UpdatorID = 1,
                    CreateTime = updTime,
                    CreatorID = 1
                };

                consList.Add(cons);
                int exeCount = 0;
                if (consList.Count == 10000)
                {
                    await consBonusHistoryRepo.InsertBatchAsync(consList);
                    consList.Clear();
                    exeCount += 10000;
                    Console.WriteLine("Execute Count " + exeCount);
                }
            }

            Console.WriteLine("End " + DateTime.Now);
        }

        public static async Task DeletBonusClear202111()
        {
            DateTime dt = DateTime.Parse("2020-01-01 00:30:00");
            await bonusHistoryUserRepo.UpdateManyAsync(t => t.MallID == 10006 && t.BonusTime > dt && t.BonusAction == BonusAction.BonusClear_Redu, BonusHistoryUserRepo.Update.Set("Status", Status.Deleted));
        }

        /// <summary>
        /// 刷会员资料出生年份字段
        /// </summary>
        /// <returns></returns>
        public static async Task RefreshUserInfoBirthorYear()
        {
            long inc = 0;
            bool isgo = true;
            do
            {
                var userInfoList = await userInfoRepo.GetListAsync(t => t.ID > inc, sortExp: t => t.ID, sortType: SortType.Ascending, limit: 1000, includeFieldExp: t => new { t.ID, t.Age, t.Birthday });
                if (userInfoList == null || userInfoList.Count == 0)
                {
                    isgo = false;
                }
                else
                {
                    inc = userInfoList.OrderBy(t => t.ID).LastOrDefault().ID;
                    foreach (var ui in userInfoList)
                    {
                        int? birthorYear = null;
                        if (ui.Birthday.HasValue)
                        {
                            birthorYear = Convert.ToInt32(ui.Birthday.Value.ToString("yyyy"));
                        }
                        else if (ui.Age.HasValue)
                        {
                            //根据年龄计算出出生年份
                            var curYear = Convert.ToInt32(DateTime.Now.ToString("yyyy"));
                            birthorYear = curYear - ui.Age.Value;
                        }

                        if (birthorYear.HasValue)
                        {
                            await userInfoRepo.FindOneAndUpdateAsync(t => t.ID == ui.ID, UserInfoRepo.Update.Set(t => t.BirthorYear, birthorYear));
                        }
                    }
                }
                Console.WriteLine("增量：" + inc);

            } while (isgo);

            Console.WriteLine("Over");
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public static async Task Refresh11647()
        {
            DateTime now = DateTime.Now;
            //冻结 异常邀请人
            List<long> uidlist = new List<long>() { 109097590, 109099334, 109101081, 109102540, 109103542, 109104379, 109105132, 109105175, 109106429, 109109047, 109109113, 109109129, 109109198, 109109223, 109109273, 109109299, 109109300, 109109315, 109109364, 109109372, 109109374, 109109380, 109109478, 109109525, 109109609, 109109639, 109109732, 109110127, 109110193, 109110425, 109110637, 109110780, 109111478, 109111514, 109111536, 109111819, 109111881, 109112052, 109112124, 109112152, 109112474, 109112479, 109112579, 109112636, 109112718, 109112850, 109113156, 109113599, 109114220, 109115006, 109115374, 109126804, 109128522, 109128661, 109128714, 109128951, 109129069, 109129207, 109129229, 109129237, 109129377, 109129477, 109129507, 109129521, 109129552, 109129554, 109129580, 109129669, 109129888, 109130053, 109130304, 109130316, 109130385, 109130591, 109130613, 109130868, 109130960, 109131489, 109131522, 109131729, 109133396, 109133425, 109133623, 109133695, 109133733, 109133755, 109133789, 109133805, 109133820, 109133821, 109133827, 109133845, 109133850, 109133855, 109133863, 109133874, 109133879, 109133883, 109133885, 109133907, 109133914, 109133919, 109133926, 109133931, 109133948, 109133976, 109133997, 109134114, 109134129, 109134136, 109134187, 109134191, 109134278, 109134288, 109134301, 109134423, 109134426, 109134471, 109134541, 109134544, 109134775, 109134804, 109134815, 109134957, 109134985, 109135020, 109135235, 109135250, 109135436, 109135506, 109136287, 109136764, 109136974, 109137012, 109137023, 109137080, 109137090, 109137095, 109137108, 109137127, 109137255, 109137307, 109137404, 109137422, 109137673, 109137763, 109137835, 109137934, 109137994, 109138447, 109138508, 109138569, 109138632, 109138685, 109138800, 109138864, 109139012, 109139089, 109139093, 109139147, 109139456, 109139464, 109139789, 109139833, 109139871, 109139912, 109140030, 109140135, 109140447, 109140509, 109141003, 109141007, 109141027, 109141241, 109141770, 109141848, 109141874, 109142052, 109142743, 109142797, 109142981, 109143147, 109143333, 109143676, 109143706, 109143969, 109144132, 109144161, 109144779, 109144935, 109144955, 109145063, 109145621, 109145742, 109146491, 109146746, 109146950, 109147202, 109147539, 109147874, 109147894, 109148016, 109148072, 109148982, 109149265, 109149292, 109149600, 109149644, 109150581, 109150587, 109150885, 109151263, 109151549, 109151551, 109151577, 109152028, 109152652, 109154346, 109154520, 109154635, 109154764, 109154904, 109157519, 109162169, 109182178 };
            await userRepo.UpdateManyAsync(t => t.MallID == 11647 && uidlist.Contains(t.ID), UserRepo.Update.Set("Status", 0).Set("UpdateTime", now));
            await mallCardRepo.UpdateManyAsync(t => t.MallID == 11647 && uidlist.Contains(t.UID), MallCardRepo.Update.Set("Status", 0).Set("UpdateTime", now));
            //删除刷会员
            long uid = 109097590;

            var addmemberlist = await addMemberRepo.GetListAsync(t => t.MallID == 11647 && t.OauthID == "odXLfjnrDKCWugVmGnwYth_Tm-EE" && t.CreateTime > DateTime.Parse("2021-01-07"), includeFieldExp: t => new { t.UID });

            var deleteUidList = addmemberlist.Select(t => t.UID).ToList();
            if (deleteUidList.Count > 0)
            {
                Console.WriteLine("delecteuid:" + deleteUidList.Count);
                await userRepo.UpdateManyAsync(t => t.MallID == 11647 && deleteUidList.Contains(t.ID) && t.ID != uid, UserRepo.Update.Set("Status", -1).Set("UpdateTime", now));
                await mallCardRepo.UpdateManyAsync(t => t.MallID == 11647 && deleteUidList.Contains(t.UID) && t.UID != uid, MallCardRepo.Update.Set("Status", -1).Set("UpdateTime", now));
                await bonusHistoryUserRepo.UpdateManyAsync(t => t.MallID == 11647 && deleteUidList.Contains(t.UserID) && t.UserID != uid, BonusHistoryUserRepo.Update.Set("Status", -1).Set("UpdateTime", now));
            }
        }

        /// <summary>
        /// 猫酷众包-回复话术新增
        /// </summary>
        /// <returns></returns>
        public static async Task InsertRVQuickReplyV2()
        {
            var baseQuickReply = await rvBaseQuickReplyRepo.GetAsync(t => t.ReplyType == "其他渠道积分");
            if (baseQuickReply == null)
            {
                List<Entity.OutSourcing.RVBaseQuickReply> baseQuickReplyList = new List<Entity.OutSourcing.RVBaseQuickReply>()
                {
                    new Entity.OutSourcing.RVBaseQuickReply()
                    {
                        ReplyType="其他渠道积分",
                        ReplyContent="该商户小票采用其他渠道积分。感谢您的理解！",
                        ReplyMaxType=RVReplyMaxType.BusinessRule
                    }
                };
                await rvBaseQuickReplyRepo.InsertBatchAsync(baseQuickReplyList);
            }

            var mallQuickReplyList = await rvMallQuickReplyRepo.GetListAsync(t => t.IsBase, includeFieldExp: t => new { t.MallID });
            if (mallQuickReplyList?.Count > 0)
            {
                var mallList = mallQuickReplyList.Select(t => t.MallID).Distinct().ToList();
                List<Entity.OutSourcing.RVMallQuickReply> mqrList = new List<Entity.OutSourcing.RVMallQuickReply>();
                foreach (var mallID in mallList)
                {
                    var mqr1 = await rvMallQuickReplyRepo.GetAsync(t => t.MallID == mallID && t.IsBase && t.ReplyType == "其他渠道积分");
                    if (mqr1 == null)
                    {
                        mqrList.Add(new Entity.OutSourcing.RVMallQuickReply()
                        {
                            MallID = mallID,
                            ReplyType = "其他渠道积分",
                            ReplyContent = "该商户小票采用其他渠道积分。感谢您的理解！",
                            ReplyMaxType = RVReplyMaxType.BusinessRule,
                            IsBase = true
                        });
                    }
                }

                if (mqrList?.Count > 0)
                {
                    await rvMallQuickReplyRepo.InsertBatchAsync(mqrList);
                }
            }

            Console.WriteLine("Over");
        }

        /// <summary>
        /// 刷新MallConfig拍照积分提交数据顺序
        /// </summary>
        /// <returns></returns>
        public static async Task RefreshMallConfigPosTicketBonusDataV2()
        {
            DateTime curTime = DateTime.Now;
            var mallConfigList = await mallConfigRepo.GetListAsync(t => t.ID > 0);
            if (mallConfigList?.Count > 0)
            {
                foreach (var item in mallConfigList)
                {
                    if (item.PosTicketBonusDataList == null || item.PosTicketBonusDataList.Count == 0)
                    {
                        continue;
                    }

                    var posTicketBonusDataList = item.PosTicketBonusDataList;
                    PosTicketBonusData shopData = posTicketBonusDataList.FirstOrDefault(t => t.Name == "消费商户");
                    if (shopData == null)
                    {
                        continue;
                    }

                    posTicketBonusDataList.Remove(shopData);

                    List<PosTicketBonusData> list = new List<PosTicketBonusData>();
                    list.Add(shopData);
                    foreach (var posData in posTicketBonusDataList)
                    {
                        list.Add(posData);
                    }

                    await mallConfigRepo.FindOneAndUpdateAsync(t => t.ID == item.ID, MallConfigRepo.Update.Set(t => t.PosTicketBonusDataList, list).Set(t => t.UpdateTime, curTime));
                }
            }
        }

        public static async Task RefreshErrMallCardLevel()
        {
            //mallcoo crm2.0和crm3.0 集团商场数据

            DateTime st = DateTime.Parse("2021-5-24 23:49:00");
            DateTime et = DateTime.Parse("2021-5-25 11:12:28");

            long totalMember = 0;

            var mcslist = (await mallCardSettingRepo.GetListAsync(t => t.CRMType == 4 || t.CRMType == 2 || t.CRMType == 5, includeFieldExp: t => new { t.MallID })).Select(t => t.MallID).ToList();
            if (mcslist != null && mcslist.Count() > 0)
            {
                var groupIDList = (await mallRepo.GetListAsync(t => mcslist.Contains(t.ID) && t.GroupID.HasValue && t.Status == Status.Normal, includeFieldExp: t => new { t.GroupID })).Select(t => t.GroupID.Value);
                if (groupIDList != null)
                {
                    var disGroupIDList = groupIDList.Distinct().ToList();

                    var userbplist = await userBusinessPoolRepo.GetListAsync(t => disGroupIDList.Contains(t.GroupID) && t.IDList.Count > 1 && (t.BusinessType == Enum.BusinessType.BonusPool || t.BusinessType == Enum.BusinessType.MemberBonusPool) && t.Status == Status.Normal);
                    if (userbplist != null && userbplist.Count > 0)
                    {
                        Console.WriteLine("ubpcount:" + userbplist.Count);
                        foreach (var ubp in userbplist)
                        {
                            Console.WriteLine("ubp:" + ubp.ID);
                            foreach (var mid in ubp.IDList)
                            {
                                var membercclist = await memberCardConfigRepo.GetListAsync(t => t.MallID == mid && t.Status == Status.Normal);
                                if (membercclist == null || membercclist.Count() == 0)
                                {
                                    break;
                                }
                                Console.WriteLine("mid:" + mid);
                                //var count = await mallCardRepo.CountAsync(t => mid == t.MallID && t.Status == Status.Normal && t.IsBindUser == true && t.IsActive == false && t.SyncTime > st && t.SyncTime < et);
                                //totalMember += count;

                                var mclist = await mallCardRepo.GetListAsync(t => mid == t.MallID && t.Status == Status.Normal && t.IsBindUser == true && t.SyncTime > st && t.SyncTime < et, includeFieldExp: t => new { t.MallID, t.UID });
                                if (mclist != null)
                                {
                                    foreach (var mc in mclist)
                                    {
                                        //var mcc = membercclist.Where(t => t.CardLevel == mc.CardLevel).FirstOrDefault();
                                        //if (mcc!=null)
                                        //{
                                        //   var re= await mallCardRepo.UpdateOneAsync(t => t.ID == mc.ID && t.CardTypeID!=mcc.ID, MallCardRepo.Update.Set("CardTypeID", mcc.ID).Set("CardTitle", mcc.Title),writeConcern:WriteConcern.Acknowledged);
                                        //    if (re.ModifiedCount > 0)
                                        //    {
                                        //        totalMember += 1;
                                        //    }
                                        //}
                                        await mallCardUpdateTaskRepo.InsertAsync(new MallCardUpdateTask() { MallID = mc.MallID, UserID = mc.UID });

                                    }
                                }

                            }

                        }
                    }
                }

                Console.WriteLine("sync total count:" + totalMember);
            }
            //开卡商场
        }

        public static async Task SwapXincheng()
        {



        }
        public static async Task ClearZhuoyueBonus()
        {
            long groupID = 1818;
            List<string> mobile = new List<string>() {"13015977782",
"13049679745",
"13066928816",
"13088889226",
"13128750848",
"13144053303",
"13148857415",
"13148857495",
"13246613568",
"13418761959",
"13424306046",
"13428975443",
"13430698873",
"13502722179",
"13502836836",
"13509611543",
"13510704171",
"13530463988",
"13590104096",
"13590452874",
"13603078072",
"13632695544",
"13643024115",
"13670113876",
"13682312530",
"13692523746",
"13713919472",
"13719565406",
"13728686821",
"13751050420",
"13751100345",
"13760137670",
"13798501945",
"13802285528",
"13823193410",
"13823352127",
"13824377159",
"13828760716",
"13922331763",
"13923434259",
"13927238473",
"14715666600",
"15012832383",
"15013679967",
"15013793953",
"15016333298",
"15017130454",
"15019422262",
"15019491796",
"15090551920",
"15096105584",
"15112264339",
"15186934723",
"15207552246",
"15220126082",
"15622850641",
"15727353697",
"15766656427",
"15768397118",
"15814425091",
"15818554045",
"15889476041",
"15915300361",
"15976839468",
"15977747768",
"15986611411",
"15989544930",
"15999502267",
"17340554059",
"17507240676",
"17601262453",
"17666475348",
"18502471998",
"18510239402",
"18520898091",
"18576608911",
"18576764499",
"18598003180",
"18664568248",
"18680395125",
"18682232888",
"18682263017",
"18682269889",
"18825174605",
"18898789516",
"18899855829",
"19157471221",
"19878716662",
"19926699728",
"13073013520",
"13265672087",
"13266770935",
"13267031168",
"13510455774",
"13534071670",
"13537706609",
"13827470201",
"18665315192" };

            List<long> listMallIDBonus = new List<long>();
            var userBusinessBonusPool = await userBusinessPoolRepo.GetAsync(t => t.GroupID == groupID && t.ID == 2353 && (t.BusinessType == Enum.BusinessType.BonusPool || t.BusinessType == Enum.BusinessType.MemberBonusPool) && t.Status == Status.Normal);
            if (userBusinessBonusPool != null && userBusinessBonusPool.IDList != null && userBusinessBonusPool.IDList.Count > 0)
            {
                listMallIDBonus = userBusinessBonusPool.IDList;
            }
            foreach (var item in mobile)
            {
                var mallcard = (await mallCardRepo.GetListAsync(t => listMallIDBonus.Contains(t.MallID) && t.Status == Status.Normal && t.IsBindUser == true && t.Mobile == item)).FirstOrDefault();
                if (mallcard != null)
                {
                    var res = await BonusService.ModifyVipBonus(new BonusPostRequest()
                    {
                        MallID = mallcard.MallID,
                        UserID = mallcard.UID,
                        Bonus = -mallcard.Bonus,
                        BonusAction = BonusAction.Manual,
                        RefID=Guid.NewGuid().ToString().Replace("-",""),
                        Reason = "积分清零"
                    });
                    Console.WriteLine("Code:" + res.Code + "Msg:" + res.Message);
                }
                else
                {
                    Console.WriteLine(item + "会员不存在");
                }
            }
        }

        public static async Task ClearMygmBlackUser() {

            List<long> userIds = new List<long>() { 274305094, 274304820, 274304623, 274304146, 274303983, 274303639, 274303484, 274302755, 274302611, 274302361, 274302049, 274301903, 274301424, 274301279, 274300783, 274300578, 274300436, 274300135, 274299563, 274299239, 274299096, 274298959, 274298606, 274298366, 274298255, 274297570, 274297421, 274297218, 274297064, 274296712, 274296594, 274296466, 274296334, 274296187, 274296018, 274295840, 274295599, 274295438, 274295093, 274294950, 274294788, 274294587, 274294473, 274294352, 274294213, 274294088, 274293967, 274293807, 274293672, 274293506, 274293420, 274293288, 274293163, 274293055, 274292950, 274292861, 274292728, 274292586, 274292206, 274292096, 274291963, 274291888, 274291740, 274212036, 274211738, 274211307, 274208241, 274207748, 274206947, 274206380, 274205692, 274205330, 274204906, 274203750, 274202552, 274202101, 274201560, 274200898, 274196899, 274196289, 274195627, 274195132, 274194459, 274193866, 274193169, 274192561, 274187197, 274186695, 274185547, 274182182, 274181618, 274180971, 274180417, 274179669, 274179082, 274178670, 274176531, 274176197, 274175628, 274175346, 274175084, 274174665, 274174181, 274173884, 274173545, 274173263, 274170191, 274169865, 274169542, 274169190, 274168894, 274168608, 274168425, 274167638, 274167409, 274167149, 274166958, 274166706, 274166284, 273958820, 273928924, 273928563, 273928184, 273927665, 273927306, 273926932, 273904296, 273904070, 273903776, 273903596, 273901932, 273901013, 273900761, 273897914, 273897430, 273897105, 273896976, 273896716, 273896513, 273896077, 273895880, 273895672, 273895234, 273894894, 273893878, 273893653, 273893099, 273892825, 273892589, 273870404, 273870207, 273870110, 273850122, 273849944, 273849819, 273849628, 273849514, 273849349, 273849190, 273848956, 273848780, 273848507, 273848342, 273848129, 273847929, 273847588, 273847448, 273847227, 273846971, 273846717, 273846425, 273846220, 273845055, 273844841, 273843813, 273843616, 273843432, 273843227, 273842908, 273842785, 273842536, 273842378, 273842159, 273841943, 273841653, 273817927, 273817792, 273816444, 273816272, 273815691, 273815449, 273815260, 273815143, 273702718, 273813901, 273813798, 273813558, 273813466, 273813337, 273813231, 273809311, 273809252, 273809204, 273809090, 273809035, 273808934, 273808851, 273808820, 273808760, 273808696, 273808647, 273808594, 273808529, 273808326, 273808260, 273808225, 273808162, 273807867, 273807528, 273807476, 273807404, 273807320, 273806914, 273806836, 273806706, 273806617, 273806507, 273805549, 273805362, 273805229, 273805023, 273804894, 273804663, 273804500, 273804295, 273804130, 273803949, 273803518, 273803282, 273801718, 273801421, 273801157, 273800932, 273800662, 273799795, 273799568, 273799333, 273798666, 273798333, 273798194, 273797971, 273797687, 273797136, 273796901, 273796696, 273796544, 273790263, 273789906, 273789719, 273789482, 273788819, 273788518, 273788034, 273787865, 273787703, 273787584, 273787450, 273787275, 273787117, 273786911, 273786765, 273786598, 273786464, 273786315, 273786158, 273785661, 273785375, 273785031, 273784887, 273784688, 273784374, 273784136, 273783968, 273783739, 273783557, 273783325, 273783145, 273782899, 273782711, 273782156, 273780848, 273780260, 273779816, 273779249, 273778213, 273718484, 273777538, 273777312, 273776979, 273776672, 273776458, 273776252, 273776014, 273775856, 273775630, 273775475, 273775326, 273775154, 273774834, 273774587, 273774432, 273774240, 273774051, 273773217, 273772918, 273772733, 273772615, 273772275, 273770396, 273770200, 273769922, 273769524, 273768256, 273767998, 273767752, 273767404, 273766965, 273766717, 273766490, 273766185, 273765974, 273765112, 273764767, 273736864, 273736579, 273736416, 273736109, 273735835, 273735310, 273734895, 273734752, 273734463, 273733837, 273733621, 273733398, 273732557, 273732391, 273732151, 273731866, 273731633, 273731393, 273731175, 273731024, 273729213, 273728074, 273727864, 273727696, 273727542, 273727299, 273727082, 273726930, 273726440, 273726243, 273725918, 273725647, 273725501, 273725302, 273725158, 273724929, 273724761, 273724596, 273724210, 273724025, 273723712, 273723376, 273723172, 273723019, 273722842, 273722554, 273722317, 273722110, 273721956, 273721736, 273721590, 273721338, 273721073, 273720810, 273719431, 273719306, 273719104, 273717147, 273715795, 273715542, 273714571, 273714363, 273713817, 273713458, 273713191, 273712707, 273712466, 273711075, 273710895, 273710666, 273710365, 273710107, 273709991, 273709597, 273709423, 273709249, 273709034, 273708710, 273708497, 273708293, 273708021, 273707870, 273706895, 273706667, 273706517, 273706152, 273705984, 273705790, 273705431, 273705266, 273705085, 273704858, 273704667, 273703278, 273703176, 273702927, 273702586, 273702482, 273702224, 273702021, 273701889, 273701656, 273701550, 273701390, 273700164, 273699592, 273698714, 273698396, 273697971, 273697637, 273696541, 273696387, 273696301, 273696234, 273696099, 273695713, 273695549, 273695330, 273695249, 273695136, 273694882, 273694817, 273694749, 273694597, 273694519, 273569645, 273569522, 273568625, 273568507, 273568411, 273568322, 273568247, 273568102, 273567964, 273567841, 273567733, 273567502, 273567368, 273567227, 273567060, 273566906, 273566660, 273566455, 273566272, 273565217, 273562498, 273562114, 273561755, 273561329, 273560903, 273560442, 273559980, 273559566, 273559239, 273558552, 273557987, 273557317, 273557017, 273556450, 273555791, 273555511, 273555103, 273554344, 273553981, 273551880, 273550917, 273550310, 273549840, 273549293, 273545594, 273543459, 273542274, 273541182, 273516798, 273516367, 273510924, 273508134, 273507650, 273507155, 273506688, 273506180, 273505477, 273504767, 273500513, 273500138, 273499739, 273499214, 273496625, 273496105, 273495597, 273494780, 273494295, 273493923, 273493551, 273493163, 272432909, 273482374, 273481904, 273481172, 273478479, 273478020, 273473231, 273466480, 273466042, 273465737, 273463163, 273462884, 273462621, 273462318, 273459498, 273459310, 273459096, 273458714, 273458489, 273458235, 273458016, 273457750, 273457464, 273457206, 273456782, 273456614, 273456415, 273456239, 273456032, 273455162, 273454706, 273454260, 273453823, 273453391, 273452904, 273452394, 273452278, 273452192, 273452047, 273451905, 273451805, 273451682, 273451630, 273451551, 273451487, 273451341, 273451213, 273451135, 273450940, 273450850, 273688424, 273688038, 273687845, 273670522, 273670094, 273669629, 273669187, 273668317, 273667922, 273667376, 273666354, 273665158, 273664102, 273663778, 273663285, 273662837, 273662392, 273661980, 273661217, 273660768, 273660317, 273659724, 273658862, 273658407, 273658052, 273657067, 273656715, 273656317, 273655885, 273655341, 273655025, 273654628, 273654142, 273653827, 273653579, 273653202, 273652767, 273652207, 273651817, 273650750, 273649671, 273648690, 273644621, 273643738, 273642897, 273641738, 273640780, 273639666, 273639193, 273638830, 273638419, 273637425, 273636968, 273634646, 273633800, 273633452, 273633103, 273632692, 273630292, 273629880, 273629533, 273629088, 273628562, 273627721, 273626947, 273626554, 273626072, 273625046, 273623499, 273622782, 273622274, 273621313, 273616320, 273615065, 273614494, 273613397, 273612576, 273612163, 273610342, 273609193, 273608553, 273606287, 273605161, 273604570, 273604053, 273602846, 273602079, 273601532, 273600932, 273599825, 273589258, 273588852, 273588445, 273588102, 273587697, 273587331, 273586957, 273586447, 273586019, 273585450, 273585061, 273584170, 273583916, 273583652, 273583225, 273583010, 273582707, 273582395, 273582036, 273581655, 273581451, 273581228, 273580926, 273580667, 273580453, 273580167, 273579944, 273579922, 273579490, 273579283, 273579001, 273578731, 273578536, 273578354, 273578078, 273577903, 273577522, 273577227, 273577072, 273576884, 273576679, 273576279, 273576063, 273575949, 273575773, 273575660, 273575477, 273656178, 273058117, 273054334, 273054038, 273053451, 273050474, 273048969, 273046583, 273043051, 273042466, 273041957, 273038538, 273038387, 273038250, 273038138, 273037966, 273037650, 273037501, 273037079, 273036939, 273036787, 273036593, 273036346, 273036198, 273035850, 273035725, 273035605, 273035416, 273035236, 273034902, 273033725, 273033239, 273032535, 273032412, 273032280, 273032156, 273032011, 273031831, 273031744, 273031453, 272358924, 273031038, 273030201, 273029977, 273029839, 273029731, 273029638, 273029506, 273029145, 273028903, 273028738, 273028569, 273028417, 273028175, 273028044, 273027934, 273027819, 273027646, 273027531, 273026921, 273026711, 273026194, 273025858, 273017612, 273017306, 273017159, 273015764, 273015635, 273015439, 273111860, 273111806, 273111758, 273111665, 273111538, 273111359, 273111321, 273111167, 273111127, 273111082, 273111004, 273110850, 273110771, 273110702, 273110618, 273110499, 273110429, 273110167, 273110057, 273109765, 273109576, 273109481, 273109372, 273109242, 273109067, 273108880, 273108726, 273108528, 273107644, 273107358, 273107012, 273106646, 273105981, 273105553, 273105259, 273104893, 273104665, 273104272, 273103926, 273103638, 273103096, 273102720, 273102383, 273099605, 273099371, 273098955, 273098799, 273098592, 273098398, 273098171, 273097985, 273097779, 273097428, 273096173, 273096029, 273095623, 273095088, 273094954, 273094739, 273094381, 273094233, 273094077, 273093923, 273093774, 273093549, 273093363, 273093225, 273092785, 273092599, 273092288, 273092059, 273091809, 273091520, 273091399, 273091282, 273091132, 273090997, 273090817, 273090693, 273090231, 273090082, 273089982, 273089788, 273089601, 273089004, 273088729, 273088544, 273088196, 273087693, 273087482, 273087296, 273087066, 273086864, 273086762, 273086538, 273086443, 273086242, 273086096, 273085507, 273085311, 273085147, 273085015, 273084829, 273084628, 273082693, 273082359, 273080894, 273080698, 273080538, 273080348, 273080044, 272818687, 272818599, 272818528, 272818449, 272818380, 272818265, 272818187, 272818004, 272817988, 272817840, 272817765, 272817601, 272817496, 272817384, 272817231, 272817110, 272817001, 272816867, 272816739, 272816717, 272816308, 272816100, 272816008, 272815481, 272815456, 272814797, 272814400, 272814175, 272813974, 272813952, 272813386, 272813127, 272812802, 272812341, 272809059, 272808617, 272807769, 272806677, 272805748, 272805212, 272804759, 272804113, 272803383, 272802281, 272800790, 272799105, 272798608, 272797812, 272796498, 272795832, 272783806, 272782988, 272782211, 272779916, 272776828, 272776118, 272774851, 272772111, 272771652, 272771160, 272407251, 272769106, 272768782, 272767894, 272767572, 272766072, 272764379, 272758697, 272757143, 272756420, 272755737, 272755218, 272754787, 272754328, 272753790, 272753312, 272752700, 272750610, 272749922, 272749446, 272748892, 272748388, 272747889, 272747411, 272746778, 272745036, 272742971, 272742561, 272741825, 272741209, 272739898, 272739225, 272738806, 272738144, 272737510, 272736929, 272736475, 272735855, 272735357, 273014745, 272734654, 273014639, 272733954, 273014542, 272725670, 273014287, 272724768, 273014192, 272724226, 273013959, 272723400, 273013830, 272723038, 273013376, 272721656, 273013018, 272720288, 273012888, 272719293, 273012796, 272703071, 273012702, 272702564, 273012286, 272702025, 273012193, 272701382, 273012114, 272700588, 273011370, 272699357, 273011269, 272698171, 273011158, 272696488, 273011076, 272695063, 273010997, 272694544, 273010938, 272693933, 273010880, 272692358, 273010691, 272690163, 273010342, 272689488, 273010304, 272688549, 273008023, 272687309, 273007988, 272686362, 273007856, 272685943, 273007819, 272685044, 273007783, 272684548, 273007756, 272683807, 273007563, 272683131, 273007528, 272682280, 273007505, 272680274, 273007458, 272677429, 273007417, 272677109, 273007373, 272676860, 273007333, 272676497, 273007018, 272676083, 273006951, 272675816, 273006890, 272675280, 273006831, 272674902, 273006772, 272674647, 273006704, 272674510, 273006546, 272674115, 273006496, 272673717, 273006405, 273006331, 273006058, 273005658, 273005583, 273005412, 273005307, 273005225, 273005078, 273004571, 273004425, 273004259, 273004102, 273003962, 273003775, 273003364, 273002336, 273002099, 273001969, 273001735, 273001584, 273001305, 272981358, 272980344, 272979631, 272978742, 272978502, 272978357, 272978226, 272978091, 272977976, 272977779, 272977675, 272977446, 272977252, 272977081, 272976880, 272975918, 272975567, 272974944, 272974717, 272974543, 272972833, 272972418, 272971432, 272970974, 272969985, 272969320, 272969095, 272965582, 272965109, 272964928, 272964786, 272964662, 272964363, 272964241, 272964133, 272963998, 272963331, 272963031, 272962893, 272962792, 272962473, 272962377, 272962187, 272962050, 272961896, 272961775, 272961699, 272961644, 272955065, 272955011, 272954920, 272954681, 272954630, 272954489, 272954235, 272954162, 272953782, 272953636, 272953437, 272949495, 272949140, 272948686, 272948084, 272947451, 272946497, 272946021, 272945657, 272945388, 272941537, 272665725, 272665655, 272665558, 272665471, 272665392, 272665291, 272665217, 272665112, 272664956, 272664824, 272664693, 272664627, 272664488, 272664274, 272664163, 272664067, 272663984, 272663854, 272663554, 272663478, 272663316, 272663168, 272663089, 272662913, 272662791, 272662687, 272662555, 272662451, 272662325, 272662122, 272661994, 272661776, 272661597, 272661323, 272661056, 272660900, 272660790, 272660239, 272659960, 272659158, 272658351, 272656927, 272656046, 272655451, 272655341, 272654606, 272654387, 272653703, 272652810, 272652415, 272651782, 272651155, 272650637, 272648693, 272647558, 272644767, 272642852, 272638614, 272636868, 272635988, 272635321, 272634872, 272634331, 272633716, 272632963, 272632631, 272631347, 272612365, 272611615, 272605538, 272603551, 272600221, 272597945, 272596305, 272590524, 272590173, 272589110, 272588649, 272584308, 272581552, 272561237, 272558807, 272556753, 272535904, 272534845, 272534659, 272516559, 272512483, 272510837, 272509971, 272507267, 272506918, 272506584, 272504829, 272502894, 272500944, 272500218, 272497613, 272492803, 272492105, 272491614, 272489091, 272488414, 272488249, 272485132, 272484659, 272484442, 272483558, 272481705, 272481517, 272481372, 272480279, 272478005, 272476218, 272475632, 272475155, 272474121, 272473621, 272473176, 272459069, 271829737, 271829693, 271829636, 271829572, 271829533, 271829233, 271829195, 271829141, 271829095, 271829051, 271829005, 271828946, 271828912, 271828859, 271828765, 271828707, 271828566, 271828516, 271828450, 271828388, 271828313, 271828237, 271828157, 271828076, 271827969, 271827787, 271827645, 271827494, 271827346, 271827198, 271827006, 271826822, 271826638, 271826381, 271826183, 271825955, 271825755, 271825474, 271825151, 271824942, 271823673, 271534405, 270562081, 270561067, 270560926, 270560708, 270560311, 270559947, 270559689, 270559576, 270559483, 270559391, 270559289, 270559165, 270558973, 270558842, 270558381, 270557511, 270557357, 270557222, 270557097, 270556933, 270556510, 270555896, 270555753, 270555617, 270555249, 270555041, 270554860, 270554544, 270554406, 270554041, 270553862, 270553674, 270553474, 270553296, 270552755, 270552570, 270552334, 270552134, 270551700, 270551469, 270551278, 270551084, 270550729, 270550328, 270550149, 270549777, 270549299, 270549156, 270548989, 270548763, 270548520, 270548246, 270548026, 270547048, 270546795, 270546357, 270546022, 270545641, 270545054, 270544664, 270544466, 270544292, 270544129, 270543545, 270543378, 270543224, 270543096, 270542942, 270542764, 270542628, 270542494, 270506516, 271828006, 271798622, 271797967, 271794652, 271536695, 270482772, 270474702, 270473969, 270473558, 270473152, 270472772, 270471956, 270471655, 270471377, 270471145, 270470770, 270470581, 270458440, 270458176, 270457968, 270457653, 270457465, 270457283, 270457083, 270456888, 270456700, 270456540, 270456279, 270456060, 270455867, 270455640, 270455370, 270455198, 270454957, 270454547, 270454213, 270453980, 270453567, 270453080, 270452694, 270452530, 270452339, 270451781, 270451377, 270451220, 270450825, 270450688, 270450520, 270450132, 270449972, 270449793, 270449624, 270449255, 270449078, 270448881, 270448695, 270448238, 270448073, 270447886, 270447454, 270447226, 270447015, 270446736, 270446064, 270445777, 270445543, 270445264, 270445027, 270444821, 270444603, 270444373, 270444131, 270443932, 270443745, 270443540, 270443275, 270442991, 270442712, 270442166, 270441862, 270441266, 270440697, 270440463, 270440232, 270439959, 270439680, 270439475, 270439232, 270438775, 270438348, 270440859, 270440046, 270439846, 270425847, 270425806, 270424538, 270424514, 270424482, 270424416, 270424378, 270424343, 270424318, 270424288, 270424255, 270424226, 270424202, 270424169, 270424145, 270424117, 270424092, 270424066, 270424036, 270423990, 270423956, 270423934, 270423895, 270423859, 270423833, 270423803, 270423759, 270423721, 270423691, 270423661, 270423626, 270423601, 270423561, 270423504, 270423458, 270423407, 270423352, 270423304, 270423247, 270423206, 270423155, 270423123, 270423084, 270423044, 270423006, 270422944, 270422866, 270422828, 270422776, 270422733, 270422686, 270422601, 270422548, 270422475, 270422412, 270422312, 270422225, 270422130, 270422030, 270421942, 270421857, 270421798, 270421738, 270421671, 270421613, 270421523, 270421436, 270414263, 270412590, 270410468, 270405222, 270396232, 270413912, 270408632, 270416010, 270415787, 270415561, 270415296, 270408261, 270407892, 270407250, 270401120, 270400726, 270400124, 270399439, 270362350, 270359629, 270342474, 269700032, 269700976, 269609691, 269598817, 269412955, 269418075, 269168947, 268208253, 268083951, 267985863, 267985576, 267985265, 267984927, 267984557, 267983386, 267983000, 267981558, 267980731, 267979641, 267979304, 267978978, 267978454, 267978097, 267977547, 267976686, 267976332, 267975939, 267975601, 267975197, 267974809, 267974334, 267973433, 267972928, 267972512, 267972273, 267972088, 267971895, 267971673, 267971464, 267970975, 267970605, 267970403, 267970155, 267969984, 267969729, 267969301, 267969092, 267968891, 267968359, 267967961, 267967742, 267967522, 267967357, 267967047, 267966839, 267966580, 267965405, 267965235, 267965037, 267964596, 267964400, 267964169, 267963954, 267963744, 267963380, 267962941, 267962068, 267961739, 267961173, 267960763, 267960260, 267959273, 267958881, 267958104, 267956814, 267956065, 267955765, 267955416, 267955027, 267954694, 267954347, 267954009, 267953668, 267953305, 267952990, 267952338, 267951492, 267951218, 267950928, 267950619, 267950280, 267949891, 267949595, 267949305, 267948979, 267948389, 267948128, 267947831, 267947454, 267946886, 267946621, 267946384, 267946160, 267945540, 267945220, 267943968, 267942193, 267941481, 267941143, 267940672, 267940356, 267940006, 267939705, 267939495, 267939275, 267730123, 267730076, 267730019, 267729970, 267729918, 267729863, 267729787, 267729725, 267729667, 267729550, 267729492, 267729431, 267729364, 267729294, 267729202, 267728992, 267728895, 267728809, 267728663, 267728574, 267728462, 267728057, 267727909, 267727695, 267727576, 267727406, 267727267, 267727124, 267726916, 267726683, 267726482, 267726196, 267725766, 267725548, 267725354, 267725106, 267724807, 267723785, 267723517, 267723233, 267722942, 267722646, 267722337, 267721996, 267721704, 267721426, 267721120, 267720807, 267720496, 267720206, 267719916, 267719602, 267719233, 267718817, 267718438, 267718065, 267717705, 267717160, 267716356, 267716044, 267714860, 267714542, 267714242, 267713954, 267713697, 267713375, 267713084, 267712765, 267712490, 267712223, 267711927, 267711651, 267711311, 267710977, 267710691, 267710315, 267710009, 267709723, 267709433, 267709216, 267708914, 267708404, 267707816, 267707577, 267707317, 267707061, 267706804, 267706528, 267706308, 267706089, 267705886, 267705656, 267705422, 267705233, 267704862, 267704541, 267704294, 267703941, 267703655, 267703423, 267703154, 267702936, 267702714, 267702497, 267702251, 267701993, 267701751, 267701398, 267701189, 267700940, 267700683, 267700383, 267700179, 267699934, 267699667, 267699420, 267699155, 267698892, 267698669, 267698444, 267698212, 267697940, 267697659, 267697472, 267697273, 267697054, 267696809, 267696577, 267696356, 267695817, 267695113, 267694909, 267694523, 267694250, 267693773, 267693168, 267692924, 267692650, 267690169, 267160184, 267159698, 267159485, 267159147, 267158796, 267158607, 267158420, 267157976, 267157769, 267157327, 267157111, 267156474, 267156195, 267155987, 267155815, 267155509, 267155161, 267154971, 267154756, 267154537, 267154318, 267154070, 267153853, 267153639, 267153221, 267152517, 267135575, 267135528, 267087659, 267087528, 267087398, 267087261, 267087150, 267087037, 267086904, 267142762, 267142516, 267142275, 267144647, 267144343, 267143828, 267143658, 267143481, 267143210, 267143058, 267142493, 267142278, 267142179, 267142087, 267141988, 267141809, 267141483, 267141356, 267141210, 267141082, 267140944, 267140800, 267140510, 267140415, 267140297, 267140161, 267139958, 267139787, 267139638, 267139553, 267139471, 267139402, 267139317, 267139251, 267139181, 267139103, 267139028, 267138938, 267138860, 267138803, 267137854, 267137839, 267137808, 267137787, 267137772, 267137748, 267137734, 267137722, 267137701, 267137686, 267137669, 267137652, 267137634, 267137619, 267137599, 267137587, 267137570, 267137559, 267137543, 267137530, 267137514, 267137498, 267137485, 267137467, 267137456, 267137443, 267137430, 267137420, 267137408, 267137397, 267137380, 267137369, 267137353, 267137339, 267137325, 267137304, 267137291, 267137276, 267137263, 267137249, 267137236, 267137229, 267137220, 267137200, 267137191, 267137182, 267137174, 267137164, 267137147, 267137135, 267137126, 267137109, 267137094, 267137081, 267137065, 267137054, 267137038, 267137027, 267137011, 267136993, 267136982, 267136967, 267136953, 267136941, 267136924, 267136908, 267136891, 267136879, 267136866, 267136846, 267136818, 267136803, 267136786, 267136772, 267136753, 267136738, 267136713, 267136693, 267136674, 267136649, 267136618, 267136583, 267136560, 267136540, 267136523, 267136506, 267136490, 267136470, 267136425, 267136401, 267136378, 267136342, 267136291, 267136244, 267136191, 267136161, 267136136, 267136089, 267136058, 267136031, 267135997, 267135939, 267135858, 267135813, 267135762, 267135705, 267135662, 267135447, 267135362, 267135308, 267135245, 267135192, 267135114, 267135045, 267134972, 267134906, 267134824, 267134760, 267134693, 267134634, 267134573, 267134514, 267134412, 267134336, 267134067, 267133986, 267133844, 267133650, 267133509, 267133367, 267133222, 267133073, 267132879, 267132602, 267132430, 267132140, 267131626, 267131419, 267131196, 267130939, 267130701, 267130446, 267130187, 267129967, 267129715, 267129449, 267129180, 267128926, 267128658, 267128311, 267128038, 267127755, 267127448, 267126942, 267126643, 267126359, 267126077, 267125816, 267125517, 267125219, 267124708, 267123904, 267123650, 267123360, 267123065, 267122791, 267122550, 267122308, 267122078, 267121847, 267121534, 267120946, 267120378, 267120047, 267119820, 267119577, 267119329, 267119026, 267118359, 267118165, 267117962, 267117707, 267117451, 267116955, 267116195, 267115989, 267115782, 267115590, 267115253, 267115014, 267114775, 267114562, 267114345, 267114093, 267113882, 267113676, 267113425, 267113140, 267112934, 267112710, 267112509, 267112337, 267112144, 267111968, 267111740, 267111217, 267110998, 267110778, 267110554, 267110303, 267110012, 267109731, 267109427, 267109191, 267108937, 267108408, 267107944, 267107439, 267107080, 267106866, 267106671, 267106434, 267106175, 267105564, 267105331, 267104940, 267104366, 267104163, 267103914, 267103605, 267103367, 267103145, 267102900, 267102788, 267102455, 267102310, 267101835, 267101727, 267101448, 267101304, 267101149, 267101021, 267100864, 267100728, 267100581, 267100359, 267100030, 267099883, 267099744, 267099553, 267099326, 267098874, 267098181, 267097855, 267097552, 267097264, 267096797, 267096195, 267095603, 267095149, 267094734, 267094320, 267093482, 267092895, 267092650, 267092284, 267091929, 267091276, 267091053, 267090878, 267090686, 267090513, 267090335, 267090165, 267089988, 267089808, 267089088, 267088939, 267088791, 267088619, 267088468, 267088364, 267088261, 267088150, 267087996, 267087856, 267087727, 267087589, 267087389, 267087158, 267087047, 267086914, 267086791, 267086676, 267086575, 267086469, 267086381, 267086268, 267086106, 267086015, 267085948, 267085877, 267085741, 267085602, 267085541, 267085497, 267085456, 267085396, 267085334, 267085272, 267085216, 267085160, 267085108, 267085041, 267084538, 267084523, 267084507, 267084493, 267084473, 267084456, 267084442, 267084426, 267084411, 267084402, 267084387, 267084375, 267084361, 267084347, 267084339, 267084325, 267084314, 267084302, 267084294, 267084279, 267084264, 267084252, 267084239, 267084232, 267084219, 267084205, 267084195, 267084183, 267084172, 267084159, 267084151, 267084128, 267084117, 267084106, 267084091, 267084076, 267084064, 267084054, 267084044, 267084033, 267084019, 267084006, 267083997, 267083984, 267083970, 267083957, 267083946, 267083935, 267083922, 267083904, 267083889, 267083874, 267083859, 267083840, 267083825, 267083811, 267083797, 267083782, 267083765, 267083753, 267083705, 267083689, 267083675, 267083651, 267083625, 267083606, 267083591, 267083570, 267083553, 267083517, 267083473, 267083446, 267083410, 267083382, 267083363, 267083326, 267083305, 267083275, 267083239, 267083210, 267083153, 267083124, 267083091, 267083066, 267083034, 267083013, 267082987, 267082962, 267082927, 267082898, 267082824, 267082787, 267082741, 267082666, 267082632, 267082597, 267082559, 267082521, 267082482, 267082430, 267082384, 267082336, 267082292, 267082222, 267082155, 267082062, 267081989, 267081930, 267081880, 267081820, 267081765, 267081691, 267081567, 267081487, 267081385, 267081291, 267081169, 267081041, 267080945, 267080865, 267080772, 267080657, 267080509, 267080361, 267078689, 267078426, 267076526, 267076062, 267075345, 267074965, 267074525, 267073353, 267072841, 267072347, 267071542, 267070419, 267069147, 267068171, 267067542, 267066406, 267064764, 267064009, 267063340, 267062763, 267061412, 267060759, 267060101, 267059458, 267058753, 267058051, 267057236, 267056121, 267055057, 267053525, 267052736, 267052622, 267051878, 267051659, 267050567, 267050560, 267049889, 267048958, 267048713, 267048319, 267047691, 267046350, 267044347, 267043693, 267042948, 267042940, 267042335, 267041918, 267041193, 267041156, 267040576, 267040526, 267039614, 267039122, 267037817, 267036498, 267035767, 267034172, 267032445, 267031763, 267031040, 267029305, 267027826, 267027380, 267026713, 267025993, 267025547, 267025116, 267024740, 267024313, 267023897, 267023535, 267023109, 267022718, 267022351, 267021977, 267021138, 267020759, 267020001, 267019457, 267019075, 267018140, 267017148, 267016747, 267014095, 267013297, 267012800, 267012313, 267011930, 267011225, 267009735, 267009276, 267007749, 267006828, 267002334, 267001855, 267000844, 266998821, 266998380, 266997887, 266997432, 266996806, 266996347, 266995834, 266995362, 266994920, 266994506, 266994071, 266993542, 266992586, 266992088, 266991728, 266991336, 266990403, 266990016, 266989537, 266989068, 266988609, 266988045, 266986641, 266984502, 266983558, 266983248, 266982477, 266982131, 266981659, 266980887, 266980467, 266980124, 266979783, 266979422, 266978132, 266977765, 266977456, 266977045, 266976206, 266975751, 266975209, 266974620, 266973993, 266973555, 266972654, 266971866, 266971397, 266970896, 266970409, 266969293, 266968716, 266968197, 266967768, 266967271, 266966574, 266965991, 266965591, 266965159, 266964728, 266964226, 266963700, 266963323, 266962971, 266962634, 266962250, 266961948, 266961477, 266960643, 266959681, 266958999, 266958812, 266958487, 266958183, 266957882, 266957691, 266957519, 266957334, 266957176, 266957005, 266956827, 266956680, 266956530, 266956428, 266956316, 266956218, 266956108, 266956010, 266955915, 266955819, 266955710, 266955643, 266955577, 266955511, 266955438, 266955382, 266955325, 266955264, 266955208, 267078910, 267074643, 267074611, 267063233, 267036088, 267034074, 267031599, 267023815, 267011880, 266952353, 266952264, 266952178, 266952076, 266951954, 266951852, 266951755, 266951673, 266951587, 266951497, 266951384, 266951282, 266951186, 266950169, 266950088, 266949972, 266949851, 266949740, 266949633, 266949524, 266949408, 266949287, 266949048, 266948838, 266948501, 266948326, 266948153, 266947931, 266947551, 266946968, 266946500, 266946164, 266945807, 266945343, 266944732, 266944187, 266943578, 266942826, 266942233, 266941473, 266940724, 266940041, 266939323, 266938365, 266937568, 266936809, 266936081, 266935190, 266933866, 266933013, 266932148, 266930918, 266930174, 266929482, 266928401, 266927419, 266926587, 266925659, 266923788, 266922393, 266921574, 266920729, 266919950, 266917970, 266916949, 266915996, 266915024, 266913212, 266911154, 266910156, 266908255, 266907359, 266906509, 266905770, 266905086, 266904363, 266903484, 266901810, 266901068, 266900221, 266899481, 266898686, 266898000, 266897287, 266896645, 266895965, 266895331, 266894076, 266893441, 266892785, 266892149, 266891399, 266890581, 266889422, 266887728, 266887069, 266886458, 266885693, 266885017, 266884347, 266883649, 266883022, 267006764, 266882275, 266881628, 266880992, 266880235, 266879475, 266878817, 266878179, 266877447, 266876476, 266875736, 266875038, 266874415, 266873672, 266873011, 266872309, 266871205, 266870395, 266869593, 266868720, 266867857, 266867042, 266866237, 266863992, 266861869, 266861142, 266860476, 266859669, 266858910, 267005671, 266857315, 266855986, 266855544, 266855118, 266854577, 266854067, 266853321, 266852583, 266852007, 266851162, 266850234, 266849861, 266848840, 266848388, 266847965, 266841767, 266841387, 266840719, 266840124, 266838877, 266836057, 266835675, 266834727, 266834229, 266833949, 266833572, 266833271, 266832844, 266832564, 266831769, 266830944, 266830099, 266829784, 266829079, 266828706, 266828365, 266828074, 266827363, 266826686, 266826390, 266825961, 266825544, 266825189, 266824897, 266824627, 266823704, 266822412, 266822049, 266821776, 266821513, 266821248, 266820978, 266820652, 266820372, 266819477, 266819227, 266818930, 266818451, 266818266, 266817648, 266816778, 266816215, 266815965, 266815675, 266815446, 266815211, 266814665, 266814392, 266814160, 266813912, 266813732, 266813553, 266997334, 266972475, 266968945, 266961175, 266960281, 266958939, 266958373, 266955082, 266954911, 266954397, 266953608, 266920489, 266897707, 266891482, 266887029, 266886143, 266885607, 266883177, 266880539, 266878971, 266877459, 266876475, 266875254, 266874973, 266864591, 266861799, 266838829, 266799177, 266799161, 266799151, 266799134, 266799117, 266799107, 266799088, 266799064, 266799045, 266799026, 266799005, 266798991, 266798962, 266798936, 266798923, 266798899, 266798856, 266798838, 266798814, 266798793, 266798774, 266798751, 266798726, 266798686, 266798666, 266798641, 266798612, 266798559, 266798521, 266798491, 266798442, 266798410, 266798369, 266798336, 266798300, 266798262, 266798221, 266798175, 266798139, 266798105, 266798072, 266798032, 266798000, 266797973, 266797924, 266797897, 266797840, 266797801, 266797750, 266797683, 266797614, 266797511, 266797432, 266797368, 266797268, 266797210, 266797108, 266797019, 266796887, 266796772, 266796656, 266796558, 266796437, 266796293, 266796132, 266795997, 266795893, 266795726, 266795566, 266795438, 266795282, 266795076, 266794967, 266794836, 266794625, 266794477, 266794352, 266794189, 266793966, 266793740, 266793363, 266793060, 266792495, 266791632, 266790838, 266790470, 266789958, 266789619, 266789173, 266788313, 266787795, 266786960, 266786511, 266786074, 266785603, 266785073, 266784598, 266784094, 266783668, 266782947, 266782414, 266781925, 266781454, 266780967, 266780521, 266780059, 266779490, 266778594, 266778000, 266777086, 266776051, 266775584, 266775125, 266774732, 266774276, 266773879, 266772999, 266771895, 266771462, 266770950, 266762088, 266761817, 266760834, 266759989, 266759717, 266759394, 266759076, 266758823, 266758553, 266758272, 266757894, 266757496, 266757002, 266756482, 266756192, 266755730, 266755196, 266752858, 266752572, 266752311, 266752039, 266751727, 266751423, 266751109, 266750866, 266750571, 266750310, 266750016, 266749727, 266749236, 266748950, 266748660, 266748385, 266748090, 266747805, 266747509, 266747123, 266746800, 266746509, 266746205, 266745864, 266745499, 266745199, 266744896, 266744506, 266744067, 266743772, 266743440, 266743091, 266742581, 266742225, 266741836, 266741311, 266740969, 266740624, 266740192, 266739274, 266738935, 266738610, 266738297, 266737950, 266737546, 266737176, 266736816, 266736458, 266736111, 266735756, 266735426, 266735044, 266734624, 266734227, 266733399, 266733032, 266732385, 266732052, 266731763, 266731451, 266731222, 266730927, 266730710, 266730482, 266730226, 266729958, 266729687, 266729478, 266729259, 266728996, 266728681, 266728470, 266728237, 266727997, 266727784, 266727560, 266727320, 266727080, 266726786, 266726344, 266726089, 266725810, 266725548, 266725313, 266725091, 266724930, 266724810, 266724688, 266724525, 266724255, 266723896, 266723797, 266723708, 266723593, 266723438, 266723337, 266723169, 266723077, 266722978, 266722873, 266722742, 266722661, 266722554, 266722431, 266722222, 266722000, 266721584, 266720933, 266720528, 266720331, 266719944, 266719839, 266719681, 266719608, 266719525, 266827630, 266719270, 266719147, 266719103, 266813541, 266801030, 266800171, 266799820, 266795920, 266792369, 266783240, 266781215, 266780079, 266774048, 266771584, 266770124, 266765375, 266763438, 266763206, 266758729, 266758571, 266715187, 266715138, 266715100, 266715049, 266714978, 266714897, 266714801, 266714707, 266714621, 266714563, 266714492, 266714446, 266714367, 266714286, 266714213, 266714109, 266714046, 266713965, 266713854, 266713750, 266713649, 266713575, 266713504, 266713436, 266713379, 266713315, 266713254, 266713163, 266713055, 266712961, 266712752, 266712647, 266712548, 266712455, 266712366, 266712284, 266712059, 266711943, 266711755, 266711634, 266711528, 266711367, 266711007, 266710790, 266710324, 266710166, 266710032, 266709787, 266709434, 266709259, 266708918, 266708725, 266708575, 266708122, 266707820, 266707620, 266707356, 266707133, 266706926, 266706631, 266706449, 266706251, 266705951, 266705661, 266705483, 266703733, 266703273, 266703072, 266702689, 266702438, 266702204, 266700883, 266700677, 266700100, 266699832, 266699471, 266699174, 266698901, 266698487, 266698253, 266697603, 266697015, 266696278, 266695966, 266695594, 266695258, 266694961, 266694317, 266693795, 266693317, 266692967, 266692607, 266692279, 266691953, 266691375, 266690998, 266681263, 266680927, 266680546, 266680060, 266679145, 266678672, 266677947, 266676736, 266676043, 266675636, 266674970, 266673842, 266673432, 266673056, 266672533, 266671818, 266671460, 266668408, 266667890, 266667490, 266667106, 266666682, 266753514, 266666288, 266665963, 266665658, 266665305, 266664540, 266663617, 266663210, 266662854, 266662187, 266661441, 266660206, 266659718, 266658651, 266658091, 266657673, 266657337, 266656954, 266656403, 266656087, 266655881, 266655524, 266655170, 266654815, 266654032, 266653691, 266650944, 266650662, 266650363, 266650002, 266649621, 266649042, 266648753, 266648540, 266648115, 266647841, 266647148, 266646555, 266646155, 266645414, 266645146, 266644922, 266644734, 266644539, 266644321, 266644152, 266643965, 266643806, 266643641, 266643422, 266643261, 266643076, 266642905, 266642743, 266642582, 266642426, 266642248, 266642095, 266641896, 266641699, 266641370, 266640255, 266639870, 266639522, 266639076, 266638729, 266638525, 266638399, 266638272, 266638128, 266638019, 266637909, 266637804, 266637710, 266637553, 266637403, 266751640, 266751482, 266749567, 266723924, 266723850, 266722146, 266718657, 266718327, 266716539, 266691162, 266690796, 266680631, 266627866, 266627774, 266627708, 266627573, 266627486, 266627408, 266627334, 266627223, 266627145, 266627053, 266626980, 266626900, 266626818, 266626732, 266626646, 266626537, 266626398, 266626277, 266626183, 266626091, 266626014, 266625884, 266625727, 266625570, 266625439, 266625187, 266625078, 266624817, 266624652, 266624383, 266624222, 266624034, 266623859, 266623695, 266623516, 266623305, 266623097, 266622765, 266622264, 266621962, 266621653, 266621294, 266620883, 266620500, 266620050, 266607233, 266606676, 266606437, 266606169, 266605931, 266605714, 266605464, 266605060, 266604834, 266604499, 266604278, 266604043, 266603610, 266602578, 266602298, 266601930, 266600165, 266593795, 266590395, 266584195, 266577578, 266613232, 266612874, 266613361, 266612863, 266612094, 266611823, 266611601, 266611342, 266611026, 266611035, 266610638, 266610335, 266610333, 266609976, 266609830, 266609739, 266609374, 266609528, 266609108, 266609118, 266608688, 266022011, 266021882, 266021726, 266021393, 265970016, 265969980, 265971267, 265971171, 265971150, 265971127, 265971108, 265971090, 265971066, 265970994, 265970982, 265970962, 265970940, 265970911, 265970845, 265970822, 265970781, 265970767, 265970736, 265970716, 265970703, 265970676, 265970664, 265970643, 265970609, 265970592, 265970560, 265970541, 265970520, 265970504, 265970476, 265970454, 265970433, 265970411, 265970378, 265970347, 265970326, 265970296, 265970248, 265970208, 265970178, 265970165, 265970114, 265970143, 265970089, 266639132, 266637567, 266636925, 266634976, 266626167, 266622294, 266594699, 266591543, 266584782, 266577958, 266011537, 266009496, 266009204, 266005901, 266003944, 266001394, 265971998, 265971765, 265967813, 265951357, 265932391, 265919349, 265918360, 265917775, 265909935, 265898969, 265893423, 265889302, 265887326, 265886304, 265876969, 265876553, 265870462, 265869782, 265858105, 265854993, 265851754, 265832384, 265826870, 265819314, 265818215, 265816220, 265815867, 265807930, 265802942, 265800348, 265794998, 265794918, 265794881, 265786581, 265785675, 265767364, 265762660, 265761535, 265757307, 265753204, 265751056, 265748996, 265743798, 265739153, 265734760, 265734447, 265732004, 265731995, 265720908, 265709420, 265707391, 265700548, 265698459, 265698333, 265697738, 265695972, 265695876, 265695719, 265695191, 265688998, 265656884, 265656826, 265653481, 265651184, 265651144, 265649722, 265648402, 265646938, 265643420, 265631412, 265630289, 265625432, 265625123, 265624808, 265624238, 265624132, 265622917, 265621615, 265621538, 265621524, 265621333, 265621174, 265621145, 265621045, 265619269, 265618882, 265618871, 265618508, 265618255, 265618110, 265618000, 265614781, 265614557, 265554973, 264654150, 264650267, 264553568, 264448560, 264265043, 264159210, 263516095, 262040073, 255021368, 254100500, 245652328 };

            long mallId = 12676;
            string remark = "异常用户冻结";

            foreach (long userId in userIds)
            {
                Console.WriteLine("开始冻结用户及会员卡，userId:" + userId);
                DateTime curentTime = DateTime.Now;

                var user = await userRepo.GetAsync(x => x.ID == userId);
                if (user == null)
                {
                    Console.WriteLine("操作的线上用户不存在:"+userId);
                    continue;
                }

                var mallCard = await mallCardRepo.GetAsync(x => x.MallID == mallId && x.UID == user.ID && x.IsBindUser && x.Status ==Mc.Mall.Enum.Status.Normal, readPreference: ReadPreference.PrimaryPreferred);
                if (mallCard == null)
                {
                    Console.WriteLine("操作的线上会员卡不存在:" + userId);
                    continue;
                }

                //通知线下
                var userContext = await ThirdPartContext.GetUserHelper(mallCard.MallID);
                var crmType = await userContext.CRMType(mallCard.MallID);
                mallCard.Status = Status.Freezed;
                mallCard.UpdateTime = curentTime;
                mallCard.UpdatorID = 0;
                mallCard.Updator = "系统";
                var response = await userContext.UpdateMallCard(mallCard.ID, mallCard, "", remark, null, null, status: Status.Freezed, false);
                if (response.DStatus != 1)
                {
                    Console.WriteLine("冻结线下会员卡失败（" + userId+"):"+response.Message);
                    continue;
                }

                //变更用户状态为冻结
                await userRepo.FindOneAndUpdateAsync(x => x.ID == user.ID, u => u.Set(x => x.Status, Status.Freezed).Set(t => t.LogicID, user.ID)
                .Set(x => x.UpdateTime, curentTime).Set(x => x.UpdatorID, 0).Set(x => x.Updator, "系统"));
                ChangeUserStatusHistory changeUserStatusObj = new ChangeUserStatusHistory
                {
                    CreateTime = curentTime,
                    Remark = remark,
                    MallID = user.MallID,
                    Updator = "系统",
                    UpdatorID = 0,
                    UpdateStatus = Status.Freezed,
                    TableKeyID = user.ID,
                    UserUpdateStatusType = UserUpdateStatusType.User
                };
                await changeUserStatusHistoryRepo.InsertAsync(changeUserStatusObj);

                //变更会员状态为冻结
                await mallCardRepo.FindOneAndUpdateAsync(x => x.ID == mallCard.ID, u => u.Set(x => x.Status, Status.Freezed).Set(t => t.LogicID, mallCard.ID)
                .Set(x => x.UpdateTime, curentTime).Set(x => x.UpdatorID, 0).Set(x => x.Updator, "系统"));
                await changeUserStatusHistoryRepo.InsertAsync(new ChangeUserStatusHistory
                {
                    Remark = remark,
                    TableKeyID = mallCard.ID,
                    MallID = mallCard.MallID,
                    CreateTime = curentTime,
                    UpdateStatus = Status.Freezed,
                    Updator = "系统",
                    UpdatorID = 0,
                    UserUpdateStatusType = UserUpdateStatusType.MallCard,
                    Desc = ""
                });

            }
        }


        public static async Task DisableHLMemberUser()
        {
            var cardNosInConfig = ConfigurationManager.AppSettings["Hl_DisableMember_CardNos"] != null ? ConfigurationManager.AppSettings["Hl_DisableMember_CardNos"].ToString() : "";

            // List<string> cardNos = new List<string>() { "0503943518", "0503943444", "0503943436", "0503943317", "0503943176", "0503943099", "0503943047", "0503943011", "0503942993", "0503942979", "0503942954", "0503942947", "0503942820", "0503942815", "0503942772", "0503942712", "0503942669", "0503942639", "0503942612", "0503942609", "0503942588", "0503942509", "0503942491", "0503942435", "0503942308", "0503942237", "0503942112", "0503942043", "0503941990", "0503941829", "0503941382", "0503941130", "0503941039", "0503941021", "0503940900", "0503940813", "0503940803", "0503940788", "0503940469", "0503940460", "0503940167", "0503939916", "0503939904", "0503939849", "0503939844", "0503939778", "0503939715", "0503939494", "0503939349", "0503939297", "0503938982", "0503938622", "0503938033", "0503938028", "0503938022", "0503938021", "0503937974", "0503937789", "0503937758", "0503937743", "0503937737", "0503937635", "0503937589", "0503937543", "0503937533", "0503937493", "0503937425", "0503937351", "0503937308", "0503937270", "0503937264", "0503937261", "0503937240", "0503937176", "0503937136", "0503937116", "0503937008", "0503936839", "0503936795", "0503936772", "0503936748", "0503936733", "0503936732", "0503936707", "0503936706", "0503936701", "0503936689", "0503936669", "0503936655", "0503936648", "0503936615", "0503936517", "0503936490", "0503936470", "0503936386", "0503936365", "0503936336", "0503936296", "0503936169", "0503936134", "0503936127", "0503936049", "0503936034", "0503935961", "0503935935", "0503935903", "0503935896", "0503935890", "0503935888", "0503935788", "0503935571", "0503935555", "0503935515", "0503935477", "0503935339", "0503935216", "0503935166", "0503935129", "0503934853", "0503934838", "0503934828", "0503934816", "0503934811", "0503934802", "0503934559", "0503934326", "0503934307", "0503934116", "0503934023", "0503934003", "0503933987", "0503933986", "0503933964", "0503933903", "0503933889", "0503933875", "0503933732", "0503933714", "0503933710", "0503933572", "0503933519", "0503933504", "0503933451", "0503933317", "0503933309", "0503933095", "0503932946", "0503932809", "0503932786", "0503932773", "0503932757", "0503932634", "0503932620", "0503932599", "0503932497", "0503932417", "0503932384", "0503932318", "0503932038", "0503932030", "0503931943", "0503931553", "0503931466", "0503931348", "0503931252", "0503931233", "0503931225", "0503931215", "0503931207", "0503931177", "0503930892", "0503930795", "0503930786", "0503930781", "0503930777", "0503930774", "0503930752", "0503930750", "0503930746", "0503930670", "0503930667", "0503930530", "0503930450", "0503930439", "0503930429", "0503930428", "0503930400", "0503930392", "0503930295", "0503930251", "0503930139", "0503930006", "0503929895", "0503929784", "0503929713", "0503929678", "0503929672", "0503929188", "0503929169", "0503928802", "0503928794", "0503928747", "0503928654", "0503928529", "0503928524", "0503928460", "0503928423", "0503928415", "0503928118", "0503928114", "0503928106", "0503928096", "0503928070", "0503928030", "0503927989", "0503927969", "0503927966", "0503927909", "0503927891", "0503927828", "0503927542", "0503927535", "0503927530", "0503927282", "0503927281", "0503927278", "0503927272", "0503925698", "0503964100", "0503964097", "0503963958", "0503963954", "0503963951", "0503963944", "0503963941", "0503963789", "0503963708", "0503963690", "0503963683", "0503963642", "0503963568", "0503963536", "0503963530", "0503963432", "0503963425", "0503963297", "0503963269", "0503963261", "0503963178", "0503963069", "0503962599", "0503962337", "0503962261", "0503962224", "0503962155", "0503962141", "0503962136", "0503962133", "0503962128", "0503962120", "0503962091", "0503962086", "0503962081", "0503961694", "0503961586", "0503961523", "0503961495", "0503961424", "0503961404", "0503961399", "0503961345", "0503961323", "0503961320", "0503961275", "0503960779", "0503960696", "0503960692", "0503960675", "0503960653", "0503960645", "0503960643", "0503960639", "0503960633", "0503960585", "0503960402", "0503960306", "0503960296", "0503960278", "0503960236", "0503960089", "0503960052", "0503960041", "0503960018", "0503959914", "0503959896", "0503959806", "0503959666", "0503959645", "0503959567", "0503959509", "0503959503", "0503959362", "0503959294", "0503959251", "0503959196", "0503959129", "0503959048", "0503958956", "0503958936", "0503958827", "0503958666", "0503958642", "0503958613", "0503958591", "0503958365", "0503958350", "0503957950", "0503957889", "0503957870", "0503957602", "0503957562", "0503957155", "0503957153", "0503957059", "0503957050", "0503957031", "0503957022", "0503957020", "0503957008", "0503956926", "0503956925", "0503956868", "0503956838", "0503956803", "0503956792", "0503956785", "0503956689", "0503956449", "0503956325", "0503956282", "0503956165", "0503955931", "0503955881", "0503955875", "0503955861", "0503955792", "0503955481", "0503955411", "0503955339", "0503955297", "0503955248", "0503955210", "0503955184", "0503955141", "0503955133", "0503955124", "0503955077", "0503954963", "0503954910", "0503954903", "0503954718", "0503954481", "0503954469", "0503954369", "0503954262", "0503953904", "0503953889", "0503952670", "0503952260", "0503952201", "0503951892", "0503951887", "0503951835", "0503951798", "0503951637", "0503951633", "0503951630", "0503951616", "0503951612", "0503951574", "0503951560", "0503951490", "0503951381", "0503951356", "0503951326", "0503951313", "0503951118", "0503951106", "0503950869", "0503950692", "0503950614", "0503950590", "0503950563", "0503950498", "0503950059", "0503950041", "0503949959", "0503949635", "0503949523", "0503949450", "0503949438", "0503949419", "0503949392", "0503949384", "0503949344", "0503949292", "0503949269", "0503949247", "0503949208", "0503949094", "0503949073", "0503949047", "0503948874", "0503948869", "0503948832", "0503948829", "0503948592", "0503948577", "0503948524", "0503948421", "0503948417", "0503948404", "0503948367", "0503948238", "0503948194", "0503948123", "0503947772", "0503947765", "0503947758", "0503947358", "0503947093", "0503946934", "0503946905", "0503946903", "0503946889", "0503946886", "0503946873", "0503946846", "0503946811", "0503946807", "0503946802", "0503946797", "0503946763", "0503946729", "0503946607", "0503946595", "0503946372", "0503946226", "0503946199", "0503946051", "0503945874", "0503945873", "0503945650", "0503945280", "0503945277", "0503945274", "0503945169", "0503945037", "0503944945", "0503944938", "0503944937", "0503944907", "0503944884", "0503944869", "0503944684", "0503944671", "0503944653", "0503944645", "0503944548", "0503944531", "0503944482", "0503944471", "0503944464", "0503944455", "0503944429", "0503944427", "0503944323", "0503944319", "0503944261", "0503944251", "0503944188", "0503944171", "0503944168", "0503944152", "0503944113", "0503944060", "0503944024", "0503943987", "0503943979", "0503943968", "0503943947", "0503943940", "0503943932", "0503943925", "0503943914", "0503943896", "0503943800", "0503943784", "0503943781", "0503943777", "0503943773", "0503943771", "0503932618", "0503926203", "0503882716", "0503882606", "0503882557", "0503882535", "0503882438", "0503882189", "0503882138", "0503882104", "0503882044", "0503882014", "0503881897", "0503881882", "0503881834", "0503881812", "0503881795", "0503881723", "0503881582", "0503881453", "0503881427", "0503881416", "0503881403", "0503881289", "0503881185", "0503881012", "0503880971", "0503880897", "0503880842", "0503880806", "0503880765" };
            List<string> cardNos = new List<string>();
            try
            {
                cardNos = cardNosInConfig.Split(",").ToList();

            }
            catch (Exception ex) {
                Console.WriteLine("获取会员卡号配置失败，"+ex.ToString());
                return;
            }
            if (cardNos.Count <= 0)
            {
                Console.WriteLine("无待冻结会员卡号" );
                return;
            }
            
            long mallId = 10208;//上海港汇恒隆
            List<long> targetMallIds = new List<long>() { 10208, 10204, 10126, 11092, 10087, 10131, 10206, 10202, 11407, 10210 };//恒隆下集团项目

            string remark = "P图账号";

            foreach (string cardNo in cardNos)
            {
                Console.WriteLine("开始冻结用户及会员卡，cardNo:" + cardNo);
                DateTime curentTime = DateTime.Now;

                var mallCardBase = await mallCardRepo.GetByCardNoOrMobile(mallId, cardNo, null);
                if (mallCardBase == null)
                {
                    Console.WriteLine("操作的会员卡不存在:" + cardNo);
                    continue;
                }

                var user = await userRepo.GetAsync(x => x.ID == mallCardBase.UID);
                if (user == null)
                {
                    Console.WriteLine("操作的线上用户不存在:" + mallCardBase.UID);
                    continue;
                }
                if (targetMallIds.Contains(user.MallID) == false)
                {
                    Console.WriteLine("操作的线上用户不在允许的商场范围内:" + mallCardBase.UID);
                    continue;
                }

                //同步冻结关联商场下的会员
                var mallCardList = await mallCardRepo.GetListAsync(x => targetMallIds.Contains(x.MallID) && x.UID == user.ID && x.IsBindUser && x.Status == Mc.Mall.Enum.Status.Normal, readPreference: ReadPreference.PrimaryPreferred);
                if (mallCardList == null || mallCardList.Count == 0)
                {
                    Console.WriteLine("操作的线上会员卡不存在:" + user.ID);
                    continue;
                }

                //通知线下
                var userContext = await ThirdPartContext.GetUserHelper(mallCardBase.MallID);
                var crmType = await userContext.CRMType(mallCardBase.MallID);
                mallCardBase.Status = Status.Freezed;
                mallCardBase.UpdateTime = curentTime;
                mallCardBase.UpdatorID = 0;
                mallCardBase.Updator = "系统";
                var response = await userContext.UpdateMallCard(mallCardBase.ID, mallCardBase, "", remark, null, null, status: Status.Freezed, false);
                if (response.DStatus != 1)
                {
                    Console.WriteLine("冻结线下会员卡失败（" + mallCardBase.UID + "):" + response.Message);
                    continue;
                }

                //变更用户状态为冻结
                await userRepo.FindOneAndUpdateAsync(x => x.ID == user.ID, u => u.Set(x => x.Status, Status.Freezed).Set(t => t.LogicID, user.ID)
                .Set(x => x.UpdateTime, curentTime).Set(x => x.UpdatorID, 0).Set(x => x.Updator, "系统"));
                ChangeUserStatusHistory changeUserStatusObj = new ChangeUserStatusHistory
                {
                    CreateTime = curentTime,
                    Remark = remark,
                    MallID = user.MallID,
                    Updator = "系统",
                    UpdatorID = 0,
                    UpdateStatus = Status.Freezed,
                    TableKeyID = user.ID,
                    UserUpdateStatusType = UserUpdateStatusType.User
                };
                await changeUserStatusHistoryRepo.InsertAsync(changeUserStatusObj);

                Console.WriteLine("发现会员数量:" + mallCardList.Count);
                foreach (MallCard mallCardItem in mallCardList)
                {
                    //变更会员状态为冻结
                    await mallCardRepo.FindOneAndUpdateAsync(x => x.ID == mallCardItem.ID, u => u.Set(x => x.Status, Status.Freezed).Set(t => t.LogicID, mallCardItem.ID)
                    .Set(x => x.UpdateTime, curentTime).Set(x => x.UpdatorID, 0).Set(x => x.Updator, "系统"));
                    await changeUserStatusHistoryRepo.InsertAsync(new ChangeUserStatusHistory
                    {
                        Remark = remark,
                        TableKeyID = mallCardItem.ID,
                        MallID = mallCardItem.MallID,
                        CreateTime = curentTime,
                        UpdateStatus = Status.Freezed,
                        Updator = "系统",
                        UpdatorID = 0,
                        UserUpdateStatusType = UserUpdateStatusType.MallCard,
                        Desc = ""
                    });
                }
            }
        }



        /// <summary>
        /// -单项目小程序升级集团小程序（支付宝）
        /// </summary>
        /// <returns></returns>
        public static async Task AlipySNSUpgradeToGroup()
        {
            List<long> IDList = new List<long>();

            //IDList.Add(10328);

            IDList.Add(11026);

            foreach (var mallId in IDList)
            {
                Console.WriteLine("当前处理mallID=" + mallId);

                //物理删除memberConfigSNS
                await memberCardConfigSNSRepo.DeleteManyAsync(t => t.MallID == mallId && t.SNSType == Mall.Enum.SNSType.AliPay);

                //遍历删除每一条mallCardSNS
                var mallCardSNSList = await mallCardSNSRepo.GetListAsync(t => t.MallID == mallId && t.SNSType == Mall.Enum.SNSType.AliPay);
                Console.WriteLine("发现mallCardSns数量=" + mallCardSNSList.Count);
                foreach (var mallCardSns in mallCardSNSList)
                {
                    var openCardRes = await AliPayCardBusiness.AliPayCardUpdate(new AliPayCardNotifyRequest()
                    {
                        MallID = mallCardSns.MallID,
                        UserID = mallCardSns.UserID,
                        Act = 3
                    });

                    //成功或者失败后都删除该条mallCardSNS数据
                    //await mallCardSNSRepo.DeleteOneAsync(t => t.MallID == mallId && t.SNSType == Mall.Enum.SNSType.AliPay && t.ID == mallCardSns.ID);

                    await mallCardSNSRepo.UpdateOneAsync(t => t.MallID == mallId && t.SNSType == Mall.Enum.SNSType.AliPay && t.ID == mallCardSns.ID,
                        MallCardSNSRepo.Update.Set("Status", Mc.Mall.Enum.Status.Deleted).Set("UpdateTime", DateTime.Now));

                    if (openCardRes == null || openCardRes.Code != 1)
                    {
                        Console.WriteLine("删除mallCardSNS(id=" + mallCardSns.ID + ")失败，openCardRes：" + openCardRes == null ? "未知错误" : openCardRes.Message);
                        continue;
                    }
                }
            }
        }


        public static async Task DisableZsskXZMemberUser()
        {
            var cardNosInConfig = ConfigurationManager.AppSettings["ZSSK_DisableMember_XZ_CardNos"] != null ? ConfigurationManager.AppSettings["ZSSK_DisableMember_XZ_CardNos"].ToString() : "";

            List<string> cardNos = new List<string>();
            try
            {
                cardNos = cardNosInConfig.Split(",").ToList();

            }
            catch (Exception ex)
            {
                Console.WriteLine("获取会员卡号配置失败，" + ex.ToString());
                return;
            }
            if (cardNos.Count <= 0)
            {
                Console.WriteLine("无待冻结会员卡号");
                return;
            }

            long mallId = 11992;//招商徐州花园城
            List<long> targetMallIds = new List<long>() { 11031, 11027, 10431, 10724, 11217, 11996, 11994, 11992, 11113, 11187, 11405, 11701, 11033, 11240, 12065, 11990, 12072, 12073, 12074, 12075, 12080, 12147, 12140, 12141, 12225, 12226, 12270, 12350, 12373, 12415, 12414, 12447, 12515, 12616, 12655, 12654, 12653, 12649, 12792, 12795, 12797, 12909, 12908, 11026 };//集团项目：招商徐州花园城

            string remark = "防黑产异常用户冻结250305";

            foreach (string cardNo in cardNos)
            {
                Console.WriteLine("开始冻结用户及会员卡，cardNo:" + cardNo);
                DateTime curentTime = DateTime.Now;

                var mallCardBase = await mallCardRepo.GetByCardNoOrMobile(mallId, cardNo, null);
                if (mallCardBase == null)
                {
                    Console.WriteLine("操作的会员卡不存在:" + cardNo);
                    continue;
                }

                var user = await userRepo.GetAsync(x => x.ID == mallCardBase.UID);
                if (user == null)
                {
                    Console.WriteLine("操作的线上用户不存在:" + mallCardBase.UID);
                    continue;
                }
                if (targetMallIds.Contains(user.MallID) == false)
                {
                    Console.WriteLine("操作的线上用户不在允许的商场范围内:" + mallCardBase.UID);
                    continue;
                }

                //同步冻结关联商场下的会员
                var mallCardList = await mallCardRepo.GetListAsync(x => targetMallIds.Contains(x.MallID) && x.UID == user.ID && x.IsBindUser && x.Status == Mc.Mall.Enum.Status.Normal, readPreference: ReadPreference.PrimaryPreferred);
                if (mallCardList == null || mallCardList.Count == 0)
                {
                    Console.WriteLine("操作的线上会员卡不存在:" + user.ID);
                    continue;
                }

                //通知线下
                var userContext = await ThirdPartContext.GetUserHelper(mallCardBase.MallID);
                var crmType = await userContext.CRMType(mallCardBase.MallID);
                mallCardBase.Status = Status.Freezed;
                mallCardBase.UpdateTime = curentTime;
                mallCardBase.UpdatorID = 0;
                mallCardBase.Updator = "系统";
                var response = await userContext.UpdateMallCard(mallCardBase.ID, mallCardBase, "", remark, null, null, status: Status.Freezed, false);
                if (response.DStatus != 1)
                {
                    Console.WriteLine("冻结线下会员卡失败（" + mallCardBase.UID + "):" + response.Message);
                    continue;
                }

                //变更用户状态为冻结
                await userRepo.FindOneAndUpdateAsync(x => x.ID == user.ID, u => u.Set(x => x.Status, Status.Freezed).Set(t => t.LogicID, user.ID)
                .Set(x => x.UpdateTime, curentTime).Set(x => x.UpdatorID, 0).Set(x => x.Updator, "系统"));
                ChangeUserStatusHistory changeUserStatusObj = new ChangeUserStatusHistory
                {
                    CreateTime = curentTime,
                    Remark = remark,
                    MallID = user.MallID,
                    Updator = "系统",
                    UpdatorID = 0,
                    UpdateStatus = Status.Freezed,
                    TableKeyID = user.ID,
                    UserUpdateStatusType = UserUpdateStatusType.User
                };
                await changeUserStatusHistoryRepo.InsertAsync(changeUserStatusObj);

                Console.WriteLine("发现会员数量:" + mallCardList.Count);
                foreach (MallCard mallCardItem in mallCardList)
                {
                    //变更会员状态为冻结
                    await mallCardRepo.FindOneAndUpdateAsync(x => x.ID == mallCardItem.ID, u => u.Set(x => x.Status, Status.Freezed).Set(t => t.LogicID, mallCardItem.ID)
                    .Set(x => x.UpdateTime, curentTime).Set(x => x.UpdatorID, 0).Set(x => x.Updator, "系统"));
                    await changeUserStatusHistoryRepo.InsertAsync(new ChangeUserStatusHistory
                    {
                        Remark = remark,
                        TableKeyID = mallCardItem.ID,
                        MallID = mallCardItem.MallID,
                        CreateTime = curentTime,
                        UpdateStatus = Status.Freezed,
                        Updator = "系统",
                        UpdatorID = 0,
                        UserUpdateStatusType = UserUpdateStatusType.MallCard,
                        Desc = ""
                    });
                }
            }
        }


        public static async Task DisableZsskSHMemberUser()
        {
            var cardNosInConfig = ConfigurationManager.AppSettings["ZSSK_DisableMember_SH_CardNos"] != null ? ConfigurationManager.AppSettings["ZSSK_DisableMember_SH_CardNos"].ToString() : "";

            List<string> cardNos = new List<string>();
            try
            {
                cardNos = cardNosInConfig.Split(",").ToList();

            }
            catch (Exception ex)
            {
                Console.WriteLine("获取会员卡号配置失败，" + ex.ToString());
                return;
            }
            if (cardNos.Count <= 0)
            {
                Console.WriteLine("无待冻结会员卡号");
                return;
            }

            long mallId = 11027;//招商徐州花园城
            List<long> targetMallIds = new List<long>() { 11031, 11027, 10431, 10724, 11217, 11996, 11994, 11992, 11113, 11187, 11405, 11701, 11033, 11240, 12065, 11990, 12072, 12073, 12074, 12075, 12080, 12147, 12140, 12141, 12225, 12226, 12270, 12350, 12373, 12415, 12414, 12447, 12515, 12616, 12655, 12654, 12653, 12649, 12792, 12795, 12797, 12909, 12908, 11026 };//集团项目：招商徐州花园城

            string remark = "防黑产异常用户冻结250305";

            foreach (string cardNo in cardNos)
            {
                Console.WriteLine("开始冻结用户及会员卡，cardNo:" + cardNo);
                DateTime curentTime = DateTime.Now;

                var mallCardBase = await mallCardRepo.GetByCardNoOrMobile(mallId, cardNo, null);
                if (mallCardBase == null)
                {
                    Console.WriteLine("操作的会员卡不存在:" + cardNo);
                    continue;
                }

                var user = await userRepo.GetAsync(x => x.ID == mallCardBase.UID);
                if (user == null)
                {
                    Console.WriteLine("操作的线上用户不存在:" + mallCardBase.UID);
                    continue;
                }
                if (targetMallIds.Contains(user.MallID) == false)
                {
                    Console.WriteLine("操作的线上用户不在允许的商场范围内:" + mallCardBase.UID);
                    continue;
                }

                //同步冻结关联商场下的会员
                var mallCardList = await mallCardRepo.GetListAsync(x => targetMallIds.Contains(x.MallID) && x.UID == user.ID && x.IsBindUser && x.Status == Mc.Mall.Enum.Status.Normal, readPreference: ReadPreference.PrimaryPreferred);
                if (mallCardList == null || mallCardList.Count == 0)
                {
                    Console.WriteLine("操作的线上会员卡不存在:" + user.ID);
                    continue;
                }

                //通知线下
                var userContext = await ThirdPartContext.GetUserHelper(mallCardBase.MallID);
                var crmType = await userContext.CRMType(mallCardBase.MallID);
                mallCardBase.Status = Status.Freezed;
                mallCardBase.UpdateTime = curentTime;
                mallCardBase.UpdatorID = 0;
                mallCardBase.Updator = "系统";
                var response = await userContext.UpdateMallCard(mallCardBase.ID, mallCardBase, "", remark, null, null, status: Status.Freezed, false);
                if (response.DStatus != 1)
                {
                    Console.WriteLine("冻结线下会员卡失败（" + mallCardBase.UID + "):" + response.Message);
                    continue;
                }

                //变更用户状态为冻结
                await userRepo.FindOneAndUpdateAsync(x => x.ID == user.ID, u => u.Set(x => x.Status, Status.Freezed).Set(t => t.LogicID, user.ID)
                .Set(x => x.UpdateTime, curentTime).Set(x => x.UpdatorID, 0).Set(x => x.Updator, "系统"));
                ChangeUserStatusHistory changeUserStatusObj = new ChangeUserStatusHistory
                {
                    CreateTime = curentTime,
                    Remark = remark,
                    MallID = user.MallID,
                    Updator = "系统",
                    UpdatorID = 0,
                    UpdateStatus = Status.Freezed,
                    TableKeyID = user.ID,
                    UserUpdateStatusType = UserUpdateStatusType.User
                };
                await changeUserStatusHistoryRepo.InsertAsync(changeUserStatusObj);

                Console.WriteLine("发现会员数量:" + mallCardList.Count);
                foreach (MallCard mallCardItem in mallCardList)
                {
                    //变更会员状态为冻结
                    await mallCardRepo.FindOneAndUpdateAsync(x => x.ID == mallCardItem.ID, u => u.Set(x => x.Status, Status.Freezed).Set(t => t.LogicID, mallCardItem.ID)
                    .Set(x => x.UpdateTime, curentTime).Set(x => x.UpdatorID, 0).Set(x => x.Updator, "系统"));
                    await changeUserStatusHistoryRepo.InsertAsync(new ChangeUserStatusHistory
                    {
                        Remark = remark,
                        TableKeyID = mallCardItem.ID,
                        MallID = mallCardItem.MallID,
                        CreateTime = curentTime,
                        UpdateStatus = Status.Freezed,
                        Updator = "系统",
                        UpdatorID = 0,
                        UserUpdateStatusType = UserUpdateStatusType.MallCard,
                        Desc = ""
                    });
                }
            }
        }


        public static async Task ChangeEnabledStatus_Member()
        {
            var mobilesInConfig = ConfigurationManager.AppSettings["IFC_Enable_Mobiles"] != null ? ConfigurationManager.AppSettings["IFC_Enable_Mobiles"].ToString() : "";

            List<string> mobiles = new List<string>();
            try
            {
                mobiles = mobilesInConfig.Split(",").ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine("获取手机号配置失败，" + ex.ToString());
                return;
            }
            if (mobiles.Count <= 0)
            {
                Console.WriteLine("无待解冻手机号");
                return;
            }

            List<long> targetMallIds = new List<long>() { 10237, 10238, 11277, 11775, 12677 };//集团项目：IFC

            string remark = "IFC批量解冻";

            foreach (string mobile in mobiles)
            {
                System.Threading.Thread.Sleep(500);//延迟500ms控制速率

                DateTime curentTime = DateTime.Now;
                Console.WriteLine("开始解冻会员，mobile:" + mobile);
                //同步冻结关联商场下的会员
                var mallCardListPreCheck = await mallCardRepo.GetListAsync(x => targetMallIds.Contains(x.MallID) && x.Mobile == mobile && x.IsBindUser && x.Status == Mc.Mall.Enum.Status.Freezed);
                if (mallCardListPreCheck == null || mallCardListPreCheck.Count == 0)
                {
                    Console.WriteLine("操作的线上会员卡不存在");
                    continue;
                }

                var mallCard = mallCardListPreCheck[0];

                var mall = await mallRepo.GetAsync(g => g.ID == mallCard.MallID && g.Status == Status.Normal);
                if (mall == null)
                {
                    Console.WriteLine("商场不存在");
                    continue;
                }

                var objyz = await mallCardRepo.GetAsync(x => x.MallID == mallCard.MallID && x.Mobile == mallCard.Mobile && x.IsBindUser == true && x.Status == Status.Normal);
                if (objyz != null)
                {
                    Console.WriteLine("已存在相同手机号码的会员");
                    continue;
                }

                //通知线下
                var userContext = await ThirdPartContext.GetUserHelper(mallCard.MallID);
                var crmType = await userContext.CRMType(mallCard.MallID);
                mallCard.Status = Status.Normal;
                mallCard.UpdateTime = curentTime;
                mallCard.UpdatorID = 0;
                mallCard.Updator = remark;
                var response = await userContext.UpdateMallCard(mallCard.ID, mallCard, "", remark, null, null, status: Status.Normal, false);
                if (response.DStatus != 1)
                {
                    Console.WriteLine("通知线下失败，错误："+ response.Message);
                    continue;
                }

                //CRMSaas3.0有修改会员状态发布订阅
                if (crmType != 6)
                {
                    List<MallCard> mallCardList = new List<MallCard>();
                    //会员池
                    var userBusinessPool = await userBusinessPoolRepo.GetAsync(t => t.GroupID == mall.GroupID && t.IDList.Contains(mall.ID) && (t.BusinessType == Enum.BusinessType.MemberPool || t.BusinessType == Enum.BusinessType.MemberBonusPool) && t.Status == Status.Normal);
                    if (userBusinessPool == null || userBusinessPool.IDList == null || userBusinessPool.IDList.Count == 0)
                    {
                        mallCardList.Add(mallCard);
                    }
                    else
                    {
                        //查询这个子集团下UID+CardNo+RefID+IsBindUser与当前会员卡相同的冻结状态下的会员卡集合
                        mallCardList = await mallCardRepo.GetListAsync(t => userBusinessPool.IDList.Contains(t.MallID) && t.UID == mallCard.UID && t.CardNo == mallCard.CardNo && t.RefID == mallCard.RefID && t.IsBindUser == true && t.Status == Status.Freezed, includeFieldExp: t => new { t.ID, t.MallID, t.UID, t.Mobile, t.RefID, t.CardNo });
                    }
                    foreach (MallCard mallCardItem in mallCardList)
                    {
                        await mallCardRepo.FindOneAndUpdateAsync(x => x.ID == mallCardItem.ID, u => u.Set(x => x.Status, Status.Normal).Set(t => t.LogicID, null).Set(x => x.UpdateTime, curentTime).Set(x => x.UpdatorID, 0).Set(x => x.Updator, remark));

                        await changeUserStatusHistoryRepo.InsertAsync(new ChangeUserStatusHistory
                        {
                            Remark = remark,
                            TableKeyID = mallCardItem.ID,
                            //MallCardID = mallCardItem.ID,
                            MallID = mallCardItem.MallID,
                            CreateTime = curentTime,
                            UpdateStatus = Status.Normal,
                            Updator = remark,
                            UpdatorID = 0,
                            UserUpdateStatusType = UserUpdateStatusType.MallCard,
                            //UserID = mallCardItem.UID,
                            Desc = remark
                        });

                        #region 会员冻结解冻发布订阅
                        try
                        {
                            Mc.ClientUser.MQ.Model.MQMallCardChangeStatus mqMallCardCS = new MQ.Model.MQMallCardChangeStatus()
                            {
                                MallID = mallCardItem.MallID,
                                UserID = mallCardItem.UID,
                                Mobile = mallCardItem.Mobile,
                                CardNo = mallCardItem.CardNo,
                                RefID = mallCardItem.RefID,
                                UpdateStatus = Status.Normal,
                                UpdatorID = 0,
                                Updator = "刷数据工具",
                                CreateTime = curentTime,
                                Remark = remark
                            };
                            MQClientTopic.Instance.mqClientTopic.Publish<string>(Newtonsoft.Json.JsonConvert.SerializeObject(mqMallCardCS), "usertopic.mallcardchangestatus." + mqMallCardCS.MallID, "usertopic");
                        }
                        catch
                        { 
                        }

                        #endregion
                    }
                }

                #region 推送口碑
                Service.ContractModel.MallCardNotifyRequest request = new Service.ContractModel.MallCardNotifyRequest
                {
                    MallID = mallCard.MallID,
                    UserID = mallCard.UID,
                    Act = 2
                };
                try
                {
                    await MemberCardConfigSerivce.MallCardNotify(request);
                }
                catch { }

                #endregion

            }

        }

        public static async Task<string> RefreshWXOpenidAndMimiUserID(long startId)
        {
            int totalCount = 0;
            int updateCount = 0;
            int unmatchedCount = 0;
            long currentId = startId;
            int batchSize = 100;

            var logDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "logs");
            if (!Directory.Exists(logDir))
                Directory.CreateDirectory(logDir);
            var logFile = Path.Combine(logDir, $"RefreshWXOpenidAndMimiUserID_unmatched_{DateTime.Now:yyyyMMddHHmmss}.csv");
            await File.WriteAllTextAsync(logFile, "ID,MallID,OpenID,Status,UpdateTime\r\n");

            while (true)
            {
                var list = await wXOpenidAndMimiRepo.GetListAsync(
                    t => t.ID >= currentId,
                    includeFieldExp: t => new { t.ID, t.OpenID, t.MallID, t.UserID, t.Status, t.UpdateTime },
                    sortExp: t => t.ID,
                    sortType: SortType.Ascending,
                    limit: batchSize,
                    readPreference: ReadPreference.SecondaryPreferred);

                if (list == null || list.Count == 0)
                    break;

                totalCount += list.Count;

                var updateDict = new Dictionary<long, long>();
                var unmatchedLines = new List<string>();

                foreach (var item in list)
                {
                    if (item.UserID > 0)
                        continue;

                    if (string.IsNullOrEmpty(item.OpenID) || item.OpenID == "null")
                        continue;

                    long matchedUserID = 0;

                    if (item.Status == Mall.Enum.Status.Normal)
                    {
                        var usersnsinfo = await userSNSInfoRepo.GetAsync(
                            t => t.OauthID == item.OpenID && t.MallID == item.MallID && t.Status == Mall.Enum.Status.Normal && t.SNSEnum == Mall.Enum.SNSType.WeiXin,
                            includeFieldExp: t => new { t.ID, t.UserID },
                            readPreference: ReadPreference.SecondaryPreferred);
                        if (usersnsinfo != null && usersnsinfo.UserID > 0)
                        {
                            matchedUserID = usersnsinfo.UserID;
                        }
                    }
                    else
                    {
                        var usersnsinfoList = await userSNSInfoRepo.GetListAsync(
                            t => t.OauthID == item.OpenID && t.MallID == item.MallID && t.SNSEnum == Mall.Enum.SNSType.WeiXin && t.UpdateTime >= item.UpdateTime,
                            includeFieldExp: t => new { t.ID, t.UserID, t.UpdateTime },
                            sortExp: t => t.UpdateTime,
                            sortType: SortType.Ascending,
                            limit: 1,
                            readPreference: ReadPreference.SecondaryPreferred);
                        if (usersnsinfoList != null && usersnsinfoList.Count > 0 && usersnsinfoList[0].UserID > 0)
                        {
                            matchedUserID = usersnsinfoList[0].UserID;
                        }
                    }

                    if (matchedUserID > 0)
                    {
                        updateDict[item.ID] = matchedUserID;
                    }
                    else
                    {
                        unmatchedCount++;
                        unmatchedLines.Add($"{item.ID},{item.MallID},{item.OpenID},{(int)item.Status},{item.UpdateTime:yyyy-MM-dd HH:mm:ss.fff}");
                    }
                }

                if (unmatchedLines.Count > 0)
                {
                    await File.AppendAllLinesAsync(logFile, unmatchedLines);
                }

                if (updateDict.Count > 0)
                {
                    var groups = updateDict.GroupBy(x => x.Value);
                    foreach (var group in groups)
                    {
                        var idList = group.Select(x => x.Key).ToList();
                        await wXOpenidAndMimiRepo.UpdateManyAsync(
                            t => idList.Contains(t.ID),
                            WXOpenidAndMimiRepo.Update.Set(t => t.UserID, group.Key).Set(t => t.UpdateTime, DateTime.Now));
                        await Task.Delay(100);
                    }
                    updateCount += updateDict.Count;
                }

                currentId = list[list.Count - 1].ID + 1;

                await Task.Delay(100);
            }

            return $"扫描:{totalCount}, 更新:{updateCount}, 未匹配:{unmatchedCount}, 结束ID:{currentId}, 日志文件:{logFile}";
        }
    }
}