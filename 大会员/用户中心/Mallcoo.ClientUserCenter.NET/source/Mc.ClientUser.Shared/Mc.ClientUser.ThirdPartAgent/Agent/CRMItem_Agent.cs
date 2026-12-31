using Mc.ClientUser.ThirdPartAgent.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.ClientUser.ThirdPartAgent.Model;
using Mc.ClientUser.Util;
using Newtonsoft.Json.Linq;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Enum;
using Mc.Mall.Entity;
using Mc.ClientUser.ThirdPartAgent.Base;
using Mc.ClientUser.Repository;
using Mc.Mall.Enum;
using MongoDB.Repository;
using MongoDB.Driver;
using Mc.Mall.PPEntity;
using Mc.ClientUser.Service.ContractModel;
using Mc.ClientUser.MQ.Model.SubModel;
using System.Linq.Expressions;
using Mc.ClientUser.ThirdPartAgent.Interface.Model;

namespace Mc.ClientUser.ThirdPartAgent.Agent
{
    /// <summary>
    /// 项目版代理
    /// </summary>
    public class CRMItem_Agent : UserBase, IUser
    {
        private string ApiUrl = System.Configuration.ConfigurationManager.AppSettings["API"];
        private MemberCardConfig_PPRepo memberCardConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MemberCardConfig_PPRepo>();
            }
        }

        private MallCard_PPRepo mallCardRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCard_PPRepo>();
            }
        }
        private User_PPRepo userRepo
        {
            get
            {
                return RepositoryContainer.Resolve<User_PPRepo>();
            }
        }
        //private AppSetting_Repo appSetting_Repo
        //{
        //    get
        //    {
        //        try
        //        {
        //            return RepositoryContainer.Resolve<AppSetting_Repo>();
        //        }
        //        catch (Exception ex)
        //        {
        //            return null;
        //        }
        //    }
        //}
        private Mall_PPRepo mall_PPRepo
        {
            get
            {
                try
                {
                    return RepositoryContainer.Resolve<Mall_PPRepo>();
                }
                catch (Exception ex)
                {
                    return null;
                }
            }
        }



        #region 用户信息
        public async Task<Mall.Entity.User> GetUser(long mallid, long userid)
        {
            Mall.Entity.User userre = null;
            //var appSetting = await appSetting_Repo.GetAsync(t => t.IDList.Contains(mallid));
            //if (appSetting == null)
            //{
            //    return null;
            //}
            //var user = await userRepo.GetAsync(x => x.ID == userid && x.Status == Status.Normal);
            //if (user != null)
            //{
            //    var pwdinfo = user.UserPwd.FirstOrDefault(t => t.Type == appSetting.ProjectType);
            //    if (pwdinfo != null)
            //    {
            //        userre = new Mall.Entity.User();
            //        userre.ID = user.ID;
            //        userre.Mobile = pwdinfo.Mobile;
            //        userre.Avatar = pwdinfo.Avatar;
            //        userre.NickName = pwdinfo.NickName;
            //    }
            //}
            return userre;
        }
        public new async Task<Mall.Entity.User> GetUserByMobile(long mallid, string mobile)
        {
            Mall.Entity.User userre = null;
            //var appSetting = await appSetting_Repo.GetAsync(t => t.IDList.Contains(mallid));
            //if (appSetting == null)
            //{
            //    return null;
            //}
            //var user = await userRepo.GetUserByMobile(appSetting.ProjectType, mobile);
            //if (user != null)
            //{
            //    var pwdinfo = user.UserPwd.FirstOrDefault(t => t.Type == appSetting.ProjectType);
            //    if (pwdinfo != null)
            //    {
            //        userre = new Mall.Entity.User();
            //        userre.ID = user.ID;
            //        userre.Mobile = pwdinfo.Mobile;
            //        userre.Avatar = pwdinfo.Avatar;
            //        userre.NickName = pwdinfo.NickName;
            //    }
            //}
            return userre;
        }
        #endregion

        #region 会员
        public async Task<Mc.ClientUser.Entity.MallCard> GetMallCard(long mallID, long userID = 0, long ID = 0, string cardNo = "", string mobile = "", string refID = "", bool isonlythirdCRM = false, bool isrealBonus = false, bool isIgnoreState = false, bool isNotSyncMemberInfo = false)
        {
            Mc.ClientUser.Entity.MallCard mallcard = null;
            try
            {
                try
                {
                    if (isonlythirdCRM)
                    {
                        string requesturl = "/v3/NonStandard/GetCardInfo";
                        string postUrl = ApiUrl + requesturl;
                        string postparam = "mid=" + mallID + "&mobile=" + mobile + "&cardNO=" + cardNo;

                        string result = Common.GetReponseByURL(postUrl, postparam);
                        JObject jodetail = JObject.Parse(result);
                        if (!string.IsNullOrEmpty(jodetail["m"].ToString()))
                        {
                            if (jodetail["m"].ToString() == "1")//成功
                            {
                                string username = jodetail["d"]["UserName"] != null ? jodetail["d"]["UserName"].ToString() : "";
                                string cn = jodetail["d"]["CardNo"] != null ? jodetail["d"]["CardNo"].ToString() : "";
                                //string cardid = jodetail["d"]["mc"]["cid"] != null ? jodetail["d"]["mc"]["cid"].ToString() : "";
                                string t = jodetail["d"]["Mobile"] != null ? jodetail["d"]["Mobile"].ToString() : "";
                                string cardtitle = jodetail["d"]["CardTypeName"] != null ? jodetail["d"]["CardTypeName"].ToString() : "";
                                double bonus = 0;
                                if (jodetail["d"]["Bonus"] != null)
                                {
                                    double.TryParse(jodetail["d"]["Bonus"].ToString(), out bonus);
                                }

                                GenderType gender = GenderType.Female;
                                //if (jodetail["d"]["mc"]["g"] != null)
                                //{
                                //    if (jodetail["d"]["mc"]["g"].ToString() == "0")
                                //    {
                                //        gender = GenderType.Unknown;
                                //    }
                                //    else if (jodetail["d"]["mc"]["g"].ToString() == "1")
                                //    {
                                //        gender = GenderType.Male;
                                //    }
                                //    else if (jodetail["d"]["mc"]["g"].ToString() == "2")
                                //    {
                                //        gender = GenderType.Female;
                                //    }
                                //}
                                mallcard = new Mc.ClientUser.Entity.MallCard()
                                {
                                    UserName = username,
                                    CardNo = cn,
                                    Mobile = t,
                                    //RefID = cardid,
                                    Gender = gender,
                                    CardTitle = cardtitle,
                                    MallID = mallID,
                                    UID = userID,
                                    Bonus = bonus,
                                    //AuthStatus = AuthStatus.Authenticated
                                };
                            }

                        }
                    }
                    else
                    {
                        if (isrealBonus)
                        {
                            string requesturl = "/v3/mallcard/mymallcard";
                            string postUrl = ApiUrl + requesturl;
                            string postparam = "_s=3&m=" + userID + "&mid=" + mallID + "&cn=" + cardNo;

                            string result = Common.GetReponseByURL(postUrl, postparam);
                            JObject jodetail = JObject.Parse(result);
                            if (!string.IsNullOrEmpty(jodetail["m"].ToString()))
                            {
                                if (jodetail["m"].ToString() == "1")//成功
                                {
                                    string username = jodetail["d"]["mc"]["n"] != null ? jodetail["d"]["mc"]["n"].ToString() : "";
                                    string cn = jodetail["d"]["mc"]["cn"] != null ? jodetail["d"]["mc"]["cn"].ToString() : "";
                                    string cardid = jodetail["d"]["mc"]["cid"] != null ? jodetail["d"]["mc"]["cid"].ToString() : "";
                                    string t = jodetail["d"]["mc"]["t"] != null ? jodetail["d"]["mc"]["t"].ToString() : "";
                                    string cardtitle = jodetail["d"]["mc"]["g"] != null ? jodetail["d"]["mc"]["g"].ToString() : "";
                                    double bonus = 0;
                                    if (jodetail["d"]["mc"]["p"] != null)
                                    {
                                        double.TryParse(jodetail["d"]["mc"]["p"].ToString(), out bonus);
                                    }

                                    GenderType gender = GenderType.Female;
                                    if (jodetail["d"]["mc"]["g"] != null)
                                    {
                                        if (jodetail["d"]["mc"]["g"].ToString() == "0")
                                        {
                                            gender = GenderType.Unknown;
                                        }
                                        else if (jodetail["d"]["mc"]["g"].ToString() == "1")
                                        {
                                            gender = GenderType.Male;
                                        }
                                        else if (jodetail["d"]["mc"]["g"].ToString() == "2")
                                        {
                                            gender = GenderType.Female;
                                        }
                                    }
                                    mallcard = new Mc.ClientUser.Entity.MallCard()
                                    {
                                        UserName = username,
                                        CardNo = cn,
                                        Mobile = t,
                                        RefID = cardid,
                                        Gender = gender,
                                        CardTitle = cardtitle,
                                        MallID = mallID,
                                        UID = userID,
                                        Bonus = bonus,
                                        //AuthStatus = AuthStatus.Authenticated
                                    };
                                }

                            }
                        }
                        else
                        {
                            string requesturl = "/v3/mallcard/MyNRTMallCard";
                            string postUrl = ApiUrl + requesturl;
                            string postparam = "m=" + userID + "&mid=" + mallID;

                            string result = Common.GetReponseByURL(postUrl, postparam);
                            JObject jodetail = JObject.Parse(result);
                            if (!string.IsNullOrEmpty(jodetail["m"].ToString()))
                            {
                                if (jodetail["m"].ToString() == "1")//成功
                                {
                                    string username = jodetail["d"]["n"] != null ? jodetail["d"]["n"].ToString() : "";
                                    string cn = jodetail["d"]["cn"] != null ? jodetail["d"]["cn"].ToString() : "";
                                    string cardid = jodetail["d"]["cid"] != null ? jodetail["d"]["cid"].ToString() : "";
                                    string t = jodetail["d"]["t"] != null ? jodetail["d"]["t"].ToString() : "";
                                    string cardtitle = jodetail["d"]["g"] != null ? jodetail["d"]["g"].ToString() : "";
                                    double bonus = 0;
                                    if (jodetail["d"]["p"] != null)
                                    {
                                        double.TryParse(jodetail["d"]["p"].ToString(), out bonus);
                                    }

                                    GenderType gender = GenderType.Unknown;
                                    if (jodetail["d"]["gd"] != null)
                                    {
                                        if (jodetail["d"]["gd"].ToString() == "0")
                                        {
                                            gender = GenderType.Unknown;
                                        }
                                        else if (jodetail["d"]["gd"].ToString() == "1")
                                        {
                                            gender = GenderType.Male;
                                        }
                                        else if (jodetail["d"]["gd"].ToString() == "2")
                                        {
                                            gender = GenderType.Female;
                                        }
                                    }
                                    mallcard = new Mc.ClientUser.Entity.MallCard()
                                    {
                                        UserName = username,
                                        CardNo = cn,
                                        Mobile = t,
                                        RefID = cardid,
                                        Gender = gender,
                                        CardTitle = cardtitle,
                                        MallID = mallID,
                                        UID = userID,
                                        Bonus = bonus,
                                        //AuthStatus = AuthStatus.Authenticated
                                    };
                                }

                            }
                        }
                    }
                }
                catch
                {
                    return null;
                }
                return mallcard;


            }
            catch
            {
                return null;
            }

            return mallcard;

        }
        public async Task<BonusUpdateDModel> UpdateBonus(long mallid, long userid, double bonus, string password, BonusAction bonusAction, string reason = "", string refID = "", double cost = 0, string other = "", string shopName = "", int businessSourceID = 0, string businessSourceData = "", bool isAsynchronous = false, DateTime? BonusTime = null, long creatorID = 0, string creator = "", DateTime? bonusClearTime = null, string oriRefID_Revoke = "")
        {
            BonusUpdateDModel res = new BonusUpdateDModel();
            return res;
        }
        public async Task<BaseModel> AddMallCard(Mc.ClientUser.Entity.MallCard mallcard, bool IsChangeCard = false, string cardCode = "", string unionID = "")
        {
            BaseModel res = new BaseModel();
            return res;
        }

        public async Task<BaseModel> UpdateMallCard(long id, Mc.ClientUser.Entity.MallCard mallcard, string cardCode, string remark, int? gradeChangeType, string graderecordRemark, Status? status, bool isChangeMallCard = true, int businessType = 0, string businessName = "", string businessParameter = "")
        {
            BaseModel res = new BaseModel();
            return res;
        }

        public async Task<double> GetUserRealBonus(long mallid, long userid)
        {
            double bonus = -1;
            //var mallcard = await mallCardRepo.GetAsync(t => t.MallID == mallid && t.UID == userid && t.Status == Status.Normal);
            //if (mallcard != null)
            //{
            //    bonus = MallCardHelper.MallCardOutSideHelper.QueryUserBonus(mallid, MallCardHelper.QueryType.CardNo, mallcard.CardID, mallcard.UID).d;
            //}
            return bonus;
        }

        /// <summary>
        /// 添加积分历史
        /// </summary>
        /// <param name="bonusHistoryUser"></param>
        /// <returns></returns>
        public async Task<bool> AddBonusHistory(BonusHistoryUser bonusHistoryUser)
        {
            return false;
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
            BonusHistoryListDModel res = new BonusHistoryListDModel();
            return res;
        }
        #endregion

        #region 会员卡配置

        public async Task<MemberCardConfig> GetMemberCardConfig(long id)
        {
            MemberCardConfig membercardconfig = null;
            var memcc = await memberCardConfigRepo.GetAsync(t => t.ID == id);
            if (memcc != null)
            {
                membercardconfig = new MemberCardConfig();
                membercardconfig.ID = memcc.ID;
                membercardconfig.CardLevel = (CardLevel)memcc.Level;
                membercardconfig.MallID = memcc.MallID;
                membercardconfig.MallName = memcc.MallName;
                membercardconfig.Photo = memcc.Photo;
                membercardconfig.ShopID = memcc.ShopID;
                membercardconfig.ShopName = memcc.ShopName;
                membercardconfig.Status = memcc.Status;
                membercardconfig.Title = memcc.Title;
            }
            return membercardconfig;
        }

        public async Task<List<MemberCardConfig>> GetMemberCardConfigList(long? mallID)
        {

            List<MemberCardConfig> mcclist = new List<MemberCardConfig>();
            List<MemberCardConfig_PP> memberCardConfigList = new List<MemberCardConfig_PP>();
            if (mallID.HasValue)
            {
                var mall = await mall_PPRepo.GetAsync(t => t.ID == mallID);
                if (mall != null && mall.GroupID.HasValue && mall.GroupMallUseOwnCRM == false)
                {
                    memberCardConfigList = await memberCardConfigRepo.GetListByGroupID(mall.GroupID);
                }
                else
                {
                    memberCardConfigList = await memberCardConfigRepo.GetList(mallID);
                }
            }
            else
            {
                memberCardConfigList = await memberCardConfigRepo.GetList(mallID);
            }
            if (memberCardConfigList != null && memberCardConfigList.Count > 0)
            {
                memberCardConfigList.ForEach(memcc =>
                {
                    mcclist.Add(new MemberCardConfig()
                    {
                        ID = memcc.ID,
                        CardLevel = (CardLevel)memcc.Level,
                        MallID = memcc.MallID,
                        MallName = memcc.MallName,
                        Photo = memcc.Photo,
                        ShopID = memcc.ShopID,
                        ShopName = memcc.ShopName,
                        Status = memcc.Status,
                        Title = memcc.Title
                    });
                });
            }
            return mcclist;
        }

        public async Task<Dictionary<Mc.ClientUser.Entity.MallCard, UserInfo>> GetThirdMallCardList(long mallID, string mobile, long uid, string userinfostr, string unionID = "")
        {
            Dictionary<Mc.ClientUser.Entity.MallCard, UserInfo> res = new Dictionary<Mc.ClientUser.Entity.MallCard, UserInfo>();
            return res;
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

        public async Task<BaseModel> UpdateUserInfo(UserInfo userinfo, long uid, long mallID, string userinfoStr = "", long updatorID = 0, string updator = "", int modifySource = 0)
        {
            BaseModel res = new BaseModel();
            return res;
        }

        public async Task<CodeDModel> GetCode(long mallID, string cardNo, string mobile, string refID, long uid = 0)
        {
            CodeDModel model = new Model.CodeDModel() { BarCode = cardNo, QrCode = cardNo };
            return model;
        }

        public async Task<BaseModel> ChangeUserMobile(MallCard mallCard, long mallid, long userid, string newMobile, string oldMobile, long updatorID, string updator)
        {
            BaseModel res = new BaseModel();
            return res;
        }

        public async Task<BaseModel> ChangeUserMobileCheck(long mallid, string mobile)
        {
            BaseModel res = new BaseModel();
            return res;
        }

        public async Task<BonusRollbackDModel> BonusRollback(long mallID, long UID, string TradeSerialNo, BonusAction BonusAction)
        {
            BonusRollbackDModel res = new BonusRollbackDModel();
            return res;
        }

        public async Task<Dictionary<MallCard, UserInfo>> GetThirdMallCardList(long mallID, string mobile, long uid, string userinfostr = "", UserInfo userinfotemp = null, BindSearchType? bindSearchType = null, string openID = "", string unionID = "")
        {
            Dictionary<MallCard, UserInfo> res = new Dictionary<MallCard, UserInfo>();
            return res;
        }
        public async Task<BonusClearDModel> BonusClear(long mallID, long UID)
        {
            BonusClearDModel res = new BonusClearDModel();
            return res;
        }

        public async Task RegisterPotentialUser(long mallID, string openID)
        {
            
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

        public async Task<GradeMarginConditionModelResponse> GetMallCardUpCondition(long mallID, long userID, string refID)
        {
            GradeMarginConditionModelResponse res = new GradeMarginConditionModelResponse();
            return res;
        }

        public async Task<GradeChangeRuleV2CModelResponse> GetGradeChangeRuleV2List(long mallID, long userID)
        {
            GradeChangeRuleV2CModelResponse response = new GradeChangeRuleV2CModelResponse();
            response.Data = new List<GradeChangeRuleV2CModel>();
            return response;
        }


        public async Task<GradeMarginConditionModelResponse> GetMallCardUpCondition(GradeMarginConditionModelRequest request)
        {
            GradeMarginConditionModelResponse res = new GradeMarginConditionModelResponse();
            res.Data = new GradeMarginConditionModel();
            return res;
        }
        /// <summary>
        /// 获取商场会员卡相关配置
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<Mc.ClientUser.Service.ContractModel.MallCardSettingResponse> GetMallCardSettingAsync(long mallID)
        {
            Mc.ClientUser.Service.ContractModel.MallCardSettingResponse res = new MallCardSettingResponse();
            return res;
        }
        public async Task<int> CRMType(long mallID)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> LoginOffMallCard(long mallid, long userid, long loginofftype, UserLoginOffWays userLoginOffWays, string remarks, long creatorID = 0, string creator = "")
        {
            return false;
        }

        public async Task<ModifyVipBonusRevokeResponse> ModifyVipBonusRevoke(ModifyVipBonusRevokeRequest request)
        {
            ModifyVipBonusRevokeResponse res = new ModifyVipBonusRevokeResponse();
            return res;
        }
        #region 获取会员等级变更记录信息
        /// <summary>
        /// 获取会员等级变更记录信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetGradeRecordResponse> GetGradeRecord(long mallID, long userID)
        {
            GetGradeRecordResponse res = new GetGradeRecordResponse();
            return res;
        }
        /// <summary>
        /// 获取商场待审核的超上限积分
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<GetWaitApproveBonusLimitResponse> GetWaitApproveBonusLimit(long mallID)
        {
            GetWaitApproveBonusLimitResponse res = new GetWaitApproveBonusLimitResponse();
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
            return res;
        }

        public async Task<GetMallCardPreDeConditionResponse> GetMallCardPreDeCondition(long mallID, long userID, string refID)
        {
            GetMallCardPreDeConditionResponse res = new GetMallCardPreDeConditionResponse();
            return res;
        }

        public async Task<UserExpiredBounsPlanResponse> GetUserExpiredBounsPlan(long mallID, long userID, string refID, DateTime? clearTime, int? clearPlanType)
        {
            UserExpiredBounsPlanResponse res = new UserExpiredBounsPlanResponse();
            return res;
        }
        public async Task<bool> LoginOffMallCardOnly(MallCard mallCard, long loginofftype, UserLoginOffWays userLoginOffWays, string remarks, long creatorID = 0, string creator = "")
        {
            return false;
        }

        public async Task<ResponseModel> AddProtectionRecord(long mallID, long userID, string refID)
        {
            ResponseModel res = new ResponseModel();
            return res;
        }

        public async Task<BaseModel> ChangeUserMobileWithoutNotificationAsync(long mallID, long userID, string newMobile, string oldMobile, string remark)
        {
            BaseModel res = new BaseModel();
            return res;
        }

        public async Task<GetLastGradeRecordResponse> GetLastGradeRecord(long mallID, long userID)
        {
            GetLastGradeRecordResponse res = new GetLastGradeRecordResponse();
            return res;
        }

        public async Task<ResponseModel> MergeMember(long mallID, string mobile, User user, MallCard mallCard, Dictionary<string, string> fileDataDict, UserInfo userInfo, string userInfoStr = "")
        {
            ResponseModel res = new ResponseModel();

            return res;
        }

        public async Task<ResponseModel> UpdateMemberLevel(long mallID, MallCard mallCard, string cardCode, int adjustmentWay, long updatorID, string updator)
        {
            ResponseModel res = new ResponseModel();

            return res;
        }

        public async Task<ResponseModel> UpgradeMemberLevelWithWhite(long mallID, MallCard mallCard, long positionMemberCardConfigId, DateTime? startTime, DateTime? endTime, long operateId, string @operator, string remark)
        {
            return new ResponseModel();
        }

        public async Task<MallCard> MemberToolsActiveMallCard(long mallid, long uid, string mobile, string cardno, string refid)
        {
            return null;
        }

        public async Task<NewGradeChangeRuleResponse> GetNewGradeChangeRuleList(long mallID, long userID)
        {
            NewGradeChangeRuleResponse res = new NewGradeChangeRuleResponse();

            return res;
        }

        public async Task<GetMallCardPreDeConditionResponse> GetNewMallCardPreDeCondition(long mallID, long userID, string refID)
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
