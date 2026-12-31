
using Mc.ClientUser.Entity;
using Mc.ClientUser.Enum;
using Mc.ClientUser.Service.ContractModel;
using Mc.ClientUser.ThirdPartAgent.Interface.Model;
using Mc.ClientUser.ThirdPartAgent.Model;
using Mc.Mall.Entity;
using Mc.Mall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.ThirdPartAgent.Interface
{
    /// <summary>
    /// 会员接口
    /// </summary>
    public interface IUser
    {
        #region 用户信息
        /// <summary>
        /// 获取用户-根据商场&用户ID
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="userID"></param>
        /// <returns></returns>
        Task<Mc.Mall.Entity.User> GetUserByID(long mallid, long userID);
        /// <summary>
        /// 根据手机号查询用户
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="phone"></param>
        /// <returns></returns>
        Task<Mc.Mall.Entity.User> GetUserByMobile(long mallid, string mobile);
        /// <summary>
        /// 根据手机号查询用户(微信专用)
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="mobile"></param>
        /// <param name="oauthid"></param>
        /// <returns></returns>
        Task<UserDModel> GetUserByMobile(long mallid, string mobile, string oauthid);
        /// <summary>
        /// 查询用户
        /// </summary>
        /// <param name="userid"></param>
        /// <returns></returns>
        Task<Mc.Mall.Entity.User> GetUser(long mallid, long userid);
        /// <summary>
        /// 更改用户手机号
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="userid"></param>
        /// <param name="mobile"></param>
        /// <returns></returns>
        Task<BaseModel> ChangeUserMobile(MallCard mallCard, long mallid, long userid, string newMobile, string oldMobile, long updatorID, string updator);

        Task<BaseModel> ChangeUserMobileCheck(long mallid, string mobile);

        #region 添加用户
        /// <summary>
        /// 添加会员
        /// </summary>
        /// <param name="userDM"></param>
        /// <returns></returns>
        Task AddUser(Mc.Mall.Entity.User user);
        #endregion

        #region 修改用户
        /// <summary>
        /// 修改会员
        /// </summary>
        /// <param name="userDM"></param>
        /// <returns></returns>
        Task UpdateUser(Mc.Mall.Entity.User user);
        #endregion
        #endregion

        #region 会员信息
        Task<Mc.ClientUser.Entity.MallCard> GetMallCard(long mallID, long userID = 0, long ID = 0, string cardNo = "", string mobile = "", string refID = "", bool isonlythirdCRM = false, bool isrealBonus = false, bool isIgnoreState = false, bool isNotSyncMemberInfo = false);
        /// <summary>
        /// 查询会员卡
        /// </summary>
        /// <param name="userID">用户ID</param>
        /// <returns></returns>
        //Task<Mc.ClientUser.Entity.MallCard> GetMallCardByUserID(long userID);
        /// <summary>
        /// 查询会员卡
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        //Task<Mc.ClientUser.Entity.MallCard> GetMallCard(long id);
        //Task<Mc.ClientUser.Entity.MallCard> GetMallCard(long mallID, string cardNO = "", string mobile = "");

        //查询第三方开卡列表
        Task<Dictionary<MallCard, UserInfo>> GetThirdMallCardList(long mallID, string mobile, long uid, string userinfostr = "", UserInfo userinfotemp = null, BindSearchType? bindSearchType = null, string openID = "", string unionID = "");
        /// <summary>
        /// 更新会员卡
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        Task<BaseModel> UpdateMallCard(long id, Mc.ClientUser.Entity.MallCard mallcard, string cardCode, string remark, int? gradeChangeType, string graderecordRemark, Status? status, bool isChangeMallCard = true, int businessType = 0, string businessName = "", string businessParameter = "");
        /// <summary>
        ///更新userinfo
        /// </summary>
        /// <param name="userinfo"></param>
        /// <returns></returns>
        Task<BaseModel> UpdateUserInfo(UserInfo userinfo, long uid, long mallID, string userinfoStr = "", long updatorID = 0, string updator = "", int modifySource = 0);
        /// <summary>
        /// 新增会员卡
        /// </summary>
        /// <param name="mallcard"></param>
        /// <returns></returns>
        Task<BaseModel> AddMallCard(Mc.ClientUser.Entity.MallCard mallcard, bool IsChangeCard = false, string cardCode = "", string unionID = "");
        /// <summary>
        /// 更新积分
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="userid"></param>
        /// <param name="bonus"></param>
        /// <param name="password"></param>
        /// <returns></returns>
        Task<BonusUpdateDModel> UpdateBonus(long mallid, long userid, double bonus, string password, BonusAction bonusAction, string reason = "", string refID = "", double cost = 0, string other = "", string shopName = "", int businessSourceID = 0, string businessSourceData = "", bool isAsynchronous = false, DateTime? BonusTime = null, long creatorID = 0, string creator = "",DateTime? bonusClearTime=null,string oriRefID_Revoke = "");
        /// <summary>
        /// 添加积分历史
        /// </summary>
        /// <param name="bonusHistoryUser"></param>
        /// <returns></returns>
        Task<bool> AddBonusHistory(BonusHistoryUser bonusHistoryUser);
        /// <summary>
        /// 获取积分历史记录
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="userid"></param>
        /// <param name="pageindex"></param>
        /// <param name="pagesize"></param>
        /// <returns></returns>
        Task<BonusHistoryListDModel> GetBonusHistoryList(long mallid, long userid, DateTime? bonusStartTime, DateTime? bonusEndTime, int pageindex, int pagesize);
        /// <summary>
        /// 注销删除会员（只能由User/LoginOff用户注销接口调用，因为它会注销集团下所有会员池下所有会员）
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="userid"></param>
        /// <returns></returns>
        Task<bool> LoginOffMallCard(long mallid, long userid, long loginofftype, UserLoginOffWays userLoginOffWays, string remarks, long creatorID = 0, string creator = "");

        #endregion

        #region 会员卡配置

        /// <summary>
        /// 会员卡配置列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        Task<List<MemberCardConfig>> GetMemberCardConfigList(long? mallID);

        /// <summary>
        /// 会员卡配置
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        Task<MemberCardConfig> GetMemberCardConfig(long id);

        #endregion

        #region 实时积分查询

        Task<double> GetUserRealBonus(long mallid, long userid);

        #endregion
        /// <summary>
        /// 获取各种码（条形码，二维码）
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>

        Task<CodeDModel> GetCode(long mallID, string cardNo, string mobile, string refID, long uid = 0);

        /// <summary>
        /// 是否第三方CRM
        /// </summary>
        /// <returns></returns>
        bool IsThirdCRM();
        /// <summary>
        ///  CRM类型（1：mallcoocrm(云单商场)，2：本地第三方crm，3：mallcoo集团crm2.0,4:本地mallcoocrm(2.0)5:本地mallcoocrm(3.0),6:mallcoo集团crm3.0）
        /// </summary>
        /// <returns></returns>
        Task<int> CRMType(long mallID);
        /// <summary>
        /// 积分回滚
        /// </summary>
        /// <returns></returns>
        Task<BonusRollbackDModel> BonusRollback(long mallID, long UID, string TradeSerialNo, BonusAction BonusAction);
        /// <summary>
        /// 积分清零
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="UID"></param>
        /// <returns></returns>
        Task<BonusClearDModel> BonusClear(long mallID, long UID);
        /// <summary>
        /// 注册潜在客户
        /// </summary>
        /// <returns></returns>
        Task RegisterPotentialUser(long mallID, string openID);

        /// <summary>
        /// 集团商场激活生成会员
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="uid"></param>
        /// <param name="mobile"></param>
        /// <returns></returns>
        Task<MallCard> ActiveMallCard(long mallid, long uid, string mobile, string cardno, string refid);
        /// <summary>
        /// 集团生成用户中心会员
        /// </summary>
        /// <param name="mallcard"></param>
        /// <returns></returns>
        Task InsertGroupMallCard(MallCard mallcard);

        /// <summary>
        /// 获取升级到目标卡条件
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<GradeMarginConditionModelResponse> GetMallCardUpCondition(long mallID, long userID, string refID);

        /// <summary>
        /// 获取升降级规则列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="userID"></param>
        /// <returns></returns>
        Task<GradeChangeRuleV2CModelResponse> GetGradeChangeRuleV2List(long mallID, long userID);

        /// <summary>
        /// 获取商场会员卡相关配置
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        Task<Mc.ClientUser.Service.ContractModel.MallCardSettingResponse> GetMallCardSettingAsync(long mallID);
        /// <summary>
        /// 积分回滚接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<ModifyVipBonusRevokeResponse> ModifyVipBonusRevoke(ModifyVipBonusRevokeRequest request);
        /// 获取会员升降级记录信息
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="userID"></param>
        /// <returns></returns>
        Task<Mc.ClientUser.Service.ContractModel.GetGradeRecordResponse> GetGradeRecord(long mallID, long userID);
        /// <summary>
        /// 获取商场待审核拍照积分
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        Task<GetWaitApproveBonusLimitResponse> GetWaitApproveBonusLimit(long mallID);
        /// <summary>
        /// 新增异常用户（进入待审核列表-风控中心）
        /// </summary>
        /// <param name="mallCard"></param>
        /// <param name="sub_IMSRuleEngineSence"></param>
        /// <returns></returns>
        Task<ResponseModel> CreateRiskUserAuditHistory(MallCard mallCard, MQ.Model.SubModel.MQ_Sub_IMSRuleEngineSence sub_IMSRuleEngineSence);

        /// <summary>
        /// 新增异常用户-风控中心
        /// </summary>
        /// <param name="mallCard"></param>
        /// <param name="sub_IMSRuleEngineSence"></param>
        /// <param name="operateType">操作类型，1：移入黑名单，2：移入白名单</param>   
        /// <returns></returns>
        Task<ResponseModel> RiskuserInsert(MallCard mallCard, MQ.Model.SubModel.MQ_Sub_IMSRuleEngineSence sub_IMSRuleEngineSence, int operateType);

        /// <summary>
        /// 按UserId查询用户简要信息
        /// </summary>
        /// <param name="mallCard"></param>
        /// <param name="sub_IMSRuleEngineSence"></param>        
        /// <param name="operateType">操作类型，1：移入黑名单，2：移入白名单</param>        
        /// <returns></returns>
        Task<UserCRMDModel> GetbyUserId(long mallId, string userRefId);

        /// <summary>
        /// 获取用户积分清零明细
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="mallCard"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        Task<GetClearBonusDetailResponse> GetClearBonusDetail(long mallID, MallCard mallCard, int pageIndex = 1, int pageSize = 20);

        /// <summary>
        /// 获取会员预降级记录
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<GetMallCardPreDeConditionResponse> GetMallCardPreDeCondition(long mallID, long userID, string refID);
        /// <summary>
        /// 获取用户积分清零计划
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<UserExpiredBounsPlanResponse> GetUserExpiredBounsPlan(long mallID, long userID, string refID, DateTime? clearTime, int? clearPlanType);

        /// <summary>
        /// 仅限注销删除会员
        /// </summary>
        /// <param name="mallCard"></param>
        /// <param name="loginofftype"></param>
        /// <param name="userLoginOffWays"></param>
        /// <param name="remarks"></param>
        /// <returns></returns>
        Task<bool> LoginOffMallCardOnly(MallCard mallCard, long loginofftype, UserLoginOffWays userLoginOffWays, string remarks, long creatorID = 0, string creator = "");

        /// <summary>
        /// 查询用户-根据OpenID
        /// </summary>
        /// <param name="userid"></param>
        /// <returns></returns>
        Task<Mc.Mall.Entity.User> GetUserByOpenID(long mallID, string openID, SNSType snsType);
        /// <summary>
        /// 添加保级记录
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<ResponseModel> AddProtectionRecord(long mallID, long userID, string refID);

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
        Task<BaseModel> ChangeUserMobileWithoutNotificationAsync(long mallID, long userID, string newMobile, string oldMobile, string remark);
        #endregion

        /// <summary>
        /// 查询会员最近一次等级变更记录
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="userID"></param>
        /// <returns></returns>
        Task<GetLastGradeRecordResponse> GetLastGradeRecord(long mallID, long userID);

        /// <summary>
        /// 合并会员-会员工具使用
        /// </summary>
        /// <returns></returns>
        Task<ResponseModel> MergeMember(long mallID, string mobile, User user, MallCard mallCard, Dictionary<string, string> fileDataDict, UserInfo userInfo, string userInfoStr = "");
        /// <summary>
        /// 调整等级-会员工具使用
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="mallCard"></param>
        /// <param name="CardCode">会员卡Code</param>
        /// <param name="adjustmentWay">调整方式（0:不限制；1:只升级；2:只降级；）</param>
        /// <returns></returns>
        Task<ResponseModel> UpdateMemberLevel(long mallID, MallCard mallCard, string cardCode, int adjustmentWay, long updatorID, string updator);
        /// <summary>
        /// 只升级会员等级并写入降级白名单（最低保护等级=目标等级）
        /// </summary>
        Task<ResponseModel> UpgradeMemberLevelWithWhite(long mallID, MallCard mallCard, long positionMemberCardConfigId, DateTime? startTime, DateTime? endTime, long operateId, string @operator, string remark);
        /// <summary>
        /// 集团商场激活生成会员-会员工具使用
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="uid"></param>
        /// <param name="mobile"></param>
        /// <param name="cardno"></param>
        /// <param name="refid"></param>
        /// <returns></returns>
        Task<MallCard> MemberToolsActiveMallCard(long mallid, long uid, string mobile, string cardno, string refid);

        /// <summary>
        /// 获取升降级规则列表(新版)
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="userID"></param>
        /// <returns></returns>
        Task<NewGradeChangeRuleResponse> GetNewGradeChangeRuleList(long mallID, long userID);

        /// <summary>
        /// 获取会员预降级记录(新版)
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<GetMallCardPreDeConditionResponse> GetNewMallCardPreDeCondition(long mallID, long userID, string refID);

        Task<Mc.ClientUser.Entity.Task.ChangeMobileBusTask> GetChangeMobileBusTaskByMobile(long mallid, string mobile);

        Task<Mc.ClientUser.Entity.Task.ChangeMobileBusTask> GetChangeMobileBusTaskByUserID(long mallid, long userID);
        /// <summary>
        /// 生成mallcoo 会员卡
        /// </summary>
        /// <param name="mallcard"></param>
        /// <returns></returns>
        Task InsertMallCard(MallCard mallcard);

        /// <summary>
        /// 查询用户资料修改记录
        /// </summary>
        /// <param name="mallcard"></param>
        /// <returns></returns>
        Task<Service.ContractModel.GetUserInfoChangeHistoryResponse> GetUserInfoChangeHistory(long mallID, long userID, string refID, int modifySource, DateTime? createTimeStart, DateTime? createTimeEnd, int pageIndex, int pageSize);

        /// <summary>
        /// 查询用户资料修改记录明细
        /// </summary>
        /// <param name="mallcard"></param>
        /// <returns></returns>
        Task<Service.ContractModel.GetUserInfoChangeItemsResponse> GetUserInfoChangeItems(long mallID, long userID, string refID, long historyID, int pageIndex, int pageSize);

        /// <summary>
        /// 获取升降级备注配置
        /// </summary>
        /// <param name="mallcard"></param>
        /// <returns></returns>
        Task<Service.ContractModel.GetGradeCommentConfigResponse> GetGradeCommentConfig(long mallID);

        /// <summary>
        /// 查询消费积分汇总
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="UID"></param>
        /// <returns></returns>
        Task<GetConsBonusSumResponse> GetConsBonusSum(long mallID, long UID);

        /// <summary>
        /// 查询消费积分汇总（批量）
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="UIDList"></param>
        /// <returns></returns>
        Task<GetConsBonusSumBatchResponse> GetConsBonusSumBatch(long mallID, List<long> UIDList);


        /// <summary>
        /// 获取用户消费金额总和
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="UID"></param>
        /// <returns></returns>
        Task<GetConsumeAmonutSumResponse> GetConsumeAmonutSum(long mallID, long UID, int? year);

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
        Task<ResponseModel> ConsumeDiscard(long mallID, long userID, SerialNumberStrong serialNumberStrong, SerialNumberWeak serialNumberWeak, long updateID, string updator, string remarks = "");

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
        Task<GetZsskHuiDouListResponse> ZsskGetHuiDouList(long mallid, long userid, DateTime? startTime, DateTime? endTime, int pageindex, int pagesize);

        /// <summary>
        /// 查询荟豆详情
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="userid"></param>
        /// <param name="transId"></param>
        /// <param name="transType"></param>
        /// <returns></returns>
        Task<GetZsskHuiDouDetailResponse> ZsskGetHuiDouDetail(long mallid, long userid, string transId, int transType);

        /// <summary>
        /// 切换成社商银行的时候，crm中用户积分拆解详情
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="userid"></param>
        /// <returns></returns>
        Task<GetCrmUserBonusDetailListResponse> GetCrmUserBonusDetailList(long mallid, long userid);

        /// <summary>
        /// 查询用户命中消费积分规则
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="userID"></param>
        /// <param name="shopID"></param>
        /// <param name="shopCode"></param>
        /// <param name="commercialTypeId"></param>
        /// <returns></returns>
        Task<Service.ContractModel.GetConsumeBoostRuleResponse> GetConsumeBoostRule(long mallID, long userID, long shopID, string shopCode, long commercialTypeId);

        /// <summary>
        /// 批量查询用户命中消费积分规则
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="userID"></param>
        /// <param name="shopIDList"></param>
        /// <returns></returns>
        Task<Service.ContractModel.GetConsumeBoostRuleBatchResponse> GetConsumeBoostRuleBatch(long mallID, long userID, List<long> shopIDList);

        /// <summary>
        /// 商户消费积分规则查询
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="shopIDList"></param>
        /// <returns></returns>
        Task<Service.ContractModel.GetShopConsumeBoostRuleResponse> GetShopConsumeBoostRule(long mallID, List<long> shopIDList);

        /// <summary>
        /// 消费判重检查，判断当前项目下有无积分成功的记录
        /// </summary>
        Task<Service.ContractModel.GetConsumeHistoryCheckResponse> GetConsumeHistoryCheck(Service.ContractModel.GetConsumeHistoryCheckRequest request);

        #endregion
    }
}
