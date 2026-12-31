package com.jdd.mallcoo.crm.risk.control.entity;


import com.baomidou.mybatisplus.annotation.IdType;
import com.baomidou.mybatisplus.annotation.TableField;
import com.baomidou.mybatisplus.annotation.TableId;
import com.baomidou.mybatisplus.annotation.TableName;

import java.io.Serializable;
import java.time.LocalDateTime;

/**
 * <p>
 * 黑名单规则表
 * </p>
 *
 * @author zzp
 * @since 2025-03-27
 */
@TableName("risk_blacklist_rule")
public class RiskBlacklistRule implements Serializable {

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
     * 项目ID
     */
    @TableField("project_id")
    private Long projectId;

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
    @TableField("update_time")
    private LocalDateTime updateTime;

    /**
     * 最后更新时间
     */
    @TableField("latest_time")
    private LocalDateTime latestTime;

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
     * 名称
     */
    @TableField("rule_name")
    private String ruleName;

    /**
     * 规则层级 1:代表集团，2:代表项目
     */
    @TableField("rule_type")
    private Integer ruleType;

    /**
     *创建方： 1:代表集团，2:代表项目
     */
    @TableField("creater_type")
    private Integer createrType;


    /**
     * 黑名单限制规则 0：未设置，1：禁止开卡，2：禁止增加积分（消费），3：禁止增加积分（其他），4：禁止使用积分，5：积分需要审核
     */
    @TableField("black_rule_list")
    private Integer blackRuleList;

    /**
     * 备注
     */
    @TableField("remark")
    private String remark;

    /**
     * 开始时间
     */
    @TableField("start_time")
    private LocalDateTime startTime;

    /**
     * 结束时间
     */
    @TableField("end_time")
    private LocalDateTime endTime;

    /**
     * 限制标记 【类型为禁止开卡的时候-集团层适用】，1基于用户ID，2基于手机号码-可多选
     */
    @TableField("limit_mark")
    private String limitMark;

    /**
     * 适用商户【类型为禁止增加积分（消费）-项目层下适用】 0未设置，1代表全部商户，2代表部分业态，3代表部分商户
     */
    @TableField("apply_shop")
    private Integer applyShop;

    /**
     * 消费积分渠道 【类型为禁止增加积分（消费）-项目层下适用】
     */
    @TableField("cbo_list")
    private String cboList;

    /**
     * 适用范围【类型为禁止增加积分（其他）-项目层下适用】 0未设置，1所有非消费加积分，2指定积分类型
     */
    @TableField("apply_range_addbonus")
    private Integer applyRangeAddbonus;

    /**
     * 适用范围【禁止使用积分-项目层下适用】 0未设置，1所有积分类型，2指定积分类型
     */
    @TableField("apply_range_usebonus")
    private Integer applyRangeUsebonus;

    /**
     * 积分来源【积分需要审核-项目层下适用】，1消费积分，2其他积分
     */
    @TableField("bonus_source")
    private String bonusSource;

    public Integer getCreaterType() {
        return createrType;
    }

    public void setCreaterType(Integer createrType) {
        this.createrType = createrType;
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

    public Long getProjectId() {
        return projectId;
    }

    public void setProjectId(Long projectId) {
        this.projectId = projectId;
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

    public LocalDateTime getLatestTime() {
        return latestTime;
    }

    public void setLatestTime(LocalDateTime latestTime) {
        this.latestTime = latestTime;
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

    public String getRuleName() {
        return ruleName;
    }

    public void setRuleName(String ruleName) {
        this.ruleName = ruleName;
    }

    public Integer getRuleType() {
        return ruleType;
    }

    public void setRuleType(Integer ruleType) {
        this.ruleType = ruleType;
    }

    public Integer getBlackRuleList() {
        return blackRuleList;
    }

    public void setBlackRuleList(Integer blackRuleList) {
        this.blackRuleList = blackRuleList;
    }

    public String getRemark() {
        return remark;
    }

    public void setRemark(String remark) {
        this.remark = remark;
    }

    public LocalDateTime getStartTime() {
        return startTime;
    }

    public void setStartTime(LocalDateTime startTime) {
        this.startTime = startTime;
    }

    public LocalDateTime getEndTime() {
        return endTime;
    }

    public void setEndTime(LocalDateTime endTime) {
        this.endTime = endTime;
    }

    public String getLimitMark() {
        return limitMark;
    }

    public void setLimitMark(String limitMark) {
        this.limitMark = limitMark;
    }

    public Integer getApplyShop() {
        return applyShop;
    }

    public void setApplyShop(Integer applyShop) {
        this.applyShop = applyShop;
    }

    public String getCboList() {
        return cboList;
    }

    public void setCboList(String cboList) {
        this.cboList = cboList;
    }

    public Integer getApplyRangeAddbonus() {
        return applyRangeAddbonus;
    }

    public void setApplyRangeAddbonus(Integer applyRangeAddbonus) {
        this.applyRangeAddbonus = applyRangeAddbonus;
    }

    public Integer getApplyRangeUsebonus() {
        return applyRangeUsebonus;
    }

    public void setApplyRangeUsebonus(Integer applyRangeUsebonus) {
        this.applyRangeUsebonus = applyRangeUsebonus;
    }

    public String getBonusSource() {
        return bonusSource;
    }

    public void setBonusSource(String bonusSource) {
        this.bonusSource = bonusSource;
    }

    @Override
    public String toString() {
        return "RiskBlacklistRule{" +
                "id=" + id +
                ", groupId=" + groupId +
                ", projectId=" + projectId +
                ", createrId=" + createrId +
                ", creater=" + creater +
                ", createTime=" + createTime +
                ", updaterId=" + updaterId +
                ", updater=" + updater +
                ", updateTime=" + updateTime +
                ", latestTime=" + latestTime +
                ", bizStatus=" + bizStatus +
                ", isDelete=" + isDelete +
                ", ruleName=" + ruleName +
                ", ruleType=" + ruleType +
                ", createrType=" + createrType +
                ", blackRuleList=" + blackRuleList +
                ", remark=" + remark +
                ", startTime=" + startTime +
                ", endTime=" + endTime +
                ", limitMark=" + limitMark +
                ", applyShop=" + applyShop +
                ", cboList=" + cboList +
                ", applyRangeAddbonus=" + applyRangeAddbonus +
                ", applyRangeUsebonus=" + applyRangeUsebonus +
                ", bonusSource=" + bonusSource +
                "}";
    }
}
