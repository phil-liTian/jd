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
using Mc.CRM3OpenApi.Impl.CRM3;
using Mc.CRM3OpenApi.Common;
using OpenApiModel = Mc.CRM3OpenApi.Model.CRM3;
using Mc.ClientUser.ThirdPartAgent.Interface.Model;
using Nest;
using RabbitMQ.Client.Framing.Impl;
using MongoDB.Driver.Builders;
using static MongoDB.Driver.WriteConcern;
using System.Threading.Channels;
using Mc.MVip.Contract.Service;
using System.Security.Cryptography;
using MallCoo.Framework.MongoDB;

namespace Mc.ClientUser.ThirdPartAgent.Agent
{
    public class CRM3_Agent : UserBase, IUser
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

            try
            {

                var request = new CRM3OpenApi.Model.CRM3.DTO.ChangeUserMobileRequest()
                {
                    projectId = mallCard.MallID,
                    mobile = newMobile,
                    userRefId = mallCard.RefID,
                    modifyUserName = "ClientUser接口修改"
                };

                var changeUserMobileRes = await CRM3OpenApiService.GetInstance.InvokeOpenAPIAsync<bool>(request, CRM3OpenApiUrlConfig.CRM3_ChangeUserMobile);

                res.DStatus = changeUserMobileRes.Code;
                res.Message = changeUserMobileRes.Message;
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
                mallcard = await mallCardRepo.GetAsync(x => x.MallID == mallID && x.ID == ID && x.Status == Status.Normal && x.IsBindUser == true, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
            }
            if (userID != 0)
            {
                mallcard = await mallCardRepo.GetAsync(x => x.MallID == mallID && x.UID == userID && x.Status == Status.Normal && x.IsBindUser == true, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
            }
            else if (!string.IsNullOrWhiteSpace(cardNo))
            {
                mallcard = await mallCardRepo.GetAsync(t => t.MallID == mallID && t.CardNo == cardNo && t.Status == Status.Normal && t.IsBindUser == true, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
            }
            else if (!string.IsNullOrWhiteSpace(mobile))
            {
                mallcard = await mallCardRepo.GetAsync(t => t.MallID == mallID && t.Mobile == mobile && t.Status == Status.Normal && t.IsBindUser == true, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
            }
            else if (!string.IsNullOrWhiteSpace(refID))
            {
                mallcard = await mallCardRepo.GetAsync(t => t.MallID == mallID && t.RefID == refID && t.Status == Status.Normal && t.IsBindUser == true, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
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
                    OpenApiModel.DTO.GetMemberWithUserInfoRequest request = new OpenApiModel.DTO.GetMemberWithUserInfoRequest
                    {
                        projectId = mallID,
                        mobile = mallcard.Mobile,
                    };

                    request.userRefId = mallcard.RefID;
                    var res = await CRM3OpenApiService.GetInstance.InvokeOpenAPIAsync<OpenApiModel.DTO.MemberWithUserInfoDTO>(request, CRM3OpenApiUrlConfig.CRM3_GetMemberWithUserInfo);
                    if (res != null && res.Code == 1)
                    {
                        //var membercardconfiglist = await memberCardConfigRepo.GetListAsync(t => t.MallID == mallID && t.Status == Status.Normal);
                        if (res.Data != null)
                        {
                            var mallcardsetting = await mallCardSettingRepo.GetAsync(t => t.MallID == mallID);
                            var mmc = res.Data;
                            //var memecc = await memberCardConfigRepo.GetAsync(t => t.MallID == mallID && t.Status == Status.Normal && t.Code == mmc.memberCardConfigId.ToString());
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
                                var mmcN = UserInfoMapBusinese.mapFromMemberModel(mmc);
                                if (mallcardsetting.RequiredFieldsList != null && mallcardsetting.RequiredFieldsList.Count > 0)
                                {
                                    await UserInfoMapBusinese.UserinfoMapCRM3(mallcardsetting.RequiredFieldsList, userinfo, mmcN);
                                }
                                if (mallcardsetting.ProfileFieldsList != null && mallcardsetting.ProfileFieldsList.Count > 0)
                                {
                                    await UserInfoMapBusinese.UserinfoMapCRM3(mallcardsetting.ProfileFieldsList, userinfo, mmcN);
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
                            //mallcard.CardLevel = memecc != null ? memecc.CardLevel : 0;
                            //mallcard.CardTypeID = memecc != null ? memecc.ID : 0;
                            //mallcard.CardTitle = memecc != null ? memecc.Title : "";
                            //mallcard.RefID = mmc.CardNo;
                            mallcard.CardNo = mmc.cardNo;
                            mallcard.UpdateTime = DateTime.Now;
                            mallcard.Bonus = mmc.bonus;
                            mallcard.CacheBonus = mmc.bonus;
                            mallcard.ApplyTime = mmc.applyTime;
                            mallcard.SourceMallID = mmc.projectId;
                            mallcard.Status = CRM3MapperBusiness.CRM3Status2MpMap(mmc.status);

                            //同步会员信息
                            await UserInfoMapBusinese.SyncMallCardInfo(mallID, mallcard, mmc.memberCardConfigId.ToString());
                            #endregion
                        }
                    }
                }
            }

            return mallcard;
        }

        #endregion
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
                var res = await CRM3OpenApiService.GetInstance.InvokeOpenAPIAsync<OpenApiModel.DTO.AddUserActive>(new OpenApiModel.DTO.AddUserActive()
                {
                    activeTime = DateTime.Now,
                    projectId = mallid,
                    userRefId = mallcard.RefID
                }, CRM3OpenApiUrlConfig.CRM3_AddUserActive);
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
            OpenApiModel.DTO.GetMemberWithUserInfoRequest request = new OpenApiModel.DTO.GetMemberWithUserInfoRequest
            {
                projectId = mallID
            };
            if (!string.IsNullOrEmpty(mobile))
            {
                request.mobile = mobile;
            }
            else
            {
                var mallcard1 = await mallCardRepo.GetAsync(x => x.MallID == mallID && x.UID == uid && x.Status == Status.Normal && x.IsBindUser == true, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
                if (mallcard1 != null) request.mobile = mallcard1.Mobile;
            }
            var res = await CRM3OpenApiService.GetInstance.InvokeOpenAPIAsync<OpenApiModel.DTO.MemberWithUserInfoDTO>(request, CRM3OpenApiUrlConfig.CRM3_GetMemberWithUserInfo);
            if (res != null && res.Code == 1)
            {
                //var membercardconfiglist = await memberCardConfigRepo.GetListAsync(t => t.MallID == mallID && t.Status == Status.Normal);
                if (res.Data != null)
                {
                    UserInfo userinfoOld = null;
                    if (uid != 0)
                    {
                        userinfoOld = await userinfoRepo.GetAsync(t => t.UID == uid && t.Status == Status.Normal);
                    }

                    var mallcardsetting = await mallCardSettingRepo.GetAsync(t => t.MallID == mallID);
                    var mmc = res.Data;
                    var memecc = await memberCardConfigRepo.GetAsync(t => t.MallID == mallID && t.Status == Status.Normal && t.Code == mmc.memberCardConfigId.ToString());

                    Dictionary<string, string> userinfoDic = new Dictionary<string, string>();
                    if (!string.IsNullOrWhiteSpace(mmc.userInfo))
                    {
                        JToken jodetail = JToken.Parse(mmc.userInfo);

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
                        userinfo.Remark1 = mmc.cardNo;
                    }
                    if (mallcardsetting != null)
                    {
                        var mmcN = UserInfoMapBusinese.mapFromMemberModel(mmc);
                        if (mallcardsetting.RequiredFieldsList != null && mallcardsetting.RequiredFieldsList.Count > 0)
                        {
                            await UserInfoMapBusinese.UserinfoMapCRM3(mallcardsetting.RequiredFieldsList, userinfo, mmcN);
                        }
                        if (mallcardsetting.ProfileFieldsList != null && mallcardsetting.ProfileFieldsList.Count > 0)
                        {
                            await UserInfoMapBusinese.UserinfoMapCRM3(mallcardsetting.ProfileFieldsList, userinfo, mmcN);
                        }

                        mclist.Add(new Mc.ClientUser.Entity.MallCard()
                        {
                            Address = userinfoDic.ContainsKey("Address") ? userinfoDic["Address"] : "",
                            ApplyTime = mmc.applyTime,
                            Birthday = dtBirthday,
                            Mobile = mmc.mobile,
                            UserName = userinfoDic.ContainsKey("UserName") ? userinfoDic["UserName"] : "",
                            //CardLevel = memecc != null ? memecc.CardLevel : 0,
                            CardTypeID = memecc != null ? memecc.ID : 0,
                            CardTitle = memecc != null ? memecc.Title : "",
                            RefID = mmc.userRefId,
                            CardNo = mmc.cardNo,
                            Bonus = mmc.bonus,
                            SourceMallID = mmc.projectId,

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

            OpenApiModel.DTO.UpdateMemberRequest updateRequest = new OpenApiModel.DTO.UpdateMemberRequest
            {
                projectId = mallcard.MallID,
                status = CRM3MapperBusiness.MpStatus2CRM3Map(mallcard.Status),
                userRefId = mallcard.RefID,
                remark = remark,
                operateId = mallcard.UpdatorID,
                @operator = mallcard.Updator,
                businessType = businessType,
                businessName = businessName,
                businessParameter = businessParameter,
            };
            if (!string.IsNullOrWhiteSpace(cardCode))
            {
                long myCode;
                if (long.TryParse(cardCode, out myCode))
                {
                    updateRequest.memberCardConfigId = myCode;
                    updateRequest.gradeRecordRemark = graderecordRemark;
                }
            }

            OpenApiModel.CRM3OpenApiBaseResponse<bool> res = new OpenApiModel.CRM3OpenApiBaseResponse<bool>();
            try
            {
                res = await CRM3OpenApiService.GetInstance.InvokeOpenAPIAsync<bool>(updateRequest, CRM3OpenApiUrlConfig.CRM3_UpdateMember); ;
            }
            catch (Exception ex)
            {
                res.Code = CodeEnum.TimeOut.GetValue();
                res.Message = "系统异常：调用接口超时";
            }

            if (res.Code == 1 && res.Data)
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
            var mallcard = await mallCardRepo.GetAsync(t => t.MallID == mallID && t.UID == uid && t.Status == Status.Normal && t.IsBindUser == true, readPreference: ReadPreference.PrimaryPreferred);
            if (mallcard != null)
            {
                OpenApiModel.DTO.UpdateMemberRequest updateRequest = new OpenApiModel.DTO.UpdateMemberRequest
                {
                    projectId = mallcard.MallID,
                    userRefId = mallcard.RefID,
                    userInfo = await UserInfoMapBusinese.UserinfoMP2CRM3(userinfo),
                    operateId = updatorID,
                    @operator = updator,
                    status = CRM3MapperBusiness.MpStatus2CRM3Map(mallcard.Status),
                    modifySource = modifySource
                };

                var res = await CRM3OpenApiService.GetInstance.InvokeOpenAPIAsync<bool>(updateRequest, CRM3OpenApiUrlConfig.CRM3_UpdateMember); ;
                if (res.Code != 1 || res.Data == false)
                {
                    bm.DStatus = res.Code;
                    bm.Message = res.Message;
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


                    MemberCardConfig membercardconfig = mallcard.CardTypeID != null ? await memberCardConfigRepo.GetAsync(t => t.MallID == mallcard.MallID && t.ID == mallcard.CardTypeID.Value && t.Status == Status.Normal) : null;

                    OpenApiModel.DTO.UpdateMemberRequest updateRequest = new OpenApiModel.DTO.UpdateMemberRequest
                    {
                        projectId = mallcard.MallID,
                        status = (int)mallcard.Status,
                        //MemberCardTypeID = mallcard.CardTypeID
                        userRefId = mallcard.RefID,
                        openId = addmember.OauthID,
                    };
                    if (membercardconfig != null)
                    {
                        long myCode;
                        if (long.TryParse(membercardconfig.Code, out myCode))
                        {
                            updateRequest.memberCardConfigId = myCode;
                            updateRequest.gradeRecordRemark = "UserClient接口调用修改";
                        }
                    }
                    await CRM3OpenApiService.GetInstance.InvokeOpenAPIAsync<bool>(updateRequest, CRM3OpenApiUrlConfig.CRM3_UpdateMember);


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
                //string userinfoStr = "";
                var userinfo = await userInfoRepo.GetAsync(t => t.UID == mallcard.UID, readPreference: ReadPreference.PrimaryPreferred);

                //addmember.Business
                //string userinfostr = "{\"Gender\":\"" + thmallcard.Gender + "\",\"Business\":\"" + addmember.Business + "\",\"Address\":\"" + thmallcard.Address + "\",\"Email\":\"" + thmallcard.Email + "\",\"Birthday\":\"" + thmallcard.Birthday + "\",\"IDNum\":\"" + thmallcard.IDCard + "\",\"UserName\":\"" + thmallcard.UserName + "\"}";
                OpenApiModel.DTO.RegisterRequest insertRegisterRequest = new OpenApiModel.DTO.RegisterRequest
                {
                    projectId = mallcard.MallID,
                    mobile = mallcard.Mobile,
                    dataSource = (int)mallcard.DataSource,
                    openId = addmember.OauthID,
                    snsType = (int)SNSType.WeiXin,
                    userInfo = await UserInfoMapBusinese.UserinfoMP2CRM3(userinfo),
                    operateId = addmember.CreatorID,
                    @operator = addmember.Creator
                };

                if (mallcard.CardTypeID != null && mallcard.CardTypeID > 0)
                {
                    var membercardconfig = await memberCardConfigRepo.GetAsync(t => t.MallID == mallcard.MallID && t.ID == mallcard.CardTypeID.Value && t.Status == Status.Normal);
                    long myGroupCardTypeID;
                    if (membercardconfig != null && long.TryParse(membercardconfig.Code, out myGroupCardTypeID))
                    {
                        insertRegisterRequest.memberCardConfigId = myGroupCardTypeID;
                    }
                }

                //指定卡号
                if (!string.IsNullOrEmpty(addmember.CardNo))
                {
                    insertRegisterRequest.cardNo = addmember.CardNo;
                }

                var result = await CRM3OpenApiService.GetInstance.InvokeOpenAPIAsync<OpenApiModel.DTO.MemberDTO>(insertRegisterRequest, CRM3OpenApiUrlConfig.CRM3_Register);

                if (result.Code == 1)
                {
                    #region 生成mallcard及触发走发布订阅完成
                    /*
                    var refid = result.Data.UserID.ToString();
                    mallcard.RefID = refid;
                    //开卡后查询一次
                    res = await GetThirdMallCardList(mallcard.MallID, mallcard.Mobile, mallcard.UID, openID: addmember.OauthID);//MallCardHelper.MallCardOutSideHelper.QueryUsers(mallcard.MallID, queryType: MallCardHelper.QueryType.Mobile, query: mallcard.Mobile).d;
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
                            mallcard.UserName = string.IsNullOrEmpty(bindmallcard.UserName) ? mallcard.UserName : bindmallcard.UserName;
                            mallcard.CardLevel = bindmallcard.CardLevel;
                            mallcard.CardTypeID = bindmallcard.CardTypeID;
                            mallcard.CardTitle = bindmallcard.CardTitle;
                            mallcard.RefID = bindmallcard.RefID;
                            mallcard.CardNo = bindmallcard.CardNo;
                            mallcard.Bonus = bindmallcard.Bonus;
                            mallcard.TotalBonus = bindmallcard.TotalBonus;
                            await mallCardRepo.InsertAsync(mallcard, WriteConcern.Acknowledged);
                            //换卡同步集团下其他卡
                            await UpdateGroupMallCard(mallcard);
                            //更新userinfo
                            var binduserinfo = kvp.Value; //res.Values.FirstOrDefault(t => t.Remark1 == mallcard.RefID);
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
                        resBaseModel.DStatus = 0;
                        resBaseModel.Message = "开卡接口返回成功，查询接口未查到";
                    }
                    */
                    #endregion
                    return resBaseModel;

                }
                else
                {
                    resBaseModel.DStatus = result.Code;
                    resBaseModel.Message = result.Message;
                    try
                    {
                        Loger.GetInstance.LogBiz(mallcard.MallID, mallcard.UID, "注册开卡", $"CRM3开卡失败：开卡接口返回失败，Code={result.Code}，Message={result.Message}", mallcard.Mobile);
                    }
                    catch { }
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
            var result = new OpenApiModel.CRM3OpenApiBaseResponse<OpenApiModel.DTO.ModifyMemberBonusResponse>();
            try
            {
                OpenApiModel.DTO.ModifyMemberBonusRequest myBonusRequest = new OpenApiModel.DTO.ModifyMemberBonusRequest
                {
                    userRefId = mallcard.RefID,
                    RefID = refID,
                    projectId = mallid,
                    Bonus = Convert.ToDecimal(bonus),
                    BonusTime = BonusTime,
                    Reason = reason,
                    BonusAction = (int)bac,
                    Creator = creator,
                    CreatorID = creatorID,
                    BusinessSourceID = businessSourceID.ToString(),
                    BusinessSourceData = businessSourceData,
                    BonusClearTime = bonusClearTime

                };
                result = await CRM3OpenApiService.GetInstance.InvokeOpenAPIAsync<OpenApiModel.DTO.ModifyMemberBonusResponse>(myBonusRequest, CRM3OpenApiUrlConfig.CRM3_ModifyMemberBonus); ;

            }
            catch (Exception ex)
            {
                result.Code = Mc.Mall.Code.CodeEnum.TimeOut.GetValue();
                result.Message = ex.Message;
            }

            resCode = result.Code == 3002 ? 11 : result.Code;//转化3002 成11 和crm2.0 一致;
            resMessage = result.Message;
            long cardTypeID = 0;
            //成功或者11(风控中心待审核)12(异步积分处理中)
            if (resCode == 1 || resCode == 11 || resCode == 12)
            {
                //获取返回的积分前会员等级
                if (result.Data != null && result.Data.cardTypeId > 0)
                {
                    var memecc = await memberCardConfigRepo.GetAsync(t => t.MallID == mallid && t.Code == result.Data.cardTypeId.ToString() && t.Status == Mall.Enum.Status.Normal);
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

                    var request = new OpenApiModel.DTO.GetMemberRequest
                    {
                        projectId = mallid,
                        mobile = mallcard.Mobile
                    };
                    var bonusresult = await CRM3OpenApiService.GetInstance.InvokeOpenAPIAsync<OpenApiModel.DTO.MemberDTO>(request, CRM3OpenApiUrlConfig.CRM3_GetMember);
                    if (bonusresult.Code == 1)
                    {
                        var currentbonus = Convert.ToDouble(bonusresult.Data.bonus);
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
            OpenApiModel.CRM3OpenApiBaseResponse<OpenApiModel.DTO.GetBonusHistoryListResponse> result = new OpenApiModel.CRM3OpenApiBaseResponse<OpenApiModel.DTO.GetBonusHistoryListResponse>();
            try
            {
                var request = new OpenApiModel.DTO.GetBonusHistoryListRequest
                {
                    projectId = mallid,
                    pageIndex = pageindex,
                    pageSize = pagesize,
                    userRefId = mallcard.RefID,
                    bonusTimeStart = bonusStartTime,
                    bonusTimeEnd = bonusEndTime
                };

                result = await CRM3OpenApiService.GetInstance.InvokeOpenAPIAsync<OpenApiModel.DTO.GetBonusHistoryListResponse>(request, CRM3OpenApiUrlConfig.CRM3_GetBonusHistoryList);
            }
            catch (Exception ex)
            {
                return res;
            }

            if (result.Code == 1)
            {
                if (result.Data != null)
                {
                    res.Bonus = Convert.ToDouble(result.Data.Bonus);
                    if (result.Data.activeBonus.HasValue)
                    {
                        res.ActiveBonus = Convert.ToDouble(result.Data.activeBonus.Value);
                    }

                    //更新积分值
                    mallcard.Bonus = Convert.ToDouble(result.Data.Bonus);
                    await mallCardRepo.UpdateOneAsync(t => t.ID == mallcard.ID, MallCardRepo.Update.Set("Bonus", mallcard.Bonus));
                    if (result.Data.BonusHistoryList != null && result.Data.BonusHistoryList.Count > 0)
                    {
                        foreach (var t in result.Data.BonusHistoryList)
                        {
                            var shopname = (string.IsNullOrEmpty(t.shopName) ? "" : t.shopName);
                            //var productname = (string.IsNullOrEmpty(t.ProductName) ? "" : (string.IsNullOrEmpty(shopname) ? t.ProductName : ("-" + t.ProductName)));
                            res.BonusHistoryList.Add(new BonusHistoryDModel()
                            {
                                MallName = t.projectName,
                                Bonus = Convert.ToDouble(t.bonus),
                                BonusType = t.bonusType,
                                BonusTime = t.bonusTime,
                                Desc = (!string.IsNullOrEmpty(shopname)) ? shopname : ((!string.IsNullOrEmpty(t.desc)) ? t.desc : t.bonusType),
                                BonusHistoryID = t.transactionNo,
                                Remark1 = t.transactionNo,
                                Remark2 = t.shopName,
                                Remark3 = t.amount == 0 ? "" : t.amount.ToString(),
                                Remark4 = "",// t.TransactionTime.Value.ToString("yyyy-MM-dd HH:mm:ss")
                                TotalAmount = (double)t.totalAmount,
                                PromotionAmount = (double)t.promotionAmount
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
                OpenApiModel.DTO.GetMemberRequest request = new OpenApiModel.DTO.GetMemberRequest
                {
                    projectId = mallid,
                    mobile = mallcard.Mobile
                };
                var res = await CRM3OpenApiService.GetInstance.InvokeOpenAPIAsync<OpenApiModel.DTO.MemberDTO>(request, CRM3OpenApiUrlConfig.CRM3_GetMember);

                if (res.Code == 1 && res.Data != null)
                {
                    var mmc = res.Data;
                    var membercardconfiglist = await memberCardConfigRepo.GetListAsync(t => t.MallID == mallid && t.Status == Status.Normal);
                    var memecc = membercardconfiglist != null ? membercardconfiglist.FirstOrDefault(t => t.Code == mmc.memberCardConfigId.ToString()) : null;

                    Dictionary<string, string> userinfoDic = new Dictionary<string, string>();
                    if (!string.IsNullOrWhiteSpace(mmc.userInfo))
                    {
                        JToken jodetail = JToken.Parse(mmc.userInfo);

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
                    mallcard.RefID = mmc.userRefId;
                    mallcard.CardNo = mmc.cardNo;
                    mallcard.UpdateTime = DateTime.Now;
                    mallcard.SyncTime = DateTime.Now;
                    mallcard.Bonus = Convert.ToDouble(mmc.bonus);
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
                return 6;
            }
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
                var request = new OpenApiModel.DTO.GetUserExpiredBounsRequest
                {
                    projectId = mallID,
                    userRefId = mallCard.RefID
                };

                var res = await CRM3OpenApiService.GetInstance.InvokeOpenAPIAsync<OpenApiModel.DTO.UserExpiredBounsDTO>(request, CRM3OpenApiUrlConfig.CRM3_GetUserExpiredBouns);
                if (res.Code == 1)
                {
                    model.DStatus = 1;
                    model.Message = res.Message;
                    model.ClearBonus = Convert.ToDouble(res.Data.bonus);
                    model.RealClearTime = model.ClearTime = res.Data.clearTime;

                    //2021-5-19 返回实际清零时间不做时间加减
                    //if (model.ClearTime > DateTime.MinValue)
                    //{
                    //    //显示清零时间减一天
                    //    model.ClearTime = model.ClearTime.AddDays(-1);
                    //}
                    if (res.Data.expiredBounsDetails?.Count > 0)
                    {
                        model.ExpiredBounsDetails = new List<Model.ExpiredBounsDetail>();
                        res.Data.expiredBounsDetails.ForEach(t => model.ExpiredBounsDetails.Add(new Model.ExpiredBounsDetail()
                        {
                            ClearTime = t.clearTime,
                            Bonus = Convert.ToDouble(t.bonus)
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
            res.Data.GradeConditionListAnd = new List<List<Service.ContractModel.GradeConditionModel>>();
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

            try
            {
                var request = new OpenApiModel.DTO.GetCardUpConditionRequest
                {
                    projectId = mallID,
                    userRefId = myRefID
                };

                var response = await CRM3OpenApiService.GetInstance.InvokeOpenAPIAsync<List<OpenApiModel.DTO.GetCardUpConditionResponse>>(request, CRM3OpenApiUrlConfig.CRM3_GetCardUpCondition);
                if (response.Code == 1)
                {
                    if (response.Data != null && response.Data.Count > 0)
                    {
                        var dtoList = response.Data;
                        var first = dtoList.First();
                        var membercardconfiglist = await memberCardConfigRepo.GetListAsync(t => t.MallID == mallID && t.Status == Status.Normal);
                        MemberCardConfig positionMemberCardConfig = null;
                        if (first.memberCardId > 0)
                        {
                            positionMemberCardConfig = membercardconfiglist.FirstOrDefault(t => t.Code == first.memberCardId.ToString());
                        }
                        MemberCardConfig currentMemberCardConfig = null;
                        if (first.currentMemberCardId > 0)
                        {
                            currentMemberCardConfig = membercardconfiglist.FirstOrDefault(t => t.Code == first.currentMemberCardId.ToString());
                        }

                        res.Data.MemberCardID = positionMemberCardConfig != null ? positionMemberCardConfig.ID : 0;
                        res.Data.MemberCardName = positionMemberCardConfig != null ? positionMemberCardConfig.Title : "";
                        res.Data.CurrentMemberCardID = currentMemberCardConfig != null ? currentMemberCardConfig.ID : 0;
                        res.Data.CurrentMemberCardName = currentMemberCardConfig != null ? currentMemberCardConfig.Title : "";
                        foreach (var dto in dtoList)
                        {
                            //res.Data.MemberCardID = response.Data.MemberCardID <= 0 ? response.Data.MemberCardID : (membercardconfiglist.FirstOrDefault(f => f.Code == response.Data.MemberCardID.ToString())?.ID ?? 0);
                            //res.Data.MemberCardName = response.Data.MemberCardName;
                            //res.Data.CurrentMemberCardID = response.Data.CurrentMemberCardID <= 0 ? response.Data.CurrentMemberCardID : (membercardconfiglist.FirstOrDefault(f => f.Code == response.Data.CurrentMemberCardID.ToString())?.ID ?? 0);//response.Data.CurrentMemberCardID;
                            //res.Data.CurrentMemberCardName = response.Data.CurrentMemberCardName;

                            if (dto.gradeConditionList != null)
                            {
                                //string srcDataString = Newtonsoft.Json.JsonConvert.SerializeObject(response.Data.gradeConditionList);
                                //var objList = Newtonsoft.Json.JsonConvert.DeserializeObject<List<Service.ContractModel.GradeConditionModel>>(srcDataString);
                                //res.Data.GradeConditionList = objList;

                                var conditionList = dto.gradeConditionList;
                                var conditionModelList = new List<Service.ContractModel.GradeConditionModel>();
                                foreach (var item in conditionList)
                                {
                                    conditionModelList.Add(new Service.ContractModel.GradeConditionModel
                                    {
                                        ConditionValue = (double)item.conditionValue,
                                        CurrentConditionValue = (double)item.currentConditionValue,
                                        ConditionSumValue = (double)item.conditionSumValue,
                                        ProgressRate = (double)item.progressRate,
                                        UpGradeTimeCondition = (Enum.UpGradeTimeCondition)item.upGradeTimeCondition,
                                        UpGradeCondition = (Enum.UpGradeCondition)item.upGradeCondition,
                                        GradeYearCondition = (Enum.GradeYearCondition)item.gradeTimeYearCondition
                                    });
                                }

                                if (dto.ConditionType == 2)
                                {
                                    res.Data.GradeConditionListAnd.Add(conditionModelList);
                                }
                                else
                                {
                                    res.Data.GradeConditionList.AddRange(conditionModelList);
                                }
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
                var request = new OpenApiModel.DTO.GetGradeChangeRuleRequest
                {
                    projectId = mallID,
                    //UserID = long.Parse(mall1card1.RefID)

                };
                var response = await CRM3OpenApiService.GetInstance.InvokeOpenAPIAsync<List<OpenApiModel.DTO.GradeChangeRuleDTO>>(request, CRM3OpenApiUrlConfig.CRM3_GetGradeChangeRule);
                if (response.Code == 1)
                {
                    List<Mc.ClientUser.Service.ContractModel.GradeChangeRuleV2CModel> listResponse = new List<Mc.ClientUser.Service.ContractModel.GradeChangeRuleV2CModel>();
                    if (response.Data?.Count > 0)
                    {
                        var membercardconfiglist = await memberCardConfigRepo.GetListAsync(t => t.MallID == mallID && t.Status == Status.Normal);
                        foreach (var grade2 in response.Data)
                        {
                            List<Mc.ClientUser.Service.ContractModel.GradeCondition> listGradeCondition = new List<Mc.ClientUser.Service.ContractModel.GradeCondition>();
                            if (grade2.gradeConditionList?.Count > 0)
                            {
                                foreach (var gradeCondition2 in grade2.gradeConditionList)
                                {
                                    listGradeCondition.Add(new Mc.ClientUser.Service.ContractModel.GradeCondition
                                    {
                                        ConditionValue = Convert.ToDouble(gradeCondition2.conditionValue),
                                        DeGradeCondition = (Enum.DeGradeCondition)gradeCondition2.deGradeCondition,
                                        DeGradeTimeCondition = (Enum.DeGradeTimeCondition)gradeCondition2.deGradeTimeCondition,
                                        GradeTimeYearCondition = (Enum.GradeYearCondition)gradeCondition2.gradeTimeYearCondition,
                                        UpGradeCondition = (Enum.UpGradeCondition)gradeCondition2.upGradeCondition,
                                        UpGradeTimeCondition = (Enum.UpGradeTimeCondition)gradeCondition2.upGradeTimeCondition,
                                    });
                                }
                            }

                            listResponse.Add(new Mc.ClientUser.Service.ContractModel.GradeChangeRuleV2CModel
                            {
                                CurrentMemberCardConfigID = grade2.currentMemberCardConfigId <= 0 ? grade2.currentMemberCardConfigId : (membercardconfiglist.FirstOrDefault(f => f.Code == grade2.currentMemberCardConfigId.ToString())?.ID ?? 0),
                                CurrentMemberCardConfigTitle = grade2.currentMemberCardConfigTitle,
                                GradeConditionList = listGradeCondition,
                                //转换用户中心与CRM的升降级类型枚举
                                GradeType = (Mc.ClientUser.Enum.GradeType)(grade2.gradeType - 1),
                                PositionCardLevel = (Mc.ClientUser.Enum.CardLevel)grade2.positionCardLevel,
                                PositionMemberCardConfigID = grade2.positionMemberCardConfigId <= 0 ? grade2.positionMemberCardConfigId : (membercardconfiglist.FirstOrDefault(f => f.Code == grade2.positionMemberCardConfigId.ToString())?.ID ?? 0), //grade2.PositionMemberCardConfigID,
                                PositionMemberCardConfigTitle = grade2.positionMemberCardConfigTitle,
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
            Mc.ClientUser.Service.ContractModel.MallCardSettingResponse res = new MallCardSettingResponse();
            try
            {
                var response = await CRM3OpenApiService.GetInstance.InvokeOpenAPIAsync<OpenApiModel.DTO.MemberPoolConfigDTO>(new OpenApiModel.DTO.GetMemberPoolConfigRequest()
                {
                    projectId = mallID
                }, CRM3OpenApiUrlConfig.CRM3_GetMemberPoolConfig);

                if (response.Code == 1)
                {
                    if (response.Data != null)
                    {
                        var data = response.Data;
                        res.Data = new MallCardSettingCModel
                        {
                            ID = data.id.ToString(),
                            MallID = mallID,
                            IsCardAutoUpgrade = data.isAutoUpgrade == 1 ? true : false,
                            IsCardAutoDegrade = data.isDegradeCalculate == 1 ? true : false,
                            FiscalStartMonth = data.fiscalStartMonth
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
            //===================================
            var mallobj = await mallRepo.GetAsync(g => g.ID == mallid && g.Status == Status.Normal, includeFieldExp: t => new { t.ID, t.GroupID });
            if (mallobj == null) return true;

            var mallIDList = new List<long>();
            //查询会员池（整个集团）
            var userBusinessPoolList = await userBusinessPoolRepo.GetListAsync(t => t.GroupID == mallobj.GroupID && (t.BusinessType == Mc.ClientUser.Enum.BusinessType.MemberPool
            || t.BusinessType == Mc.ClientUser.Enum.BusinessType.MemberBonusPool) && t.Status == Status.Normal);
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
            if (mallIDList == null || mallIDList.Count == 0)
            {
                return true;
            }

            ///========================================
            List<Status> statusList = new List<Status>() { Status.Normal, Status.Freezed };
            var mallCardList = await mallCardRepo.GetListAsync(t => mallIDList.Contains(t.MallID) && t.UID == userid && statusList.Contains(t.Status));
            if (mallCardList?.Count > 0)
            {
                //注销云集团crm会员
                var refIdList = mallCardList.Select(x => x.RefID).Distinct().ToList();
                foreach (var refId in refIdList)
                {
                    var res = await CRM3OpenApiService.GetInstance.InvokeOpenAPIAsync<bool>(new OpenApiModel.DTO.LogOfMemberRequest()
                    {
                        projectId = mallid,
                        userRefId = refId,
                        logOffType = (int)loginofftype,
                    }, CRM3OpenApiUrlConfig.CRM3_LogOfMember);

                    //crm返回特定code 5002时，同步禁止注销用户中心会员
                    if (res.Code == 5002)
                    {
                        return false;
                    }
                }
            }
            else
            {
                //如果正常和冻结的会员找不到，则需要找到最近注销的会员卡，否则会出现CRM中user无法注销的问题
                var deletedMallCard = await mallCardRepo.GetAsync(t => mallIDList.Contains(t.MallID) && t.UID == userid && t.Status == Status.Deleted, sortExp: x => x.ID, sortType: SortType.Descending);
                if (deletedMallCard != null)
                {
                    var res = await CRM3OpenApiService.GetInstance.InvokeOpenAPIAsync<bool>(new OpenApiModel.DTO.LogOfMemberRequest()
                    {
                        projectId = mallid,
                        userRefId = deletedMallCard.RefID,
                        logOffType = (int)loginofftype,
                    }, CRM3OpenApiUrlConfig.CRM3_LogOfMember);

                    //crm返回特定code 5002时，同步禁止注销用户中心会员
                    if (res.Code == 5002)
                    {
                        return false;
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

            Mc.CRM.Enum.BonusAction bac = (Mc.CRM.Enum.BonusAction)(request.BonusAction);
            BonusAction? rollbcBonusAction = GetRollBackBonusAction(request.BonusAction);
            var response = await CRM3OpenApiService.GetInstance.InvokeOpenAPIAsync<OpenApiModel.DTO.BonusRollBackResponse>(new OpenApiModel.DTO.BonusRollBackRequest()
            {
                projectID = request.MallID,
                bonusAction = (int)bac,
                refID = request.RefID,
                rollBackRefID = request.RollBackRefID,
                userRefId = mallCard.RefID,
                businessSourceID = request.BusinessSourceID.ToString(),
                businessSourceData = request.BusinessSourceData,
                bonus = Convert.ToDecimal(request.Bonus),
                reason = request.Reason,
                other = request.Other
            }, CRM3OpenApiUrlConfig.CRM3_BonusRollBack);

            if (response.Data != null)
            {
                res.Data = new ModifyVipBonusRevokeModel();

                res.Data.RollBackBonusAction = rollbcBonusAction;
                res.Data.Bonus = (double)response.Data.bonus;
                res.Data.GetBonus = (double)response.Data.getBonus;// - request.Bonus;
                res.Data.MallCardID = mallCard.ID;
                res.Data.CardNo = mallCard.CardNo;
                res.Data.Mobile = mallCard.Mobile;
                res.Data.MallCardRefID = mallCard.RefID;
            }
            res.Code = response.Code;
            res.Message = response.Message;
            return res;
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
                var response = await CRM3OpenApiService.GetInstance.InvokeOpenAPIAsync<List<OpenApiModel.DTO.GradeRecordDTO>>(new OpenApiModel.DTO.GetGradeRecordsRequest()
                {
                    projectId = mallID,
                    userRefId = mallcard.RefID
                }, CRM3OpenApiUrlConfig.CRM3_GetGradeRecords);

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
                        var beforeMcc = await memberCardConfigRepo.GetAsync(t => t.MallID == mallID && t.Status == Mall.Enum.Status.Normal && t.Code == item.cardTypeBeforeId.ToString());
                        var afterMcc = await memberCardConfigRepo.GetAsync(t => t.MallID == mallID && t.Status == Mall.Enum.Status.Normal && t.Code == item.cardTypeAfterId.ToString());
                        res.Data.Add(new Service.ContractModel.GradeRecordCModel()
                        {
                            UserID = mallcard.UID,
                            CardNo = mallcard.CardNo,
                            MallCardID = mallcard.ID,
                            ConsumeBonusID = item.consumeBonusId,
                            Mobile = mallcard.Mobile,
                            GradeType = CRM3MapperBusiness.CRM3GradeType2MpMap(item.gradeType),
                            TitleAfter = afterMcc != null ? afterMcc.Title : "",
                            TitleBefore = beforeMcc != null ? beforeMcc.Title : "",
                            CardTypeAfterID = afterMcc != null ? afterMcc.ID : 0,
                            CardTypeBeforeID = beforeMcc != null ? beforeMcc.ID : 0,
                            IsHandadjustment = item.isHandAdjustment == 1 ? true : false,
                            Bonus = Convert.ToDouble(item.bonus),
                            CreateTime = item.createTime,
                            Remark = item.remark,
                            GradeChangeRuleID = item.gradeChangeRuleId,
                            GradeChangeType = (item.gradeChangeType.HasValue ? (Mc.ClientUser.Enum.GradeChangeType)item.gradeChangeType : 0)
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
                var crmRes = await CRM3OpenApiService.GetInstance.InvokeOpenAPIAsync<OpenApiModel.DTO.GetBonusLimitResponse>(new OpenApiModel.DTO.GetBonusLimitRequest() { projectId = mallID }, CRM3OpenApiUrlConfig.CRM3_GetBonusLimit);
                if (crmRes.Code == CodeEnum.Success.GetValue())
                {
                    if (crmRes.Data != null)
                    {
                        res.Data = new BonusLimitCModel()
                        {
                            BonusLimitSetting = crmRes.Data.bonusLimitSetting,
                            BonusLimitCount = crmRes.Data.bonusLimitCount,
                            RedirectUrl = crmRes.Data.redirectUrl,
                        };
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
                var riskRequest = new OpenApiModel.DTO.MarkRiskUserRequest()
                {
                    projectId = sub_IMSRuleEngineSence.MallID,
                    userRefId = mallCard.RefID,
                    riskTime = sub_IMSRuleEngineSence.MarDate.HasValue ? sub_IMSRuleEngineSence.MarDate.Value : DateTime.Now,
                    riskReason = sub_IMSRuleEngineSence.PlanName,
                    riskType = 2,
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
                    riskRequest.riskConsumeList = new List<OpenApiModel.DTO.RiskConsumeRequest>();
                    foreach (var item in sub_IMSRuleEngineSence.EventDetail)
                    {
                        if (item.Data != null)
                        {
                            if (riskConsumeType != 0)
                            {
                                riskRequest.riskConsumeList.Add(new OpenApiModel.DTO.RiskConsumeRequest()
                                {
                                    projectId = sub_IMSRuleEngineSence.MallID,
                                    amount = item.Data.payment_amount.HasValue ? Convert.ToDecimal(item.Data.payment_amount.Value) : new decimal(0),
                                    bonus = item.Data.getBonus.HasValue ? Convert.ToDecimal(item.Data.getBonus.Value) : new decimal(0),
                                    shopId = item.Data.shopID.HasValue ? item.Data.shopID.Value : 0,
                                    //ShopCode = item.Data.shopCode,
                                    shopName = item.Data.shopname,
                                    tradeTime = item.Data.consumptionDateFixed,
                                    type = riskConsumeType
                                });
                            }
                        }
                    }
                }
                var response = await CRM3OpenApiService.GetInstance.InvokeOpenAPIAsync(riskRequest, CRM3OpenApiUrlConfig.CRM3_MarkRiskUser);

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
        /// <param name="sub_IMSRuleEngineSence"></param>        
        /// <param name="operateType">操作类型，1：移入黑名单，2：移入白名单</param>        
        /// <returns></returns>
        public async Task<ResponseModel> RiskuserInsert(MallCard mallCard, MQ.Model.SubModel.MQ_Sub_IMSRuleEngineSence sub_IMSRuleEngineSence, int operateType)
        {
            Service.ContractModel.ResponseModel res = new Service.ContractModel.ResponseModel();
            try
            {
                if (!sub_IMSRuleEngineSence.Sence.Split(',').Contains("6"))
                {
                    return res;
                }
                var riskRequest = new OpenApiModel.DTO.RiskUserRecordRequest()
                {
                    projectId = sub_IMSRuleEngineSence.MallID,
                    userRefId = mallCard.RefID,
                    operateType = operateType,
                    mobile = mallCard.Mobile,
                    remark = sub_IMSRuleEngineSence.PlanName,
                    operatorId = 0,
                    operatorName = "IMS系统判定",
                };
                var response = await CRM3OpenApiService.GetInstance.InvokeOpenAPIAsync(riskRequest, CRM3OpenApiUrlConfig.CRM3_RiskuserInsert);

            }
            catch (Exception ex)
            {

            }
            return res;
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

            try
            {

                var riskRequest = new OpenApiModel.DTO.GetCrmUserRequest()
                {
                    projectId = mallId,
                    userRefId = userRefId,
                };
                var response = await CRM3OpenApiService.GetInstance.InvokeOpenAPIAsync<OpenApiModel.DTO.GetCrmUserDto>(riskRequest, CRM3OpenApiUrlConfig.CRM3_Getbyuserid);
                if (response.Code == 1)
                {
                    if (response.Data != null)
                    {
                        return new UserCRMDModel
                        {
                            BlackWhite = response.Data.blackWhite ?? 0,
                            Mobile = response.Data.mobile,
                            UserName = response.Data.userName
                        };
                    }
                }

            }
            catch (Exception ex)
            {

            }
            return null;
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
                var response = await CRM3OpenApiService.GetInstance.InvokeOpenAPIAsync<OpenApiModel.DTO.GetMemberPreDeConditionDTO>(new OpenApiModel.DTO.GetMemberPreDeConditionRequest()
                {
                    projectId = mallID,
                    userRefId = refID
                }, CRM3OpenApiUrlConfig.CRM3_GetMemberPreDeCondition);
                if (response.Code == 1)
                {
                    if (response.Data != null)
                    {
                        res.Data.UserID = userID;
                        res.Data.CardNo = response.Data.cardNo;
                        res.Data.Mobile = response.Data.mobile;
                        res.Data.GradeChangeRuleID = response.Data.gradeChangeRuleId;
                        res.Data.ConditionValue = Convert.ToDouble(response.Data.conditionValue);
                        res.Data.MallCardConditionValue = Convert.ToDouble(response.Data.mallCardConditionValue);
                        res.Data.DeGradeCondition = (Mc.ClientUser.Enum.DeGradeCondition)response.Data.deGradeCondition;
                        res.Data.StartTime = response.Data.startTime;
                        res.Data.EndTime = response.Data.endTime;
                        res.Data.RunTime = response.Data.runTime;
                        res.Data.IsDe = response.Data.isDe == 1;
                        res.Data.Remark = response.Data.remark;
                        res.Data.GradingPlannedSpeed = response.Data.gradingPlannedSpeed;


                        var membercardconfiglist = await memberCardConfigRepo.GetListAsync(t => t.MallID == mallID && t.Status == Status.Normal);
                        MemberCardConfig afterMemberCardConfig = null;
                        if (response.Data.cardTypeAfterId > 0)
                        {
                            afterMemberCardConfig = membercardconfiglist.FirstOrDefault(t => t.Code == response.Data.cardTypeAfterId.ToString());
                        }
                        MemberCardConfig beforeMemberCardConfig = null;
                        if (response.Data.cardTypeBeforeId > 0)
                        {
                            beforeMemberCardConfig = membercardconfiglist.FirstOrDefault(t => t.Code == response.Data.cardTypeBeforeId.ToString());
                        }


                        res.Data.CardTypeAfterID = afterMemberCardConfig != null ? afterMemberCardConfig.ID : 0;
                        res.Data.TitleAfter = afterMemberCardConfig != null ? afterMemberCardConfig.Title : "";
                        res.Data.CardTypeBeforeID = beforeMemberCardConfig != null ? beforeMemberCardConfig.ID : 0;
                        res.Data.TitleBefore = beforeMemberCardConfig != null ? beforeMemberCardConfig.Title : "";

                        if (response.Data.mallCardPreDeDetailList?.Count > 0)
                        {
                            foreach (var deDetail in response.Data.mallCardPreDeDetailList)
                            {
                                Service.ContractModel.MallCardPreDeDetailModel deDetailModel = new Service.ContractModel.MallCardPreDeDetailModel();
                                deDetailModel.GradeChangeRuleID = deDetail.gradeChangeRuleID;
                                deDetailModel.ConditionValue = Convert.ToDouble(deDetail.conditionValue);
                                deDetailModel.MallCardConditionValue = Convert.ToDouble(deDetail.mallCardConditionValue);
                                deDetailModel.DeGradeTimeCondition = (Mc.ClientUser.Enum.DeGradeTimeCondition)deDetail.deGradeTimeCondition;
                                deDetailModel.DeGradeCondition = (Mc.ClientUser.Enum.DeGradeCondition)deDetail.deGradeCondition;
                                deDetailModel.GradeTimeYearCondition = (Mc.ClientUser.Enum.GradeYearCondition)deDetail.gradeTimeYearCondition;
                                deDetailModel.StartTime = deDetail.startTime;
                                deDetailModel.EndTime = deDetail.endTime;
                                deDetailModel.RunTime = deDetail.runTime;
                                deDetailModel.IsDe = deDetail.isDe == 1;
                                deDetailModel.Remark = deDetail.remark;
                                deDetailModel.GradingPlannedSpeed = deDetail.gradingPlannedSpeed;
                                deDetailModel.CustomNumber = deDetail.customNumber;
                                deDetailModel.CustomMonthDay = deDetail.customMonthDay;
                                deDetailModel.ConditionType = deDetail.conditionType;

                                MemberCardConfig afterMemberCardConfig1 = null;
                                if (deDetail.cardTypeAfterID > 0)
                                {
                                    afterMemberCardConfig1 = membercardconfiglist.FirstOrDefault(t => t.Code == deDetail.cardTypeAfterID.ToString());
                                }
                                MemberCardConfig beforeMemberCardConfig1 = null;
                                if (deDetail.cardTypeBeforeID > 0)
                                {
                                    beforeMemberCardConfig1 = membercardconfiglist.FirstOrDefault(t => t.Code == deDetail.cardTypeBeforeID.ToString());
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

        public async Task<ResponseModel> AddProtectionRecord(long mallID, long userID, string refID)
        {
            Service.ContractModel.ResponseModel res = new Service.ContractModel.ResponseModel();
            try
            {
                var response = await CRM3OpenApiService.GetInstance.InvokeOpenAPIAsync<bool>(new OpenApiModel.DTO.AddProtectionRecordRequest()
                {
                    projectId = mallID,
                    userRefId = refID
                }, CRM3OpenApiUrlConfig.CRM3_addProtectionRecord);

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

        public async Task<UserExpiredBounsPlanResponse> GetUserExpiredBounsPlan(long mallID, long userID, string refID, DateTime? clearTime, int? clearPlanType)
        {
            //throw new NotImplementedException();
            UserExpiredBounsPlanResponse res = new UserExpiredBounsPlanResponse();
            res.Data = new List<Service.ContractModel.UserExpiredBounsPlan>();
            try
            {
                var response = await CRM3OpenApiService.GetInstance.InvokeOpenAPIAsync<List<OpenApiModel.DTO.GetUserExpiredBasicsActivityBounsDTO>>(new OpenApiModel.DTO.GetUserExpiredBounsRequest()
                {
                    projectId = mallID,
                    userRefId = refID,
                    clearPlanType = clearPlanType,
                    clearTime = clearTime
                }, CRM3OpenApiUrlConfig.CRM3_GetUserExpiredBasicsActivityBouns);

                if (response.Code == 1)
                {
                    if (response.Data != null)
                    {
                        foreach (var item in response.Data)
                        {
                            res.Data.Add(new UserExpiredBounsPlan()
                            {
                                Bonus = item.bonus,
                                ClearPlanType = item.clearPlanType,
                                ClearTime = item.clearTime
                            });
                        }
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

        public async Task<bool> LoginOffMallCardOnly(MallCard mallCard, long loginofftype, Enum.UserLoginOffWays userLoginOffWays, string remarks, long creatorID = 0, string creator = "")
        {
            if (mallCard != null)
            {
                var res = await CRM3OpenApiService.GetInstance.InvokeOpenAPIAsync<bool>(new OpenApiModel.DTO.LogOfMemberRequest()
                {
                    projectId = mallCard.MallID,
                    userRefId = mallCard.RefID,
                    logOffType = (int)loginofftype,
                }, CRM3OpenApiUrlConfig.CRM3_LogOfMember);

                //crm返回特定code 5002时，同步禁止注销用户中心会员
                if (res.Code == 5002)
                {
                    return false;
                }
            }

            //注销本地会员
            return await LoginOffGroupMallCard(mallCard.MallID, mallCard.UID, loginofftype, userLoginOffWays, false, remarks, creatorID, creator);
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
            // 更改mallcoo系统手机号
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
                    // 不存在会员时，查询是否有失败的异步开卡并修改手机号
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
                var request = new CRM3OpenApi.Model.CRM3.DTO.ChangeUserMobileRequest()
                {
                    projectId = mallID,
                    mobile = newMobile,
                    userRefId = mallCard.RefID,
                    modifyUserName = "ClientUser接口修改"
                };

                await CRM3OpenApiService.GetInstance.InvokeOpenAPIAsync<bool>(request, CRM3OpenApiUrlConfig.CRM3_ChangeUserMobile);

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
                var response = await CRM3OpenApiService.GetInstance.InvokeOpenAPIAsync<OpenApiModel.DTO.GradeRecordDTO>(new OpenApiModel.DTO.GetGradeRecordRequest()
                {
                    projectId = mallID,
                    userRefId = mallcard.RefID
                }, CRM3OpenApiUrlConfig.CRM3_GetLastGradeRecord);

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
                    var beforeMcc = await memberCardConfigRepo.GetAsync(t => t.MallID == mallID && t.Status == Mall.Enum.Status.Normal && t.Code == item.cardTypeBeforeId.ToString());
                    var afterMcc = await memberCardConfigRepo.GetAsync(t => t.MallID == mallID && t.Status == Mall.Enum.Status.Normal && t.Code == item.cardTypeAfterId.ToString());
                    res.Data = new Service.ContractModel.GradeRecordCModel()
                    {
                        UserID = mallcard.UID,
                        CardNo = mallcard.CardNo,
                        MallCardID = mallcard.ID,
                        ConsumeBonusID = item.consumeBonusId,
                        Mobile = mallcard.Mobile,
                        GradeType = CRM3MapperBusiness.CRM3GradeType2MpMap(item.gradeType),
                        TitleAfter = afterMcc != null ? afterMcc.Title : "",
                        TitleBefore = beforeMcc != null ? beforeMcc.Title : "",
                        CardTypeAfterID = afterMcc != null ? afterMcc.ID : 0,
                        CardTypeBeforeID = beforeMcc != null ? beforeMcc.ID : 0,
                        IsHandadjustment = item.isHandAdjustment == 1 ? true : false,
                        Bonus = Convert.ToDouble(item.bonus),
                        CreateTime = item.createTime,
                        Remark = item.remark,
                        GradeChangeRuleID = item.gradeChangeRuleId,
                        EndTime = item.endTime,
                        GradeChangeType = (item.gradeChangeType.HasValue ? (Mc.ClientUser.Enum.GradeChangeType)item.gradeChangeType : 0)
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
        public async Task<ResponseModel> MergeMember(long mallID, string mobile, User user, MallCard mallCard, Dictionary<string, string> fileDataDict, UserInfo userInfo, string userInfoStr = "")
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
            var statusVal = 0;
            if (fileDataDict.ContainsKey("Status") && fileDataDict["Status"] != null)
            {
                int statusValue = 0;
                if (int.TryParse(fileDataDict["Status"].ToString().Trim(), out statusValue))
                {
                    //只能冻结
                    if (statusValue == 0)
                    {
                        statusVal = 2;
                        isChangeStatus = true;
                    }
                }
            }

            var userRefID = "";
            if (mallCard != null && !string.IsNullOrEmpty(mallCard.RefID))
            {
                userRefID = mallCard.RefID;
            }

            var mergeMemberRequest = new OpenApiModel.DTO.MergeMemberRequest()
            {
                projectId = mallID,
                userRefId = userRefID,
                mobile = mobile,
                bizStatus = statusVal,
                userInfo = await UserInfoMapBusinese.UserinfoMP2CRM3(userInfo)
            };

            if (fileDataDict.ContainsKey("CardNO") && !string.IsNullOrWhiteSpace(fileDataDict["CardNO"]))
            {
                mergeMemberRequest.cardNo = fileDataDict["CardNO"];
            }

            var result = await CRM3OpenApiService.GetInstance.InvokeOpenAPIAsync<OpenApiModel.DTO.MergeMemberResponse>(mergeMemberRequest, CRM3OpenApiUrlConfig.CRM3_MergeMember);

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
            var memberCardConfig = await memberCardConfigRepo.GetAsync(t => t.MallID == mallID && t.Code == resData.memberCardConfigId.ToString() && t.Status == Status.Normal);
            if (memberCardConfig == null)
            {
                res.Code = CodeEnum.Fail.GetValue();
                res.Message = "“CardLevel”匹配不到会员卡配置;";
                return res;
            }

            //是否修改手机号
            bool isChangeMobile = false;
            //传入的手机号与CRM系统返回的手机号不一致
            if (!string.IsNullOrWhiteSpace(resData.mobile) && !resData.mobile.Equals(mobile))
            {
                var userByMobile = await userRepo.GetAsync(x => x.Mobile == resData.mobile && x.ProjectType == projectConfig.ID && x.Status != Status.Deleted);
                if (userByMobile != null)
                {
                    res.Code = CodeEnum.Fail.GetValue();
                    res.Message = "CRM返回的手机号在线上已注册";
                    return res;
                }

                isChangeMobile = true;
                mobile = resData.mobile;
            }

            if (user == null)
            {
                //用户处理   
                user = new Mall.Entity.User()
                {
                    ID = await userRepo.CreateIncIDAsync(),
                    MallID = mallID,
                    MobileVerStatus = string.IsNullOrWhiteSpace(mobile) ? Mall.Enum.MobileVerStatus.UnAuthenticate : Mall.Enum.MobileVerStatus.Authenticated,
                    NickName = !string.IsNullOrEmpty(resData.nickName) ? resData.nickName : ("Mallcoo" + Guid.NewGuid().ToString().Replace("-", "").Substring(8, 5)),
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
                if (fileDataDict.ContainsKey("NickName") && fileDataDict["NickName"] != null)
                {
                    await userRepo.FindOneAndUpdateAsync(t => t.ID == user.ID, UserRepo.Update.Set(t => t.NickName, fileDataDict["NickName"]).Set(t => t.UpdateTime, DateTime.Now));
                }
                if (fileDataDict.ContainsKey("Password") && fileDataDict["Password"] != null)
                {
                    await userRepo.FindOneAndUpdateAsync(t => t.ID == user.ID, UserRepo.Update.Set(t => t.Pwd, Common.StrToMd5(fileDataDict["Password"])).Set(t => t.UpdateTime, DateTime.Now));
                }
            }

            var mmcN = new CRM.Service.ContractModel.MemberModel() { UserInfo = resData.userInfo };
            var mallCardFieldsSetting = await mallCardFieldsSettingRepo.GetListAsync();
            if (mallCardFieldsSetting?.Count > 0)
            {
                await UserInfoMapBusinese.UserinfoMapCRM3(mallCardFieldsSetting, userInfo, mmcN);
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

            Status status = CRM3MapperBusiness.CRM3Status2MpMap(resData.status);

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
                        RefID = resData.userRefId,
                        MallID = mallID,
                        UserName = userInfo.UserName,
                        UID = user.ID,
                        CardNo = resData.cardNo,
                        CardTitle = memberCardConfig.Title,
                        CardTypeID = memberCardConfig.ID,
                        IsBindUser = true,
                        IsBindCard = true,
                        CreateTime = DateTime.Now,
                        ApplyTime = resData.applyTime,
                        SourceMallID = resData.projectId > 0 ? resData.projectId : mallID,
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
                mallCard.CardNo = resData.cardNo;
                mallCard.UpdateTime = DateTime.Now;
                mallCard.Bonus = resData.bonus;
                mallCard.CacheBonus = resData.bonus;
                mallCard.ApplyTime = resData.applyTime;
                mallCard.SourceMallID = resData.projectId == 0 ? mallCard.MallID : resData.projectId;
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

            var result = await CRM3OpenApiService.GetInstance.InvokeOpenAPIAsync(new OpenApiModel.DTO.UpdateMemberCardLevelRequest()
            {
                projectId = mallCard.MallID,
                userRefId = mallCard.RefID,
                positionMemberCardConfigId = cardTypeID,
                type = adjustmentWay,
                operateId = updatorID,
                @operator = updator

            }, CRM3OpenApiUrlConfig.CRM3_UpdateMemberCardLevel);

            if (result.Code != 1)
            {
                res.Code = result.Code;
                res.Message = result.Message;
                return res;
            }

            await base.UpdateGroupMallCardLevel(mallCard, memberCardConfig, curMemberCard);
            return res;
        }

        /// <summary>
        /// 只升级会员等级并写入降级白名单（最低保护等级=目标等级）
        /// </summary>
        public async Task<ResponseModel> UpgradeMemberLevelWithWhite(long mallID, MallCard mallCard, long positionMemberCardConfigId, DateTime? startTime, DateTime? endTime, long operateId, string @operator, string remark)
        {
            var res = new ResponseModel();
            if (mallCard == null)
            {
                res.Code = CodeEnum.MallCardIsNull.GetValue();
                res.Message = CodeEnum.MallCardIsNull.GetDesc();
                return res;
            }

            var result = await CRM3OpenApiService.GetInstance.InvokeOpenAPIAsync(new OpenApiModel.DTO.UpgradeMemberLevelWithWhiteRequest()
            {
                projectId = mallID,
                //userId = mallCard.UID,
                userRefId = mallCard.RefID,
                mobile = mallCard.Mobile,
                cardNo = mallCard.CardNo,
                positionMemberCardConfigId = positionMemberCardConfigId,
                startTime = startTime,
                endTime = endTime,
                operateId = operateId,
                @operator = @operator,
                remark = remark
            }, CRM3OpenApiUrlConfig.CRM3_UpgradeMemberLevelWithWhite);

            if (result.Code != 1)
            {
                res.Code = result.Code;
                res.Message = result.Message;
                return res;
            }

            return res;
        }

        /// <summary>
        /// 集团商场激活生成会员-会员工具使用
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="uid"></param>
        /// <param name="mobile"></param>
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

            try
            {
                var request = new OpenApiModel.DTO.GetGradeChangeRuleRequest
                {
                    projectId = mallID
                };
                var response = await CRM3OpenApiService.GetInstance.InvokeOpenAPIAsync<List<OpenApiModel.DTO.GradeChangeRuleDTO>>(request, CRM3OpenApiUrlConfig.CRM3_GetGradeChangeRuleV2);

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
                    if (grade2.gradeConditionList?.Count > 0)
                    {
                        foreach (var gradeCondition2 in grade2.gradeConditionList)
                        {
                            listGradeCondition.Add(new Mc.ClientUser.Service.ContractModel.NewGradeCondition
                            {
                                ConditionValue = Convert.ToDouble(gradeCondition2.conditionValue),
                                DeGradeCondition = (Enum.DeGradeCondition)gradeCondition2.deGradeCondition,
                                DeGradeTimeCondition = (Enum.DeGradeTimeCondition)gradeCondition2.deGradeTimeCondition,
                                GradeTimeYearCondition = (Enum.GradeYearCondition)gradeCondition2.gradeTimeYearCondition,
                                UpGradeCondition = (Enum.UpGradeCondition)gradeCondition2.upGradeCondition,
                                UpGradeTimeCondition = (Enum.UpGradeTimeCondition)gradeCondition2.upGradeTimeCondition,
                                CustomNumber = gradeCondition2.customNumber,
                                CustomMonthDay = gradeCondition2.customMonthDay,
                                ShopList = gradeCondition2.shopIds,
                            });
                        }
                    }

                    listResponse.Add(new Mc.ClientUser.Service.ContractModel.NewGradeChangeRuleCModel
                    {
                        CurrentMemberCardConfigID = grade2.currentMemberCardConfigId <= 0 ? grade2.currentMemberCardConfigId : (membercardconfiglist.FirstOrDefault(f => f.Code == grade2.currentMemberCardConfigId.ToString())?.ID ?? 0),
                        CurrentMemberCardConfigTitle = grade2.currentMemberCardConfigTitle,
                        GradeConditionList = listGradeCondition,
                        //转换用户中心与CRM的升降级类型枚举
                        GradeType = (Mc.ClientUser.Enum.GradeType)(grade2.gradeType - 1),
                        PositionCardLevel = (Mc.ClientUser.Enum.CardLevel)grade2.positionCardLevel,
                        PositionMemberCardConfigID = grade2.positionMemberCardConfigId <= 0 ? grade2.positionMemberCardConfigId : (membercardconfiglist.FirstOrDefault(f => f.Code == grade2.positionMemberCardConfigId.ToString())?.ID ?? 0), //grade2.PositionMemberCardConfigID,
                        PositionMemberCardConfigTitle = grade2.positionMemberCardConfigTitle,
                        MallID = mallID,
                        ConditionType = grade2.conditionType
                    }); ;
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
                var response = await CRM3OpenApiService.GetInstance.InvokeOpenAPIAsync<OpenApiModel.DTO.GetMemberPreDeConditionDTO>(new OpenApiModel.DTO.GetMemberPreDeConditionRequest()
                {
                    projectId = mallID,
                    userRefId = refID
                }, CRM3OpenApiUrlConfig.CRM3_GetMemberPreDeConditionV2);

                if (response.Code != CodeEnum.Success.GetValue())
                {
                    res.Code = response.Code;
                    res.Message = response.Message;
                    return res;
                }

                if (response.Data == null)
                {
                    return res;
                }

                res.Data.UserID = userID;
                res.Data.CardNo = response.Data.cardNo;
                res.Data.Mobile = response.Data.mobile;
                res.Data.GradeChangeRuleID = response.Data.gradeChangeRuleId;
                res.Data.ConditionValue = Convert.ToDouble(response.Data.conditionValue);
                res.Data.MallCardConditionValue = Convert.ToDouble(response.Data.mallCardConditionValue);
                res.Data.DeGradeCondition = (Mc.ClientUser.Enum.DeGradeCondition)response.Data.deGradeCondition;
                res.Data.StartTime = response.Data.startTime;
                res.Data.EndTime = response.Data.endTime;
                res.Data.RunTime = response.Data.runTime;
                res.Data.IsDe = response.Data.isDe == 1;
                res.Data.Remark = response.Data.remark;
                res.Data.GradingPlannedSpeed = response.Data.gradingPlannedSpeed;

                var membercardconfiglist = await memberCardConfigRepo.GetListAsync(t => t.MallID == mallID && t.Status == Status.Normal);
                MemberCardConfig afterMemberCardConfig = null;
                if (response.Data.cardTypeAfterId > 0)
                {
                    afterMemberCardConfig = membercardconfiglist.FirstOrDefault(t => t.Code == response.Data.cardTypeAfterId.ToString());
                }
                MemberCardConfig beforeMemberCardConfig = null;
                if (response.Data.cardTypeBeforeId > 0)
                {
                    beforeMemberCardConfig = membercardconfiglist.FirstOrDefault(t => t.Code == response.Data.cardTypeBeforeId.ToString());
                }


                res.Data.CardTypeAfterID = afterMemberCardConfig != null ? afterMemberCardConfig.ID : 0;
                res.Data.TitleAfter = afterMemberCardConfig != null ? afterMemberCardConfig.Title : "";
                res.Data.CardTypeBeforeID = beforeMemberCardConfig != null ? beforeMemberCardConfig.ID : 0;
                res.Data.TitleBefore = beforeMemberCardConfig != null ? beforeMemberCardConfig.Title : "";

                if (response.Data.mallCardPreDeDetailList?.Count > 0)
                {
                    foreach (var deDetail in response.Data.mallCardPreDeDetailList)
                    {
                        Service.ContractModel.MallCardPreDeDetailModel deDetailModel = new Service.ContractModel.MallCardPreDeDetailModel();
                        deDetailModel.GradeChangeRuleID = deDetail.gradeChangeRuleID;
                        deDetailModel.ConditionValue = Convert.ToDouble(deDetail.conditionValue);
                        deDetailModel.MallCardConditionValue = Convert.ToDouble(deDetail.mallCardConditionValue);
                        deDetailModel.DeGradeTimeCondition = (Mc.ClientUser.Enum.DeGradeTimeCondition)deDetail.deGradeTimeCondition;
                        deDetailModel.DeGradeCondition = (Mc.ClientUser.Enum.DeGradeCondition)deDetail.deGradeCondition;
                        deDetailModel.GradeTimeYearCondition = (Mc.ClientUser.Enum.GradeYearCondition)deDetail.gradeTimeYearCondition;
                        deDetailModel.StartTime = deDetail.startTime;
                        deDetailModel.EndTime = deDetail.endTime;
                        deDetailModel.RunTime = deDetail.runTime;
                        deDetailModel.IsDe = deDetail.isDe == 1;
                        deDetailModel.Remark = deDetail.remark;
                        deDetailModel.GradingPlannedSpeed = deDetail.gradingPlannedSpeed;
                        deDetailModel.CustomNumber = deDetail.customNumber;
                        deDetailModel.CustomMonthDay = deDetail.customMonthDay;
                        deDetailModel.ConditionType = deDetail.conditionType;

                        MemberCardConfig afterMemberCardConfig1 = null;
                        if (deDetail.cardTypeAfterID > 0)
                        {
                            afterMemberCardConfig1 = membercardconfiglist.FirstOrDefault(t => t.Code == deDetail.cardTypeAfterID.ToString());
                        }
                        MemberCardConfig beforeMemberCardConfig1 = null;
                        if (deDetail.cardTypeBeforeID > 0)
                        {
                            beforeMemberCardConfig1 = membercardconfiglist.FirstOrDefault(t => t.Code == deDetail.cardTypeBeforeID.ToString());
                        }

                        deDetailModel.CardTypeAfterID = afterMemberCardConfig1 != null ? afterMemberCardConfig1.ID : 0;
                        deDetailModel.TitleAfter = afterMemberCardConfig1 != null ? afterMemberCardConfig1.Title : "";
                        deDetailModel.CardTypeBeforeID = beforeMemberCardConfig1 != null ? beforeMemberCardConfig1.ID : 0;
                        deDetailModel.TitleBefore = beforeMemberCardConfig1 != null ? beforeMemberCardConfig1.Title : "";
                        deDetailModel.ThatDayConsume = deDetail.thatDayConsume;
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
            res.Data = new GetUserInfoChangeHistoryModel();
            res.Data.List = new List<Service.ContractModel.UserInfoChangeHistoryModel>();

            try
            {
                var response = await CRM3OpenApiService.GetInstance.InvokeOpenAPIAsync<OpenApiModel.DTO.GetUserInfoChangeHistoryResponse>(new OpenApiModel.DTO.GetUserInfoChangeHistoryRequest()
                {
                    projectId = mallID,
                    userRefId = refID,
                    modifySource = modifySource,
                    createTimeStart = createTimeStart.HasValue ? createTimeStart.Value.ToString("yyyy-MM-dd HH:mm:ss") : "",
                    createTimeEnd = createTimeEnd.HasValue ? createTimeStart.Value.ToString("yyyy-MM-dd HH:mm:ss") : "",
                    pageIndex = pageIndex,
                    pageSize = pageSize,

                }, CRM3OpenApiUrlConfig.CRM3_GetUserInfoChangeHistory); ;

                if (response.Code != CodeEnum.Success.GetValue())
                {
                    res.Code = response.Code;
                    res.Message = response.Message;
                    return res;
                }

                if (response.Data == null)
                {
                    return res;
                }

                res.Data.TotalCount = response.Data.totalCount;
                res.Data.PageIndex = response.Data.pageIndex;
                res.Data.PageSize = response.Data.pageSize;

                if (response.Data.list == null || response.Data.list.Count == 0)
                {
                    return res;
                }

                foreach (var item in response.Data.list)
                {
                    Service.ContractModel.UserInfoChangeHistoryModel userInfoChangeHistoryModel = new Service.ContractModel.UserInfoChangeHistoryModel();
                    userInfoChangeHistoryModel.ID = item.id;
                    userInfoChangeHistoryModel.CreaterID = item.createrId;
                    userInfoChangeHistoryModel.Creater = item.creater;
                    userInfoChangeHistoryModel.CreateTime = item.createTime;
                    userInfoChangeHistoryModel.ModifySource = item.modifySource;
                    userInfoChangeHistoryModel.ModifySourceDesc = item.modifySourceDesc;

                    res.Data.List.Add(userInfoChangeHistoryModel);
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
        /// 查询用户资料修改记录明细
        /// </summary>
        /// <returns></returns>
        public async Task<Service.ContractModel.GetUserInfoChangeItemsResponse> GetUserInfoChangeItems(long mallID, long userID, string refID, long historyID, int pageIndex, int pageSize)
        {
            Service.ContractModel.GetUserInfoChangeItemsResponse res = new Service.ContractModel.GetUserInfoChangeItemsResponse();
            res.Data = new GetUserInfoChangeItemsModel();
            res.Data.List = new List<UserInfoChangeItemsModel>();
            try
            {
                var response = await CRM3OpenApiService.GetInstance.InvokeOpenAPIAsync<OpenApiModel.DTO.GetUserInfoChangeItemsResponse>(new OpenApiModel.DTO.GetUserInfoChangeItemsRequest()
                {
                    projectId = mallID,
                    userRefId = refID,
                    historyId = historyID,
                    pageIndex = pageIndex,
                    pageSize = pageSize,

                }, CRM3OpenApiUrlConfig.CRM3_GetUserInfoChangeItems);

                if (response.Code != CodeEnum.Success.GetValue())
                {
                    res.Code = response.Code;
                    res.Message = response.Message;
                    return res;
                }

                if (response.Data == null)
                {
                    return res;
                }

                res.Data.TotalCount = response.Data.totalCount;
                res.Data.PageIndex = response.Data.pageIndex;
                res.Data.PageSize = response.Data.pageSize;

                if (response.Data.list == null || response.Data.list.Count == 0)
                {
                    return res;
                }

                foreach (var item in response.Data.list)
                {
                    Service.ContractModel.UserInfoChangeItemsModel userInfoChangeItemsModel = new Service.ContractModel.UserInfoChangeItemsModel();
                    userInfoChangeItemsModel.ID = item.id;
                    userInfoChangeItemsModel.HistoryID = item.historyId;
                    userInfoChangeItemsModel.CreaterID = item.createrId;
                    userInfoChangeItemsModel.Creater = item.creater;
                    userInfoChangeItemsModel.CreateTime = item.createTime;
                    userInfoChangeItemsModel.ModifySource = item.modifySource;
                    userInfoChangeItemsModel.ModifySourceDesc = item.modifySourceDesc;
                    userInfoChangeItemsModel.FieldDesc = item.fieldDesc;
                    userInfoChangeItemsModel.FieldName = item.fieldName;
                    userInfoChangeItemsModel.NewValue = item.newValue;
                    userInfoChangeItemsModel.NewValueDesc = item.newValueDesc;
                    userInfoChangeItemsModel.OldValueDesc = item.oldValueDesc;
                    userInfoChangeItemsModel.OldValue = item.oldValue;

                    res.Data.List.Add(userInfoChangeItemsModel);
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
        /// 获取升降级备注配置
        /// </summary>
        /// <returns></returns>
        public async Task<Service.ContractModel.GetGradeCommentConfigResponse> GetGradeCommentConfig(long mallID)
        {
            Service.ContractModel.GetGradeCommentConfigResponse res = new Service.ContractModel.GetGradeCommentConfigResponse();
            res.Data = new GetGradeCommentConfigModel();
            res.Data.GradeCommentList = new List<Service.ContractModel.GradeCommentConfigModel>();
            try
            {
                var response = await CRM3OpenApiService.GetInstance.InvokeOpenAPIAsync<OpenApiModel.DTO.GetGradeCommentConfigResponse>(new OpenApiModel.DTO.GetUserInfoChangeItemsRequest()
                {
                    projectId = mallID

                }, CRM3OpenApiUrlConfig.CRM3_GetGradeCommentConfig);

                if (response.Code != CodeEnum.Success.GetValue())
                {
                    res.Code = response.Code;
                    res.Message = response.Message;
                    return res;
                }

                if (response.Data == null)
                {
                    return res;
                }

                if (response.Data.isOpenGradeComment != 1)
                {
                    return res;
                }

                res.Data.IsOpenGradeComment = true;

                if (response.Data.gradeCommentConfigItemDTOS == null || response.Data.gradeCommentConfigItemDTOS.Count == 0)
                {
                    return res;
                }

                foreach (var item in response.Data.gradeCommentConfigItemDTOS)
                {
                    Service.ContractModel.GradeCommentConfigModel gradeCommentConfigModel = new Service.ContractModel.GradeCommentConfigModel();
                    gradeCommentConfigModel.ID = item.id;
                    gradeCommentConfigModel.Comment = item.comment;

                    res.Data.GradeCommentList.Add(gradeCommentConfigModel);
                }
            }
            catch (Exception ex)
            {
                res.Code = CodeEnum.TimeOut.GetValue();
                res.Message = CodeEnum.TimeOut.GetDesc();
            }

            return res;
        }

        public async Task<GetConsBonusSumResponse> GetConsBonusSum(long mallID, long UID)
        {
            Service.ContractModel.GetConsBonusSumResponse res = new Service.ContractModel.GetConsBonusSumResponse();

            GetConsBonusSumModel model = new GetConsBonusSumModel();

            var mallCard = await mallCardRepo.GetAsync(t => t.MallID == mallID && t.UID == UID && t.Status != Status.Deleted && t.IsBindUser == true);
            if (mallCard != null)
            {
                try
                {
                    var res_total = await CRM3OpenApiService.GetInstance.InvokeOpenAPIAsync<OpenApiModel.DTO.GetConsBonusSumDTO>(new OpenApiModel.DTO.GetConsBonusSumRequest
                    {
                        projectId = mallID,
                        cardNo = mallCard.CardNo
                    }, CRM3OpenApiUrlConfig.CRM3_GetConsBonusSum);
                    if (res_total.Code == 1 && res_total.Data != null)
                    {
                        model.AmountSum = res_total.Data.realAmountSum;
                        model.BonusSum = res_total.Data.realBonusSum;
                    }

                    var res_year = await CRM3OpenApiService.GetInstance.InvokeOpenAPIAsync<OpenApiModel.DTO.GetConsBonusSumDTO>(new OpenApiModel.DTO.GetConsBonusSumRequest
                    {
                        projectId = mallID,
                        cardNo = mallCard.CardNo,
                        tradeTimeStart = new DateTime(DateTime.Now.Year, 1, 1),
                        tradeTimeEnd = DateTime.Now,
                    }, CRM3OpenApiUrlConfig.CRM3_GetConsBonusSum);
                    if (res_year.Code == 1 && res_year.Data != null)
                    {
                        model.AmountSumYear = res_year.Data.realAmountSum;
                        model.BonusSumYear = res_year.Data.realBonusSum;
                    }

                }
                catch (Exception ex)
                {
                    res.Code = CodeEnum.TimeOut.GetValue();
                    res.Message = CodeEnum.TimeOut.GetDesc();
                }
            }
            else
            {
                res.Code = -1;
                res.Message = "会员不存在";
            }
            res.Data = model;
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
            List<GetConsBonusSumBatchModel> model = new List<GetConsBonusSumBatchModel>();

            var mallCardList = await mallCardRepo.GetListAsync(t => t.MallID == mallID && UIDList.Contains(t.UID) && t.Status != Status.Deleted && t.IsBindUser == true);
            if (mallCardList != null && mallCardList.Count > 0)
            {
                try
                {
                    var cardNoList = mallCardList.Select(x => x.CardNo).Distinct().ToList();
                    var res_total = await CRM3OpenApiService.GetInstance.InvokeOpenAPIAsync<List<OpenApiModel.DTO.GetConsBonusSumBatchDTO>>(new OpenApiModel.DTO.GetConsBonusSumBatchRequest
                    {
                        projectId = mallID,
                        cardNoList = cardNoList
                    }, CRM3OpenApiUrlConfig.CRM3_GetConsBonusSumBatch);

                    List<OpenApiModel.DTO.GetConsBonusSumBatchDTO> resData = new List<OpenApiModel.DTO.GetConsBonusSumBatchDTO>();
                    if (res_total.Code == 1 && res_total.Data != null)
                    {
                        resData = res_total.Data;
                    }

                    foreach (var mallCard in mallCardList)
                    {
                        GetConsBonusSumBatchModel item = new GetConsBonusSumBatchModel();
                        item.UserID = mallCard.UID;
                        item.CardNo = mallCard.CardNo;

                        var dto = resData.Where(x => x.cardNo.Equals(mallCard.CardNo)).FirstOrDefault();
                        if (dto != null)
                        {
                            item.CurrentBonus = dto.currentBonus;
                            item.AmountSum = dto.amountSum;
                            item.BonusSum = dto.bonusSum;
                            item.RealAmountSum = dto.realAmountSum;
                            item.RealBonusSum = dto.realBonusSum;
                        }
                        model.Add(item);
                    }
                }
                catch (Exception ex)
                {
                    res.Code = CodeEnum.TimeOut.GetValue();
                    res.Message = CodeEnum.TimeOut.GetDesc();
                }
            }
            else
            {
                res.Code = -1;
                res.Message = "会员不存在";
            }
            res.Data = model;
            return res;
        }


        /// <summary>
        /// 获取用户消费金额总和
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="UIDList"></param>
        /// <returns></returns>
        public async Task<GetConsumeAmonutSumResponse> GetConsumeAmonutSum(long mallID, long UID, int? year)
        {
            GetConsumeAmonutSumResponse res = new GetConsumeAmonutSumResponse();
            GetConsumeAmonutSumModel model = new GetConsumeAmonutSumModel { ConsumeAmountSum = 0 };

            var mallCard = await mallCardRepo.GetAsync(t => t.MallID == mallID && t.UID == UID && t.Status != Status.Deleted && t.IsBindUser == true);
            if (mallCard != null)
            {
                try
                {
                    var res_total = await CRM3OpenApiService.GetInstance.InvokeOpenAPIAsync<OpenApiModel.DTO.GetConsumeAmonutSumDTO>(new OpenApiModel.DTO.GetConsumeAmonutSumRequest
                    {
                        projectId = mallID,
                        userRefId = mallCard.RefID,
                        year = year
                    }, CRM3OpenApiUrlConfig.CRM3_GetConsumeAmonutSum);
                    if (res_total.Code == 1 && res_total.Data != null)
                    {
                        model.ConsumeAmountSum = res_total.Data.consumeAmountSum;
                    }
                }
                catch (Exception ex)
                {
                    res.Code = CodeEnum.TimeOut.GetValue();
                    res.Message = CodeEnum.TimeOut.GetDesc();
                }
            }
            else
            {
                res.Code = -1;
                res.Message = "会员不存在";
            }
            res.Data = model;
            return res;
        }


        /// <summary>
        /// 消费积分作废
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="userID"></param>
        /// <param name="serialNumberStrong"></param>
        /// <param name="serialNumberWeak"></param>
        /// <param name="updateID"></param>
        /// <param name="updator"></param>
        /// <param name="remarks"></param>
        /// <returns></returns>
        public async Task<ResponseModel> ConsumeDiscard(long mallID, long userID, SerialNumberStrong serialNumberStrong, SerialNumberWeak serialNumberWeak, long updateID, string updator, string remarks = "")
        {
            Service.ContractModel.ResponseModel res = new Service.ContractModel.ResponseModel();

            var mallcard = await mallCardRepo.GetAsync(t => t.MallID == mallID && t.UID == userID && t.Status == Mall.Enum.Status.Normal && t.IsBindUser == true);
            if (mallcard == null)
            {
                res.Code = CodeEnum.MallCardIsNull.GetValue();
                res.Message = CodeEnum.MallCardIsNull.GetDesc();
                return res;
            }

            try
            {
                var request = new OpenApiModel.DTO.ConsumeDiscardRequest
                {
                    userRefId = mallcard.RefID,
                    discardRemark = remarks,
                    operatorId = updateID,
                    operatorName = updator
                };
                if (serialNumberStrong != null)
                {
                    var _serialNumberStrong = new OpenApiModel.DTO.SerialNumberStrong
                    {
                        projectId = mallID,
                        shopId = serialNumberStrong.ShopID,
                        shopCode = serialNumberStrong.ShopCode,
                        tradeNo = serialNumberStrong.TradeNo
                    };
                    request.serialNumberStrong = _serialNumberStrong;
                }
                else if (serialNumberWeak != null)
                {
                    var _serialNumberWeak = new OpenApiModel.DTO.SerialNumberWeakNew
                    {
                        projectId = mallID,
                        shopId = serialNumberWeak.ShopID,
                        tradeTime = serialNumberWeak.TradeTime.ToString("yyyy-MM-dd HH:mm:ss"),
                        amount = serialNumberWeak.Amount,
                        deviceId = serialNumberWeak.DeviceID,
                        tradeSerialNo = serialNumberWeak.TradeSerialNo
                    };
                    request.serialNumberWeak = _serialNumberWeak;
                }

                var response = await CRM3OpenApiService.GetInstance.InvokeOpenAPIAsync(request, CRM3OpenApiUrlConfig.CRM3_consumeBonusDiscardForOpen);

                //199=消费积分已经作废
                if (response.Code == 199)
                {
                    res.Code = CodeEnum.Success.GetValue();
                }
                else
                {
                    res.Code = response.Code;
                    res.Message = response.Message;
                }

                return res;
            }
            catch (Exception ex)
            {
                res.Code = CodeEnum.TimeOut.GetValue();
                res.Message = CodeEnum.TimeOut.GetDesc();
            }
            return res;
        }

        #region 招商蛇口 - 查询荟豆历史

        /// <summary>
        /// 查询荟豆历史
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="userid"></param>
        /// <param name="pageindex"></param>
        /// <param name="pagesize"></param>
        /// <returns></returns>
        public async Task<Service.ContractModel.GetZsskHuiDouListResponse> ZsskGetHuiDouList(long mallid, long userid, DateTime? startTime,
            DateTime? endTime, int pageindex, int pagesize)
        {
            Service.ContractModel.GetZsskHuiDouListResponse res = new Service.ContractModel.GetZsskHuiDouListResponse();
            res.Data = new GetZsskHuiDouListModel();
            res.Data.List = new List<Service.ContractModel.ZsskHuiDouModel>();

            var mallcard = await mallCardRepo.GetAsync(t => t.MallID == mallid && t.UID == userid && t.IsBindUser == true && t.Status == Mall.Enum.Status.Normal);
            if (mallcard == null)
            {
                return res;
            }
            try
            {
                var response = await CRM3OpenApiService.GetInstance.InvokeOpenAPIAsync<OpenApiModel.DTO.GetZsskHuiDouListResponse>(new OpenApiModel.DTO.GetZsskHuiDouListRequest()
                {
                    projectId = mallid,
                    userRefId = mallcard.RefID,
                    mobile = mallcard.Mobile,
                    beginDate = startTime.HasValue ? startTime.Value.ToString("yyyy-MM-dd HH:mm:ss") : "",
                    endDate = endTime.HasValue ? endTime.Value.ToString("yyyy-MM-dd HH:mm:ss") : "",
                    currentPage = pageindex,
                    pageSize = pagesize,

                }, CRM3OpenApiUrlConfig.CRM3_Zssk_GetHuiDouList); ;

                if (response.Code != CodeEnum.Success.GetValue())
                {
                    res.Code = response.Code;
                    res.Message = response.Message;
                    return res;
                }

                if (response.Data == null)
                {
                    return res;
                }

                res.Data.TotalCount = response.Data.total;
                res.Data.PageIndex = response.Data.currentPage;
                res.Data.PageSize = response.Data.pageSize;

                if (response.Data.list == null || response.Data.list.Count == 0)
                {
                    return res;
                }

                foreach (var item in response.Data.list)
                {
                    Service.ContractModel.ZsskHuiDouModel model = new Service.ContractModel.ZsskHuiDouModel();
                    model.OneUserId = item.oneUserId;
                    model.TransId = item.transId;
                    model.TransType = item.transType;
                    model.TransTime = item.transTime;
                    model.ExpirationTime = item.expirationTime;
                    model.Points = item.points;
                    model.Remark = item.remark;
                    model.RefId = item.refId;
                    model.RemainPoints = item.remainPoints;
                    model.SceneId = item.sceneId;
                    model.SceneName = item.sceneName;
                    model.BizTypeName = item.bizTypeName;
                    model.BizAccountName = item.bizAccountName;

                    res.Data.List.Add(model);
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
        /// 查询荟豆详情
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="userid"></param>
        /// <param name="transId"></param>
        /// <param name="transType"></param>
        /// <returns></returns>
        public async Task<Service.ContractModel.GetZsskHuiDouDetailResponse> ZsskGetHuiDouDetail(long mallid, long userid, string transId, int transType)
        {
            Service.ContractModel.GetZsskHuiDouDetailResponse res = new Service.ContractModel.GetZsskHuiDouDetailResponse();
            res.Data = new ZsskHuiDouTransModel();

            var mallcard = await mallCardRepo.GetAsync(t => t.MallID == mallid && t.UID == userid && t.IsBindUser == true && t.Status == Mall.Enum.Status.Normal);
            if (mallcard == null)
            {
                return res;
            }
            try
            {
                var response = await CRM3OpenApiService.GetInstance.InvokeOpenAPIAsync<OpenApiModel.DTO.GetZsskHuiDouDetailResponse>(new OpenApiModel.DTO.GetZsskHuiDouDetailRequest()
                {
                    projectId = mallid,
                    userRefId = mallcard.RefID,
                    transId = transId,
                    transType = transType

                }, CRM3OpenApiUrlConfig.CRM3_Zssk_GetHuiDouDetail);

                if (response.Code != CodeEnum.Success.GetValue())
                {
                    res.Code = response.Code;
                    res.Message = response.Message;
                    return res;
                }

                if (response.Data == null)
                {
                    return res;
                }

                res.Data.OneUserId = response.Data.oneUserId;
                res.Data.TransId = response.Data.transId;
                res.Data.TransType = response.Data.transType;
                res.Data.TransTime = response.Data.transTime;
                res.Data.ExpirationTime = response.Data.expirationTime;
                res.Data.Points = response.Data.points;
                res.Data.Remark = response.Data.remark;
                res.Data.RefId = response.Data.refId;
                res.Data.RemainPoints = response.Data.remainPoints;
                res.Data.SceneId = response.Data.sceneId;
                res.Data.SceneName = response.Data.sceneName;
                res.Data.BizTypeName = response.Data.bizTypeName;
                res.Data.BizAccountName = response.Data.bizAccountName;

                res.Data.OrderNo = response.Data.orderNo;
                res.Data.ShopName = response.Data.shopName;
                res.Data.Amount = response.Data.amount;
                res.Data.TradeTime = response.Data.tradeTime;
                res.Data.TotalAmount = response.Data.totalAmount;
            }
            catch (Exception ex)
            {
                res.Code = CodeEnum.TimeOut.GetValue();
                res.Message = CodeEnum.TimeOut.GetDesc();
            }

            return res;
        }


        /// <summary>
        /// 切换成社商银行的时候，crm中用户积分拆解详情
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="userid"></param>
        /// <returns></returns>
        public async Task<Service.ContractModel.GetCrmUserBonusDetailListResponse> GetCrmUserBonusDetailList(long mallid, long userid)
        {
            Service.ContractModel.GetCrmUserBonusDetailListResponse res = new Service.ContractModel.GetCrmUserBonusDetailListResponse();
            res.Data = new List<GetCrmUserBonusDetailListModel>();

            var mallcard = await mallCardRepo.GetAsync(t => t.MallID == mallid && t.UID == userid && t.IsBindUser == true && t.Status == Mall.Enum.Status.Normal);
            if (mallcard == null)
            {
                return res;
            }
            try
            {
                var response = await CRM3OpenApiService.GetInstance.InvokeOpenAPIAsync<OpenApiModel.DTO.GetCrmUserBonusDetailListResponse>(new OpenApiModel.DTO.GetCrmUserBonusDetailListRequest()
                {
                    projectId = mallid,
                    userRefId = mallcard.RefID

                }, CRM3OpenApiUrlConfig.CRM3_Zssk_GetCrmUserBonusDetailList);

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

                foreach (var item in response.Data)
                {
                    Service.ContractModel.GetCrmUserBonusDetailListModel model = new Service.ContractModel.GetCrmUserBonusDetailListModel();
                    model.ID = item.id;
                    model.GroupID = item.groupId;
                    model.BonusPoolID = item.bonusPoolId;
                    model.ProjectID = item.projectId;
                    model.UserID = item.userId;
                    model.ExpireTime = item.expireTime;
                    model.Mobile = item.mobile;
                    model.Bonus = item.bonus;
                    model.RefID = item.refId;
                    model.AsyncStaus = item.asyncStaus;
                    model.CallMessage = item.callMessage;
                    model.CreateTime = item.createTime;
                    model.UpdateTime = item.updateTime;

                    res.Data.Add(model);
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

        /// <summary>
        /// 查询用户命中消费积分规则
        /// </summary>
        public async Task<Service.ContractModel.GetConsumeBoostRuleResponse> GetConsumeBoostRule(long mallID, long userID, long shopID, string shopCode, long commercialTypeId)
        {
            Service.ContractModel.GetConsumeBoostRuleResponse res = new Service.ContractModel.GetConsumeBoostRuleResponse();
            var mallcard = await mallCardRepo.GetAsync(t => t.MallID == mallID && t.UID == userID && t.IsBindUser == true && t.Status == Mall.Enum.Status.Normal);
            if (mallcard == null)
            {
                res.Code = CodeEnum.MallCardIsNull.GetValue();
                res.Message = CodeEnum.MallCardIsNull.GetDesc();
                return res;
            }

            try
            {
                var response = await CRM3OpenApiService.GetInstance.InvokeOpenAPIAsync<OpenApiModel.DTO.GetConsumeBoostRuleDTO>(
                    new OpenApiModel.DTO.GetConsumeBoostRuleRequest()
                    {
                        projectId = mallID,
                        userRefId = mallcard.RefID,
                        shopId = shopID,
                        shopCode = shopCode,
                        commercialTypeId = commercialTypeId
                    },
                    CRM3OpenApiUrlConfig.CRM3_GetConsumeBoostRule);

                if (response.Code != 1)
                {
                    res.Code = response.Code;
                    res.Message = response.Message;
                    return res;
                }

                if (response.Data != null)
                {
                    var d = response.Data;
                    res.Data = new Service.ContractModel.ConsumeBoostRuleModel()
                    {
                        RuleID = d.ruleId,
                        RuleName = d.ruleName,
                        RuleLevel = d.ruleLevel,
                        IsSimpleRuleMode = d.isSimpleRuleMode,
                        ComputingMode = d.computingMode,
                        EffectiveTime = d.effectiveTime,
                        MemberCardConfigID = d.memberCardConfigId,//这里返回的是CRM3.0的会员卡ID，关联到用户中心MemberCardConfig的表的Code
                        MemberCardTitle = d.memberCardTitle,
                        MemberCardLevel = d.memberCardLevel,
                        Multiple = d.multiple,
                        Description = d.description
                    };

                    if (d.ruleItemList != null)
                    {
                        res.Data.RuleItemList = new System.Collections.Generic.List<Service.ContractModel.ConsumeBoostRuleItemModel>();
                        foreach (var item in d.ruleItemList)
                        {
                            res.Data.RuleItemList.Add(new Service.ContractModel.ConsumeBoostRuleItemModel()
                            {
                                BeginTotalAmount = item.beginTotalAmount,
                                EndTotalAmount = item.endTotalAmount,
                                Unit = item.unit,
                                Bonus = item.bonus
                            });
                        }
                    }

                    if (d.mccRuleList != null)
                    {
                        res.Data.MccRuleList = new System.Collections.Generic.List<Service.ContractModel.ConsumeBoostMccRuleModel>();
                        foreach (var item in d.mccRuleList)
                        {
                            res.Data.MccRuleList.Add(new Service.ContractModel.ConsumeBoostMccRuleModel()
                            {
                                MccId = item.mccId,
                                MccTitle = item.mccTitle,
                                Multiple = item.multiple
                            });
                        }
                    }

                    if (d.shopList != null)
                    {
                        res.Data.ShopList = new System.Collections.Generic.List<Service.ContractModel.ConsumeBoostShopInfoModel>();
                        foreach (var item in d.shopList)
                        {
                            res.Data.ShopList.Add(new Service.ContractModel.ConsumeBoostShopInfoModel()
                            {
                                ShopId = item.shopId,
                                ShopName = item.shopName,
                                ShopCode = item.shopCode
                            });
                        }
                    }

                    if (d.categoryList != null)
                    {
                        res.Data.CategoryList = new System.Collections.Generic.List<Service.ContractModel.ConsumeBoostCategoryInfoModel>();
                        foreach (var item in d.categoryList)
                        {
                            res.Data.CategoryList.Add(new Service.ContractModel.ConsumeBoostCategoryInfoModel()
                            {
                                CategoryId = item.categoryId,
                                CategoryName = item.categoryName
                            });
                        }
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
        /// 批量查询用户命中消费积分规则
        /// </summary>
        public async Task<Service.ContractModel.GetConsumeBoostRuleBatchResponse> GetConsumeBoostRuleBatch(long mallID, long userID, List<long> shopIDList)
        {
            Service.ContractModel.GetConsumeBoostRuleBatchResponse res = new Service.ContractModel.GetConsumeBoostRuleBatchResponse();
            var mallcard = await mallCardRepo.GetAsync(t => t.MallID == mallID && t.UID == userID && t.IsBindUser == true && t.Status == Mall.Enum.Status.Normal);
 
            if (mallcard == null)
            {
                res.Code = CodeEnum.MallCardIsNull.GetValue();
                res.Message = CodeEnum.MallCardIsNull.GetDesc();
                return res;
            }

            try
            {
                var response = await CRM3OpenApiService.GetInstance.InvokeOpenAPIAsync<List<OpenApiModel.DTO.GetConsumeBoostRuleBatchDTO>>(
                    new OpenApiModel.DTO.GetConsumeBoostRuleBatchRequest()
                    {
                        projectId = mallID,
                        userRefId = mallcard.RefID,
                        shopIdList = shopIDList
                    },
                    CRM3OpenApiUrlConfig.CRM3_GetConsumeBoostRuleBatch);

                if (response.Code != 1)
                {
                    res.Code = response.Code;
                    res.Message = response.Message;
                    return res;
                }

                if (response.Data != null)
                {
                    res.Data = new List<Service.ContractModel.ConsumeBoostRuleBatchModel>();
                    foreach (var d in response.Data)
                    {
                        var item = new Service.ContractModel.ConsumeBoostRuleBatchModel()
                        {
                            ShopID = d.shopId,
                            RuleID = d.ruleId,
                            RuleName = d.ruleName,
                            RuleLevel = d.ruleLevel,
                            IsSimpleRuleMode = d.isSimpleRuleMode,
                            ComputingMode = d.computingMode,
                            EffectiveTime = d.effectiveTime,
                            MemberCardConfigID = d.memberCardConfigId,
                            MemberCardTitle = d.memberCardTitle,
                            MemberCardLevel = d.memberCardLevel,
                            Multiple = d.multiple,
                            Description = d.description
                        };

                        if (d.ruleItemList != null)
                        {
                            item.RuleItemList = new List<Service.ContractModel.ConsumeBoostRuleItemModel>();
                            foreach (var ri in d.ruleItemList)
                            {
                                item.RuleItemList.Add(new Service.ContractModel.ConsumeBoostRuleItemModel()
                                {
                                    BeginTotalAmount = ri.beginTotalAmount,
                                    EndTotalAmount = ri.endTotalAmount,
                                    Unit = ri.unit,
                                    Bonus = ri.bonus
                                });
                            }
                        }

                        if (d.mccRuleList != null)
                        {
                            item.MccRuleList = new List<Service.ContractModel.ConsumeBoostMccRuleModel>();
                            foreach (var mr in d.mccRuleList)
                            {
                                item.MccRuleList.Add(new Service.ContractModel.ConsumeBoostMccRuleModel()
                                {
                                    MccId = mr.mccId,
                                    MccTitle = mr.mccTitle,
                                    Multiple = mr.multiple
                                });
                            }
                        }

                        if (d.shopList != null)
                        {
                            item.ShopList = new List<Service.ContractModel.ConsumeBoostShopInfoModel>();
                            foreach (var s in d.shopList)
                            {
                                item.ShopList.Add(new Service.ContractModel.ConsumeBoostShopInfoModel()
                                {
                                    ShopId = s.shopId,
                                    ShopName = s.shopName,
                                    ShopCode = s.shopCode
                                });
                            }
                        }

                        if (d.categoryList != null)
                        {
                            item.CategoryList = new List<Service.ContractModel.ConsumeBoostCategoryInfoModel>();
                            foreach (var c in d.categoryList)
                            {
                                item.CategoryList.Add(new Service.ContractModel.ConsumeBoostCategoryInfoModel()
                                {
                                    CategoryId = c.categoryId,
                                    CategoryName = c.categoryName
                                });
                            }
                        }

                        res.Data.Add(item);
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
        /// 消费判重检查，判断当前项目下有无积分成功的记录
        /// </summary>
        public async Task<Service.ContractModel.GetConsumeHistoryCheckResponse> GetConsumeHistoryCheck(Service.ContractModel.GetConsumeHistoryCheckRequest request)
        {
            Service.ContractModel.GetConsumeHistoryCheckResponse res = new Service.ContractModel.GetConsumeHistoryCheckResponse();
            var mallcard = await mallCardRepo.GetAsync(t => t.MallID == request.MallID && t.UID == request.UserID && t.IsBindUser == true && t.Status == Mall.Enum.Status.Normal);
            if (mallcard == null)
            {
                res.Code = CodeEnum.MallCardIsNull.GetValue();
                res.Message = CodeEnum.MallCardIsNull.GetDesc();
                return res;
            }

            try
            {
                var response = await CRM3OpenApiService.GetInstance.InvokeOpenAPIAsync<OpenApiModel.DTO.ConsumeHistoryCheckDTO>(
                    new OpenApiModel.DTO.ConsumeHistoryCheckRequest()
                    {
                        projectId = request.MallID,
                        userRefId = mallcard.RefID,
                        refID = request.RefID,
                        shopID = request.ShopID,
                        shopCode = request.ShopCode,
                        amount = request.Amount,
                        consBonusOrigin = request.ConsBonusOrigin.GetValue(),
                        tradeSerialNo = request.TradeSerialNo,
                        tradeNO = request.TradeNO,
                        deviceID = request.DeviceID,
                        tradeTime = request.TradeTime,
                        appChannelID = request.AppChannelID
                    },
                    CRM3OpenApiUrlConfig.CRM3_GetConsumeHistoryCheck);


                if (response.Data != null)
                {
                    var d = response.Data;


                    res.Data = new Service.ContractModel.ConsumeHistoryCheckModel()
                    {
                        MallID = d.projectID,
                        ShopID = d.shopID,
                        Bonus = d.bonus,
                        Remark = d.remark,
                        CreateTime = d.createTime,
                        TradeID = d.tradeID,
                        Amount = d.amount,
                        RealAmount = d.realAmount,
                        ReturnAmount = d.returnAmount,
                        ReturnBonus = d.returnBonus,
                        TradeNo = d.tradeNo,
                        TradeSerialNo = d.tradeSerialNo,
                        TradeTime = d.tradeTime,
                        RealBonus = d.realBonus,
                        UserID = d.userId,
                        Mobile = d.mobile,
                        UserRefId = d.userRefId,
                        CardNo = d.cardNo
                    };

                    if (response.Code == 2104)
                    {
                        MallCard mallCard_res = null;
                        if (!string.IsNullOrWhiteSpace(d.userRefId))
                        {
                            mallCard_res = await mallCardRepo.GetAsync(g => g.MallID == request.MallID && g.RefID == d.userRefId && g.IsBindUser == true && g.Status != Status.Deleted);
                        }
                        if (mallCard_res == null)
                        {
                            if (!string.IsNullOrWhiteSpace(d.cardNo))
                            {
                                mallCard_res = await mallCardRepo.GetAsync(g => g.MallID == request.MallID && g.CardNo == d.cardNo && g.IsBindUser == true && g.Status != Status.Deleted);
                            }
                        }
                        if (mallCard_res == null)
                        {
                            if (!string.IsNullOrWhiteSpace(d.mobile))
                            {
                                mallCard_res = await mallCardRepo.GetAsync(g => g.MallID == request.MallID && g.Mobile == d.mobile && g.IsBindUser == true && g.Status != Status.Deleted);
                            }
                        }
                        res.Data.UserID = mallCard_res?.UID ?? 0;
                    }
                    else
                    {
                        res.Data.UserID = mallcard.UID;
                    }
                }


                if (response.Code != 1)
                {
                    res.Code = response.Code;
                    res.Message = response.Message;
                    return res;
                }


            }
            catch (Exception)
            {
                res.Code = CodeEnum.TimeOut.GetValue();
                res.Message = CodeEnum.TimeOut.GetDesc();
            }

            return res;
        }


        /// <summary>
        /// 商户消费积分规则查询
        /// </summary>
        public async Task<Service.ContractModel.GetShopConsumeBoostRuleResponse> GetShopConsumeBoostRule(long mallID, List<long> shopIDList)
        {
            Service.ContractModel.GetShopConsumeBoostRuleResponse res = new Service.ContractModel.GetShopConsumeBoostRuleResponse();

            try
            {
                var response = await CRM3OpenApiService.GetInstance.InvokeOpenAPIAsync<List<OpenApiModel.DTO.GetShopConsumeBoostRuleDTO>>(
                    new OpenApiModel.DTO.GetShopConsumeBoostRuleRequest()
                    {
                        projectId = mallID,
                        shopIdList = shopIDList
                    },
                    CRM3OpenApiUrlConfig.CRM3_GetShopConsumeBoostRule);

                if (response.Code != 1)
                {
                    res.Code = response.Code;
                    res.Message = response.Message;
                    return res;
                }

                if (response.Data != null)
                {
                    res.Data = new List<Service.ContractModel.ShopConsumeBoostRuleModel>();
                    foreach (var d in response.Data)
                    {
                        var item = new Service.ContractModel.ShopConsumeBoostRuleModel()
                        {
                            ShopID = d.shopId,
                            RuleID = d.ruleId,
                            RuleName = d.ruleName,
                            RuleLevel = d.ruleLevel,
                            IsSimpleRuleMode = d.isSimpleRuleMode,
                            ComputingMode = d.computingMode,
                            EffectiveTime = d.effectiveTime,
                            ShopList = d.shopList,
                            CategoryList = d.categoryList,
                            Description = d.description
                        };

                        if (d.ruleItemList != null)
                        {
                            item.RuleItemList = new List<Service.ContractModel.ConsumeBoostRuleItemModel>();
                            foreach (var ri in d.ruleItemList)
                            {
                                item.RuleItemList.Add(new Service.ContractModel.ConsumeBoostRuleItemModel()
                                {
                                    BeginTotalAmount = ri.beginTotalAmount,
                                    EndTotalAmount = ri.endTotalAmount,
                                    Unit = ri.unit,
                                    Bonus = ri.bonus
                                });
                            }
                        }

                        if (d.mccRuleList != null)
                        {
                            item.MccRuleList = new List<Service.ContractModel.ShopConsumeMccRuleModel>();
                            foreach (var mr in d.mccRuleList)
                            {
                                item.MccRuleList.Add(new Service.ContractModel.ShopConsumeMccRuleModel()
                                {
                                    MccId = mr.mccId,
                                    Multiple = mr.multiple
                                });
                            }
                        }

                        if (d.categoryDoubleList != null)
                        {
                            item.CategoryDoubleList = new List<Service.ContractModel.ShopConsumeCategoryDoubleModel>();
                            foreach (var cd in d.categoryDoubleList)
                            {
                                item.CategoryDoubleList.Add(new Service.ContractModel.ShopConsumeCategoryDoubleModel()
                                {
                                    CategoryId = cd.categoryId,
                                    SubCategoryIdList = cd.subCategoryIdList
                                });
                            }
                        }

                        res.Data.Add(item);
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
    }
}