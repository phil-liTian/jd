package com.jd.mallcoo.crm.pojo;

import com.baomidou.mybatisplus.annotation.*;

import java.io.Serializable;
import java.math.BigDecimal;
import java.time.LocalDateTime;

/**
 * <p>
 * 升降级规则条件
 * </p>
 *
 * @author zzc
 * @since 2020-09-09
 * 查询索引：grade_change_rule_id + biz_status
 */
@TableName("grade_condition")
public class GradeCondition implements Serializable {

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
     * 会员池ID
     */
    @TableField("member_pool_id")
    private Long memberPoolId;

    /**
     * 升降级规则ID from gradechangerule id
     */
    @TableField("grade_change_rule_id")
    private Long gradeChangeRuleId;

    /**
     * 降级时间条件
     */
    @TableField("degrade_time_condition")
    private Integer degradeTimeCondition;

    /**
     * 升级时间条件
     */
    @TableField("upgrade_time_condition")
    private Integer upgradeTimeCondition;

    /**
     * 降级条件
     */
    @TableField("degrade_condition")
    private Integer degradeCondition;

    /**
     * 升级条件
     */
    @TableField("upgrade_condition")
    private Integer upgradeCondition;

    /**
     * 升级数值
     */
    @TableField("condition_value")
    private BigDecimal conditionValue;

    /**
     * 升降级时间年度条件
     */
    @TableField("gradetime_year_condition")
    private Integer gradetimeYearCondition;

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
     * 逻辑状态 0:未设置|1:正常|2:冻结|3:删除
     */
    @TableField("biz_status")
    private Integer bizStatus;

    /**
     * 是否删除 0:否|1:是
     */
    @TableField("is_delete")
    private Integer isDelete;

    /**
     * 自定义-年月日，数值
     */
    @TableField("custom_number")
    private Integer customNumber;


    public Integer getCustomNumber() {
        return customNumber;
    }

    public void setCustomNumber(Integer customNumber) {
        this.customNumber = customNumber;
    }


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

    public Long getMemberPoolId() {
        return memberPoolId;
    }

    public void setMemberPoolId(Long memberPoolId) {
        this.memberPoolId = memberPoolId;
    }

    public Long getGradeChangeRuleId() {
        return gradeChangeRuleId;
    }

    public void setGradeChangeRuleId(Long gradeChangeRuleId) {
        this.gradeChangeRuleId = gradeChangeRuleId;
    }

    public Integer getDegradeTimeCondition() {
        return degradeTimeCondition;
    }

    public void setDegradeTimeCondition(Integer degradeTimeCondition) {
        this.degradeTimeCondition = degradeTimeCondition;
    }

    public Integer getUpgradeTimeCondition() {
        return upgradeTimeCondition;
    }

    public void setUpgradeTimeCondition(Integer upgradeTimeCondition) {
        this.upgradeTimeCondition = upgradeTimeCondition;
    }

    public Integer getDegradeCondition() {
        return degradeCondition;
    }

    public void setDegradeCondition(Integer degradeCondition) {
        this.degradeCondition = degradeCondition;
    }

    public Integer getUpgradeCondition() {
        return upgradeCondition;
    }

    public void setUpgradeCondition(Integer upgradeCondition) {
        this.upgradeCondition = upgradeCondition;
    }

    public BigDecimal getConditionValue() {
        return conditionValue;
    }

    public void setConditionValue(BigDecimal conditionValue) {
        this.conditionValue = conditionValue;
    }

    public Integer getGradetimeYearCondition() {
        return gradetimeYearCondition;
    }

    public void setGradetimeYearCondition(Integer gradetimeYearCondition) {
        this.gradetimeYearCondition = gradetimeYearCondition;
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
        return "GradeCondition{" +
                "id=" + id +
                ", groupId=" + groupId +
                ", memberPoolId=" + memberPoolId +
                ", gradeChangeRuleId=" + gradeChangeRuleId +
                ", degradeTimeCondition=" + degradeTimeCondition +
                ", upgradeTimeCondition=" + upgradeTimeCondition +
                ", degradeCondition=" + degradeCondition +
                ", upgradeCondition=" + upgradeCondition +
                ", conditionValue=" + conditionValue +
                ", gradetimeYearCondition=" + gradetimeYearCondition +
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
