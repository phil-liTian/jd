using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CRM3OpenApi.Common
{
    public static class CRM3OpenApiUrlConfig
    {
        #region 会员

        /// <summary>
        /// 会员查询
        /// </summary>
        public const string CRM3_GetMember = "/getMember";

        /// <summary>
        /// 会员查询
        /// </summary>
        public const string CRM3_GetMemberWithUserInfo = "/getMemberWithUserInfo";

        /// <summary>
        /// 会员更新
        /// </summary>
        public const string CRM3_UpdateMember = "/updateMember";

        /// <summary>
        /// 用户注册
        /// </summary>
        public const string CRM3_Register = "/register";

        /// <summary>
        /// 获取会员升降级记录
        /// </summary>
        public const string CRM3_GetGradeRecords = "/getGradeRecords";

        /// <summary>
        /// 注销接口
        /// </summary>
        public const string CRM3_LogOfMember= "/logOfMember";

        /// <summary>
        /// 标记风险用户进入待审核列表
        /// </summary>
        public const string CRM3_MarkRiskUser = "/markRiskUser";

        /// <summary>
        /// 新增异常用户
        /// </summary>
        public const string CRM3_RiskuserInsert = "/riskuserInsert";

        /// <summary>
        /// 按UserId查询用户简要信息
        /// </summary>
        public const string CRM3_Getbyuserid = "/getbyuserid";

        /// <summary>
        /// 更改手机号
        /// </summary>
        public const string CRM3_ChangeUserMobile = "/changeUserMobile";

        /// <summary>
        /// 新增用户激活记录
        /// </summary>
        public const string CRM3_AddUserActive = "/addUserActive";

        #endregion

        #region 积分

        /// <summary>
        /// 积分变更
        /// </summary>
        public const string CRM3_ModifyMemberBonus= "/modifyMemberBonus";

        /// <summary>
        /// 查询用户积分列表
        /// </summary>
        public const string CRM3_GetBonusHistoryList = "/getBonusHistoryList";

        /// <summary>
        /// 招商蛇口-获取荟豆列表
        /// </summary>
        public const string CRM3_Zssk_GetHuiDouList = "/getBonusHistoryOneSkList";

        /// <summary>
        /// 招商蛇口-获取荟豆详情
        /// </summary>
        public const string CRM3_Zssk_GetHuiDouDetail = "/getBonusHistoryOneSkDetail";

        /// <summary>
        /// 切换成社商银行的时候，crm中用户积分拆解详情
        /// </summary>
        public const string CRM3_Zssk_GetCrmUserBonusDetailList = "/getCrmUserBonusDetailList";

        /// <summary>
        /// 积分超上限查询，mp后台待处理事项使用
        /// </summary>
        public const string CRM3_GetBonusLimit = "/getBonusLimit";

        /// <summary>
        /// 积分回滚
        /// </summary>
        public const string CRM3_BonusRollBack= "/BonusRollBack";

        /// <summary>
        /// 获取用户到期的积分
        /// </summary>
        public const string CRM3_GetUserExpiredBouns = "/getUserExpiredBouns";

        /// <summary>
        /// 查询消费积分汇总
        /// </summary>
        public const string CRM3_GetConsBonusSum = "/getConsBonusSum";

        /// <summary>
        /// 获取用户消费金额总和
        /// </summary>
        public const string CRM3_GetConsumeAmonutSum = "/getConsumeAmonutSum";

        /// <summary>
        /// 查询消费积分汇总(批量)
        /// </summary>
        public const string CRM3_GetConsBonusSumBatch = "/getConsBonusSumBatch";
        /// <summary>
        /// crm增加积分清零计划查询接口
        /// </summary>
        public const string CRM3_GetUserExpiredBasicsActivityBouns = "/getUserExpiredBasicsActivityBouns";

        #endregion

        #region 会员卡升降机

        /// <summary>
        /// 获取升级到目标卡条件
        /// </summary>
        public const string CRM3_GetCardUpCondition = "/getCardUpConditionV2";

        /// <summary>
        /// 获取升降级规则列表
        /// </summary>
        public const string CRM3_GetGradeChangeRule = "/getGradeChangeRule";

        /// <summary>
        /// 获取会员预降级记录
        /// </summary>
        public const string CRM3_GetMemberPreDeCondition = "/getMemberPreDeCondition";

        /// <summary>
        /// 查询会员最近一次等级变更记录
        /// </summary>
        public const string CRM3_GetLastGradeRecord = "getLastGradeRecord";

        /// <summary>
        /// 查询项目的会员池相关配置
        /// </summary>
        public const string CRM3_GetMemberPoolConfig = "getMemberPoolConfig";

        /// <summary>
        /// 获取升降级规则列表V2
        /// </summary>
        public const string CRM3_GetGradeChangeRuleV2 = "/getGradeChangeRuleV2";

        /// <summary>
        /// 获取会员预降级记录
        /// </summary>
        public const string CRM3_GetMemberPreDeConditionV2 = "/getMemberPreDeConditionV2";

        #endregion

        #region 消费
        /// <summary>
        /// 消费积分预计算
        /// </summary>
        public const string CRM3_ConsumeBonusCheck = "/ConsumeBonusCheck";

        /// <summary>
        /// 消费判重检查，判断当前项目下有无积分成功的记录
        /// </summary>
        public const string CRM3_GetConsumeHistoryCheck = "/getConsumeHistoryCheck";

        /// <summary>
        /// 消费接口
        /// </summary>
        public const string CRM3_consume = "/consume";
        /// <summary>
        /// 消费退积分接口
        /// </summary>
        public const string CRM3_returnConsumeForOpen = "/returnConsumeForOpen";
        /// <summary>
        /// 获取消费活动积分的其他条件集合
        /// </summary>
        public const string CRM3_GetConsumeActivityBonusOtherCondition = "/GetConsumeActivityBonusOtherCondition";

        /// <summary>
        /// 消费积分作废
        /// </summary>
        public const string CRM3_consumeBonusDiscardForOpen = "/consumeBonusDiscardForOpen";

        /// <summary>
        /// 查询用户命中消费积分规则
        /// </summary>
        public const string CRM3_GetConsumeBoostRule = "/getConsumeBoostRule";
        /// <summary>
        /// 批量查询用户命中消费积分规则
        /// </summary>
        public const string CRM3_GetConsumeBoostRuleBatch = "/getConsumeBoostRuleBatch";
        /// <summary>
        /// 商户消费积分规则查询
        /// </summary>
        public const string CRM3_GetShopConsumeBoostRule = "/getShopConsumeBoostRule";

        #endregion

        #region 会员工具
        /// <summary>
        /// 合并会员-会员工具
        /// </summary>
        public const string CRM3_MergeMember = "/MergeMember";
        /// <summary>
        /// 修改会员等级=会员工具
        /// </summary>
        public const string CRM3_UpdateMemberCardLevel = "/UpdateMemberCardLevel";
        /// <summary>
        /// 只升级会员等级并写入降级白名单
        /// </summary>
        public const string CRM3_UpgradeMemberLevelWithWhite = "/upgradeMemberLevelWithWhite";
        #endregion

        /// <summary>
        /// 添加保级记录
        /// </summary>
        public const string CRM3_addProtectionRecord = "/addProtectionRecord";

        /// <summary>
        /// 查询用户资料修改记录
        /// </summary>
        public const string CRM3_GetUserInfoChangeHistory = "/getUserInfoChangeHistory";

        /// <summary>
        /// 查询用户资料修改记录明细
        /// </summary>
        public const string CRM3_GetUserInfoChangeItems = "/getUserInfoChangeItems";

        /// <summary>
        /// 获取升降级备注配置
        /// </summary>
        public const string CRM3_GetGradeCommentConfig = "/getGradeCommentConfig";

        #region AI拍照积分单获取
        /// <summary>
        /// 获取升降级备注配置
        /// </summary>
        public const string AIPhotoBonus_GetCountByUserId = "/identify/getCountByUserId";
        #endregion
    }
}
