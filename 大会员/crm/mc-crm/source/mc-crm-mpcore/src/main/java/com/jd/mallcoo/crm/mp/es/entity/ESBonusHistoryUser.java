package com.jd.mallcoo.crm.mp.es.entity;

import org.springframework.data.annotation.Id;
import org.springframework.data.elasticsearch.annotations.Document;
import org.springframework.data.elasticsearch.annotations.Field;

import java.math.BigDecimal;
import java.time.LocalDateTime;

/**
 * @author yuanchengman
 * @date 2023-01-06
 */
@Document(indexName = "crm_saas.bonus_history_user")
public class ESBonusHistoryUser {

    /**
     * 主键
     */
    @Id
    @Field(value = "id")
    private Long id;

    /**
     * 集团ID from group id
     */
    @Field("group_id")
    private Long groupId;

    /**
     * 积分池ID from businesspool id
     */
    @Field("bonus_pool_id")
    private Long bonusPoolId;

    /**
     * 会员池ID
     */
    @Field("member_pool_id")
    private Long memberPoolId;

    /**
     * 项目ID from project id
     */
    @Field("project_id")
    private Long projectId;

    /**
     * 项目名称
     */
    @Field("pj_name")
    private String pjName;

    /**
     * 用户ID from user id
     */
    @Field("user_id")
    private Long userId;

    /**
     * 业务ID
     */
    @Field("business_source_id")
    private String businessSourceId;

    /**
     * 业务参数
     */
    @Field("business_source_data")
    private String businessSourceData;

    /**
     * 商户ID
     */
    @Field("shop_id")
    private Long shopId;

    /**
     * 会员ID
     */
    @Field("member_id")
    private Long memberId;

    /**
     * 积分ID
     */
    @Field("bonus_id")
    private Long bonusId;

    /**
     * 会员卡号
     */
    @Field("card_no")
    private String cardNo;

    /**
     * 用户手机号
     */
    @Field("mobile")
    private String mobile;

    /**
     * 积分时间
     */
    @Field("bonus_time")
    private LocalDateTime bonusTime;

    /**
     * 外部单号
     */
    @Field("refid")
    private String refid;

    /**
     * 积分动作
     */
    @Field("bonus_action")
    private Integer bonusAction;

    /**
     * 动作名称
     */
    @Field("action_name")
    private String actionName;
    /**
     * 应得积分
     */
    @Field("desired_bonus")
    private BigDecimal desiredBonus;
    /**
     * 实得积分
     */
    @Field("bonus")
    private BigDecimal bonus;

    /**
     * 可用积分
     */
    @Field("useable_bonus")
    private BigDecimal useableBonus;

    /**
     * 剩余积分
     */
    @Field("real_bonus")
    private BigDecimal realBonus;

    /**
     * 是否属于积分退还 0:否|1:是
     */
    @Field("is_return_bonus")
    private Integer isReturnBonus;

    /**
     * 描述
     */
    @Field("bhu_desc")
    private String bhuDesc;

    /**
     * 预留拓展子段
     */
    @Field("other")
    private String other;

    /**
     * 计算时间
     */
    @Field("calculate_time")
    private LocalDateTime calculateTime;

    /**
     * 审核状态 0:未设置|1:已通过|2:已关闭|3:待审核|
     */
    @Field("audit_status")
    private Integer auditStatus;

    /**
     * 审核人
     */
    @Field("auditor")
    private String auditor;

    /**
     * 审核人ID
     */
    @Field("auditor_id")
    private Long auditorId;

    /**
     * 审核时间
     */
    @Field("audit_time")
    private LocalDateTime auditTime;

    /**
     * 审核备注
     */
    @Field("audit_remark")
    private String auditRemark;

    /**
     * 超上限原因
     */
    @Field("exceed_limit_reason")
    private String exceedLimitReason;

    /**
     * 审核通过后自增长Inex
     */
    @Field("audit_index")
    private Long auditIndex;

    /**
     * 设备类型 0:未设置|1:android|2:ios|3:web|
     */
    @Field("device_type")
    private Integer deviceType;

    /**
     * 应用一级渠道
     */
    @Field("channel1")
    private String channel1;

    /**
     * 应用二级渠道
     */
    @Field("channel2")
    private String channel2;

    /**
     * 应用三级渠道
     */
    @Field("channel3")
    private String channel3;

    /**
     * 拓展渠道
     */
    @Field("expand")
    private String expand;

    /**
     * 命中消费活动规则
     */
    @Field(value = "bonus_activity_rule_info_list")
    private String bonusActivityRuleInfoList;

    /**
     * 退单关联的变更记录ID
     */
    @Field("return_bonus_history_user_id")
    private Long returnBonusHistoryUserId;

    /**
     * 是否退单完成
     */
    @Field("is_return_accomplish")
    private Integer isReturnAccomplish;

    /**
     * 当前卡等级ID
     */
    @Field("card_type_id")
    private Long cardTypeId;

    /**
     * 作废状态
     */
    @Field("discard_status")
    private Integer discardStatus;

    /**
     * 作废时间
     */
    @Field("discard_time")
    private LocalDateTime discardTime;

    /**
     * 作废原因
     */
    @Field("discard_remark")
    private String discardRemark;

    /**
     * 创建人ID
     */
    @Field("creater_id")
    private Long createrId;

    /**
     * 创建人
     */
    @Field("creater")
    private String creater;

    /**
     * 创建时间
     */
    @Field("create_time")
    private LocalDateTime createTime;

    /**
     * 更新人ID
     */
    @Field("updater_id")
    private Long updaterId;

    /**
     * 更新人
     */
    @Field("updater")
    private String updater;

    /**
     * 更新时间
     */
    @Field(value = "update_time")
    private LocalDateTime updateTime;

    /**
     * 逻辑状态 0:未设置|1:正常|2:冻结|3:逻辑删除
     */
    @Field("biz_status")
    private Integer bizStatus;

    /**
     * 是否删除 0:否|1:是
     */
    @Field("is_delete")
    private Integer isDelete;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public Long getGroupId() {
        return groupId;
    }

    public void setGroupId(Long groupId) {
        this.groupId = groupId;
    }

    public Long getBonusPoolId() {
        return bonusPoolId;
    }

    public void setBonusPoolId(Long bonusPoolId) {
        this.bonusPoolId = bonusPoolId;
    }

    public Long getMemberPoolId() {
        return memberPoolId;
    }

    public void setMemberPoolId(Long memberPoolId) {
        this.memberPoolId = memberPoolId;
    }

    public Long getProjectId() {
        return projectId;
    }

    public void setProjectId(Long projectId) {
        this.projectId = projectId;
    }

    public String getPjName() {
        return pjName;
    }

    public void setPjName(String pjName) {
        this.pjName = pjName;
    }

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public String getBusinessSourceId() {
        return businessSourceId;
    }

    public void setBusinessSourceId(String businessSourceId) {
        this.businessSourceId = businessSourceId;
    }

    public String getBusinessSourceData() {
        return businessSourceData;
    }

    public void setBusinessSourceData(String businessSourceData) {
        this.businessSourceData = businessSourceData;
    }

    public Long getShopId() {
        return shopId;
    }

    public void setShopId(Long shopId) {
        this.shopId = shopId;
    }

    public Long getMemberId() {
        return memberId;
    }

    public void setMemberId(Long memberId) {
        this.memberId = memberId;
    }

    public Long getBonusId() {
        return bonusId;
    }

    public void setBonusId(Long bonusId) {
        this.bonusId = bonusId;
    }

    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public LocalDateTime getBonusTime() {
        return bonusTime;
    }

    public void setBonusTime(LocalDateTime bonusTime) {
        this.bonusTime = bonusTime;
    }

    public String getRefid() {
        return refid;
    }

    public void setRefid(String refid) {
        this.refid = refid;
    }

    public Integer getBonusAction() {
        return bonusAction;
    }

    public void setBonusAction(Integer bonusAction) {
        this.bonusAction = bonusAction;
    }

    public String getActionName() {
        return actionName;
    }

    public void setActionName(String actionName) {
        this.actionName = actionName;
    }

    public BigDecimal getDesiredBonus() {
        return desiredBonus;
    }

    public void setDesiredBonus(BigDecimal desiredBonus) {
        this.desiredBonus = desiredBonus;
    }

    public BigDecimal getBonus() {
        return bonus;
    }

    public void setBonus(BigDecimal bonus) {
        this.bonus = bonus;
    }

    public BigDecimal getUseableBonus() {
        return useableBonus;
    }

    public void setUseableBonus(BigDecimal useableBonus) {
        this.useableBonus = useableBonus;
    }

    public BigDecimal getRealBonus() {
        return realBonus;
    }

    public void setRealBonus(BigDecimal realBonus) {
        this.realBonus = realBonus;
    }

    public Integer getIsReturnBonus() {
        return isReturnBonus;
    }

    public void setIsReturnBonus(Integer isReturnBonus) {
        this.isReturnBonus = isReturnBonus;
    }

    public String getBhuDesc() {
        return bhuDesc;
    }

    public void setBhuDesc(String bhuDesc) {
        this.bhuDesc = bhuDesc;
    }

    public String getOther() {
        return other;
    }

    public void setOther(String other) {
        this.other = other;
    }

    public LocalDateTime getCalculateTime() {
        return calculateTime;
    }

    public void setCalculateTime(LocalDateTime calculateTime) {
        this.calculateTime = calculateTime;
    }

    public Integer getAuditStatus() {
        return auditStatus;
    }

    public void setAuditStatus(Integer auditStatus) {
        this.auditStatus = auditStatus;
    }

    public String getAuditor() {
        return auditor;
    }

    public void setAuditor(String auditor) {
        this.auditor = auditor;
    }

    public Long getAuditorId() {
        return auditorId;
    }

    public void setAuditorId(Long auditorId) {
        this.auditorId = auditorId;
    }

    public LocalDateTime getAuditTime() {
        return auditTime;
    }

    public void setAuditTime(LocalDateTime auditTime) {
        this.auditTime = auditTime;
    }

    public String getAuditRemark() {
        return auditRemark;
    }

    public void setAuditRemark(String auditRemark) {
        this.auditRemark = auditRemark;
    }

    public String getExceedLimitReason() {
        return exceedLimitReason;
    }

    public void setExceedLimitReason(String exceedLimitReason) {
        this.exceedLimitReason = exceedLimitReason;
    }

    public Long getAuditIndex() {
        return auditIndex;
    }

    public void setAuditIndex(Long auditIndex) {
        this.auditIndex = auditIndex;
    }

    public Integer getDeviceType() {
        return deviceType;
    }

    public void setDeviceType(Integer deviceType) {
        this.deviceType = deviceType;
    }

    public String getChannel1() {
        return channel1;
    }

    public void setChannel1(String channel1) {
        this.channel1 = channel1;
    }

    public String getChannel2() {
        return channel2;
    }

    public void setChannel2(String channel2) {
        this.channel2 = channel2;
    }

    public String getChannel3() {
        return channel3;
    }

    public void setChannel3(String channel3) {
        this.channel3 = channel3;
    }

    public String getExpand() {
        return expand;
    }

    public void setExpand(String expand) {
        this.expand = expand;
    }

    public String getBonusActivityRuleInfoList() {
        return bonusActivityRuleInfoList;
    }

    public void setBonusActivityRuleInfoList(String bonusActivityRuleInfoList) {
        this.bonusActivityRuleInfoList = bonusActivityRuleInfoList;
    }

    public Long getReturnBonusHistoryUserId() {
        return returnBonusHistoryUserId;
    }

    public void setReturnBonusHistoryUserId(Long returnBonusHistoryUserId) {
        this.returnBonusHistoryUserId = returnBonusHistoryUserId;
    }

    public Integer getIsReturnAccomplish() {
        return isReturnAccomplish;
    }

    public void setIsReturnAccomplish(Integer isReturnAccomplish) {
        this.isReturnAccomplish = isReturnAccomplish;
    }

    public Long getCardTypeId() {
        return cardTypeId;
    }

    public void setCardTypeId(Long cardTypeId) {
        this.cardTypeId = cardTypeId;
    }

    public Integer getDiscardStatus() {
        return discardStatus;
    }

    public void setDiscardStatus(Integer discardStatus) {
        this.discardStatus = discardStatus;
    }

    public LocalDateTime getDiscardTime() {
        return discardTime;
    }

    public void setDiscardTime(LocalDateTime discardTime) {
        this.discardTime = discardTime;
    }

    public String getDiscardRemark() {
        return discardRemark;
    }

    public void setDiscardRemark(String discardRemark) {
        this.discardRemark = discardRemark;
    }

    public Long getCreaterId() {
        return createrId;
    }

    public void setCreaterId(Long createrId) {
        this.createrId = createrId;
    }

    public String getCreater() {
        return creater;
    }

    public void setCreater(String creater) {
        this.creater = creater;
    }

    public LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
    }

    public Long getUpdaterId() {
        return updaterId;
    }

    public void setUpdaterId(Long updaterId) {
        this.updaterId = updaterId;
    }

    public String getUpdater() {
        return updater;
    }

    public void setUpdater(String updater) {
        this.updater = updater;
    }

    public LocalDateTime getUpdateTime() {
        return updateTime;
    }

    public void setUpdateTime(LocalDateTime updateTime) {
        this.updateTime = updateTime;
    }

    public Integer getBizStatus() {
        return bizStatus;
    }

    public void setBizStatus(Integer bizStatus) {
        this.bizStatus = bizStatus;
    }

    public Integer getIsDelete() {
        return isDelete;
    }

    public void setIsDelete(Integer isDelete) {
        this.isDelete = isDelete;
    }
}
