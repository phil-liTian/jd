package com.jd.mallcoo.crm.pojo;


import com.baomidou.mybatisplus.annotation.*;

import java.io.Serializable;
import java.math.BigDecimal;
import java.time.LocalDateTime;

/**
 * <p>
 * 积分订单化任务表
 * </p>
 *
 * @author zzc
 * @since 2020-10-24
 */
@TableName("bonus_order_task")
public class BonusOrderTask implements Serializable {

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
     * 积分池名称
     */
    @TableField("bonus_pool_name")
    private String bonusPoolName;

    /**
     * 项目ID
     */
    @TableField("project_id")
    private Long projectId;

    /**
     * 项目名称
     */
    @TableField("project_name")
    private String projectName;

    /**
     * 用户ID from user id
     */
    @TableField("user_id")
    private Long userId;

    /**
     * 会员id from member id
     */
    @TableField("member_id")
    private Long memberId;

    /**
     * 卡号
     */
    @TableField("card_no")
    private String cardNo;

    /**
     * 手机号
     */
    @TableField("mobile")
    private String mobile;

    /**
     * 积分变更记录ID from bonus_history_user id
     */
    @TableField("bonus_history_user_id")
    private Long bonusHistoryUserId;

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
     * 积分
     */
    @TableField("bonus")
    private BigDecimal bonus;

    /**
     * 任务类型
     */
    @TableField("task_type")
    private Integer taskType;

    /**
     * 过期时间
     */
    @TableField("bonus_expire_time")
    private LocalDateTime bonusExpireTime;

    /**
     * 描述
     */
    @TableField("biz_desc")
    private String bizDesc;

    /**
     * 积分时间 积分时间（产生积分业务的时间）
     */
    @TableField("bonus_time")
    private LocalDateTime bonusTime;

    /**
     * 会员积分余额
     */
    @TableField("usable_bonus")
    private BigDecimal usableBonus;

    /**
     * 积分计算时间
     */
    @TableField("calculate_time")
    private LocalDateTime calculateTime;

    /**
     * 积分清零ID from 积分清零表ID
     */
    @TableField("bonus_clear_rule_id")
    private Long bonusClearRuleId;

    /**
     * 是否重算 0:否|1:是
     */
    @TableField("is_user_backroll")
    private Integer isUserBackroll;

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
     * 是否属于积分退还 积分退还业务部触发升降级
     */
    @TableField("is_return_bonus")
    private Integer isReturnBonus;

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
    public String getBonusPoolName() {
        return bonusPoolName;
    }

    public void setBonusPoolName(String bonusPoolName) {
        this.bonusPoolName = bonusPoolName;
    }
    public Long getProjectId() {
        return projectId;
    }

    public void setProjectId(Long projectId) {
        this.projectId = projectId;
    }
    public String getProjectName() {
        return projectName;
    }

    public void setProjectName(String projectName) {
        this.projectName = projectName;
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
    public Long getBonusHistoryUserId() {
        return bonusHistoryUserId;
    }

    public void setBonusHistoryUserId(Long bonusHistoryUserId) {
        this.bonusHistoryUserId = bonusHistoryUserId;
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
    public Integer getTaskType() {
        return taskType;
    }

    public void setTaskType(Integer taskType) {
        this.taskType = taskType;
    }
    public LocalDateTime getBonusExpireTime() {
        return bonusExpireTime;
    }

    public void setBonusExpireTime(LocalDateTime bonusExpireTime) {
        this.bonusExpireTime = bonusExpireTime;
    }
    public String getBizDesc() {
        return bizDesc;
    }

    public void setBizDesc(String bizDesc) {
        this.bizDesc = bizDesc;
    }
    public LocalDateTime getBonusTime() {
        return bonusTime;
    }

    public void setBonusTime(LocalDateTime bonusTime) {
        this.bonusTime = bonusTime;
    }
    public BigDecimal getUsableBonus() {
        return usableBonus;
    }

    public void setUsableBonus(BigDecimal usableBonus) {
        this.usableBonus = usableBonus;
    }
    public LocalDateTime getCalculateTime() {
        return calculateTime;
    }

    public void setCalculateTime(LocalDateTime calculateTime) {
        this.calculateTime = calculateTime;
    }
    public Long getBonusClearRuleId() {
        return bonusClearRuleId;
    }

    public void setBonusClearRuleId(Long bonusClearRuleId) {
        this.bonusClearRuleId = bonusClearRuleId;
    }
    public Integer getIsUserBackroll() {
        return isUserBackroll;
    }

    public void setIsUserBackroll(Integer isUserBackroll) {
        this.isUserBackroll = isUserBackroll;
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
    public Integer getIsReturnBonus() {
        return isReturnBonus;
    }

    public void setIsReturnBonus(Integer isReturnBonus) {
        this.isReturnBonus = isReturnBonus;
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
        return "BonusOrderTask{" +
                "id=" + id +
                ", groupId=" + groupId +
                ", bonusPoolId=" + bonusPoolId +
                ", bonusPoolName=" + bonusPoolName +
                ", projectId=" + projectId +
                ", projectName=" + projectName +
                ", userId=" + userId +
                ", memberId=" + memberId +
                ", cardNo=" + cardNo +
                ", mobile=" + mobile +
                ", bonusHistoryUserId=" + bonusHistoryUserId +
                ", bonusAction=" + bonusAction +
                ", actionName=" + actionName +
                ", bonus=" + bonus +
                ", taskType=" + taskType +
                ", bonusExpireTime=" + bonusExpireTime +
                ", bizDesc=" + bizDesc +
                ", bonusTime=" + bonusTime +
                ", usableBonus=" + usableBonus +
                ", calculateTime=" + calculateTime +
                ", bonusClearRuleId=" + bonusClearRuleId +
                ", isUserBackroll=" + isUserBackroll +
                ", returnBonusHistoryUserId=" + returnBonusHistoryUserId +
                ", isReturnAccomplish=" + isReturnAccomplish +
                ", isReturnBonus=" + isReturnBonus +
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
