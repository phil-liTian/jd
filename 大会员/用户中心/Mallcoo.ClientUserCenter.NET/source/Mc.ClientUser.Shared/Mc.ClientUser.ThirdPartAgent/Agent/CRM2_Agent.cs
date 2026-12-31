using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Entity.Task;
using Mc.ClientUser.MQ;
using Mc.ClientUser.Repository;
using Mc.ClientUser.Repository.MallBase;
using Mc.ClientUser.Service.ContractModel;
using Mc.ClientUser.ThirdPartAgent.Base;
using Mc.ClientUser.ThirdPartAgent.Business;
using Mc.ClientUser.ThirdPartAgent.Model;
using Mc.ClientUser.Util;
using Mc.CRM.Enum;
using Mc.CRM.Service.ContractModel;
using Mc.Mall.Code;
using Mc.Mall.Entity;
using Mc.MVip.Contract.Model;
using Mc.ClientUser.ThirdPartAgent.Interface;
using MongoDB.Bson;
using MongoDB.Driver;
using MongoDB.Repository;
using Newtonsoft.Json.Linq;
using BindSearchType = Mc.ClientUser.Enum.BindSearchType;
using BonusAction = Mc.ClientUser.Enum.BonusAction;
using GradeMarginConditionModelResponse = Mc.ClientUser.Service.ContractModel.GradeMarginConditionModelResponse;
using SNSType = Mc.Mall.Enum.SNSType;
using Status = Mc.Mall.Enum.Status;
using SyncState = Mc.ClientUser.Enum.SyncState;
using UserExpiredBounsRequest = Mc.CRM.Service.ContractModel.UserExpiredBounsRequest;
using BaseModel = Mc.ClientUser.ThirdPartAgent.Model.BaseModel;
using Mc.ClientUser.Code;
using Mc.ClientUser.MQ.Model.SubModel;
using Mc.CRM3OpenApi.Common;
using Mc.CRM3OpenApi.Impl.CRM3;
using Mc.ClientUser.ThirdPartAgent.Interface.Model;

namespace Mc.ClientUser.ThirdPartAgent.Agent
{
    public class CRM2_Agent : UserBase, IUser
    {
        #region 仓储
        private static BonusHistoryUserRepo bonusHistoryUserRepo
        {
            get
            {
                return RepositoryContainer.Resolve<BonusHistoryUserRepo>();
            }
        }

        private static UserBonusClearHistoryRepo userBonusClearHistoryRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserBonusClearHistoryRepo>();
            }
        }

        private static BonusClearRuleRepo bonusClearRuleRepo
        {
            get
            {
                return RepositoryContainer.Resolve<BonusClearRuleRepo>();
            }
        }

        private MallCardRepo mallCardRepo
        {
            get { return RepositoryContainer.Resolve<MallCardRepo>(); }
        }

        private MemberCardConfigRepo memberCardConfigRepo
        {
            get { return RepositoryContainer.Resolve<MemberCardConfigRepo>(); }
        }

        private UserRepo userRepo
        {
            get { return RepositoryContainer.Resolve<UserRepo>(); }
        }

        private ProjectConfigRepo projectConfigRepo
        {
            get { return RepositoryContainer.Resolve<ProjectConfigRepo>(); }
        }

        private MallCardThirdRepo mallCardThirdRepo
        {
            get { return RepositoryContainer.Resolve<MallCardThirdRepo>(); }
        }

        private static AddMemberRepo addMemberRepo
        {
            get { return RepositoryContainer.Resolve<AddMemberRepo>(); }
        }

        private static UserInfoRepo userinfoRepo
        {
            get { return RepositoryContainer.Resolve<UserInfoRepo>(); }
        }

        private UserInfoRepo userInfoRepo
        {
            get { return RepositoryContainer.Resolve<UserInfoRepo>(); }
        }

        private MallCardSettingRepo mallCardSettingRepo
        {
            get { return RepositoryContainer.Resolve<MallCardSettingRepo>(); }
        }

        private static RegionRepo regionRepo
        {
            get { return RepositoryContainer.Resolve<RegionRepo>(); }
        }

        private BonusHistoryUserRepo bonushistoryuserrep
        {
            get { return RepositoryContainer.Resolve<BonusHistoryUserRepo>(); }
        }

        private EventBusTaskRepo eventBusTaskRepo
        {
            get { return RepositoryContainer.Resolve<EventBusTaskRepo>(); }
        }

        private MallCardUpdateTaskRepo mallCardUpdateTaskRepo
        {
            get { return RepositoryContainer.Resolve<MallCardUpdateTaskRepo>(); }
        }

        private UserSNSInfoRepo userSNSInfoRepo
        {
            get { return RepositoryContainer.Resolve<UserSNSInfoRepo>(); }
        }
        private ShopRepo shopRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ShopRepo>();
            }
        }

        private MallRepo mallRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallRepo>();
            }
        }

        private UserBusinessPoolRepo userBusinessPoolRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserBusinessPoolRepo>();
            }
        }
        private ChangeMobileHistoryRepo changeMobileHistoryRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ChangeMobileHistoryRepo>();
            }
        }

        private FixMobileCountryCodeHistoryRepo _fixMobileCountryCodeHistoryRepo => RepositoryContainer.Resolve<FixMobileCountryCodeHistoryRepo>();
        private ChangeUserStatusHistoryRepo changeUserStatusHistoryRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ChangeUserStatusHistoryRepo>();
            }
        }

        private MallCardFieldsSettingRepo mallCardFieldsSettingRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardFieldsSettingRepo>();
            }
        }
        #endregion

        #region 更改用户手机号

        /// <summary>
        /// 更改用户手机号
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="userid"></param>
        /// <param name="mobile"></param>
        /// <returns></returns>
        public async Task<Model.BaseModel> ChangeUserMobile(MallCard mallCard, long mallid, long userid, string newMobile, string oldMobile, long updatorID, string updator)
        {
            DateTime curTime = DateTime.Now;
            Model.BaseModel res = new Model.BaseModel();

            if (string.IsNullOrWhiteSpace(mallCard.RefID))
            {
                res.DStatus = -1;
                res.Message = "会员外部编号为空";
                return res;
            }

            long myUID;
            if (!long.TryParse(mallCard.RefID, out myUID))
            {
                res.DStatus = -1;
                res.Message = "会员外部编号转换异常";
                return res;
            }

            try
            {
                var request = new Mc.CRM.Service.ContractModel.ChangeUserMobileRequest
                {
                    MallID = mallCard.MallID,
                    Mobile = newMobile,
                    UID = myUID,
                    Updator = "ClientUser接口修改"
                };
                var resGroupApi = await Mc.CRM.Service.Client.APIClient.GetInstance.ChangeUserMobileAsync(request);
                res.DStatus = resGroupApi.Code;
                res.Message = resGroupApi.Message;
            }
            catch (TimeoutException ex)
            {
                res.DStatus = Mc.Mall.Code.CodeEnum.TimeOut.GetValue();
                res.Message = Mc.Mall.Code.CodeEnum.TimeOut.GetDesc();
            }
            catch (TaskCanceledException ex)
            {
                res.DStatus = Mc.Mall.Code.CodeEnum.TimeOut.GetValue();
                res.Message = Mc.Mall.Code.CodeEnum.TimeOut.GetDesc();
            }
            catch (Exception ex)
            {
                res.DStatus = -1;
                res.Message = ex.Message;
            }

            return res;
        }


        #endregion

        public async Task<Model.BaseModel> ChangeUserMobileCheck(long mallid, string mobile)
        {
            Model.BaseModel res = new Model.BaseModel();
            var user = await GetUserByMobile(mallid, mobile);
            if (user != null)
            {
                res.DStatus = CodeEnum.UserPhoneIsRegistered.GetValue();
                res.Message = CodeEnum.UserPhoneIsRegistered.GetDesc();
                return res;
            }
            return res;
        }

        #region 查询会员卡

        /// <summary>
        /// 查询会员卡
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="userID"></param>
        /// <param name="ID"></param>
        /// <param name="cardNo"></param>
        /// <param name="mobile"></param>
        /// <param name="refID"></param>
        /// <param name="isonlythirdCRM"></param>
        /// <param name="isrealBonus"></param>
        /// <param name="isIgnoreState"></param>
        /// <returns></returns>
        public async Task<MallCard> GetMallCard(long mallID, long userID = 0, long ID = 0, string cardNo = "", string mobile = "", string refID = "", bool isonlythirdCRM = false, bool isrealBonus = false, bool isIgnoreState = false, bool isNotSyncMemberInfo = false)
        {
            MallCard mallcard = null;
            if (ID != 0)
            {
                //MallCard mallcard = null;
                if (isIgnoreState)
                {
                    mallcard = await mallCardRepo.GetAsync(x => x.MallID == mallID && x.ID == ID && x.Status != Status.Deleted && x.IsBindUser == true, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
                }
                else
                {
                    mallcard = await mallCardRepo.GetAsync(x => x.MallID == mallID && x.ID == ID && x.Status == Status.Normal && x.IsBindUser == true, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
                }


                //mallcard.CacheBonus = mallcard.Bonus;
                //return mallcard;
            }
            if (userID != 0)
            {
                //MallCard mallcard = null;
                if (isIgnoreState)
                {
                    mallcard = await mallCardRepo.GetAsync(x => x.MallID == mallID && x.UID == userID && x.Status != Status.Deleted && x.IsBindUser == true, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
                }
                else
                {
                    mallcard = await mallCardRepo.GetAsync(x => x.MallID == mallID && x.UID == userID && x.Status == Status.Normal && x.IsBindUser == true, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
                }
                //if (mallcard == null)
                //{
                //    mallcard = await ActiveMallCard(mallID, userID, mobile, cardNo, refID);
                //    if (mallcard == null)
                //    {
                //        return null;
                //    }
                //}
                //mallcard.CacheBonus = mallcard.Bonus;
                //return mallcard;
            }
            else if (!string.IsNullOrWhiteSpace(cardNo))
            {
                // MallCard mallcard = null;
                if (isIgnoreState)
                {
                    mallcard = await mallCardRepo.GetAsync(t => t.MallID == mallID && t.CardNo == cardNo && t.Status != Status.Deleted && t.IsBindUser == true, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
                }
                else
                {
                    mallcard = await mallCardRepo.GetAsync(t => t.MallID == mallID && t.CardNo == cardNo && t.Status == Status.Normal && t.IsBindUser == true, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
                }

                //if (mallcard == null)
                //{
                //    mallcard = await ActiveMallCard(mallID, userID, mobile, cardNo, refID);
                //    if (mallcard == null)
                //    {
                //        return null;
                //    }
                //}
                //mallcard.CacheBonus = mallcard.Bonus;
                //return mallcard;
            }
            else if (!string.IsNullOrWhiteSpace(mobile))
            {
                //MallCard mallcard = null;
                if (isIgnoreState)
                {
                    mallcard = await mallCardRepo.GetAsync(t => t.MallID == mallID && t.Mobile == mobile && t.Status != Status.Deleted && t.IsBindUser == true, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
                }
                else
                {
                    mallcard = await mallCardRepo.GetAsync(t => t.MallID == mallID && t.Mobile == mobile && t.Status == Status.Normal && t.IsBindUser == true, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
                }

                //if (mallcard == null)
                //{
                //    mallcard = await ActiveMallCard(mallID, userID, mobile, cardNo, refID);
                //    if (mallcard == null)
                //    {
                //        return null;
                //    }
                //}
                //mallcard.CacheBonus = mallcard.Bonus;
                //return mallcard;
            }
            else if (!string.IsNullOrWhiteSpace(refID))
            {
                //MallCard mallcard = null;
                if (isIgnoreState)
                {
                    mallcard = await mallCardRepo.GetAsync(t => t.MallID == mallID && t.RefID == refID && t.Status != Status.Deleted && t.IsBindUser == true, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
                }
                else
                {
                    mallcard = await mallCardRepo.GetAsync(t => t.MallID == mallID && t.RefID == refID && t.Status == Status.Normal && t.IsBindUser == true, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
                }

                //if (mallcard == null)
                //{
                //    mallcard = await ActiveMallCard(mallID, userID, mobile, cardNo, refID);
                //    if (mallcard == null)
                //    {
                //        return null;
                //    }
                //}
                //mallcard.CacheBonus = mallcard.Bonus;
                //return mallcard;
            }
            if (mallcard == null)
            {
                mallcard = await ActiveMallCard(mallID, userID, mobile, cardNo, refID);
            }
            if (mallcard != null)
            {
                mallcard.CacheBonus = mallcard.Bonus;
                //不同步会员信息
                if (isNotSyncMemberInfo)
                {
                    return mallcard;
                }
                if (isrealBonus)
                {
                    Mc.CRM.Service.ContractModel.GetMemberRequest request = new GetMemberRequest
                    {
                        MallID = mallID,
                        Mobile = mallcard.Mobile,
                    };
                    long userId = 0;
                    if (long.TryParse(mallcard.RefID, out userId))
                    {
                        request.UserID = userId;
                    }

                    var res = await Mc.CRM.Service.Client.APIClient.GetInstance.GetMemberAsync(request);
                    if (res != null && res.Code == 1)
                    {
                        if (res.Data != null)
                        {
                            var mallcardsetting = await mallCardSettingRepo.GetAsync(t => t.MallID == mallID);
                            var mmc = res.Data;
                            #region 更新用户资料

                            //更新用户资料
                            UserInfo userinfoOld = null;
                            userinfoOld = await userinfoRepo.GetAsync(t => t.UID == mallcard.UID && t.Status == Status.Normal);
                            UserInfo userinfo = new UserInfo();
                            if (userinfoOld != null)
                            {
                                userinfo = ModelConverter.ConvertObject<Mc.ClientUser.Entity.UserInfo, Mc.ClientUser.Entity.UserInfo>(userinfoOld);
                            }
                            if (mallcardsetting != null)
                            {
                                if (mallcardsetting.RequiredFieldsList != null && mallcardsetting.RequiredFieldsList.Count > 0)
                                {
                                    await UserInfoMapBusinese.UserinfoMapCRM2(mallcardsetting.RequiredFieldsList, userinfo, mmc);
                                }
                                if (mallcardsetting.ProfileFieldsList != null && mallcardsetting.ProfileFieldsList.Count > 0)
                                {
                                    await UserInfoMapBusinese.UserinfoMapCRM2(mallcardsetting.ProfileFieldsList, userinfo, mmc);
                                }
                            }
                            if (userinfo.ID != 0)
                            {
                                userinfo.UpdateTime = DateTime.Now;
                                await userinfoRepo.UpdateOneAsync(t => t.UID == userinfo.UID, userinfo, writeConcern: WriteConcern.Acknowledged);
                            }
                            else
                            {
                                await userinfoRepo.InsertAsync(userinfo, writeConcern: WriteConcern.Acknowledged);
                            }
                            #endregion

                            #region 更新会员

                            //更新会员
                            mallcard.SyncTime = DateTime.Now;
                            mallcard.Address = userinfo.Address;
                            mallcard.Birthday = userinfo.Birthday;
                            mallcard.UserName = userinfo.UserName;
                            mallcard.CardNo = mmc.CardNO;
                            mallcard.UpdateTime = DateTime.Now;
                            mallcard.Bonus = mmc.Bonus;
                            mallcard.CacheBonus = mmc.Bonus;
                            mallcard.ApplyTime = mmc.ApplyTime;
                            mallcard.SourceMallID = mmc.MallID;

                            //同步会员信息
                            await UserInfoMapBusinese.SyncMallCardInfo(mallID,mallcard,mmc.MemberCardTypeID.ToString());
                            #endregion
                        }
                    }
                }
            }

            return mallcard;
        }

        #endregion

        #region 查询第三方开卡列表

        /// <summary>
        /// 查询第三方开卡列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="mobile"></param>
        /// <param name="uid"></param>
        /// <param name="userinfostr"></param>
        /// <param name="userinfotemp"></param>
        /// <param name="bindSearchType"></param>
        /// <param name="openID"></param>
        /// <returns></returns>
        public async Task<Dictionary<MallCard, UserInfo>> GetThirdMallCardList(long mallID, string mobile, long uid, string userinfostr = "", UserInfo userinfotemp = null, BindSearchType? bindSearchType = null, string openID = "", string unionID = "")
        {
            Dictionary<MallCard, UserInfo> mclist = new Dictionary<MallCard, UserInfo>();
            Mc.CRM.Service.ContractModel.GetMemberRequest request = new GetMemberRequest
            {
                MallID = mallID
            };
            if (!string.IsNullOrEmpty(mobile))
            {
                request.Mobile = mobile;
            }
            else
            {
                var mallcard1 = await mallCardRepo.GetAsync(x => x.MallID == mallID && x.UID == uid && x.Status == Status.Normal && x.IsBindUser == true, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
                if (mallcard1 != null) request.Mobile = mallcard1.Mobile;

            }
            var res = await Mc.CRM.Service.Client.APIClient.GetInstance.GetMemberAsync(request);
            if (res != null && res.Code == 1)
            {
                var membercardconfiglist = await memberCardConfigRepo.GetListAsync(t => t.MallID == mallID && t.Status == Status.Normal);
                if (res.Data != null)
                {
                    UserInfo userinfoOld = null;
                    if (uid != 0)
                    {
                        userinfoOld = await userinfoRepo.GetAsync(t => t.UID == uid);
                    }

                    var mallcardsetting = await mallCardSettingRepo.GetAsync(t => t.MallID == mallID);
                    var mmc = res.Data;
                    var memecc = membercardconfiglist != null ? membercardconfiglist.FirstOrDefault(t => t.Code == mmc.MemberCardTypeID.ToString()) : null;

                    Dictionary<string, string> userinfoDic = new Dictionary<string, string>();
                    if (!string.IsNullOrWhiteSpace(mmc.UserInfo))
                    {
                        JToken jodetail = JToken.Parse(mmc.UserInfo);

                        foreach (JProperty jp in jodetail)
                        {
                            var k = jp.Name;
                            var v = jp.Value.ToString();
                            if (!userinfoDic.Keys.Contains(k))
                            {
                                userinfoDic.Add(k, v);
                            }
                        }
                    }

                    DateTime? dtBirthday = null;
                    if (userinfoDic.ContainsKey("Birthday"))
                    {
                        DateTime dtBirthday1;
                        if (DateTime.TryParse(userinfoDic["Birthday"], out dtBirthday1))
                        {
                            dtBirthday = dtBirthday1;
                        }
                    }

                    UserInfo userinfo = new UserInfo();
                    if (userinfoOld != null)
                    {
                        userinfo = ModelConverter.ConvertObject<Mc.ClientUser.Entity.UserInfo, Mc.ClientUser.Entity.UserInfo>(userinfoOld);
                        userinfo.Remark1 = mmc.CardNO;
                    }
                    if (mallcardsetting != null)
                    {

                        if (mallcardsetting.RequiredFieldsList != null && mallcardsetting.RequiredFieldsList.Count > 0)
                        {
                            await UserInfoMapBusinese.UserinfoMapCRM2(mallcardsetting.RequiredFieldsList, userinfo, mmc);
                        }
                        if (mallcardsetting.ProfileFieldsList != null && mallcardsetting.ProfileFieldsList.Count > 0)
                        {
                            await UserInfoMapBusinese.UserinfoMapCRM2(mallcardsetting.ProfileFieldsList, userinfo, mmc);

                        }


                        mclist.Add(new Mc.ClientUser.Entity.MallCard()
                        {
                            Address = userinfoDic.ContainsKey("Address") ? userinfoDic["Address"] : "",
                            ApplyTime = mmc.ApplyTime,
                            Birthday = dtBirthday,
                            Mobile = mmc.Mobile,
                            UserName = userinfoDic.ContainsKey("UserName") ? userinfoDic["UserName"] : "",
                            //CardLevel = memecc != null ? memecc.CardLevel : 0,
                            CardTypeID = memecc != null ? memecc.ID : 0,
                            CardTitle = memecc != null ? memecc.Title : "",
                            RefID = mmc.UserID.ToString(),
                            CardNo = mmc.CardNO,
                            Bonus = mmc.Bonus,
                            SourceMallID = mmc.MallID,

                        }, userinfo);
                    }
                }
            }
            return mclist;
        }
        #endregion

        #region 会员修改

        /// <summary>
        /// 会员修改
        /// </summary>
        /// <param name="id"></param>
        /// <param name="mallcard"></param>
        /// <param name="cardCode"></param>
        /// <returns></returns>
        public async Task<Model.BaseModel> UpdateMallCard(long id, MallCard mallcard, string cardCode, string remark, int? gradeChangeType, string graderecordRemark, Status? status, bool isChangeMallCard = true, int businessType = 0, string businessName = "", string businessParameter = "")
        {
            Model.BaseModel basemodel = new Model.BaseModel();
            GetMemberRequest request = new GetMemberRequest
            {
                MallID = mallcard.MallID
            };
            long myRefID;
            if (!string.IsNullOrEmpty(mallcard.RefID) && long.TryParse(mallcard.RefID, out myRefID))
            {
                request.UserID = myRefID;
            }

            UpdateMemberRequest updateRequest = new UpdateMemberRequest
            {
                MallID = mallcard.MallID,
                Status = (CRM.Enum.Status?)mallcard.Status,
                //MemberCardTypeID = mallcard.CardTypeID
                UserID = request.UserID,// result.Data.UserID,
                Remark = remark,
                UpdatorID = mallcard.UpdatorID,
                Updator = mallcard.Updator
            };

            if (!string.IsNullOrWhiteSpace(cardCode))
            {
                long myCode;
                if (long.TryParse(cardCode, out myCode))
                {
                    updateRequest.MemberCardTypeID = myCode;
                    updateRequest.GraderecordRemark = graderecordRemark;
                }
            }

            Mc.CRM.Service.ContractModel.UpdateMemberResponse res = new UpdateMemberResponse();
            try
            {
                res = await Mc.CRM.Service.Client.APIClient.GetInstance.UpdateMemberAsync(updateRequest);
            }
            catch (Exception ex)
            {
                res.Code = CodeEnum.TimeOut.GetValue();
                res.Message = "系统异常：调用接口超时";
            }

            if (res.Code == 1)
            {
                if (isChangeMallCard)
                {
                    long? logicID = null;
                    if (mallcard.Status != Status.Normal)
                    {
                        logicID = id;
                    }

                    mallcard.LogicID = logicID;
                    await mallCardRepo.UpdateOneAsync(x => x.ID == id, mallcard);
                }
            }
            else
            {
                basemodel.DStatus = res.Code;
                basemodel.Message = res.Message;
            }

            return basemodel;
        }


        #endregion

        #region 修改用户信息
        /// <summary>
        /// 修改用户信息
        /// </summary>
        /// <param name="userinfo"></param>
        /// <param name="uid"></param>
        /// <param name="mallID"></param>
        /// <param name="userinfoStr"></param>
        /// <returns></returns>
        public async Task<Model.BaseModel> UpdateUserInfo(UserInfo userinfo, long uid, long mallID, string userinfoStr = "", long updatorID = 0, string updator = "", int modifySource = 0)
        {
            Model.BaseModel bm = new Model.BaseModel();

            //2021-9-26 1.有无会员的情况都新增Or修改用户信息，2.在调用集团修改会员接口之前新增Or修改用户信息
            #region 新增Or修改用户信息
            userinfo.UpdateTime = DateTime.Now;
            if (userinfo.UID != 0)
            {
                await userInfoRepo.UpdateOneAsync(t => t.UID == userinfo.UID, userinfo, isUpsert: true, writeConcern: WriteConcern.Acknowledged);
            }
            else
            {
                userinfo.UID = uid;
                await userInfoRepo.InsertAsync(userinfo, writeConcern: WriteConcern.Acknowledged);
            }
            #endregion

            var mallcard = await mallCardRepo.GetAsync(t => t.MallID == mallID && t.UID == uid && t.Status == Status.Normal && t.IsBindUser == true);
            if (mallcard != null)
            {
                long myUserid;
                if (long.TryParse(mallcard.RefID, out myUserid))
                {
                    UpdateMemberRequest updateRequest = new UpdateMemberRequest
                    {
                        MallID = mallcard.MallID,
                        //MemberCardTypeID = mallcard.CardTypeID
                        UserID = myUserid,
                        UserInfo = userinfoStr,
                        UpdatorID = updatorID,
                        Updator = updator
                    };

                    var res = await Mc.CRM.Service.Client.APIClient.GetInstance.UpdateMemberAsync(updateRequest);
                    if (res.Code != 1)
                    {
                        bm.DStatus = res.Code;
                        bm.Message = res.Message;
                    }
                    //var result = MallCardHelper.MallCardOutSideHelper.UpdateUser(mallID, membermallcard, "{}", MallCardHelper.UpdateAction.Update, dic);

                    //var upresult = UpdateUser_Group(mallcard.MallID, uid, mallcard.Mobile, mallcard.RefID, userinfo, userinfoStr);
                    //if (upresult.Code != 1)
                    //{
                    //    bm.DStatus = upresult.Code;
                    //    bm.Message = upresult.Message;
                    //}
                }
            }
            else
            {
                userinfo.UpdateTime = DateTime.Now;
                if (userinfo.UID != 0)
                {
                    await userInfoRepo.UpdateOneAsync(t => t.UID == userinfo.UID, userinfo, isUpsert: true, writeConcern: WriteConcern.Acknowledged);
                }
                else
                {
                    userinfo.UID = uid;
                    await userInfoRepo.InsertAsync(userinfo, writeConcern: WriteConcern.Acknowledged);
                }
            }
            return bm;
        }
        #endregion

        #region 开卡

        /// <summary>
        /// 开卡
        /// </summary>
        /// <param name="mallcard"></param>
        /// <param name="IsChangeCard"></param>
        /// <param name="cardCode"></param>
        /// <returns></returns>
        public async Task<Model.BaseModel> AddMallCard(Mc.ClientUser.Entity.MallCard mallcard, bool IsChangeCard = false, string cardCode = "", string unionID = "")
        {
            Model.BaseModel resBaseModel = new Model.BaseModel();
            var addmember = await addMemberRepo.GetAsync(t => t.MallID == mallcard.MallID && t.UID == mallcard.UID && t.SyncState == SyncState.Processing && t.Status == Status.Normal, readPreference: ReadPreference.PrimaryPreferred);

            if (string.IsNullOrEmpty(addmember.OauthID))
            {
                var usersnsinfo = await userSNSInfoRepo.GetAsync(t => t.MallID == addmember.MallID && t.UserID == addmember.UID && t.SNSEnum == SNSType.WeiXin && t.Status == Status.Normal);
                if (usersnsinfo != null)
                {
                    addmember.OauthID = usersnsinfo.OauthID;
                }
            }

            if (!string.IsNullOrEmpty(mallcard.RefID))
            {
                mallcard.IsBindCard = true;
            }


            //存在第三方线下卡的情况下，默认走选卡流程
            BindSearchType bindsearchType = BindSearchType.BindCard;

            var res = await GetThirdMallCardList(mallcard.MallID, mallcard.Mobile, mallcard.UID, bindSearchType: bindsearchType, openID: addmember.OauthID);
            //选卡
            if (res != null && res.Count > 0)
            {
                var kvp = res.FirstOrDefault(t => t.Key.RefID == mallcard.RefID);

                if (kvp.Key == null)
                {
                    kvp = res.FirstOrDefault();
                }

                if (kvp.Key != null)
                {
                    var bindmallcard = kvp.Key;
                    mallcard.Address = string.IsNullOrEmpty(bindmallcard.Address) ? mallcard.Address : bindmallcard.Address;
                    mallcard.ApplyTime = bindmallcard.ApplyTime;
                    mallcard.Birthday = bindmallcard.Birthday.HasValue ? mallcard.Birthday : bindmallcard.Birthday;
                    //mallcard.Mobile = bindmallcard.Mobile;
                    mallcard.UserName = string.IsNullOrEmpty(bindmallcard.UserName) ? mallcard.UserName : bindmallcard.UserName;
                    //mallcard.CardLevel = bindmallcard.CardLevel;
                    mallcard.CardTypeID = bindmallcard.CardTypeID;
                    mallcard.CardTitle = bindmallcard.CardTitle;
                    mallcard.RefID = bindmallcard.RefID;
                    mallcard.CardNo = bindmallcard.CardNo;
                    mallcard.Bonus = bindmallcard.Bonus;
                    mallcard.TotalBonus = bindmallcard.TotalBonus;
                    mallcard.SourceMallID = bindmallcard.SourceMallID;
                    if (addmember != null)
                    {
                        mallcard.CreatorID = addmember.CreatorID;
                        mallcard.Creator = addmember.Creator;
                    }
                    await InsertMallCard(mallcard);
                    //换卡同步集团下其他卡
                    await UpdateGroupMallCard(mallcard);
                    //回调绑卡接口

                    //MallCardHelper.MallCardOutSideHelper.UpdateUser(new MVip.Contract.Param.UpdateMemberParam()
                    //{
                    //    MallID = mallcard.MallID,
                    //    UID = mallcard.UID,
                    //    Mobile = mallcard.Mobile,
                    //    CardNo = mallcard.RefID,
                    //    DisplayCardNo = mallcard.CardNo,
                    //}, updateAction: MVip.Code.Enum.UpdateMemberAction.SetBindCard, dic: dic);

                    MemberCardConfig membercardconfig = mallcard.CardTypeID != null ? await memberCardConfigRepo.GetAsync(t => t.MallID == mallcard.MallID && t.ID == mallcard.CardTypeID.Value && t.Status == Status.Normal) : null;

                    long myUID;
                    if (!long.TryParse(bindmallcard.RefID, out myUID))
                    {
                        myUID = 0;
                    }

                    UpdateMemberRequest updateRequest = new UpdateMemberRequest
                    {
                        MallID = mallcard.MallID,
                        Status = (CRM.Enum.Status?)mallcard.Status,
                        //MemberCardTypeID = mallcard.CardTypeID
                        UserID = myUID,
                        OpenID = addmember.OauthID,
                    };
                    if (membercardconfig != null)
                    {
                        long myCode;
                        if (long.TryParse(membercardconfig.Code, out myCode))
                        {
                            updateRequest.MemberCardTypeID = myCode;
                            updateRequest.GraderecordRemark = "UserClient接口调用修改";
                        }
                    }
                    await Mc.CRM.Service.Client.APIClient.GetInstance.UpdateMemberAsync(updateRequest);


                    //更新userinfo
                    var binduserinfo = kvp.Value;//res.Values.FirstOrDefault(t => t.Remark1 == mallcard.RefID);
                    if (binduserinfo != null && binduserinfo.ID != 0)
                    {
                        await userinfoRepo.UpdateOneAsync(t => t.ID == binduserinfo.ID, binduserinfo, writeConcern: WriteConcern.Acknowledged);
                    }
                    else
                    {
                        binduserinfo.UID = mallcard.UID;
                        await userinfoRepo.InsertAsync(binduserinfo, writeConcern: WriteConcern.Acknowledged);
                    }

                    return resBaseModel;
                }
            }
            else
            {
                string userinfoStr = "";
                var userinfo = await userInfoRepo.GetAsync(t => t.UID == mallcard.UID, readPreference: ReadPreference.PrimaryPreferred);
                if (userinfo != null)
                {
                    userinfoStr = Newtonsoft.Json.JsonConvert.SerializeObject(userinfo);
                }
                //addmember.Business
                //string userinfostr = "{\"Gender\":\"" + thmallcard.Gender + "\",\"Business\":\"" + addmember.Business + "\",\"Address\":\"" + thmallcard.Address + "\",\"Email\":\"" + thmallcard.Email + "\",\"Birthday\":\"" + thmallcard.Birthday + "\",\"IDNum\":\"" + thmallcard.IDCard + "\",\"UserName\":\"" + thmallcard.UserName + "\"}";
                RegisterRequest insertRegisterRequest = new RegisterRequest
                {
                    MallID = mallcard.MallID,
                    Mobile = mallcard.Mobile,
                    DataSource = (CRM.Enum.DataSource?)mallcard.DataSource,
                    OpenID = addmember.OauthID,
                    SNSType = (CRM.Enum.SNSType)SNSType.WeiXin,
                    UserInfo = userinfoStr
                };

                if (mallcard.CardTypeID != null && mallcard.CardTypeID > 0)
                {
                    var membercardconfig = await memberCardConfigRepo.GetAsync(t => t.MallID == mallcard.MallID && t.ID == mallcard.CardTypeID.Value && t.Status == Status.Normal);
                    long myGroupCardTypeID;
                    if (membercardconfig != null && long.TryParse(membercardconfig.Code, out myGroupCardTypeID))
                    {
                        insertRegisterRequest.MemberCardConfigID = myGroupCardTypeID;
                    }
                }

                //指定卡号
                if (!string.IsNullOrEmpty(addmember.CardNo))
                {
                    insertRegisterRequest.CardNo = addmember.CardNo;
                }

                var result = await Mc.CRM.Service.Client.APIClient.GetInstance.RegisterAsync(insertRegisterRequest);

                if (result.Code == 1)
                {
                    #region 生成mallcard及触发走发布订阅完成

                    #endregion
                    return resBaseModel;

                }
                else
                {
                    resBaseModel.DStatus = result.Code;
                    resBaseModel.Message = result.Message;
                    try
                    {
                        Loger.GetInstance.LogBiz(mallcard.MallID, mallcard.UID, "注册开卡", $"CRM2开卡失败：开卡接口返回失败，Code={result.Code}，Message={result.Message}", mallcard.Mobile);
                    }catch{}
                }
            }

            return resBaseModel;
        }

        #endregion

        #region 修改积分

        /// <summary>
        /// 修改积分
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="userid"></param>
        /// <param name="bonus"></param>
        /// <param name="password"></param>
        /// <param name="bonusAction"></param>
        /// <param name="reason"></param>
        /// <param name="refID"></param>
        /// <param name="cost"></param>
        /// <param name="other"></param>
        /// <param name="shopName"></param>
        /// <param name="businessSourceID"></param>
        /// <param name="businessSourceData"></param>
        /// <returns></returns>
        public async Task<BonusUpdateDModel> UpdateBonus(long mallid, long userid, double bonus, string password, BonusAction bonusAction, string reason = "", string refID = "", double cost = 0, string other = "", string shopName = "", int businessSourceID = 0, string businessSourceData = "", bool isAsynchronous = false, DateTime? BonusTime = null, long creatorID = 0, string creator = "", DateTime? bonusClearTime = null, string oriRefID_Revoke = "")
        {
            BonusUpdateDModel res = new BonusUpdateDModel();
            var mallcard = await mallCardRepo.GetAsync(t => t.MallID == mallid && t.UID == userid && t.Status == Status.Normal && t.IsBindUser == true, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
            if (mallcard == null || mallcard.Status != Status.Normal)
            {
                res.DStatus = CodeEnum.MallCardIsNull.GetValue();
                res.Message = CodeEnum.MallCardIsNull.GetDesc();
                return res;
            }

            int resCode = 0;
            string resMessage = "";

            Mc.CRM.Enum.BonusAction bac = (Mc.CRM.Enum.BonusAction)(bonusAction);

            //修改第三方积分
            //var result = MallCardHelper.MallCardOutSideHelper.ModifyUserBonus(mallid, bonus, reason, cost, MallCardHelper.QueryType.CardNo, mallcard.RefID, userid, bonusAction: bac, TradeSerialNo: refID);
            ModifyMemberBonusResponse result = new ModifyMemberBonusResponse();
            try
            {
                long myUID;
                if (!long.TryParse(mallcard.RefID, out myUID))
                {
                    myUID = 0;
                }
                ModifyMemberBonusRequest myBonusRequest = new ModifyMemberBonusRequest
                {
                    UserID = myUID,
                    RefID = refID,
                    MallID = mallid,
                    Bonus = bonus,
                    BonusTime = BonusTime,
                    Reason = reason,
                    BonusAction = bac,
                    Creator = creator,
                    CreatorID = creatorID,
                    BusinessSourceID = businessSourceID,
                    BusinessSourceData = businessSourceData

                };
                result = await Mc.CRM.Service.Client.APIClient.GetInstance.ModifyMemberBonusAsync(myBonusRequest);

            }
            catch (Exception ex)
            {
                result.Code = Mc.Mall.Code.CodeEnum.TimeOut.GetValue();
                result.Message = ex.Message;
            }

            resCode = result.Code;
            resMessage = result.Message;
            long cardTypeID = 0;
            //成功或者11(风控中心待审核)
            if (resCode == 1 || resCode == 11)
            {
                //获取返回的积分前会员等级
                if (result.Data != null && result.Data.CardTypeID > 0)
                {
                    var memecc = await memberCardConfigRepo.GetAsync(t => t.MallID == mallid && t.Code == result.Data.CardTypeID.ToString() && t.Status == Mall.Enum.Status.Normal);
                    if (memecc != null)
                    {
                        cardTypeID = memecc.ID;
                    }
                }
                res.CardTypeID = cardTypeID;
                try
                {
                    //查询实时积分
                    //var bonusresult = MallCardHelper.MallCardOutSideHelper.QueryUserBonus(mallid, MallCardHelper.QueryType.CardNo, mallcard.RefID);
                    var bonusresult = await Mc.CRM.Service.Client.APIClient.GetInstance.GetMemberAsync(new GetMemberRequest
                    {
                        MallID = mallid,
                        Mobile = mallcard.Mobile
                    });
                    if (bonusresult.Code == 1)
                    {
                        var currentbonus = bonusresult.Data.Bonus;
                        Mc.ClientUser.Entity.MallCard curmallcard = null;
                        UpdateDefinition<Mc.ClientUser.Entity.MallCard> update = null;
                        update = MallCardRepo.Update.Set(x => x.Bonus, currentbonus).Inc(x => x.TotalBonus, bonus).Set("UpdateTime", DateTime.Now);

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

                        //var malllist = await mallRepo.GetListAsync(g => g.SubGroupID == mallobj.SubGroupID && g.Status == Status.Normal, includeFieldExp: p => new { p.ID });
                        //List<long> listMallIdList = malllist.Select(s => s.ID).ToList();
                        if (listMallIDBonus.Count > 1)
                        {
                            await mallCardRepo.UpdateManyAsync(t => listMallIDBonus.Contains(t.MallID) && t.UID == mallcard.UID && t.IsBindUser == true && t.Status == Status.Normal, update);
                            //curmallcard = await mallCardRepo.GetAsync(t => t.ID == mallcard.ID, readPreference: ReadPreference.PrimaryPreferred);
                            //mallcard.TotalBonus += bonus;
                            curmallcard = mallcard;
                            curmallcard.Bonus = currentbonus;
                        }
                        else
                        {
                            curmallcard = await mallCardRepo.FindOneAndUpdateAsync(t => t.ID == mallcard.ID, update);
                        }

                        if (curmallcard != null)
                        {
                            mallcard.Bonus = curmallcard.Bonus;
                        }

                        //成功发发布订阅&&模板推送
                        if (resCode == 1)
                        {
                            #region 消息及事件推送-crm2.0 saas 走crm事件订阅
                            #endregion
                        }
                        else
                        {
                            res.DStatus = resCode;
                            res.Message = resMessage;
                        }

                        mallcard.Bonus = currentbonus;
                        mallcard.TotalBonus += bonus;
                    }
                }
                catch (Exception ex)
                {

                }
            }
            else if (resCode == -1)
            {
                res.DStatus = CodeEnum.TimeOut.GetValue();
                res.Message = resMessage;
            }
            else
            {
                res.DStatus = resCode;
                res.Message = resMessage;
            }
            res.MallCard = mallcard;
            return res;
        }

        #endregion

        public async Task<bool> AddBonusHistory(BonusHistoryUser bonusHistoryUser)
        {
            return false;
        }

        #region 查询积分历史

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
            var mallcard = await mallCardRepo.GetAsync(t => t.MallID == mallid && t.UID == userid && t.IsBindUser == true && t.Status == Mall.Enum.Status.Normal);
            if (mallcard == null)
            {
                return res;
            }
            //
            //var result = MallCardHelper.MallCardOutSideHelper.QueryBonusList(mallid, MallCardHelper.QueryType.CardNo, mallcard.RefID, PageIndex: pageindex, PageSize: pagesize);
            GetBonusHistoryListResponse result = new GetBonusHistoryListResponse();
            try
            {
                long myUID;
                if (!long.TryParse(mallcard.RefID, out myUID))
                {
                    myUID = 0;
                }
                result = await Mc.CRM.Service.Client.APIClient.GetInstance.GetBonusHistoryListAsync(new GetBonusHistoryListRequest
                {
                    MallID = mallid,
                    //QueryType = MVip.Code.Enum.QueryType.CardNo,
                    //Query = mallcard.RefID,
                    PageIndex = pageindex,
                    PageSize = pagesize,
                    UserID = myUID,
                    BonusStartTime = bonusStartTime,
                    BonusEndTime = bonusEndTime
                });
            }
            catch (Exception ex)
            {
                return res;
            }

            if (result.Code == 1)
            {
                if (result.Data != null)
                {
                    res.Bonus = result.Data.Bonus;
                    res.ActiveBonus = result.Data.ActiveBonus;

                    //更新积分值
                    mallcard.Bonus = result.Data.Bonus;
                    await mallCardRepo.UpdateOneAsync(t => t.ID == mallcard.ID, MallCardRepo.Update.Set("Bonus", mallcard.Bonus));
                    if (result.Data.BonusHistoryList != null && result.Data.BonusHistoryList.Count > 0)
                    {
                        foreach (var t in result.Data.BonusHistoryList)
                        {
                            var shopname = (string.IsNullOrEmpty(t.ShopName) ? "" : t.ShopName);
                            //var productname = (string.IsNullOrEmpty(t.ProductName) ? "" : (string.IsNullOrEmpty(shopname) ? t.ProductName : ("-" + t.ProductName)));
                            res.BonusHistoryList.Add(new BonusHistoryDModel()
                            {
                                MallName = t.MallName,
                                Bonus = t.Bonus,
                                BonusType = !string.IsNullOrWhiteSpace(t.Desc) ? t.Desc : t.BonusType,
                                BonusTime = t.BonusTime,
                                Desc = shopname,
                                //BonusHistoryID = t.TransactionNo,
                                BonusHistoryID = t.BonusHistoryID,
                                Remark1 = t.TransactionNo,
                                Remark2 = t.ShopName,
                                Remark3 = t.Amount == 0 ? "" : t.Amount.ToString(),
                                Remark4 = (t.TradeTime.HasValue ? t.TradeTime.Value.ToString("yyyy-MM-dd HH:mm:ss") : ""),
                                TotalAmount = t.TotalAmount,
                                PromotionAmount = t.PromotionAmount
                            });
                        }
                    }
                }
            }

            return res;
        }

        #endregion

        #region 会员
        public async Task<List<MemberCardConfig>> GetMemberCardConfigList(long? mallID)
        {
            var memberCardConfigList = await memberCardConfigRepo.GetList(mallID);
            return memberCardConfigList;
        }

        public async Task<MemberCardConfig> GetMemberCardConfig(long id)
        {
            var membercardconfig = await memberCardConfigRepo.GetAsync(x => x.ID == id);
            return membercardconfig;
        }
        #endregion

        #region 查询用户真实积分
        /// <summary>
        /// 查询用户真实积分
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="userid"></param>
        /// <returns></returns>
        public async Task<double> GetUserRealBonus(long mallid, long userid)
        {
            try
            {
                var mallcard = await mallCardRepo.GetAsync(t => t.UID == userid && t.MallID == mallid && t.Status == Status.Normal && t.IsBindUser == true);
                Mc.CRM.Service.ContractModel.GetMemberRequest request = new GetMemberRequest
                {
                    MallID = mallid,
                    Mobile = mallcard.Mobile
                };
                var res = await Mc.CRM.Service.Client.APIClient.GetInstance.GetMemberAsync(request);

                if (res.Code == 1 && res.Data != null)
                {
                    var mmc = res.Data;
                    var membercardconfiglist = await memberCardConfigRepo.GetListAsync(t => t.MallID == mallid && t.Status == Status.Normal);
                    var memecc = membercardconfiglist != null ? membercardconfiglist.FirstOrDefault(t => t.Code == mmc.MemberCardTypeID.ToString()) : null;

                    Dictionary<string, string> userinfoDic = new Dictionary<string, string>();
                    if (!string.IsNullOrWhiteSpace(mmc.UserInfo))
                    {
                        JToken jodetail = JToken.Parse(mmc.UserInfo);

                        foreach (JProperty jp in jodetail)
                        {
                            var k = jp.Name;
                            var v = jp.Value.ToString();
                            if (!userinfoDic.Keys.Contains(k))
                            {
                                userinfoDic.Add(k, v);
                            }
                        }
                    }

                    DateTime? dtBirthday = null;
                    if (userinfoDic.ContainsKey("Birthday"))
                    {
                        DateTime dtBirthday1;
                        if (DateTime.TryParse(userinfoDic["Birthday"], out dtBirthday1))
                        {
                            dtBirthday = dtBirthday1;
                        }
                    }

                    mallcard.Address = userinfoDic.ContainsKey("Address") ? userinfoDic["Address"] : "";
                    mallcard.Birthday = dtBirthday;
                    mallcard.UserName = userinfoDic.ContainsKey("UserName") ? userinfoDic["UserName"] : "";
                    //mallcard.CardLevel = memecc != null ? memecc.CardLevel : 0;
                    mallcard.CardTypeID = memecc != null ? memecc.ID : 0;
                    mallcard.CardTitle = memecc != null ? memecc.Title : "";
                    mallcard.RefID = mmc.UserID.ToString();
                    mallcard.CardNo = mmc.CardNO;
                    mallcard.UpdateTime = DateTime.Now;
                    mallcard.SyncTime = DateTime.Now;
                    mallcard.Bonus = mmc.Bonus;
                }

                await mallCardRepo.UpdateOneAsync(t => t.ID == mallcard.ID, mallcard);
                return mallcard.Bonus;
            }
            catch (Exception e)
            {
                return 0;
            }

        }
        #endregion

        public async Task<CodeDModel> GetCode(long mallID, string cardNo, string mobile, string refID, long uid = 0)
        {
            CodeDModel model = new Model.CodeDModel() { BarCode = cardNo, QrCode = cardNo, };
            return model;
        }

        public bool IsThirdCRM()
        {
            return false;
        }

        public async Task<int> CRMType(long mallID)
        {
            var mallcardsetting = await mallCardSettingRepo.GetAsync(t => t.MallID == mallID);
            if (mallcardsetting != null)
            {
                return mallcardsetting.CRMType;
            }
            else
            {
                return 3;
            }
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

        public Task<BonusRollbackDModel> BonusRollback(long mallID, long UID, string TradeSerialNo, BonusAction BonusAction)
        {
            throw new System.NotImplementedException();
        }

        public async Task<BonusClearDModel> BonusClear(long mallID, long UID)
        {
            BonusClearDModel model = new BonusClearDModel();
            var mallCard = await mallCardRepo.GetAsync(t => t.MallID == mallID && t.UID == UID && t.Status != Status.Deleted && t.IsBindUser == true);
            if (mallCard != null)
            {
                long myUserID;
                if (long.TryParse(mallCard.RefID, out myUserID))
                {
                    var res = await CRM.Service.Client.APIClient.GetInstance.GetUserExpiredBounsAsync(new UserExpiredBounsRequest
                    {
                        MallID = mallID,
                        UserID = myUserID
                    });
                    if (res.Code == 1)
                    {
                        model.DStatus = 1;
                        model.Message = res.Message;
                        model.ClearBonus = res.Data.Bonus;
                        model.RealClearTime = model.ClearTime = res.Data.ClearTime;

                        //2021-5-19 返回实际清零时间不做时间加减
                        //if (model.ClearTime > DateTime.MinValue)
                        //{
                        //    //显示清零时间减一天
                        //    model.ClearTime = model.ClearTime.AddDays(-1);
                        //}
                        if (res.Data.ExpiredBounsDetails?.Count > 0)
                        {
                            model.ExpiredBounsDetails = new List<Model.ExpiredBounsDetail>();
                            res.Data.ExpiredBounsDetails.ForEach(t => model.ExpiredBounsDetails.Add(new Model.ExpiredBounsDetail()
                            {
                                ClearTime = t.ClearTime,
                                Bonus = t.Bonus
                            }));
                        }
                        return model;
                    }
                    else
                    {
                        model.DStatus = 0;
                        model.Message = res.Message;
                        return model;
                    }
                }
                else
                {
                    model.DStatus = 0;
                    model.Message = "mp用户和集团crm用户没有建立映射关系";
                    return model;
                }
            }
            else
            {
                model.DStatus = 0;
                model.Message = "会员不存在";
            }
            return model;
        }

        public async Task RegisterPotentialUser(long mallID, string openID)
        {
            //throw new System.NotImplementedException();
        }

        #region 获取升级到目标卡条件

        public async Task<GradeMarginConditionModelResponse> GetMallCardUpCondition(long mallID, long userID, string refID)
        {
            GradeMarginConditionModelResponse res = new GradeMarginConditionModelResponse();
            res.Data = new Mc.ClientUser.Service.ContractModel.GradeMarginConditionModel();
            res.Data.GradeConditionList = new List<Service.ContractModel.GradeConditionModel>();

            string myRefID = string.Empty;

            if (string.IsNullOrEmpty(refID))
            {
                var mallcard1 = await mallCardRepo.GetAsync(x => x.MallID == mallID && x.UID == userID && x.Status == Status.Normal && x.IsBindUser == true, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
                if (mallcard1 == null)
                {
                    res.Code = CodeEnum.ParamsError.GetValue();
                    res.Message = "参数异常";
                    return res;
                }

                myRefID = mallcard1.RefID;

            }
            else
            {
                myRefID = refID;
            }

            long tUser = 0;
            if (!long.TryParse(myRefID, out tUser))
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = "参数异常";
                return res;
            }

            try
            {
                var response = await Mc.CRM.Service.Client.APIClient.GetInstance.GetMallCardUpConditionAsync(new Mc.CRM.Service.ContractModel.GradeMarginConditionModelRequest
                {
                    MallID = mallID,
                    UserID = tUser
                });
                if (response.Code == 1)
                {
                    if (response.Data != null)
                    {
                        var membercardconfiglist = await memberCardConfigRepo.GetListAsync(t => t.MallID == mallID && t.Status == Status.Normal);
                        MemberCardConfig positionMemberCardConfig = null;
                        if (response.Data.MemberCardID > 0)
                        {
                            positionMemberCardConfig = membercardconfiglist.FirstOrDefault(t => t.Code == response.Data.MemberCardID.ToString());
                        }
                        MemberCardConfig currentMemberCardConfig = null;
                        if (response.Data.CurrentMemberCardID > 0)
                        {
                            currentMemberCardConfig = membercardconfiglist.FirstOrDefault(t => t.Code == response.Data.CurrentMemberCardID.ToString());
                        }

                        res.Data.MemberCardID = positionMemberCardConfig != null ? positionMemberCardConfig.ID : 0;
                        res.Data.MemberCardName = positionMemberCardConfig != null ? positionMemberCardConfig.Title : "";
                        res.Data.CurrentMemberCardID = currentMemberCardConfig != null ? currentMemberCardConfig.ID : 0;
                        res.Data.CurrentMemberCardName = currentMemberCardConfig != null ? currentMemberCardConfig.Title : "";

                        //res.Data.MemberCardID = response.Data.MemberCardID <= 0 ? response.Data.MemberCardID : (membercardconfiglist.FirstOrDefault(f => f.Code == response.Data.MemberCardID.ToString())?.ID ?? 0);
                        //res.Data.MemberCardName = response.Data.MemberCardName;
                        //res.Data.CurrentMemberCardID = response.Data.CurrentMemberCardID <= 0 ? response.Data.CurrentMemberCardID : (membercardconfiglist.FirstOrDefault(f => f.Code == response.Data.CurrentMemberCardID.ToString())?.ID ?? 0);//response.Data.CurrentMemberCardID;
                        //res.Data.CurrentMemberCardName = response.Data.CurrentMemberCardName;

                        if (response.Data.GradeConditionList != null)
                        {
                            string srcDataString = Newtonsoft.Json.JsonConvert.SerializeObject(response.Data.GradeConditionList);
                            var objList = Newtonsoft.Json.JsonConvert.DeserializeObject<List<Service.ContractModel.GradeConditionModel>>(srcDataString);
                            res.Data.GradeConditionList = objList;
                        }
                    }
                }
                else
                {
                    res.Code = response.Code;
                    res.Message = response.Message;
                }
            }
            catch (Exception ex)
            {
                res.Code = CodeEnum.TimeOut.GetValue();
                res.Message = CodeEnum.TimeOut.GetDesc();
            }

            return res;
        }


        #endregion

        #region 获取升降级规则列表

        public async Task<Mc.ClientUser.Service.ContractModel.GradeChangeRuleV2CModelResponse> GetGradeChangeRuleV2List(long mallID, long userID)
        {
            Mc.ClientUser.Service.ContractModel.GradeChangeRuleV2CModelResponse res = new Mc.ClientUser.Service.ContractModel.GradeChangeRuleV2CModelResponse();
            res.Data = new List<Mc.ClientUser.Service.ContractModel.GradeChangeRuleV2CModel>();

            //var mallcard1 = await mallCardRepo.GetAsync(x => x.MallID == mallID && x.UID == userID && x.Status == Status.Normal && x.IsBindUser == true, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
            //if (mallcard1 == null)
            //{
            //    res.Code = CodeEnum.ParamsError.GetValue();
            //    res.Message = "参数异常";
            //    return res;
            //}
            try
            {
                var response = await Mc.CRM.Service.Client.APIClient.GetInstance.GetGradeChangeRuleV2ListAsync(new Mc.CRM.Service.ContractModel.GradeChangeRuleV2CModelRequest
                {
                    MallID = mallID,
                    //UserID = long.Parse(mallcard1.RefID)

                });
                if (response.Code == 1)
                {
                    List<Mc.ClientUser.Service.ContractModel.GradeChangeRuleV2CModel> listResponse = new List<Mc.ClientUser.Service.ContractModel.GradeChangeRuleV2CModel>();
                    if (response.Data?.Count > 0)
                    {
                        var membercardconfiglist = await memberCardConfigRepo.GetListAsync(t => t.MallID == mallID && t.Status == Status.Normal);
                        foreach (var grade2 in response.Data)
                        {
                            List<Mc.ClientUser.Service.ContractModel.GradeCondition> listGradeCondition = new List<Mc.ClientUser.Service.ContractModel.GradeCondition>();
                            if (grade2.GradeConditionList?.Count > 0)
                            {
                                foreach (var gradeCondition2 in grade2.GradeConditionList)
                                {
                                    listGradeCondition.Add(new Mc.ClientUser.Service.ContractModel.GradeCondition
                                    {
                                        ConditionValue = gradeCondition2.ConditionValue,
                                        DeGradeCondition = (Mc.ClientUser.Enum.DeGradeCondition)gradeCondition2.DeGradeCondition,
                                        DeGradeTimeCondition = (Mc.ClientUser.Enum.DeGradeTimeCondition)gradeCondition2.DeGradeTimeCondition,
                                        GradeTimeYearCondition = (Mc.ClientUser.Enum.GradeYearCondition)gradeCondition2.GradeTimeYearCondition,
                                        UpGradeCondition = (Mc.ClientUser.Enum.UpGradeCondition)gradeCondition2.UpGradeCondition,
                                        UpGradeTimeCondition = (Mc.ClientUser.Enum.UpGradeTimeCondition)gradeCondition2.UpGradeTimeCondition,
                                    });
                                }
                            }

                            var currentCard = membercardconfiglist.FirstOrDefault(f => f.Code == grade2.CurrentMemberCardConfigID.ToString());
                            var posotionCard = membercardconfiglist.FirstOrDefault(f => f.Code == grade2.PositionMemberCardConfigID.ToString());
                            listResponse.Add(new Mc.ClientUser.Service.ContractModel.GradeChangeRuleV2CModel
                            {
                                CurrentMemberCardConfigID = currentCard != null ? currentCard.ID : 0,
                                CurrentMemberCardConfigTitle = currentCard != null ? currentCard.Title : "",
                                GradeConditionList = listGradeCondition,
                                GradeType = (Mc.ClientUser.Enum.GradeType)grade2.GradeType,
                                PositionCardLevel = posotionCard != null ? (Mc.ClientUser.Enum.CardLevel)posotionCard.CardLevel : 0,
                                PositionMemberCardConfigID = posotionCard != null ? posotionCard.ID : 0,
                                PositionMemberCardConfigTitle = posotionCard != null ? posotionCard.Title : "",
                                MallID = mallID,
                            });
                        }
                    }
                    res.Data = listResponse;
                }
                else
                {
                    res.Code = response.Code;
                    res.Message = response.Message;
                }
            }
            catch (Exception ex)
            {
                res.Code = CodeEnum.TimeOut.GetValue();
                res.Message = CodeEnum.TimeOut.GetDesc();
            }

            return res;
        }

        #endregion

        #region 获取商场会员卡相关配置

        /// <summary>
        /// 获取商场会员卡相关配置
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<Mc.ClientUser.Service.ContractModel.MallCardSettingResponse> GetMallCardSettingAsync(long mallID)
        {
            Mc.ClientUser.Service.ContractModel.MallCardSettingResponse res = new Mc.ClientUser.Service.ContractModel.MallCardSettingResponse();
            res.Data = null;
            try
            {
                var response = await Mc.CRM.Service.Client.APIClient.GetInstance.GetMallCardSettingAsync(new Mc.CRM.Service.ContractModel.MallCardSettingCModelRequest
                {
                    MallID = mallID
                });
                if (response.Code == 1)
                {
                    if (response.Data != null)
                    {
                        res.Data = new Mc.ClientUser.Service.ContractModel.MallCardSettingCModel
                        {
                            RequiredFieldsList = string.IsNullOrEmpty(response.Data.RequiredFieldsList) ? new List<Mc.ClientUser.Service.ContractModel.MallCardFieldsSettingCModel>() : Newtonsoft.Json.JsonConvert.DeserializeObject<List<Mc.ClientUser.Service.ContractModel.MallCardFieldsSettingCModel>>(response.Data.RequiredFieldsList),
                            ProfileFieldsList = string.IsNullOrEmpty(response.Data.ProfileFieldsList) ? new List<Mc.ClientUser.Service.ContractModel.MallCardFieldsSettingCModel>() : Newtonsoft.Json.JsonConvert.DeserializeObject<List<Mc.ClientUser.Service.ContractModel.MallCardFieldsSettingCModel>>(response.Data.ProfileFieldsList),
                            MustFieldsList = string.IsNullOrEmpty(response.Data.MustFieldsList) ? new List<Mc.ClientUser.Service.ContractModel.MallCardFieldsSettingCModel>() : Newtonsoft.Json.JsonConvert.DeserializeObject<List<Mc.ClientUser.Service.ContractModel.MallCardFieldsSettingCModel>>(response.Data.MustFieldsList),
                            IsCardAutoUpgrade = response.Data.IsCardAutoUpgrade,
                            IsCardAutoDegrade = response.Data.IsCardAutoDegrade,
                            ID = response.Data.ID.ToString(),
                            FiscalStartMonth = response.Data.FiscalStartMonth
                        };
                    }
                }
                else
                {
                    res.Code = response.Code;
                    res.Message = response.Message;
                }
            }
            catch (Exception ex)
            {
                res.Code = CodeEnum.TimeOut.GetValue();
                res.Message = CodeEnum.TimeOut.GetDesc();
            }

            return res;
        }

        public async Task<bool> LoginOffMallCard(long mallid, long userid, long loginofftype, Mc.ClientUser.Enum.UserLoginOffWays userLoginOffWays, string remarks, long creatorID = 0, string creator = "")
        {
            var mallcard = await mallCardRepo.GetAsync(t => t.MallID == mallid && t.UID == userid && t.Status == Status.Normal && t.IsBindUser == true);
            if (mallcard != null)
            {
                //注销云集团crm会员
                long refid = 0;
                if (long.TryParse(mallcard.RefID, out refid))
                {
                    await Mc.CRM.Service.Client.APIClient.GetInstance.LogOfMemberAsync(new LogOfMemberRequest()
                    {
                        MallID = mallcard.MallID,
                        UserID = refid,
                        LoginOffType = (int)loginofftype,
                        UserLoginOffWays = (Mc.CRM.Enum.UserLoginOffWays)userLoginOffWays,
                        Remarks = remarks
                    });
                }
            }
            else
            {
                //获取用户商场下非删除的会员卡集合
                var mallCardList = await mallCardRepo.GetListAsync(t => t.MallID == mallid && t.UID == userid && t.Status != Status.Deleted);
                if (mallCardList?.Count > 0)
                {
                    foreach (var item in mallCardList)
                    {
                        //注销云集团crm会员
                        long refid = 0;
                        if (long.TryParse(item.RefID, out refid))
                        {
                            await Mc.CRM.Service.Client.APIClient.GetInstance.LogOfMemberAsync(new LogOfMemberRequest()
                            {
                                MallID = mallid,
                                UserID = refid,
                                LoginOffType = (int)loginofftype,
                                UserLoginOffWays = (Mc.CRM.Enum.UserLoginOffWays)userLoginOffWays,
                                Remarks = remarks
                            });
                        }
                    }
                }
            }

            //注销本地会员
            return await LoginOffGroupMallCard(mallid, userid, loginofftype, userLoginOffWays, true, remarks, creatorID, creator);
        }

        public async Task<ModifyVipBonusRevokeResponse> ModifyVipBonusRevoke(ModifyVipBonusRevokeRequest request)
        {
            ModifyVipBonusRevokeResponse res = new ModifyVipBonusRevokeResponse();
            var mallCard = await mallCardRepo.GetAsync(t => t.MallID == request.MallID && t.Status == Status.Normal && t.IsBindUser == true && t.UID == request.UserID);
            if (mallCard == null)
            {
                res.Code = -1;
                res.Message = "mallcoo会员不存在";
                return res;
            }
            long myUserID;
            if (string.IsNullOrWhiteSpace(mallCard.RefID) || !long.TryParse(mallCard.RefID, out myUserID))
            {
                res.Code = 0;
                res.Message = "mp用户和集团crm用户没有建立映射关系";
                return res;
            }

            Mc.CRM.Enum.BonusAction bac = (Mc.CRM.Enum.BonusAction)(request.BonusAction);
            BonusAction? rollbcBonusAction = GetRollBackBonusAction(request.BonusAction);
            var rollbackres = await Mc.CRM.Service.Client.APIClient.GetInstance.BonusRollBackAsync(new BonusRollBackRequest()
            {
                MallID = request.MallID,
                BonusAction = bac,
                RefID = request.RefID,
                RollBackRefID = request.RollBackRefID,
                UserID = myUserID,
                BusinessSourceID = request.BusinessSourceID,
                BusinessSourceData = request.BusinessSourceData,
                Bonus = request.Bonus,
                Reason = request.Reason,
                Other = request.Other
            });
            if (rollbackres.Data != null)
            {
                res.Data = new ModifyVipBonusRevokeModel();
                res.Data.GetBonus = rollbackres.Data.Bonus;

                res.Data.RollBackBonusAction = rollbcBonusAction;
                res.Data.Bonus = rollbackres.Data.Bonus;
                res.Data.GetBonus = rollbackres.Data.GetBonus;// - request.Bonus;
                res.Data.MallCardID = mallCard.ID;
                res.Data.CardNo = mallCard.CardNo;
                res.Data.Mobile = mallCard.Mobile;
                res.Data.MallCardRefID = mallCard.RefID;
            }
            res.Code = rollbackres.Code;
            res.Message = rollbackres.Message;
            return res;
            //ModifyVipBonusRevokeResponse res = new ModifyVipBonusRevokeResponse();

            //var bhu = await bonushistoryuserrep.GetAsync(t => t.MallID == request.MallID && t.BonusAction == request.BonusAction && t.RefID == request.RefID);
            //if (bhu == null)
            //{
            //    res.Code = BonusCodeEnum.BonusRollBackNotExist.GetValue();
            //    res.Message = BonusCodeEnum.BonusRollBackNotExist.GetDesc();
            //    return res;
            //}
            //BonusAction? rollbcBonusAction = GetRollBackBonusAction(bhu.BonusAction);
            //if (!rollbcBonusAction.HasValue)
            //{
            //    res.Code = -1;
            //    res.Message = "当前积分类型不支持回滚";
            //    return res;
            //}
            ////更改积分
            //var updatebonusresult = await UpdateBonus(request.MallID, request.UserID, -bhu.Bonus, "", rollbcBonusAction.Value, refID: request.RollBackRefID, businessSourceID: request.BusinessSourceID, businessSourceData: request.BusinessSourceData);
            //if (updatebonusresult.DStatus == 1)
            //{
            //    res.Data = new ModifyVipBonusRevokeModel();
            //    res.Data.Bonus = updatebonusresult.MallCard.Bonus;
            //    res.Data.RollBackBonusAction = rollbcBonusAction;
            //    res.Data.GetBonus = -bhu.Bonus;
            //    res.Data.MallCardID = updatebonusresult.MallCard.ID;
            //    res.Data.CardNo = updatebonusresult.MallCard.CardNo;
            //    res.Data.Mobile = updatebonusresult.MallCard.Mobile;
            //}
            //else
            //{
            //    res.Code = updatebonusresult.DStatus;
            //    res.Message = updatebonusresult.Message;
            //}
            //return res;
        }

        #endregion

        #region 获取会员等级变更记录信息
        /// <summary>
        /// 获取会员等级变更记录信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<Mc.ClientUser.Service.ContractModel.GetGradeRecordResponse> GetGradeRecord(long mallID, long userID)
        {
            Mc.ClientUser.Service.ContractModel.GetGradeRecordResponse res = new Mc.ClientUser.Service.ContractModel.GetGradeRecordResponse();
            var mallcard = await mallCardRepo.GetAsync(t => t.MallID == mallID && t.UID == userID && t.IsBindUser == true && t.Status == Mall.Enum.Status.Normal);
            if (mallcard == null)
            {
                res.Code = CodeEnum.MallCardIsNull.GetValue();
                res.Message = CodeEnum.MallCardIsNull.GetDesc();
                return res;
            }

            try
            {
                long myUID;
                if (!long.TryParse(mallcard.RefID, out myUID))
                {
                    myUID = 0;
                }

                var response = await Mc.CRM.Service.Client.APIClient.GetInstance.GetGradeRecordAsync(new CRM.Service.ContractModel.GetGradeRecordRequest()
                {
                    MallID = mallID,
                    UserID = myUID
                });

                if (response.Code != 1)
                {
                    res.Code = response.Code;
                    res.Message = response.Message;
                    return res;
                }

                if (response.Data != null && response.Data.Count > 0)
                {
                    res.Data = new List<Service.ContractModel.GradeRecordCModel>();
                    foreach (var item in response.Data)
                    {
                        var beforeMcc = await memberCardConfigRepo.GetAsync(t => t.MallID == mallID && t.Status == Mall.Enum.Status.Normal && t.Code == item.CardTypeBeforeID.ToString());
                        var afterMcc = await memberCardConfigRepo.GetAsync(t => t.MallID == mallID && t.Status == Mall.Enum.Status.Normal && t.Code == item.CardTypeAfterID.ToString());
                        res.Data.Add(new Service.ContractModel.GradeRecordCModel()
                        {
                            UserID = mallcard.UID,
                            CardNo = mallcard.CardNo,
                            MallCardID = mallcard.ID,
                            ConsumeBonusID = item.ConsumeBonusID,
                            Mobile = mallcard.Mobile,
                            GradeType = (Mc.ClientUser.Enum.GradeType)item.GradeType,
                            TitleAfter = afterMcc != null ? afterMcc.Title : "",
                            TitleBefore = beforeMcc != null ? beforeMcc.Title : "",
                            CardTypeAfterID = afterMcc != null ? afterMcc.ID : 0,
                            CardTypeBeforeID = beforeMcc != null ? beforeMcc.ID : 0,
                            IsHandadjustment = item.IsHandadjustment,
                            Bonus = item.Bonus,
                            CreateTime = item.CreateTime,
                            Remark = item.Remark,
                            GradeChangeRuleID = item.GradeChangeRuleID,
                            GradeChangeType = (item.GradeChangeType.HasValue ? (Mc.ClientUser.Enum.GradeChangeType)item.GradeChangeType : 0)
                        });
                    }
                    //response.Data.ForEach(t =>
                    //{
                    //    res.Data.Add(new Service.ContractModel.GradeRecordCModel()
                    //    {
                    //        UserID = t.UserID,
                    //        CardNo = t.CardNo,
                    //        MallCardID = t.MallCardID,
                    //        ConsumeBonusID = t.ConsumeBonusID,
                    //        Mobile = t.Mobile,
                    //        GradeType = (Mc.ClientUser.Enum.GradeType)t.GradeType,
                    //        TitleAfter = t.TitleAfter,
                    //        TitleBefore = t.TitleBefore,
                    //        CardTypeAfterID = t.CardTypeAfterID,
                    //        CardTypeBeforeID = t.CardTypeBeforeID,
                    //        IsHandadjustment = t.IsHandadjustment,
                    //        Bonus = t.Bonus,
                    //        CreateTime = t.CreateTime,
                    //        Remark = t.Remark,
                    //        GradeChangeRuleID = t.GradeChangeRuleID,
                    //        GradeChangeType = (t.GradeChangeType.HasValue ? (Mc.ClientUser.Enum.GradeChangeType)t.GradeChangeType : 0)
                    //    });
                    //});
                }
            }
            catch (Exception ex)
            {
                res.Code = CodeEnum.TimeOut.GetValue();
                res.Message = CodeEnum.TimeOut.GetDesc();
            }

            return res;
        }
        #endregion

        #region 获取待审核超上限积分
        /// <summary>
        /// 获取待审核超上限积分
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetWaitApproveBonusLimitResponse> GetWaitApproveBonusLimit(long mallID)
        {
            GetWaitApproveBonusLimitResponse res = new GetWaitApproveBonusLimitResponse();
            try
            {
                var crmRes = await Mc.CRM.Service.Client.APIClient.GetInstance.GetBonusLimitAsync(new BonusLimitRequest() { MallID = mallID });
                if (crmRes.Code == CodeEnum.Success.GetValue())
                {
                    if (crmRes.Data != null)
                    {
                        res.Data = new BonusLimitCModel();
                        res.Data = ModelConverter.ConvertObject<Mc.CRM.Service.ContractModel.BonusLimitResponseModel, Mc.ClientUser.Service.ContractModel.BonusLimitCModel>(crmRes.Data);
                    }
                }
            }
            catch (Exception ex)
            {

            }

            return res;
        }

        #endregion

        /// <summary>
        /// 新增异常用户（进入待审核列表-风控中心）
        /// </summary>
        /// <param name="mallCard"></param>
        /// <param name="sub_IMSRuleEngineSence"></param>
        /// <returns></returns>

        public async Task<Service.ContractModel.ResponseModel> CreateRiskUserAuditHistory(MallCard mallCard, MQ_Sub_IMSRuleEngineSence sub_IMSRuleEngineSence)
        {
            Service.ContractModel.ResponseModel res = new Service.ContractModel.ResponseModel();
            try
            {
                //if (sub_IMSRuleEngineSence.EventName != "ConsumeBonus" && sub_IMSRuleEngineSence.EventName != "PointModify")
                //{
                //    return res;
                //}
                long myUserID;
                if (long.TryParse(mallCard.RefID, out myUserID))
                {
                    var riskRequest = new AddRiskUserAuditHistoryRequest()
                    {
                        MallID = sub_IMSRuleEngineSence.MallID,
                        UserID = myUserID,
                        RiskTime = sub_IMSRuleEngineSence.MarDate.HasValue ? sub_IMSRuleEngineSence.MarDate.Value : DateTime.Now,
                        RiskReason = sub_IMSRuleEngineSence.PlanName,
                        RiskType = 2,
                    };

                    var riskConsumeType = 0;
                    //EventName=ConsumeBonus为消费积分，EventName=PointModify为积分变更
                    if (sub_IMSRuleEngineSence.EventName == "ConsumeBonus")
                    {
                        riskConsumeType = 1;
                    }
                    else if (sub_IMSRuleEngineSence.EventName == "PointModify")
                    {
                        riskConsumeType = 2;
                    }

                    if (sub_IMSRuleEngineSence.EventDetail?.Count > 0)
                    {
                        riskRequest.RiskConsumeList = new List<RiskConsumeListModel>();
                        foreach (var item in sub_IMSRuleEngineSence.EventDetail)
                        {
                            if (item.Data != null)
                            {
                                if (riskConsumeType != 0)
                                {
                                    riskRequest.RiskConsumeList.Add(new RiskConsumeListModel()
                                    {
                                        Amount = item.Data.payment_amount.HasValue ? item.Data.payment_amount.Value : 0,
                                        Bonus = item.Data.getBonus.HasValue ? item.Data.getBonus.Value : 0,
                                        ShopID = item.Data.shopID.HasValue ? item.Data.shopID.Value : 0,
                                        ShopCode = item.Data.shopCode,
                                        ShopName = item.Data.shopname,
                                        TradeTime = item.Data.consumptionDateFixed,
                                        Type = riskConsumeType
                                    });
                                }
                            }
                        }
                    }
                    var response = await Mc.CRM.Service.Client.APIClient.GetInstance.AddRiskUserAuditHistoryAsync(riskRequest);
                }
            }
            catch (Exception ex)
            {

            }
            return res;

        }

        /// <summary>
        /// 新增异常用户-风控中心
        /// </summary>
        /// <param name="mallCard"></param>
        /// <param name="sub_IMSRuleEngineSence">操作类型，1：移入黑名单，2：移入白名单</param>        
        /// <param name="operateType"></param>        
        /// <returns></returns>
        public async Task<Service.ContractModel.ResponseModel> RiskuserInsert(MallCard mallCard, MQ.Model.SubModel.MQ_Sub_IMSRuleEngineSence sub_IMSRuleEngineSence, int operateType)
        {
            Service.ContractModel.ResponseModel res = new Service.ContractModel.ResponseModel();           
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

        /// <summary>
        /// 获取会员预降级记录
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="userID"></param>
        /// <param name="refID"></param>
        /// <returns></returns>
        public async Task<Service.ContractModel.GetMallCardPreDeConditionResponse> GetMallCardPreDeCondition(long mallID, long userID, string refID)
        {
            Service.ContractModel.GetMallCardPreDeConditionResponse res = new Service.ContractModel.GetMallCardPreDeConditionResponse();
            res.Data = new MallCardPreDeConditionModel();
            res.Data.MallCardPreDeDetailList = new List<Service.ContractModel.MallCardPreDeDetailModel>();
            try
            {

                long myUID;
                if (!long.TryParse(refID, out myUID))
                {
                    res.Code = 0;
                    res.Message = "mp用户和集团crm用户没有建立映射关系";
                    return res;
                }

                var response = await Mc.CRM.Service.Client.APIClient.GetInstance.GetMallCardPreDeConditionAsync(new CRM.Service.ContractModel.GradeMarginConditionModelRequest()
                {
                    MallID = mallID,
                    UserID = myUID
                });
                if (response.Code == 1)
                {
                    if (response.Data != null && response.Data.UserID > 0)
                    {
                        res.Data.UserID = userID;
                        res.Data.CardNo = response.Data.CardNo;
                        res.Data.Mobile = response.Data.Mobile;
                        res.Data.GradeChangeRuleID = response.Data.GradeChangeRuleID;
                        res.Data.ConditionValue = response.Data.ConditionValue;
                        res.Data.MallCardConditionValue = response.Data.MallCardConditionValue;
                        res.Data.DeGradeCondition = (Mc.ClientUser.Enum.DeGradeCondition)response.Data.DeGradeCondition;
                        res.Data.StartTime = response.Data.StartTime;
                        res.Data.EndTime = response.Data.EndTime;
                        res.Data.RunTime = response.Data.RunTime;
                        res.Data.IsDe = response.Data.IsDe;
                        res.Data.Remark = response.Data.Remark;
                        res.Data.GradingPlannedSpeed = response.Data.GradingPlannedSpeed;

                        var membercardconfiglist = await memberCardConfigRepo.GetListAsync(t => t.MallID == mallID && t.Status == Status.Normal);
                        MemberCardConfig afterMemberCardConfig = null;
                        if (response.Data.CardTypeAfterID > 0)
                        {
                            afterMemberCardConfig = membercardconfiglist.FirstOrDefault(t => t.Code == response.Data.CardTypeAfterID.ToString());
                        }
                        MemberCardConfig beforeMemberCardConfig = null;
                        if (response.Data.CardTypeBeforeID > 0)
                        {
                            beforeMemberCardConfig = membercardconfiglist.FirstOrDefault(t => t.Code == response.Data.CardTypeBeforeID.ToString());
                        }


                        res.Data.CardTypeAfterID = afterMemberCardConfig != null ? afterMemberCardConfig.ID : 0;
                        res.Data.TitleAfter = afterMemberCardConfig != null ? afterMemberCardConfig.Title : "";
                        res.Data.CardTypeBeforeID = beforeMemberCardConfig != null ? beforeMemberCardConfig.ID : 0;
                        res.Data.TitleBefore = beforeMemberCardConfig != null ? beforeMemberCardConfig.Title : "";

                        if (response.Data.MallCardPreDeDetailList?.Count > 0)
                        {
                            foreach (var deDetail in response.Data.MallCardPreDeDetailList)
                            {
                                Service.ContractModel.MallCardPreDeDetailModel deDetailModel = new Service.ContractModel.MallCardPreDeDetailModel();
                                deDetailModel.GradeChangeRuleID = deDetail.GradeChangeRuleID;
                                deDetailModel.ConditionValue = deDetail.ConditionValue;
                                deDetailModel.MallCardConditionValue = deDetail.MallCardConditionValue;
                                deDetailModel.DeGradeTimeCondition = (Mc.ClientUser.Enum.DeGradeTimeCondition)deDetail.DeGradeTimeCondition;
                                deDetailModel.DeGradeCondition = (Mc.ClientUser.Enum.DeGradeCondition)deDetail.DeGradeCondition;
                                deDetailModel.GradeTimeYearCondition = (Mc.ClientUser.Enum.GradeYearCondition)deDetail.GradeTimeYearCondition;
                                deDetailModel.StartTime = deDetail.StartTime;
                                deDetailModel.EndTime = deDetail.EndTime;
                                deDetailModel.RunTime = deDetail.RunTime;
                                deDetailModel.IsDe = deDetail.IsDe;
                                deDetailModel.Remark = deDetail.Remark;
                                deDetailModel.GradingPlannedSpeed = deDetail.GradingPlannedSpeed;

                                MemberCardConfig afterMemberCardConfig1 = null;
                                if (deDetail.CardTypeAfterID > 0)
                                {
                                    afterMemberCardConfig1 = membercardconfiglist.FirstOrDefault(t => t.Code == deDetail.CardTypeAfterID.ToString());
                                }
                                MemberCardConfig beforeMemberCardConfig1 = null;
                                if (deDetail.CardTypeBeforeID > 0)
                                {
                                    beforeMemberCardConfig1 = membercardconfiglist.FirstOrDefault(t => t.Code == deDetail.CardTypeBeforeID.ToString());
                                }

                                deDetailModel.CardTypeAfterID = afterMemberCardConfig1 != null ? afterMemberCardConfig1.ID : 0;
                                deDetailModel.TitleAfter = afterMemberCardConfig1 != null ? afterMemberCardConfig1.Title : "";
                                deDetailModel.CardTypeBeforeID = beforeMemberCardConfig1 != null ? beforeMemberCardConfig1.ID : 0;
                                deDetailModel.TitleBefore = beforeMemberCardConfig1 != null ? beforeMemberCardConfig1.Title : "";

                                res.Data.MallCardPreDeDetailList.Add(deDetailModel);
                            }
                        }
                    }
                }
                else
                {
                    res.Code = response.Code;
                    res.Message = response.Message;
                }
            }
            catch (Exception ex)
            {
                res.Code = CodeEnum.TimeOut.GetValue();
                res.Message = CodeEnum.TimeOut.GetDesc();
            }

            return res;
        }

        /// <summary>
        /// 获取用户积分清零计划
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<UserExpiredBounsPlanResponse> GetUserExpiredBounsPlan(long mallID, long userID, string refID, DateTime? clearTime, int? clearPlanType)
        {
            Service.ContractModel.UserExpiredBounsPlanResponse res = new Service.ContractModel.UserExpiredBounsPlanResponse();
            res.Data = new List<Service.ContractModel.UserExpiredBounsPlan>();

            try
            {

                long myUID;
                if (!long.TryParse(refID, out myUID))
                {
                    res.Code = 0;
                    res.Message = "mp用户和集团crm用户没有建立映射关系";
                    return res;
                }

                var response = await Mc.CRM.Service.Client.APIClient.GetInstance.GetUserExpiredBasicsActivityBounsAsync(new BonusClearPlanRequest()
                {
                    MallID = mallID,
                    UserID = myUID,
                    ClearPlanType = clearPlanType,
                    ClearTime = clearTime
                });
                if (response.Code == 1)
                {
                    if (response.Data != null)
                    {
                        res.Data = ModelConverter.ConvertObject<List<CRM.Service.ContractModel.BonusClearPlanDetail>, List<Service.ContractModel.UserExpiredBounsPlan>>(response.Data);
                    }
                }
                else
                {
                    res.Code = response.Code;
                    res.Message = response.Message;
                }
            }
            catch (Exception ex)
            {
                res.Code = CodeEnum.TimeOut.GetValue();
                res.Message = CodeEnum.TimeOut.GetDesc();
            }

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
        public async Task<bool> LoginOffMallCardOnly(MallCard mallCard, long loginofftype, Mc.ClientUser.Enum.UserLoginOffWays userLoginOffWays, string remarks, long creatorID = 0, string creator = "")
        {
            if (mallCard != null)
            {
                //注销云集团crm会员
                long refid = 0;
                if (long.TryParse(mallCard.RefID, out refid))
                {
                    await Mc.CRM.Service.Client.APIClient.GetInstance.LogOfMemberAsync(new LogOfMemberRequest()
                    {
                        MallID = mallCard.MallID,
                        UserID = refid,
                        LoginOffType = (int)loginofftype,
                        UserLoginOffWays = (Mc.CRM.Enum.UserLoginOffWays)userLoginOffWays,
                        Remarks = remarks
                    });
                }
            }

            //注销本地会员
            return await LoginOffGroupMallCard(mallCard.MallID, mallCard.UID, loginofftype, userLoginOffWays, false,remarks,creatorID,creator);
        }

        public async Task<Service.ContractModel.ResponseModel> AddProtectionRecord(long mallID, long userID, string refID)
        {
            Service.ContractModel.ResponseModel res = new Service.ContractModel.ResponseModel();
            try
            {

                long myUID;
                if (!long.TryParse(refID, out myUID))
                {
                    res.Code = 0;
                    res.Message = "mp用户和集团crm用户没有建立映射关系";
                    return res;
                }

                var response = await Mc.CRM.Service.Client.APIClient.GetInstance.AddProtectionRecordAsync(new CRM.Service.ContractModel.GradeMarginConditionModelRequest()
                {
                    MallID = mallID,
                    UserID = myUID
                });

                if (response.Code != 1)
                {
                    res.Code = response.Code;
                    res.Message = response.Message;
                }

            }
            catch (Exception ex)
            {
                res.Code = CodeEnum.TimeOut.GetValue();
                res.Message = CodeEnum.TimeOut.GetDesc();
            }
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
            var projectConfig = await projectConfigRepo.GetAsync(t => t.IDList.Contains(mallID));
            if (projectConfig != null)
            {
                // 查询会员(不等于删除状态)
                var existsNotDeleted = await mallCardRepo.ExistsAsync(t => t.UID == userID && t.ProjectType == projectConfig.ID && t.Status != Status.Deleted);
                if (existsNotDeleted)
                {
                    await userRepo.UpdateOneAsync(t => t.ID == userID, UserRepo.Update
                        .Set(t => t.Mobile, newMobile)
                        .Set(t => t.UpdateTime, now));
                    //不存在会员时，查询是否有失败的异步开卡并修改手机号
                    await addMemberRepo.UpdateManyAsync(t => projectConfig.IDList.Contains(t.MallID) && t.UID == userID && t.SyncState == SyncState.Fail, AddMemberRepo.Update
                        .Set(t => t.Mobile, newMobile)
                        .Set(t => t.UpdateTime, now));
                    await mallCardRepo.UpdateManyAsync(t => t.UID == userID && t.ProjectType == projectConfig.ID && t.Status != Status.Deleted, MallCardRepo.Update
                        .Set(t => t.Mobile, newMobile)
                        .Set(t => t.UpdateTime, now));
                    // 记录修复国际手机号变更日志
                    await _fixMobileCountryCodeHistoryRepo.CreateAsync(mallID, userID, newMobile, oldMobile, remark);
                }
            }

            var mallCard = await mallCardRepo.GetAsync(t => t.MallID == mallID && t.UID == userID && t.IsBindUser == true && t.Status == Status.Normal,
                includeFieldExp: x => new { x.ID, x.RefID });
            if (mallCard == null)
            {
                return response;
            }

            try
            {
                if (long.TryParse(mallCard.RefID, out var myUID))
                {
                    var request = new Mc.CRM.Service.ContractModel.ChangeUserMobileRequest
                    {
                        MallID = mallID,
                        Mobile = newMobile,
                        UID = myUID,
                        Updator = "ClientUser接口修改"
                    };
                    await Mc.CRM.Service.Client.APIClient.GetInstance.ChangeUserMobileAsync(request);
                }
            }
            catch (Exception ex)
            {
                response.DStatus = 1;
                response.Message = ex.Message;
            }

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
            var mallcard = await mallCardRepo.GetAsync(t => t.MallID == mallID && t.UID == userID && t.IsBindUser == true && t.Status == Mall.Enum.Status.Normal);
            if (mallcard == null)
            {
                res.Code = CodeEnum.MallCardIsNull.GetValue();
                res.Message = CodeEnum.MallCardIsNull.GetDesc();
                return res;
            }

            try
            {
                long myUID;
                if (!long.TryParse(mallcard.RefID, out myUID))
                {
                    myUID = 0;
                }

                var response = await Mc.CRM.Service.Client.APIClient.GetInstance.GetGradeRecordLastOneAsync(new CRM.Service.ContractModel.GetGradeRecordRequest()
                {
                    MallID = mallID,
                    UserID = myUID
                });

                if (response.Code != 1)
                {
                    res.Code = response.Code;
                    res.Message = response.Message;
                    return res;
                }

                if (response.Data != null)
                {
                    res.Data = new Service.ContractModel.GradeRecordCModel();
                    var item = response.Data;

                    var beforeMcc = await memberCardConfigRepo.GetAsync(t => t.MallID == mallID && t.Status == Mall.Enum.Status.Normal && t.Code == item.CardTypeBeforeID.ToString());
                    var afterMcc = await memberCardConfigRepo.GetAsync(t => t.MallID == mallID && t.Status == Mall.Enum.Status.Normal && t.Code == item.CardTypeAfterID.ToString());
                    res.Data = new Service.ContractModel.GradeRecordCModel()
                    {
                        UserID = mallcard.UID,
                        CardNo = mallcard.CardNo,
                        MallCardID = mallcard.ID,
                        ConsumeBonusID = item.ConsumeBonusID,
                        Mobile = mallcard.Mobile,
                        GradeType = (Mc.ClientUser.Enum.GradeType)item.GradeType,
                        TitleAfter = afterMcc != null ? afterMcc.Title : "",
                        TitleBefore = beforeMcc != null ? beforeMcc.Title : "",
                        CardTypeAfterID = afterMcc != null ? afterMcc.ID : 0,
                        CardTypeBeforeID = beforeMcc != null ? beforeMcc.ID : 0,
                        IsHandadjustment = item.IsHandadjustment,
                        Bonus = item.Bonus,
                        CreateTime = item.CreateTime,
                        Remark = item.Remark,
                        GradeChangeRuleID = item.GradeChangeRuleID,
                        GradeChangeType = (item.GradeChangeType.HasValue ? (Mc.ClientUser.Enum.GradeChangeType)item.GradeChangeType : 0)
                    };

                }
            }
            catch (Exception ex)
            {
                res.Code = CodeEnum.TimeOut.GetValue();
                res.Message = CodeEnum.TimeOut.GetDesc();
            }

            return res;
        }

        public async Task<Service.ContractModel.ResponseModel> MergeMember(long mallID, string mobile, User user, MallCard mallCard, Dictionary<string, string> fileDataDict, UserInfo userInfo, string userInfoStr = "")
        {
            Service.ContractModel.ResponseModel res = new Service.ContractModel.ResponseModel();
            var projectConfig = await projectConfigRepo.GetAsync(x => x.IDList.Contains(mallID));
            if (projectConfig == null)
            {
                res.Code = CodeEnum.Fail.GetValue();
                res.Message = "商场基础配置未完成—projectConfig不存在";
                return res;
            }
            var mall = await mallRepo.GetAsync(g => g.ID == mallID && g.Status == Status.Normal, includeFieldExp: t => new { t.ID, t.GroupID });
            if (mall == null)
            {
                res.Code = CodeEnum.MallNotExistOrNormal.GetValue();
                res.Message = CodeEnum.MallNotExistOrNormal.GetDesc();
                return res;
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

            long myUID = 0;
            if (mallCard != null && !string.IsNullOrEmpty(mallCard.RefID))
            {
                if (long.TryParse(mallCard.RefID, out myUID))
                {

                }
            }

            var mergeMemberRequest = new MergeMemberRequest()
            {
                MallID = mallID,
                UserID = myUID,
                Mobile = mobile,
                UserInfo = userInfoStr,
            };

            if (fileDataDict.ContainsKey("CardNO") && !string.IsNullOrWhiteSpace(fileDataDict["CardNO"]))
            {
                mergeMemberRequest.CardNo = fileDataDict["CardNO"];
            }

            if (isChangeStatus)
            {
                mergeMemberRequest.Status = 0;
            }

            var result = await Mc.CRM.Service.Client.APIClient.GetInstance.MergeMemberAsync(mergeMemberRequest);
            if (result.Code != 1)
            {
                res.Code = result.Code;
                res.Message = result.Message;
                return res;
            }

            if (result.Data == null)
            {
                res.Code = -1;
                res.Message = "接口异常，Data为null";
                return res;
            }

            var resData = result.Data;
            var memberCardConfig = await memberCardConfigRepo.GetAsync(t => t.MallID == mallID && t.Code == resData.MemberCardTypeID.ToString() && t.Status == Status.Normal);
            if (memberCardConfig == null)
            {
                res.Code = CodeEnum.Fail.GetValue();
                res.Message = "“CardLevel”匹配不到会员卡配置;";
                return res;
            }

            //是否修改手机号
            bool isChangeMobile = false;
            //传入的手机号与CRM系统返回的手机号不一致
            if (!string.IsNullOrWhiteSpace(resData.Mobile) && !resData.Mobile.Equals(mobile))
            {
                var userByMobile = await userRepo.GetAsync(x => x.Mobile == resData.Mobile && x.ProjectType == projectConfig.ID && x.Status != Status.Deleted);
                if (userByMobile != null)
                {
                    res.Code = CodeEnum.Fail.GetValue();
                    res.Message = "CRM返回的手机号在线上已注册";
                    return res;
                }

                isChangeMobile = true;
                mobile = resData.Mobile;
            }

            if (user == null)
            {
                //用户处理   
                user = new Mall.Entity.User()
                {
                    ID = await userRepo.CreateIncIDAsync(),
                    MallID = mallID,
                    MobileVerStatus = string.IsNullOrWhiteSpace(mobile) ? Mall.Enum.MobileVerStatus.UnAuthenticate : Mall.Enum.MobileVerStatus.Authenticated,
                    NickName = !string.IsNullOrEmpty(resData.NickName) ? resData.NickName : ("Mallcoo" + Guid.NewGuid().ToString().Replace("-", "").Substring(8, 5)),
                    ProjectType = projectConfig.ID,
                    Mobile = mobile,
                    Pwd = fileDataDict.ContainsKey("Password") && fileDataDict["Password"] != null ? Common.StrToMd5(fileDataDict["Password"]) : "",
                    BusinessSourceID = 203,
                };

                await userRepo.InsertAsync(user);
            }
            else
            {
                if (isChangeMobile)
                {
                    await userRepo.FindOneAndUpdateAsync(t => t.ID == user.ID, UserRepo.Update.Set(t => t.Mobile, mobile).Set(t => t.UpdateTime, DateTime.Now));
                }
                if (fileDataDict.ContainsKey("Password") && fileDataDict["Password"] != null)
                {
                    await userRepo.FindOneAndUpdateAsync(t => t.ID == user.ID, UserRepo.Update.Set(t => t.Pwd, Common.StrToMd5(fileDataDict["Password"])).Set(t => t.UpdateTime, DateTime.Now));
                }
                if (fileDataDict.ContainsKey("NickName") && fileDataDict["NickName"] != null)
                {
                    await userRepo.FindOneAndUpdateAsync(t => t.ID == user.ID, UserRepo.Update.Set(t => t.NickName, fileDataDict["NickName"]).Set(t => t.UpdateTime, DateTime.Now));
                }
            }

            var mallCardFieldsSetting = await mallCardFieldsSettingRepo.GetListAsync();
            if (mallCardFieldsSetting?.Count > 0)
            {
                await UserInfoMapBusinese.UserinfoMapCRM2(mallCardFieldsSetting, userInfo, resData);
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

            Status status = (Status)resData.Status;

            if (mallCard == null)
            {
                if (memberCardConfig != null)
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
                        RefID = resData.UserID.ToString(),
                        MallID = mallID,
                        UserName = userInfo.UserName,
                        UID = user.ID,
                        CardNo = resData.CardNO,
                        CardTitle = memberCardConfig.Title,
                        CardTypeID = memberCardConfig.ID,
                        IsBindUser = true,
                        IsBindCard = true,
                        CreateTime = DateTime.Now,
                        ApplyTime = resData.ApplyTime,
                        SourceMallID = resData.MallID > 0 ? resData.MallID : mallID,
                        BusinessSourceID = 203,
                        //BusinessSourceData = ebTask.ID.ToString()
                        //DataSource = smc.DataSource
                    };

                    await mallCardRepo.InsertAsync(mallcard, writeConcern: WriteConcern.Acknowledged);
                }

            }
            else
            {
                List<MallCard> mallCardList = new List<MallCard>();
                mallCard.Address = userInfo.Address;
                mallCard.Birthday = userInfo.Birthday;
                mallCard.UserName = userInfo.UserName;
                mallCard.CardTypeID = memberCardConfig.ID;
                mallCard.CardTitle = memberCardConfig.Title;
                mallCard.CardNo = resData.CardNO;
                mallCard.UpdateTime = DateTime.Now;
                mallCard.Bonus = resData.Bonus;
                mallCard.CacheBonus = resData.Bonus;
                mallCard.ApplyTime = resData.ApplyTime;
                mallCard.SourceMallID = resData.MallID == 0 ? mallCard.MallID : resData.MallID;
                mallCard.SyncTime = DateTime.Now;
                mallCard.Status = status;
                var mallCardCardLevel = (memberCardConfig?.CardLevel ?? Mc.ClientUser.Enum.CardLevel.Level0);
                //积分池
                List<long> listMallIDBonus = new List<long>();
                var userBusinessBonusPool = await userBusinessPoolRepo.GetAsync(t => t.GroupID == mall.GroupID && t.IDList.Contains(mall.ID) && (t.BusinessType == Enum.BusinessType.BonusPool || t.BusinessType == Enum.BusinessType.MemberBonusPool) && t.Status == Status.Normal);
                if (userBusinessBonusPool != null && userBusinessBonusPool.IDList != null && userBusinessBonusPool.IDList.Count > 0)
                {
                    listMallIDBonus = userBusinessBonusPool.IDList;
                }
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
                    return res;
                }

                //同步会员池会员属性
                var listMallID = mallCardList.Select(t => t.MallID);
                var mcclist = await memberCardConfigRepo.GetListAsync(t => listMallID.Contains(t.MallID.Value) && t.CardLevel == mallCardCardLevel && t.Status == Status.Normal);
                if (mcclist == null || mcclist.Count == 0)
                {
                    return res;
                }

                foreach (var mallCardItem in mallCardList)
                {
                    var mcConfig = mcclist.FirstOrDefault(t => t.MallID == mallCardItem.MallID && t.CardLevel == mallCardCardLevel);
                    if (mcConfig == null)
                    {
                        continue;
                    }

                    long? logicID = null;
                    if (mallCard.Status != Status.Normal)
                    {
                        logicID = mallCardItem.ID;
                    }

                    UpdateDefinition<Mc.ClientUser.Entity.MallCard> update = null;
                    update = MallCardRepo.Update.Set(x => x.Address, mallCard.Address)
                        .Set(t => t.Birthday, mallCard.Birthday)
                        .Set(t => t.UserName, mallCard.UserName)
                        .Set(t => t.CardTypeID, mcConfig.ID)
                        .Set(t => t.CardTitle, mcConfig.Title)
                        .Set(t => t.CardNo, mallCard.CardNo)
                        .Set(t => t.UpdateTime, mallCard.UpdateTime)
                        .Set(t => t.ApplyTime, mallCard.ApplyTime)
                        .Set(t => t.Status, mallCard.Status)
                        .Set(t => t.LogicID, logicID)
                        .Set(t => t.SyncTime, mallCard.SyncTime);

                    if (listMallIDBonus.Count > 0 && listMallIDBonus.Contains(mallCardItem.MallID))
                    {
                        update = update.Set(t => t.Bonus, mallCard.Bonus)
                        .Set(t => t.CacheBonus, mallCard.CacheBonus);
                    }
                    if (isChangeMobile)
                    {
                        update = update.Set(t => t.Mobile, mobile);
                    }

                    await mallCardRepo.FindOneAndUpdateAsync(t => t.ID == mallCardItem.ID, update);
                    if (isChangeStatus && mallCard.Status == Status.Freezed)
                    {
                        await changeUserStatusHistoryRepo.InsertAsync(new ChangeUserStatusHistory
                        {
                            Remark = "会员工具冻结",
                            TableKeyID = mallCardItem.ID,
                            MallID = mallCardItem.MallID,
                            CreateTime = DateTime.Now,
                            UpdateStatus = Status.Freezed,
                            UserUpdateStatusType = Mc.Mall.Enum.UserUpdateStatusType.MallCard,
                            Desc = ""
                        });
                    }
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
        public async Task<Service.ContractModel.ResponseModel> UpdateMemberLevel(long mallID, MallCard mallCard, string cardCode, int adjustmentWay, long updatorID, string updator)
        {
            Service.ContractModel.ResponseModel res = new Service.ContractModel.ResponseModel();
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

            long cardTypeID = 0;
            if (!long.TryParse(cardCode, out cardTypeID))
            {
                res.Code = CodeEnum.Fail.GetValue();
                res.Message = "CRM会员卡样ID转换失败";
                return res;
            }

            long myUID = 0;
            if (!long.TryParse(mallCard.RefID, out myUID))
            {
                res.Code = CodeEnum.Fail.GetValue();
                res.Message = "CRM用户ID转换失败";
                return res;
            }

            var response = await Mc.CRM.Service.Client.APIClient.GetInstance.UpdateMemberCardLevelAsync(new UpdateCardTypeRequest() { MallID = mallID, UserID = myUID, PositionMemberCardConfigId = cardTypeID, Type = adjustmentWay });
            if (response.Code != 1)
            {
                res.Code = response.Code;
                res.Message = response.Message;
                return res;
            }

            await base.UpdateGroupMallCardLevel(mallCard, memberCardConfig, curMemberCard);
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
        public async Task<Service.ContractModel.ResponseModel> UpgradeMemberLevelWithWhite(long mallID, MallCard mallCard, long positionMemberCardConfigId, DateTime? startTime, DateTime? endTime, long operateId, string @operator, string remark)
        {
            return new Service.ContractModel.ResponseModel();
        }

        /// <param name="cardno"></param>
        /// <param name="refid"></param>
        /// <returns></returns>
        public async Task<MallCard> MemberToolsActiveMallCard(long mallid, long uid, string mobile, string cardno, string refid)
        {
            return await base.ActiveMallCard(mallid, uid, mobile, cardno, refid);
        }


        #region 集团商场激活生成会员
        /// <summary>
        /// 集团商场激活生成会员
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="uid"></param>
        /// <param name="mobile"></param>
        /// <returns></returns>
        public new async Task<MallCard> ActiveMallCard(long mallid, long uid, string mobile, string cardno, string refid)
        {
            var mallcard = await base.ActiveMallCard(mallid, uid, mobile, cardno, refid);
            if (mallcard != null)
            {
                long userid = 0;
                if (long.TryParse(mallcard.RefID, out userid))
                {
                    var res = await Mc.CRM.Service.Client.APIClient.GetInstance.AddUserActiveAsync(new AddUserActiveRequest()
                    {
                        MallID = mallid,
                        UserID = userid,
                        ActiveTime = DateTime.Now
                    });

                }
            }
            return mallcard;
        }
        #endregion

        #region 获取升降级规则列表

        public async Task<Mc.ClientUser.Service.ContractModel.NewGradeChangeRuleResponse> GetNewGradeChangeRuleList(long mallID, long userID)
        {
            Mc.ClientUser.Service.ContractModel.NewGradeChangeRuleResponse res = new Mc.ClientUser.Service.ContractModel.NewGradeChangeRuleResponse();
            res.Data = new List<Mc.ClientUser.Service.ContractModel.NewGradeChangeRuleCModel>();

            try
            {
                var response = await Mc.CRM.Service.Client.APIClient.GetInstance.GetGradeChangeRuleV3ListAsync(new Mc.CRM.Service.ContractModel.GradeChangeRuleV3CModelRequest
                {
                    MallID = mallID,

                });

                if (response.Code != CodeEnum.Success.GetValue())
                {
                    res.Code = response.Code;
                    res.Message = response.Message;
                    return res;
                }

                if (response.Data == null || response.Data.Count == 0)
                {
                    return res;
                }

                List<Mc.ClientUser.Service.ContractModel.NewGradeChangeRuleCModel> listResponse = new List<Mc.ClientUser.Service.ContractModel.NewGradeChangeRuleCModel>();

                var membercardconfiglist = await memberCardConfigRepo.GetListAsync(t => t.MallID == mallID && t.Status == Status.Normal);
                foreach (var grade2 in response.Data)
                {
                    List<Mc.ClientUser.Service.ContractModel.NewGradeCondition> listGradeCondition = new List<Mc.ClientUser.Service.ContractModel.NewGradeCondition>();
                    if (grade2.GradeConditionList?.Count > 0)
                    {
                        foreach (var gradeCondition2 in grade2.GradeConditionList)
                        {
                            listGradeCondition.Add(new Mc.ClientUser.Service.ContractModel.NewGradeCondition
                            {
                                ConditionValue = gradeCondition2.ConditionValue,
                                DeGradeCondition = (Mc.ClientUser.Enum.DeGradeCondition)gradeCondition2.DeGradeCondition,
                                DeGradeTimeCondition = (Mc.ClientUser.Enum.DeGradeTimeCondition)gradeCondition2.DeGradeTimeCondition,
                                GradeTimeYearCondition = (Mc.ClientUser.Enum.GradeYearCondition)gradeCondition2.GradeTimeYearCondition,
                                UpGradeCondition = (Mc.ClientUser.Enum.UpGradeCondition)gradeCondition2.UpGradeCondition,
                                UpGradeTimeCondition = (Mc.ClientUser.Enum.UpGradeTimeCondition)gradeCondition2.UpGradeTimeCondition,
                                CustomNumber = gradeCondition2.CustomNumber,
                                ShopList= gradeCondition2.ShopList,
                            });
                        }
                    }

                    var currentCard = membercardconfiglist.FirstOrDefault(f => f.Code == grade2.CurrentMemberCardConfigID.ToString());
                    var posotionCard = membercardconfiglist.FirstOrDefault(f => f.Code == grade2.PositionMemberCardConfigID.ToString());
                    listResponse.Add(new Mc.ClientUser.Service.ContractModel.NewGradeChangeRuleCModel
                    {
                        CurrentMemberCardConfigID = currentCard != null ? currentCard.ID : 0,
                        CurrentMemberCardConfigTitle = currentCard != null ? currentCard.Title : "",
                        GradeConditionList = listGradeCondition,
                        GradeType = (Mc.ClientUser.Enum.GradeType)grade2.GradeType,
                        PositionCardLevel = posotionCard != null ? (Mc.ClientUser.Enum.CardLevel)posotionCard.CardLevel : 0,
                        PositionMemberCardConfigID = posotionCard != null ? posotionCard.ID : 0,
                        PositionMemberCardConfigTitle = posotionCard != null ? posotionCard.Title : "",
                        MallID = mallID,
                    });
                }

                res.Data = listResponse;

            }
            catch (Exception ex)
            {
                res.Code = CodeEnum.TimeOut.GetValue();
                res.Message = CodeEnum.TimeOut.GetDesc();
            }

            return res;
        }

        #endregion

        /// <summary>
        /// 获取会员预降级记录
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="userID"></param>
        /// <param name="refID"></param>
        /// <returns></returns>
        public async Task<Service.ContractModel.GetMallCardPreDeConditionResponse> GetNewMallCardPreDeCondition(long mallID, long userID, string refID)
        {
            Service.ContractModel.GetMallCardPreDeConditionResponse res = new Service.ContractModel.GetMallCardPreDeConditionResponse();
            res.Data = new MallCardPreDeConditionModel();
            res.Data.MallCardPreDeDetailList = new List<Service.ContractModel.MallCardPreDeDetailModel>();
            try
            {

                long myUID;
                if (!long.TryParse(refID, out myUID))
                {
                    res.Code = 0;
                    res.Message = "mp用户和集团crm用户没有建立映射关系";
                    return res;
                }

                var response = await Mc.CRM.Service.Client.APIClient.GetInstance.GetMallCardPreDeConditionV3Async(new CRM.Service.ContractModel.GradeMarginConditionModelRequest()
                {
                    MallID = mallID,
                    UserID = myUID
                });

                if (response.Code != CodeEnum.Success.GetValue())
                {
                    res.Code = response.Code;
                    res.Message = response.Message;
                    return res;
                }

                if (response.Data == null || response.Data.UserID == 0)
                {
                    return res;
                }

                res.Data.UserID = userID;
                res.Data.CardNo = response.Data.CardNo;
                res.Data.Mobile = response.Data.Mobile;
                res.Data.GradeChangeRuleID = response.Data.GradeChangeRuleID;
                res.Data.ConditionValue = response.Data.ConditionValue;
                res.Data.MallCardConditionValue = response.Data.MallCardConditionValue;
                res.Data.DeGradeCondition = (Mc.ClientUser.Enum.DeGradeCondition)response.Data.DeGradeCondition;
                res.Data.StartTime = response.Data.StartTime;
                res.Data.EndTime = response.Data.EndTime;
                res.Data.RunTime = response.Data.RunTime;
                res.Data.IsDe = response.Data.IsDe;
                res.Data.Remark = response.Data.Remark;
                res.Data.GradingPlannedSpeed = response.Data.GradingPlannedSpeed;

                var membercardconfiglist = await memberCardConfigRepo.GetListAsync(t => t.MallID == mallID && t.Status == Status.Normal);
                MemberCardConfig afterMemberCardConfig = null;
                if (response.Data.CardTypeAfterID > 0)
                {
                    afterMemberCardConfig = membercardconfiglist.FirstOrDefault(t => t.Code == response.Data.CardTypeAfterID.ToString());
                }
                MemberCardConfig beforeMemberCardConfig = null;
                if (response.Data.CardTypeBeforeID > 0)
                {
                    beforeMemberCardConfig = membercardconfiglist.FirstOrDefault(t => t.Code == response.Data.CardTypeBeforeID.ToString());
                }


                res.Data.CardTypeAfterID = afterMemberCardConfig != null ? afterMemberCardConfig.ID : 0;
                res.Data.TitleAfter = afterMemberCardConfig != null ? afterMemberCardConfig.Title : "";
                res.Data.CardTypeBeforeID = beforeMemberCardConfig != null ? beforeMemberCardConfig.ID : 0;
                res.Data.TitleBefore = beforeMemberCardConfig != null ? beforeMemberCardConfig.Title : "";

                if (response.Data.MallCardPreDeDetailList?.Count > 0)
                {
                    foreach (var deDetail in response.Data.MallCardPreDeDetailList)
                    {
                        Service.ContractModel.MallCardPreDeDetailModel deDetailModel = new Service.ContractModel.MallCardPreDeDetailModel();
                        deDetailModel.GradeChangeRuleID = deDetail.GradeChangeRuleID;
                        deDetailModel.ConditionValue = deDetail.ConditionValue;
                        deDetailModel.MallCardConditionValue = deDetail.MallCardConditionValue;
                        deDetailModel.DeGradeTimeCondition = (Mc.ClientUser.Enum.DeGradeTimeCondition)deDetail.DeGradeTimeCondition;
                        deDetailModel.DeGradeCondition = (Mc.ClientUser.Enum.DeGradeCondition)deDetail.DeGradeCondition;
                        deDetailModel.GradeTimeYearCondition = (Mc.ClientUser.Enum.GradeYearCondition)deDetail.GradeTimeYearCondition;
                        deDetailModel.StartTime = deDetail.StartTime;
                        deDetailModel.EndTime = deDetail.EndTime;
                        deDetailModel.RunTime = deDetail.RunTime;
                        deDetailModel.IsDe = deDetail.IsDe;
                        deDetailModel.Remark = deDetail.Remark;
                        deDetailModel.GradingPlannedSpeed = deDetail.GradingPlannedSpeed;
                        deDetailModel.CustomNumber = deDetail.CustomNumber;

                        MemberCardConfig afterMemberCardConfig1 = null;
                        if (deDetail.CardTypeAfterID > 0)
                        {
                            afterMemberCardConfig1 = membercardconfiglist.FirstOrDefault(t => t.Code == deDetail.CardTypeAfterID.ToString());
                        }
                        MemberCardConfig beforeMemberCardConfig1 = null;
                        if (deDetail.CardTypeBeforeID > 0)
                        {
                            beforeMemberCardConfig1 = membercardconfiglist.FirstOrDefault(t => t.Code == deDetail.CardTypeBeforeID.ToString());
                        }

                        deDetailModel.CardTypeAfterID = afterMemberCardConfig1 != null ? afterMemberCardConfig1.ID : 0;
                        deDetailModel.TitleAfter = afterMemberCardConfig1 != null ? afterMemberCardConfig1.Title : "";
                        deDetailModel.CardTypeBeforeID = beforeMemberCardConfig1 != null ? beforeMemberCardConfig1.ID : 0;
                        deDetailModel.TitleBefore = beforeMemberCardConfig1 != null ? beforeMemberCardConfig1.Title : "";

                        res.Data.MallCardPreDeDetailList.Add(deDetailModel);
                    }
                }
            }
            catch (Exception ex)
            {
                res.Code = CodeEnum.TimeOut.GetValue();
                res.Message = CodeEnum.TimeOut.GetDesc();
            }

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
        public async Task<Service.ContractModel.ResponseModel> ConsumeDiscard(long mallID, long userID, Service.ContractModel.SerialNumberStrong serialNumberStrong, Service.ContractModel.SerialNumberWeak serialNumberWeak, long updateID, string updator, string remarks = "")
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