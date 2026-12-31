package com.jd.mallcoo.crm.pojo;

import com.baomidou.mybatisplus.annotation.*;

import java.io.Serializable;
import java.math.BigDecimal;
import java.time.LocalDate;
import java.time.LocalDateTime;

/**
 * <p>
 * 消费活动规则-参与次数限制记录
 * </p>
 *
 * @author zzc
 * @since 2020-09-18
 * 唯一索引：project_id+limite_type+bonus_activity_rule_id+user_id+biz_status
 */
@TableName("consume_user_activity_period")
public class ConsumeUserActivityPeriod implements Serializable {

    private static final long serialVersionUID = 1L;

    /**
     * 主键
     */
    @TableId(value = "id", type = IdType.AUTO)
    private Long id;

    /**
     * 集团ID
     */
    @TableField("group_id")
    private Long groupId;

    /**
     * 积分池ID from businesspool id
     */
    @TableField("bonus_pool_id")
    private Long bonusPoolId;

    /**
     * 项目
     */
    @TableField("project_id")
    private Long projectId;

    /**
     * 用户ID from user id
     */
    @TableField("user_id")
    private Long userId;

    /**
     * 消费活动规则ID
     */
    @TableField("bonus_activity_rule_id")
    private Long bonusActivityRuleId;

    /**
     * 累计积分
     */
    @TableField("stat_bonus")
    private BigDecimal statBonus;

    /**
     * 累计次数
     */
    @TableField("stat_count")
    private Integer statCount;

    /**
     * 统计日期
     */
    @TableField("stat_date")
    private LocalDate statDate;

    /**
     * 次数限制类型 0:未配置|1:活动期间每人|2:活动期间每人每天|3:活动期间每人每周|4:活动期间每人每月|
     */
    @TableField("limite_type")
    private Integer limiteType;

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

    /**
     * 用户额外获得积分累加
     */
    @TableField("user_additional_bonus")
    private BigDecimal userAdditionalBonus;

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

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public Long getBonusActivityRuleId() {
        return bonusActivityRuleId;
    }

    public void setBonusActivityRuleId(Long bonusActivityRuleId) {
        this.bonusActivityRuleId = bonusActivityRuleId;
    }

    public BigDecimal getStatBonus() {
        return statBonus;
    }

    public void setStatBonus(BigDecimal statBonus) {
        this.statBonus = statBonus;
    }

    public Integer getStatCount() {
        return statCount;
    }

    public void setStatCount(Integer statCount) {
        this.statCount = statCount;
    }

    public LocalDate getStatDate() {
        return statDate;
    }

    public void setStatDate(LocalDate statDate) {
        this.statDate = statDate;
    }

    public Integer getLimiteType() {
        return limiteType;
    }

    public void setLimiteType(Integer limiteType) {
        this.limiteType = limiteType;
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

    public BigDecimal getUserAdditionalBonus() {
        return userAdditionalBonus;
    }

    public void setUserAdditionalBonus(BigDecimal userAdditionalBonus) {
        this.userAdditionalBonus = userAdditionalBonus;
    }

    @Override
    public String toString() {
        return "ConsumeUserActivityPeriod{" +
                "id=" + id +
                ", groupId=" + groupId +
                ", bonusPoolId=" + bonusPoolId +
                ", projectId=" + projectId +
                ", userId=" + userId +
                ", bonusActivityRuleId=" + bonusActivityRuleId +
                ", statBonus=" + statBonus +
                ", statCount=" + statCount +
                ", statDate=" + statDate +
                ", limiteType=" + limiteType +
                ", createrId=" + createrId +
                ", creater=" + creater +
                ", createTime=" + createTime +
                ", updaterId=" + updaterId +
                ", updater=" + updater +
                ", updateTime=" + updateTime +
                ", bizStatus=" + bizStatus +
                ", isDelete=" + isDelete +
                ", userAdditionalBonus=" + userAdditionalBonus +
                "}";
    }
}
