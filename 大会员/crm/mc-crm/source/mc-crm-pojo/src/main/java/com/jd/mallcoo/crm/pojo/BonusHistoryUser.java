package com.jd.mallcoo.crm.pojo;

import com.baomidou.mybatisplus.annotation.*;
import com.jd.mallcoo.crm.pojo.json.BonusActivityRuleInfo;
import com.jd.mallcoo.crm.pojo.typehandles.BonusActivityRuleInfoTypeHandler;

import java.io.Serializable;
import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.List;

/**
 * <p>
 * 会员积分变更历史
 * </p>
 *
 * @author zzc
 * @since 2020-09-22
 * 查询索引：group_id + biz_status + project_id + audit_status
 * group_id + biz_status + project_id + user_id + member_id
 */
@TableName(value = "bonus_history_user", autoResultMap = true)
public class BonusHistoryUser implements Serializable {

    private static final long serialVersionUID = 1L;

    /**
     * 主键
     */
    @TableId(value = "id", type = IdType.AUTO)
    private Long id;

    /**
     * 集团ID from group id
     */
    @TableField("group_id")
    private Long groupId;

    /**
     * 积分池ID from businesspool id
     */
    @TableField("bonus_pool_id")
    private Long bonusPoolId;

    /**
     * 会员池ID
     */
    @TableField("member_pool_id")
    private Long memberPoolId;

    /**
     * 项目ID from project id
     */
    @TableField("project_id")
    private Long projectId;

    /**
     * 项目名称
     */
    @TableField("pj_name")
    private String pjName;

    /**
     * 用户ID from user id
     */
    @TableField("user_id")
    private Long userId;

    /**
     * 业务ID
     */
    @TableField("business_source_id")
    private String businessSourceId;

    /**
     * 业务参数
     */
    @TableField("business_source_data")
    private String businessSourceData;

    /**
     * 商户ID
     */
    @TableField("shop_id")
    private Long shopId;

    /**
     * 会员ID
     */
    @TableField("member_id")
    private Long memberId;

    /**
     * 积分ID
     */
    @TableField("bonus_id")
    private Long bonusId;

    /**
     * 会员卡号
     */
    @TableField("card_no")
    private String cardNo;

    /**
     * 用户手机号
     */
    @TableField("mobile")
    private String mobile;

    /**
     * 积分时间
     */
    @TableField("bonus_time")
    private LocalDateTime bonusTime;

    /**
     * 外部单号
     */
    @TableField("refid")
    private String refid;

    /**
     * 积分动作
     */
    @TableField("bonus_action")
    private Integer bonusAction;

    /**
     * 动作名称
     */
    @TableField("action_name")
    private String actionName;
    /**
     * 应得积分
     */
    @TableField("desired_bonus")
    private BigDecimal desiredBonus;
    /**
     * 实得积分
     */
    @TableField("bonus")
    private BigDecimal bonus;

    /**
     * 可用积分
     */
    @TableField("useable_bonus")
    private BigDecimal useableBonus;

    /**
     * 剩余积分
     */
    @TableField("real_bonus")
    private BigDecimal realBonus;

    /**
     * 是否属于积分退还 0:否|1:是
     */
    @TableField("is_return_bonus")
    private Integer isReturnBonus;

    /**
     * 描述
     */
    @TableField("bhu_desc")
    private String bhuDesc;

    /**
     * 预留拓展子段
     */
    @TableField("other")
    private String other;

    /**
     * 计算时间
     */
    @TableField("calculate_time")
    private LocalDateTime calculateTime;

    /**
     * 审核状态 0:未设置|1:已通过|2:已关闭|3:待审核|
     */
    @TableField("audit_status")
    private Integer auditStatus;

    /**
     * 审核人
     */
    @TableField("auditor")
    private String auditor;

    /**
     * 审核人ID
     */
    @TableField("auditor_id")
    private Long auditorId;

    /**
     * 审核时间
     */
    @TableField("audit_time")
    private LocalDateTime auditTime;

    /**
     * 审核备注
     */
    @TableField("audit_remark")
    private String auditRemark;

    /**
     * 超上限原因
     */
    @TableField("exceed_limit_reason")
    private String exceedLimitReason;

    /**
     * 审核通过后自增长Inex
     */
    @TableField("audit_index")
    private Long auditIndex;

    /**
     * 设备类型 0:未设置|1:android|2:ios|3:web|
     */
    @TableField("device_type")
    private Integer deviceType;

    /**
     * 应用一级渠道
     */
    @TableField("channel1")
    private String channel1;

    /**
     * 应用二级渠道
     */
    @TableField("channel2")
    private String channel2;

    /**
     * 应用三级渠道
     */
    @TableField("channel3")
    private String channel3;

    /**
     * 拓展渠道
     */
    @TableField("expand")
    private String expand;

    /**
     * 命中消费活动规则
     */
    @TableField(value = "bonus_activity_rule_info_list", typeHandler = BonusActivityRuleInfoTypeHandler.class)
    private List<BonusActivityRuleInfo> bonusActivityRuleInfoList;

    /**
     * 退单关联的变更记录ID
     */
    @TableField("return_bonus_history_user_id")
    private Long returnBonusHistoryUserId;

    /**
     * 是否退单完成
     */
    @TableField("is_return_accomplish")
    private Integer isReturnAccomplish;

    /**
     * 当前卡等级ID
     */
    @TableField("card_type_id")
    private Long cardTypeId;

    /**
     * 作废状态
     */
    @TableField("discard_status")
    private Integer discardStatus;

    /**
     * 作废时间
     */
    @TableField("discard_time")
    private LocalDateTime discardTime;

    /**
     * 作废原因
     */
    @TableField("discard_remark")
    private String discardRemark;

    /**
     * 创建人ID
     */
    @TableField("creater_id")
    private Long createrId;

    /**
     * 创建人
     */
    @TableField("creater")
    private String creater;

    /**
     * 创建时间
     */
    @TableField("create_time")
    private LocalDateTime createTime;

    /**
     * 更新人ID
     */
    @TableField("updater_id")
    private Long updaterId;

    /**
     * 更新人
     */
    @TableField("updater")
    private String updater;

    /**
     * 更新时间
     */
    @TableField(value = "update_time", updateStrategy = FieldStrategy.NEVER)
    private LocalDateTime updateTime;

    /**
     * 逻辑状态 0:未设置|1:正常|2:冻结|3:逻辑删除
     */
    @TableField("biz_status")
    private Integer bizStatus;

    /**
     * 是否删除 0:否|1:是
     */
    @TableField("is_delete")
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

    public void setDesiredBonus(BigDecimal bonus) {
        this.desiredBonus = bonus;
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

    public List<BonusActivityRuleInfo> getBonusActivityRuleInfoList() {
        return bonusActivityRuleInfoList;
    }

    public void setBonusActivityRuleInfoList(List<BonusActivityRuleInfo> bonusActivityRuleInfoList) {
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

    @Override
    public String toString() {
        return "BonusHistoryUser{" +
                "id=" + id +
                ", groupId=" + groupId +
                ", bonusPoolId=" + bonusPoolId +
                ", memberPoolId=" + memberPoolId +
                ", projectId=" + projectId +
                ", pjName=" + pjName +
                ", userId=" + userId +
                ", businessSourceId=" + businessSourceId +
                ", businessSourceData=" + businessSourceData +
                ", shopId=" + shopId +
                ", memberId=" + memberId +
                ", bonusId=" + bonusId +
                ", cardNo=" + cardNo +
                ", mobile=" + mobile +
                ", bonusTime=" + bonusTime +
                ", refid=" + refid +
                ", bonusAction=" + bonusAction +
                ", actionName=" + actionName +
                ", bonus=" + bonus +
                ", useableBonus=" + useableBonus +
                ", realBonus=" + realBonus +
                ", isReturnBonus=" + isReturnBonus +
                ", bhuDesc=" + bhuDesc +
                ", other=" + other +
                ", calculateTime=" + calculateTime +
                ", auditStatus=" + auditStatus +
                ", auditor=" + auditor +
                ", auditorId=" + auditorId +
                ", auditTime=" + auditTime +
                ", auditRemark=" + auditRemark +
                ", exceedLimitReason=" + exceedLimitReason +
                ", auditIndex=" + auditIndex +
                ", deviceType=" + deviceType +
                ", channel1=" + channel1 +
                ", channel2=" + channel2 +
                ", channel3=" + channel3 +
                ", expand=" + expand +
                ", bonusActivityRuleInfoList=" + bonusActivityRuleInfoList +
                ", returnBonusHistoryUserId=" + returnBonusHistoryUserId +
                ", isReturnAccomplish=" + isReturnAccomplish +
                ", createrId=" + createrId +
                ", creater=" + creater +
                ", createTime=" + createTime +
                ", updaterId=" + updaterId +
                ", updater=" + updater +
                ", updateTime=" + updateTime +
                ", bizStatus=" + bizStatus +
                ", isDelete=" + isDelete +
                "}";
    }
}
