
using Mc.ClientUser.Business.BusinessCommon;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Entity.CRMSync;
using Mc.ClientUser.Enum;
using Mc.ClientUser.Repository;
using Mc.ClientUser.Service.ContractModel;
using Mc.ClientUser.ThirdPartAgent;
using Mc.ClientUser.Util;
using Mc.Mall.Code;
using Mc.Mall.Entity;
using Mc.Mall.Enum;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;
using Mc.MessageCenter.Protocol;
using Mc.MessageCenter.Client;
using Mc.ClientUser.ThirdPartAgentOnline;
using Mc.ClientUser.Business.BonusTacticCenter;
using Mc.ClientUser.Cache;
using Mc.MessageCenter.Protocol.Std;
using Mc.MessageCenter.Client.Std;

namespace Mc.ClientUser.Business
{
    /// <summary>
    /// 商场会员卡
    /// </summary>
    public class MallCardBusiness
    {
        private static object _lockobject;
        #region 仓储
        public static MallCardRepo mallCardRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardRepo>();
            }
        }
        public static OffLineMallCardRepo offLineMallCardRepo
        {
            get
            {
                return RepositoryContainer.Resolve<OffLineMallCardRepo>();
            }
        }
        public static UserRepo userRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserRepo>();
            }
        }

        //private static WeixinMpConfigRepo weixinMpConfigRepo
        //{
        //    get
        //    {
        //        return RepositoryContainer.Resolve<WeixinMpConfigRepo>();
        //    }
        //}

        private static UserSNSInfoRepo userSNSInfoRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserSNSInfoRepo>();
            }
        }

        private static MallCardSettingRepo mallCardSettingRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardSettingRepo>();
            }
        }

        private static MemberCardConfigRepo memberCardConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MemberCardConfigRepo>();
            }
        }

        private static ProjectConfigRepo projectConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ProjectConfigRepo>();
            }
        }

        private static AutoIncrementedRepo autoIncrementedRepo
        {
            get
            {
                return RepositoryContainer.Resolve<AutoIncrementedRepo>();
            }
        }

        private static AddMemberRepo addmemberRepo
        {
            get
            {
                return RepositoryContainer.Resolve<AddMemberRepo>();
            }
        }

        private static GradeRecordRepo gradeRecordRepo
        {
            get
            {
                return RepositoryContainer.Resolve<GradeRecordRepo>();
            }
        }

        private static MallCardUpDeQueueRepo mallCardUpDeQueueRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardUpDeQueueRepo>();
            }
        }
        private static WxUserInfoRepo wxUserInfoRepo
        {
            get
            {
                return RepositoryContainer.Resolve<WxUserInfoRepo>();
            }
        }
        private static UserInfoRepo userInfoRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserInfoRepo>();
            }
        }
        private static UserUniqueIndexRepo userUniqueIndexRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserUniqueIndexRepo>();
            }
        }

        private static PreUserBonusRepo preUserBonusRepo
        {
            get
            {
                return RepositoryContainer.Resolve<PreUserBonusRepo>();
            }
        }

        private static MallConfigRepo mallConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallConfigRepo>();
            }
        }

        #endregion
        /// <summary>
        /// 修改Mallcard信息及User 信息
        /// </summary>
        /// <param name="mallcard"></param>
        /// <returns></returns>
        //public static async Task<bool> UpdateMallCardAndUser(Mc.ClientUser.Entity.MallCard mallcard, string mobile = "", string pwd = "")
        //{

        //    var userContext = ThirdPartContext.GetUserHelper(mallcard.MallID);
        //    await userContext.UpdateMallCard(mallcard.ID, mallcard);
        //    //await mallCardRepo.UpdateOneAsync(t => t.ID == mallcard.ID, mallcard);

        //    var user = await userRepo.GetAsync(t => t.ID == mallcard.UID);
        //    //user.Address = mallcard.Address;
        //    //user.Birthday = mallcard.Birthday;
        //    //user.Gender = mallcard.Gender;
        //    //user.IDNum = mallcard.IDNum;
        //    //user.Name = mallcard.UserName;
        //    if (!string.IsNullOrEmpty(mobile))
        //    {
        //        user.Mobile = mobile;
        //    }
        //    if (!string.IsNullOrEmpty(pwd))
        //    {
        //        user.Pwd = Common.StrToMd5(pwd);
        //    }
        //    //user.Mobile = mallcard.Mobile;
        //    await userRepo.UpdateOneAsync(t => t.ID == user.ID, user);





        //    return true;

        //}

        /// <summary>
        /// 微信用户完善卡信息（验证手机逻辑）
        /// </summary>
        /// <param name="mallcard"></param>
        /// <returns></returns>
        public static async Task<bool> UpdateMallCardAndUserWX(Mc.ClientUser.Entity.MallCard mallcard)
        {
            await mallCardRepo.UpdateOneAsync(t => t.ID == mallcard.ID, mallcard);

            var user = await userRepo.GetAsync(t => t.ID == mallcard.UID);
            //user.Address = mallcard.Address;
            //user.Birthday = mallcard.Birthday;
            //user.Gender = mallcard.Gender;
            //user.IDNum = mallcard.IDNum;
            //user.Name = mallcard.UserName;
            user.Mobile = mallcard.Mobile;
            await userRepo.UpdateOneAsync(t => t.ID == user.ID, user);
            return true;
        }
        /// <summary>
        /// user and usersnsinfo检查for 微信（微信首次发布会导致出现两条数据,usersnsinfo上根据projecttype+authorID生成唯一索引避免，数据生成流程先写入usersnsinfo再写入user和mallcard）
        /// </summary>
        /// <param name="mallcard"></param>
        /// <returns></returns>
        public static async Task<ResponseModel<Mall.Entity.User>> UserAndUserSNSInfoCheckForWeixin(Mall.Entity.User user, string oauthID = "")
        {
            ResponseModel<Mall.Entity.User> res = new ResponseModel<Mall.Entity.User>();

            var userContext = ThirdPartContext.GetUserHelper(user.MallID);
            var projectConfig = await projectConfigRepo.GetAsync(t => t.IDList.Contains(user.MallID));
            if (projectConfig == null)
            {
                res.Code = CodeEnum.Fail.GetValue();
                res.Message = "商场基础配置未完成—projectConfig不存在";
                return res;
            }
            var mallcardsetting = await mallCardSettingRepo.GetAsync(t => t.MallID == user.MallID);
            if (mallcardsetting == null)
            {
                res.Code = CodeEnum.Fail.GetValue();
                res.Message = "商场基础配置未完成—mallcardsetting不存在";
                return res;
            }
            //获取默认卡等级
            var membercardcofig = await memberCardConfigRepo.GetAsync(t => t.MallID == user.MallID && t.IsDefault == true && t.Status == Status.Normal);
            if (membercardcofig == null)
            {
                res.Code = CodeEnum.Fail.GetValue();
                res.Message = "商场基础配置未完成—membercardcofig不存在";
                return res;
            }
            //WeixinMpConfig weixinmpconfig = null;
            //if (!string.IsNullOrEmpty(oauthID))
            //{
            //    weixinmpconfig = await weixinMpConfigRepo.GetAsync(t => t.MallID == user.MallID && t.Status == Status.Normal);
            //    if (weixinmpconfig == null)
            //    {
            //        res.Code = CodeEnum.Fail.GetValue();
            //        res.Message = "商场基础配置未完成—weixinmpconfig不存在";
            //        return res;
            //    }
            //}


            if (!string.IsNullOrEmpty(oauthID))
            {//生成SNSINfo信息

                Entity.UserSNSInfo usersns = await userSNSInfoRepo.GetAsync(t => t.MallID == user.MallID && t.OauthID == oauthID && t.Status == Status.Normal && t.SNSEnum == SNSType.WeiXin);

                if (usersns == null)
                {
                    var userid = await userRepo.CreateIncIDAsync();
                    usersns = new Entity.UserSNSInfo() { OauthID = oauthID, MallID = user.MallID, UserID = userid, UserID_Bac = userid, ProjectType = projectConfig.ID, SNSEnum = SNSType.WeiXin };
                    await userSNSInfoRepo.InsertAsync(usersns, MongoDB.Driver.WriteConcern.Acknowledged);
                    #region SNS用户绑定事件发布订阅
                    UserBusniess.SendUserSNSInfoMQ(usersns);
                    #endregion
                    //生成新用户

                    user.ID = userid;
                    user.ProjectType = projectConfig.ID;
                    user.Avatar = CommonBLL.DefaultAvatar;
                    //新增用户
                    await UserBusniess.AddUser(user);
                }
                else
                {
                    user.ID = usersns.UserID;
                }
            }
            res.Data = user;
            return res;
        }
        /// <summary>
        /// 微信登录创建mallcard 和user逻辑
        /// </summary>
        /// <param name="user"></param>
        /// <param name="oauthID"></param>
        /// <returns></returns>
        public static async Task<ResponseModel<Mall.Entity.User>> CreateMallCardAndUserForWXLogin(Mall.Entity.User user, string oauthID = "", bool isSubscribe = false)
        {
            ResponseModel<Mall.Entity.User> res = new ResponseModel<Mall.Entity.User>();

            var userContext = ThirdPartContext.GetUserHelper(user.MallID);
            var projectConfig = await projectConfigRepo.GetAsync(t => t.IDList.Contains(user.MallID));
            if (projectConfig == null)
            {
                res.Code = CodeEnum.Fail.GetValue();
                res.Message = "商场基础配置未完成—projectConfig不存在";
                return res;
            }
            var mallcardsetting = await mallCardSettingRepo.GetAsync(t => t.MallID == user.MallID,includeFieldExp:t=>new{t.IsWXCreatUser,t.IsWXOpenCard });
            if (mallcardsetting == null)
            {
                res.Code = CodeEnum.Fail.GetValue();
                res.Message = "商场基础配置未完成—mallcardsetting不存在";
                return res;
            }
            if (!mallcardsetting.IsWXCreatUser)
            {
                res.Code = CodeEnum.Fail.GetValue();
                res.Message = "当前配置不生成用户";
                return res;
            }
            //获取默认卡等级
            //var membercardcofig = await memberCardConfigRepo.GetAsync(t => t.MallID == user.MallID && t.IsDefault == true);
            //if (membercardcofig == null)
            //{
            //    res.Code = CodeEnum.Fail.GetValue();
            //    res.Message = "商场基础配置未完成—membercardcofig不存在";
            //    return res;
            //}
            //WeixinMpConfig weixinmpconfig = null;
            //if (!string.IsNullOrEmpty(oauthID))
            //{
            //    weixinmpconfig = await weixinMpConfigRepo.GetAsync(t => t.MallID == user.MallID && t.Status == Status.Normal);
            //    if (weixinmpconfig == null)
            //    {
            //        res.Code = CodeEnum.Fail.GetValue();
            //        res.Message = "商场基础配置未完成—weixinmpconfig不存在";
            //        return res;
            //    }
            //}
            var userid = await userRepo.CreateIncIDAsync();
            //string uniqueid = user.MallID.ToString() + "_" + oauthID;
            //try
            //{
            //    await userUniqueIndexRepo.InsertAsync(new UserUniqueIndex() { ID = uniqueid, IsLock = true, UserID = userid }, writeConcern: WriteConcern.Acknowledged);
            //}
            //catch (Exception ex)
            //{
            //    return res;
            //}

            //if (useruniqueindex.UserID == userid)
            //{
            if (!string.IsNullOrEmpty(oauthID))
            {
                //生成SNSINfo信息
                Entity.UserSNSInfo usersns = await userSNSInfoRepo.GetAsync(t => t.MallID == user.MallID && t.OauthID == oauthID && t.Status == Status.Normal && t.SNSEnum == SNSType.WeiXin, readPreference: ReadPreference.Primary);

                if (usersns != null)
                {
                    //补充历史数据缺失 userID_bac 的问题
                    usersns.UserID_Bac = usersns.UserID;
                    usersns.UserID = userid;
                    await userSNSInfoRepo.UpdateOneAsync(t => t.ID == usersns.ID && t.MallID == usersns.MallID, usersns, writeConcern: WriteConcern.Acknowledged);
                }
                else
                {
                    usersns = new Entity.UserSNSInfo() { OauthID = oauthID, MallID = user.MallID, UserID = userid, UserID_Bac = userid, ProjectType = projectConfig.ID, SNSEnum = SNSType.WeiXin };
                    await userSNSInfoRepo.InsertAsync(usersns, writeConcern: WriteConcern.Acknowledged);
                }

                #region SNS用户绑定事件发布订阅
                UserBusniess.SendUserSNSInfoMQ(usersns);
                #endregion
            }
            //生成新用户

            user.ID = userid;
            user.ProjectType = projectConfig.ID;
            user.Avatar = CommonBLL.DefaultAvatar;
            if (!string.IsNullOrEmpty(user.Pwd))
            {
                string p = Common.StrToMd5(user.Pwd);
                user.Pwd = p;
            }
            await UserBusniess.AddUser_WX(user, oauthID, (isSubscribe ? 1 : 0));

            if (mallcardsetting.IsWXOpenCard && isSubscribe)
            {
                //微信用户异步开卡

                AddMember addmember = new AddMember();
                addmember.ProjectType = projectConfig.ID;
                addmember.UID = userid;
                addmember.MallID = user.MallID;
                addmember.DataSource = user.DataSource.HasValue ? user.DataSource.Value : DataSource.Weixin;
                addmember.SyncState = SyncState.Processing;
                await addmemberRepo.InsertAsync(addmember);
            }
            res.Data = user;

            //await userUniqueIndexRepo.FindOneAndDeleteAsync(t => t.ID == uniqueid);
            //}
            return res;
        }

        public static async Task<ResponseModel<Mc.ClientUser.Entity.MallCard>> CreateOrUpdateMallCard(AddMember addmember, string mobile = "", string pwd = "")
        {
            ResponseModel<MallCard> res = new ResponseModel<MallCard>();
            MemberCardConfig membercardcofig = null;
            string cardCode = "";
            //获取默认卡等级
            if (addmember.CardTypeID.HasValue)
            {
                membercardcofig = await memberCardConfigRepo.GetAsync(t => t.MallID == addmember.MallID && t.ID == addmember.CardTypeID.Value && t.Status == Status.Normal);
            }
            if (membercardcofig == null)
            {
                membercardcofig = await memberCardConfigRepo.GetAsync(t => t.MallID == addmember.MallID && t.IsDefault == true && t.Status == Status.Normal);
            }
            if (membercardcofig == null)
            {
                res.Code = CodeEnum.Fail.GetValue();
                res.Message = "商场基础配置未完成—membercardcofig不存在";
                
                //业务日志：会员卡配置不存在
                try
                {
                    Loger.GetInstance.LogBiz(addmember.MallID, addmember.UID, "注册开卡", "商场基础配置未完成—membercardcofig不存在", addmember.Mobile);
                }catch { }

                return res;
            }
            cardCode = membercardcofig.Code;
            var userContext = await ThirdPartContext.GetUserHelper(addmember.MallID);
            var mallcardedite = await mallCardRepo.GetAsync(t => t.MallID == addmember.MallID && t.UID == addmember.UID && t.Status == Status.Normal && t.IsBindUser == true);
            if (mallcardedite != null)
            {
                //mallcardedite.UserName = mallcard.UserName;
                //mallcardedite.Mobile = mallcard.Mobile;
                //mallcardedite.Birthday = mallcard.Birthday;
                //mallcardedite.Address = mallcard.Address;
                //mallcardedite.Business = mallcard.Business;
                //mallcardedite.Gender = mallcard.Gender;
                //mallcardedite.IDNum = mallcard.IDNum;
                //mallcardedite.XingYUNCardNO = mallcard.XingYUNCardNO;
                //mallcardedite.AuthStatus = mallcard.AuthStatus;

                //await MallCardBusiness.UpdateMallCardAndUser(mallcardedite, mobile, pwd);
                res.Data = mallcardedite;
            }
            else
            {
                //开卡
                var mallcard = ModelConverter.ConvertObject<AddMember, MallCard>(addmember);

                //卡类型信息

                var projectconfig = await projectConfigRepo.GetAsync(t => t.IDList.Contains(addmember.MallID));

                if (string.IsNullOrWhiteSpace(mallcard.CardNo))
                {
                    var mallcardsetting = await mallCardSettingRepo.GetAsync(t => t.MallID == addmember.MallID);
                    if (mallcardsetting != null && !mallcardsetting.IsCardNoDefault)
                    {
                        var pre = mallcardsetting.CardNoPre + mallcardsetting.CardNoLength.ToString();
                        string no = "";
                        string startNoStr = "{0:";
                        for (int i = 1; i <= mallcardsetting.CardNoLength; i++)
                        {
                            startNoStr += "0";
                        }
                        startNoStr += "}";
                        long cardno = 0;
                        var mallcardno = await autoIncrementedRepo.GetIncValue(addmember.MallID, "MallCard", "CardNo", def: 1);
                        var groupcardno = await autoIncrementedRepo.GetIncValueGroup(projectconfig.ID, "MallCard", "CardNo", def: 1);
                        if (projectconfig != null && projectconfig.IsGroupMember)
                        {
                            cardno = groupcardno;
                        }
                        else
                        {
                            cardno = mallcardno;
                        }
                        //cardno = await autoIncrementedRepo.GetIncValue(addmember.MallID, "MallCard", "CardNo", def: 1);
                        if (cardno.ToString().Length < startNoStr.Length)
                        {
                            no = string.Format(startNoStr, cardno);
                        }
                        else
                        {
                            no = cardno.ToString();
                        }
                        mallcard.CardNo = string.Format("{0}{1}", mallcardsetting.CardNoPre, no);
                    }
                    else
                    {
                        string no = "";
                        string startNoStr = "{0:";
                        for (int i = 1; i <= 10; i++)
                        {
                            startNoStr += "0";
                        }
                        startNoStr += "}";
                        long cardno = 0;
                        var mallcardno = await autoIncrementedRepo.GetIncValue(addmember.MallID, "MallCard", "CardNo", def: 1);
                        var groupcardno = await autoIncrementedRepo.GetIncValueGroup(projectconfig.ID, "MallCard", "CardNo", def: 1);
                        if (projectconfig != null && projectconfig.IsGroupMember)
                        {
                            cardno = groupcardno;
                        }
                        else
                        {
                            cardno = mallcardno;
                        }
                        // var cardno = await autoIncrementedRepo.GetIncValue(addmember.MallID, "MallCard", "CardNo", def: 1);
                        if (cardno.ToString().Length < startNoStr.Length)
                        {
                            no = string.Format(startNoStr, cardno);
                        }
                        else
                        {
                            no = cardno.ToString();
                        }
                        mallcard.CardNo = string.Format("{0}{1}", DateTime.Now.Year, no);
                        //var cardno = await autoIncrementedRepo.GetIncValue(addmember.MallID, "MallCard", "CardNo");
                        //mallcard.CardNo = string.Format("{0}{1}", DateTime.Now.Year, cardno);
                    }
                }
                mallcard.CardTitle = membercardcofig.Title;
                mallcard.CardTypeID = membercardcofig.ID;
                //mallcard.CardLevel = membercardcofig.CardLevel;
                mallcard.ApplyTime = mallcard.CreateTime;
                //mallcard.AuthStatus = mallcard.AuthStatus;
                mallcard.IsBindUser = true;
                mallcard.CreateTime = DateTime.Now;
                mallcard.UpdateTime = DateTime.Now;

                //merge线下导入数据完善会员信息
                var offLineMallCard = await offLineMallCardRepo.GetAsync(t => t.MallID == mallcard.MallID && t.Mobile == mallcard.Mobile);
                if (offLineMallCard != null)
                {

                    if (string.IsNullOrEmpty(mallcard.Address))
                    {
                        mallcard.Address = offLineMallCard.Address;
                    }
                    if (!mallcard.Birthday.HasValue)
                    {
                        mallcard.Birthday = offLineMallCard.Birthday;
                    }
                    if (string.IsNullOrEmpty(mallcard.IDNum))
                    {
                        mallcard.IDNum = offLineMallCard.IDNum;
                    }
                    if (string.IsNullOrEmpty(mallcard.UserName))
                    {
                        mallcard.UserName = offLineMallCard.UserName;
                    }

                    //获取关联卡等级
                    var membercardcofighas = await memberCardConfigRepo.GetAsync(t => t.MallID == mallcard.MallID && t.Code == offLineMallCard.CardLevel && t.Status == Status.Normal);
                    if (membercardcofighas != null)
                    {
                        mallcard.CardTitle = membercardcofig.Title;
                        mallcard.CardTypeID = membercardcofig.ID;
                        //mallcard.CardLevel = membercardcofig.CardLevel;
                        cardCode = membercardcofig.Code;
                    }

                    //更新UserInfo
                    var userinfo = await userInfoRepo.GetAsync(t => t.UID == mallcard.UID, readPreference: ReadPreference.PrimaryPreferred);
                    if (userinfo != null)
                    {
                        if (string.IsNullOrEmpty(userinfo.Address))
                        {
                            userinfo.Address = offLineMallCard.Address;
                        }
                        if (!userinfo.Birthday.HasValue)
                        {
                            userinfo.Birthday = offLineMallCard.Birthday;
                        }
                        if (string.IsNullOrEmpty(userinfo.IDNum))
                        {
                            userinfo.IDNum = offLineMallCard.IDNum;
                        }
                        if (string.IsNullOrEmpty(userinfo.UserName))
                        {
                            userinfo.UserName = offLineMallCard.UserName;
                        }
                        await userInfoRepo.UpdateOneAsync(t => t.UID == userinfo.UID, userinfo, writeConcern: WriteConcern.Acknowledged);

                    }
                    //更新线下用户数据
                    offLineMallCard.UID = mallcard.UID;
                    await offLineMallCardRepo.UpdateOneAsync(t => t.ID == offLineMallCard.ID, offLineMallCard);
                }
                //
                var result = await userContext.AddMallCard(mallcard, addmember.IsChangeCard, cardCode);

                //更新user
                var user = await userRepo.GetAsync(t => t.ID == mallcard.UID, readPreference: ReadPreference.PrimaryPreferred);
                //fix:开卡失败任务未检查user状态，user注销不可以开卡成功
                if (user == null || user.Status==Status.Deleted)
                {
                    res.Code = CodeEnum.Fail.GetValue();
                    res.Message = "用户不存在或已删除";
                    
                    try
                    {
                        Loger.GetInstance.LogBiz(addmember.MallID, addmember.UID, "注册开卡", "用户不存在或已删除", addmember.Mobile);
                    }catch { }

                    return res;
                }
                //user.Address = mallcard.Address;//
                //user.Birthday = mallcard.Birthday;
                //user.Gender = mallcard.Gender;//
                //user.IDNum = mallcard.IDNum;
                //user.Name = mallcard.UserName;
                if (!string.IsNullOrEmpty(mobile))
                {
                    user.Mobile = mobile;
                    user.MobileVerStatus = MobileVerStatus.Authenticated;
                }
                if (!string.IsNullOrEmpty(pwd))
                {
                    user.Pwd = pwd;
                }
                //user.Mobile = mallcard.Mobile;
                await userRepo.UpdateOneAsync(t => t.ID == user.ID, user, writeConcern: WriteConcern.Acknowledged);

                res.Data = mallcard;

                if (result.DStatus == 1 && await userContext.CRMType(mallcard.MallID) != 3 && await userContext.CRMType(mallcard.MallID) != 4 && await userContext.CRMType(mallcard.MallID) != 5 && await userContext.CRMType(mallcard.MallID) != 6)
                {
                    //首次开卡生成卡等级记录
                    GradeRecord graderecord = new GradeRecord()
                    {
                        CardNo = mallcard.CardNo,
                        GradeType = GradeType.Upgrade,
                        MallCardID = mallcard.ID,
                        MallID = mallcard.MallID,
                        Mobile = mallcard.Mobile,
                        TitleAfter = mallcard.CardTitle,
                        CardTypeAfterID = mallcard.CardTypeID.Value,
                        UserID = mallcard.UID,
                        IsCreatCard = true
                    };
                    await gradeRecordRepo.InsertAsync(graderecord, writeConcern: WriteConcern.Acknowledged);
                    //await mallCardUpDeQueueRepo.AddAndUpdateUpDeQueue(mallcard.MallID, mallcard.UID, mallcard.CardTypeID.Value);

                    try
                    {

                        //触发开卡绑卡推送
                        if (string.IsNullOrEmpty(addmember.RefID))
                        {
                            #region 消息中心推送1.0
                            try
                            {
                                //消息推送参数
                                Dictionary<string, string> parameters = new Dictionary<string, string>();
                                parameters.Add("contact", mallcard.Mobile);
                                parameters.Add("cardType", mallcard.CardTitle);
                                parameters.Add("createTime", mallcard.CreateTime.ToString("yyyy年MM月dd日 HH:mm:ss"));
                                TemplateMessage templateMessage = new TemplateMessage()
                                {
                                    BusinessModuleId = "member",
                                    BusinessNodeId = "opencard",
                                    MallId = (int)mallcard.MallID,
                                    Parameters = parameters,
                                    UserId = mallcard.UID
                                };
                                //推送消息
                                TemplateMessageService.Instance.SendAt(DateTime.Now.AddSeconds(10), templateMessage);
                            }
                            catch (Exception ex)
                            {

                            }
                            #endregion
                            #region 消息中心推送2.0
                            try
                            {
                                //消息推送参数
                                Dictionary<string, string> parameters = new Dictionary<string, string>();
                                parameters.Add("contact", mallcard.Mobile);
                                parameters.Add("cardType", mallcard.CardTitle);
                                parameters.Add("createTime", mallcard.CreateTime.ToString("yyyy年MM月dd日 HH:mm:ss"));
                                MessageCenter2.Client.Std.contract.SendMessageRequest msgRequest = new MessageCenter2.Client.Std.contract.SendMessageRequest()
                                {
                                    Module = "member",
                                    Event = "opencard",
                                    MallId = mallcard.MallID,
                                    Parameters = parameters,
                                    UserAuth = new MessageCenter2.Client.Std.contract.UserAuth() { UserId = mallcard.UID }
                                };
                                await Mc.MessageCenter2.Client.Std.MessageService.Instance.SendMessage(msgRequest);
                            }
                            catch (Exception ex)
                            {

                            }
                            #endregion
                        }
                        else
                        {
                            #region 消息中心推送1.0
                            try
                            {
                                //消息推送参数
                                Dictionary<string, string> parameters = new Dictionary<string, string>();
                                parameters.Add("contact", mallcard.Mobile);
                                parameters.Add("cardType", mallcard.CardTitle);
                                parameters.Add("bindTime", mallcard.CreateTime.ToString("yyyy年MM月dd日 HH:mm:ss"));
                                TemplateMessage templateMessage = new TemplateMessage()
                                {
                                    BusinessModuleId = "member",
                                    BusinessNodeId = "bindcard",
                                    MallId = (int)mallcard.MallID,
                                    Parameters = parameters,
                                    UserId = mallcard.UID
                                };
                                //推送消息
                                TemplateMessageService.Instance.SendAt(DateTime.Now.AddSeconds(10), templateMessage);
                            }
                            catch (Exception ex)
                            {
                            }
                            #endregion
                            #region 消息中心推送2.0
                            try
                            {
                                //消息推送参数
                                Dictionary<string, string> parameters = new Dictionary<string, string>();
                                parameters.Add("contact", mallcard.Mobile);
                                parameters.Add("cardType", mallcard.CardTitle);
                                parameters.Add("bindTime", mallcard.CreateTime.ToString("yyyy年MM月dd日 HH:mm:ss"));
                                MessageCenter2.Client.Std.contract.SendMessageRequest msgRequest = new MessageCenter2.Client.Std.contract.SendMessageRequest()
                                {
                                    Module = "member",
                                    Event = "bindcard",
                                    MallId = mallcard.MallID,
                                    Parameters = parameters,
                                    UserAuth = new MessageCenter2.Client.Std.contract.UserAuth() { UserId = mallcard.UID }
                                };
                                await Mc.MessageCenter2.Client.Std.MessageService.Instance.SendMessage(msgRequest);
                            }
                            catch (Exception ex)
                            {

                            }
                            #endregion
                        }


                    }
                    catch (Exception ex)
                    {

                    }

                    try
                    {
                        MessageCenter.Protocol.Std.MemberInfoRequest requestmessage = new MessageCenter.Protocol.Std.MemberInfoRequest()
                        {
                            //MallID = mallcard.MallID,
                            UserId = mallcard.UID
                        };
                        Mc.MessageCenter.Client.Std.AppPushConsumerService.Instance.UpdateUserInfo(requestmessage);
                    }
                    catch { }
                }
                else if (result.DStatus == -1)
                {
                    res.Code = CodeEnum.TimeOut.GetValue();
                    res.Message = CodeEnum.TimeOut.GetDesc();
                    
                    try
                    {
                        Loger.GetInstance.LogBiz(addmember.MallID, addmember.UID, "注册开卡", "开卡超时", addmember.Mobile);
                    }catch { }
                }
                else
                {
                    res.Code = result.DStatus;
                    res.Message = result.Message;
                    
                    try
                    {
                        Loger.GetInstance.LogBiz(addmember.MallID, addmember.UID, "注册开卡", $"开卡失败：，Code={res.Code}，Message={res.Message}", addmember.Mobile);
                    }
                    catch { }
                }

            }
            return res;
        }

        /// <summary>
        /// 异步开卡
        /// </summary>
        /// <param name="addmember"></param>
        /// <returns></returns>
        public static async Task<ResponseModel> AddOpenCardAsync(AddMember addmember, string authToken = "")
        {
            ResponseModel res = new ResponseModel();

            //通知第三方平台开临时卡
            // CRMSubject.OpenCardinNotify(new  OpenCardInNotifyRequest() { UserID = addmember.UID, MallID = addmember.MallID, AuthToken= authToken });
            await addmemberRepo.InsertAsync(addmember, writeConcern: MongoDB.Driver.WriteConcern.Acknowledged);
            return res;
        }
        /// <summary>
        /// 补关注，补开卡
        /// </summary>
        /// <param name="user"></param>
        /// <param name="oauthID"></param>
        /// <returns></returns>
        public static async Task<ResponseModel> CheckOpenCard(long mallid, Mall.Entity.User user)
        {
            ResponseModel res = new ResponseModel();

            var mallcard = await mallCardRepo.GetAsync(t => t.MallID == mallid && t.UID == user.ID && t.Status == Status.Normal && t.IsBindUser == true, readPreference: ReadPreference.PrimaryPreferred);
            if (mallcard == null)
            {
                var mallcardsetting = await mallCardSettingRepo.GetAsync(t => t.MallID == user.MallID);
                if (mallcardsetting == null)
                {
                    res.Code = CodeEnum.Fail.GetValue();
                    res.Message = "商场基础配置未完成—mallcardsetting不存在";
                    return res;
                }
                if (mallcardsetting.IsWXOpenCard)
                {
                    //微信用户异步开卡
                    AddMember addmember = new AddMember();
                    addmember.Mobile = user.Mobile;
                    addmember.ProjectType = user.ProjectType;
                    addmember.UID = user.ID;
                    addmember.MallID = user.MallID;
                    addmember.SyncState = SyncState.Processing;
                    addmember.DataSource = user.DataSource.HasValue ? user.DataSource.Value : DataSource.Weixin;
                    await addmemberRepo.InsertAsync(addmember);
                }
            }

            return res;
        }

        /// <summary>
        /// 计算积分并更新积分引导开卡状态
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="useid"></param>
        /// <returns></returns>
        public static async Task UpdatePreUserBonus(long mallid, long useid)
        {
            var list = await preUserBonusRepo.GetListAsync(t => t.MallID == mallid && t.UID == useid && t.ProcessStatus == ProcessStatus.Normal && t.Status == Mall.Enum.Status.Normal);
            if (list != null && list.Count > 0)
            {
                foreach (var prel in list)
                {
                    if (prel.IsComplete)
                    {
                        //判断是否过期
                        var mallconfig = await mallConfigRepo.GetAsync(x => x.MallID == mallid, t => new { t.IsBonusGuideOpencard, t.BonusGuideOpencardDay, t.ConsumeDay });
                        if (prel.BonusAction == BonusAction.Cost)
                        {
                            if (mallconfig != null && mallconfig.IsBonusGuideOpencard)
                            {
                                int day = Math.Min(mallconfig.ConsumeDay, mallconfig.BonusGuideOpencardDay);//消费积分取 天数较小值
                                if (prel.BonusTime.HasValue && prel.BonusTime.Value.AddDays(day) > DateTime.Now)//未过期
                                {
                                    GetConsumeBonusRequest request = new GetConsumeBonusRequest();
                                    request.Amount = prel.Amount.HasValue ? prel.Amount.Value : 0;
                                    request.MallID = prel.MallID;
                                    request.ShopID = prel.ShopID;
                                    request.UserID = prel.UID;
                                    if (prel.BonusTime.HasValue)
                                    {
                                        request.TradeTime = prel.BonusTime.Value;
                                    }
                                    request.ConsBonusOrigin = (ConsBonusOrigin)prel.BonusChannel;
                                    request.TradeSerialNo = prel.TradeSerialNo;
                                    request.DeviceID = prel.DeviceID;
                                    var result = await ConsumeBonusBusiness.GetConsumeBonus(request);
                                    if (result.Code == 1)
                                    {
                                        await preUserBonusRepo.FindOneAndUpdateAsync(x => x.ID == prel.ID, t => t.Set(x => x.ProcessStatus, ProcessStatus.Complete).Set(x => x.Bonus, result.Data.Bonus));
                                    }
                                    else
                                    {
                                        await preUserBonusRepo.FindOneAndUpdateAsync(x => x.ID == prel.ID, t => t.Set(x => x.ProcessStatus, ProcessStatus.Fail).Set(x => x.Remark, result.Message));
                                    }
                                }
                                else
                                {
                                    await preUserBonusRepo.FindOneAndUpdateAsync(x => x.ID == prel.ID, t => t.Set(x => x.ProcessStatus, ProcessStatus.Fail).Set(x => x.Remark, Code.PreUserBonusCodeEnum.OverTime.GetDesc()));
                                }
                            }
                            else
                            {
                                await preUserBonusRepo.FindOneAndUpdateAsync(x => x.ID == prel.ID, t => t.Set(x => x.ProcessStatus, ProcessStatus.Fail).Set(x => x.Remark, Code.PreUserBonusCodeEnum.UnSupported.GetDesc()));
                            }
                        }
                        else
                        {
                            if (mallconfig != null && mallconfig.IsBonusGuideOpencard)
                            {
                                int day = mallconfig.BonusGuideOpencardDay;
                                if (prel.BonusTime.HasValue && prel.BonusTime.Value.AddDays(day) > DateTime.Now)//未过期
                                {
                                    var super = await Business.BonusTacticCenter.BonusTacticFactary.HandlerFactory(mallid, prel.BonusAction);
                                    BonusTacticContext context = new BonusTacticContext(super);
                                    var result = await context.BonusTactic(prel.MallID, prel.ShopID, prel.UID, prel.BonusAction, prel.RefID, prel.Bonus, prel.Amount, prel.TradeSerialNo, prel.BonusTime, prel.BonusAction.GetDesc());
                                    if (result.Code == 1)
                                    {
                                        await preUserBonusRepo.FindOneAndUpdateAsync(x => x.ID == prel.ID, t => t.Set(x => x.ProcessStatus, ProcessStatus.Complete));
                                    }
                                    else
                                    {
                                        await preUserBonusRepo.FindOneAndUpdateAsync(x => x.ID == prel.ID, t => t.Set(x => x.ProcessStatus, ProcessStatus.Fail).Set(x => x.Remark, result.Message));
                                    }
                                }
                                else
                                {
                                    await preUserBonusRepo.FindOneAndUpdateAsync(x => x.ID == prel.ID, t => t.Set(x => x.ProcessStatus, ProcessStatus.Fail).Set(x => x.Remark, Code.PreUserBonusCodeEnum.OverTime.GetDesc()));
                                }
                            }
                            else
                            {
                                await preUserBonusRepo.FindOneAndUpdateAsync(x => x.ID == prel.ID, t => t.Set(x => x.ProcessStatus, ProcessStatus.Fail).Set(x => x.Remark, Code.PreUserBonusCodeEnum.UnSupported.GetDesc()));
                            }
                        }
                    }
                }
            }
        }
        /// <summary>
        /// 会员卡号转换 (根据动态会员码)
        /// </summary>
        /// <param name="dynamicMemberNo"></param>
        /// <returns></returns>
        public static async Task<string> GetMallCardNoByDynamicMemberNo(string dynamicMemberNo)
        {
            if (string.IsNullOrWhiteSpace(dynamicMemberNo))
            {
                return string.Empty;
            }
            //动态会员码判断(暂时固定写"vic"前缀)
            if (dynamicMemberNo.Length >= 13 && dynamicMemberNo.StartsWith("vic"))
            {
                //根据传入的动态会员码匹配会员卡号返回
                return await CardNoDynamicMemberNoCache.Instance.GetAsync(dynamicMemberNo);
            }
            //返回正常的会员卡号
            return dynamicMemberNo;
        }
    }
}
