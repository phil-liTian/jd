package com.jd.mallcoo.crm.mp.domain;

import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.List;

/**
 * 积分变更记录，包含项目名称、积分池名称
 *
 * @author YUANCHENGMAN
 * @date 2020-09-15
 */
public class BonusHistoryUserWrapper {
    /**
     * 主键
     */
    private Long id;

    /**
     * 集团ID from group id
     */
    private Long groupId;

    /**
     * 积分池ID
     */
    private Long bonusPoolId;

    /**
     * 项目ID from project id
     */
    private Long projectId;

    /**
     * 积分清零明细列表
     */
    private List<BonusClearDetailsSimple> bonusClearDetailsList;

    /**
     * 用户ID from user id
     */
    private Long userId;

    /**
     * 会员ID
     */
    private Long memberId;

    /**
     * 会员卡号
     */
    private String cardNo;

    /**
     * 用户手机号
     */
    private String mobile;

    /**
     * 积分时间
     */
    private LocalDateTime bonusTime;

    /**
     * 积分动作
     */
    private Integer bonusAction;

    /**
     * 动作名称
     */
    private String actionName;

    /**
     * 变更积分
     */
    private BigDecimal bonus;

    /**
     * 实际积分
     */
    private BigDecimal realBonus;

    /**
     * 审核状态 0:未设置|1:已通过|2:已关闭|3:待审核|
     */
    private Integer auditStatus;

    /**
     * 描述
     */
    private String bhuDesc;

    /**
     * 项目名称
     */
    private String projectName;

    /**
     * 积分池名称
     */
    private String bonusPoolName;

    /**
     * 创建人ID
     */
    private Long createrId;

    /**
     * 创建人
     */
    private String creater;

    /**
     * 创建时间
     */
    private LocalDateTime createTime;

    /**
     * 更新人ID
     */
    private Long updaterId;

    /**
     * 更新人
     */
    private String updater;

    /**
     * 更新时间
     */
    private LocalDateTime updateTime;

    /**
     * 消费积分作废状态 0:未设置，1：正常，2：废弃
     */
    private Integer discardStatus;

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

    public Long getProjectId() {
        return projectId;
    }

    public void setProjectId(Long projectId) {
        this.projectId = projectId;
    }

    public List<BonusClearDetailsSimple> getBonusClearDetailsList() {
        return bonusClearDetailsList;
    }

    public void setBonusClearDetailsList(List<BonusClearDetailsSimple> bonusClearDetailsList) {
        this.bonusClearDetailsList = bonusClearDetailsList;
    }

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public Long getMemberId() {
        return memberId;
    }

    public void setMemberId(Long memberId) {
        this.memberId = memberId;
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

    public BigDecimal getBonus() {
        return bonus;
    }

    public void setBonus(BigDecimal bonus) {
        this.bonus = bonus;
    }

    public BigDecimal getRealBonus() {
        return realBonus;
    }

    public void setRealBonus(BigDecimal realBonus) {
        this.realBonus = realBonus;
    }

    public Integer getAuditStatus() {
        return auditStatus;
    }

    public void setAuditStatus(Integer auditStatus) {
        this.auditStatus = auditStatus;
    }

    public String getBhuDesc() {
        return bhuDesc;
    }

    public void setBhuDesc(String bhuDesc) {
        this.bhuDesc = bhuDesc;
    }

    public String getProjectName() {
        return projectName;
    }

    public void setProjectName(String projectName) {
        this.projectName = projectName;
    }

    public String getBonusPoolName() {
        return bonusPoolName;
    }

    public void setBonusPoolName(String bonusPoolName) {
        this.bonusPoolName = bonusPoolName;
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

    public Integer getDiscardStatus() {
        return discardStatus;
    }

    public void setDiscardStatus(Integer discardStatus) {
        this.discardStatus = discardStatus;
    }
}
