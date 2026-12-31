package com.jdd.mallcoo.crm.risk.control.entity;

import com.baomidou.mybatisplus.annotation.*;
import com.jdd.mallcoo.crm.risk.control.entity.typehandler.ListIntegerTypeHandler;
import com.jdd.mallcoo.crm.risk.control.entity.typehandler.ListLongTypeHandler;
import com.jdd.mallcoo.crm.risk.control.entity.typehandler.ListStringTypeHandler;

import java.io.Serializable;
import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.List;

/**
 * <p>
 * 异常积分规则
 * </p>
 *
 * @author zzc
 * @since 2020-12-01
 */
@TableName(value = "risk_bonus_rule", autoResultMap = true)
public class RiskBonusRule implements Serializable {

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
    @TableField(value = "project_id")
    private Long projectId;

    /**
     * 项目名称
     */
    @TableField(value = "project_name", updateStrategy = FieldStrategy.IGNORED)
    private String projectName;

    /**
     * 规则名称
     */
    @TableField("rule_name")
    private String ruleName;

    /**
     * 规则开始时间
     */
    @TableField("start_time")
    private LocalDateTime startTime;

    /**
     * 规则结束时间
     */
    @TableField("end_time")
    private LocalDateTime endTime;

    /**
     * 规则类型 0：未设置，1：单笔消费金额，2：单笔积分
     */
    @TableField("rule_type")
    private Integer ruleType;

    /**
     * 是否适用全部商户 0：未设置，1：否，2：是
     */
    @TableField("is_all_shop")
    private Integer isAllShop;

    /**
     * 适用商户集合 当不适用全部商户时，此字段配置部分可适用商户
     */
    @TableField(value = "shop_list", typeHandler = ListLongTypeHandler.class)
    private List<Long> shopList;

    /**
     * 适用业态集合
     */
    @TableField(value = "category_list", typeHandler = ListLongTypeHandler.class)
    private List<Long> categoryList;

    /**
     * 适用范围：消费积分渠道
     */
    @TableField(value = "cbo_list", typeHandler = ListIntegerTypeHandler.class)
    private List<Integer> consBonusOriginList;

    /**
     * 异常阀值 金额阀值或积分阀值
     */
    @TableField("abnormal_value")
    private BigDecimal abnormalValue;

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
     * 异常积分处理方式： 0：未配置（不单独处理），1：消费积0分 其他驳回，2：进审核列表
     */
    @TableField("bonus_risk_setting")
    private Integer bonusRiskSetting;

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

    public String getProjectName() {
        return projectName;
    }

    public void setProjectName(String projectName) {
        this.projectName = projectName;
    }

    public String getRuleName() {
        return ruleName;
    }

    public void setRuleName(String ruleName) {
        this.ruleName = ruleName;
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

    public Integer getRuleType() {
        return ruleType;
    }

    public void setRuleType(Integer ruleType) {
        this.ruleType = ruleType;
    }

    public Integer getIsAllShop() {
        return isAllShop;
    }

    public void setIsAllShop(Integer isAllShop) {
        this.isAllShop = isAllShop;
    }

    public List<Long> getShopList() {
        return shopList;
    }

    public void setShopList(List<Long> shopList) {
        this.shopList = shopList;
    }

    public List<Long> getCategoryList() {
        return categoryList;
    }

    public void setCategoryList(List<Long> categoryList) {
        this.categoryList = categoryList;
    }

    public BigDecimal getAbnormalValue() {
        return abnormalValue;
    }

    public void setAbnormalValue(BigDecimal abnormalValue) {
        this.abnormalValue = abnormalValue;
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

    public List<Integer> getConsBonusOriginList() {
        return consBonusOriginList;
    }

    public void setConsBonusOriginList(List<Integer> consBonusOriginList) {
        this.consBonusOriginList = consBonusOriginList;
    }

    public Integer getBonusRiskSetting() {
        return bonusRiskSetting;
    }

    public void setBonusRiskSetting(Integer bonusRiskSetting) {
        this.bonusRiskSetting = bonusRiskSetting;
    }

    @Override
    public String toString() {
        return "RiskBonusRule{" +
                "id=" + id +
                ", groupId=" + groupId +
                ", projectId=" + projectId +
                ", projectName=" + projectName +
                ", ruleName=" + ruleName +
                ", startTime=" + startTime +
                ", endTime=" + endTime +
                ", ruleType=" + ruleType +
                ", isAllShop=" + isAllShop +
                ", shopList=" + shopList +
                ", categoryList=" + categoryList +
                ", abnormalValue=" + abnormalValue +
                ", consBonusOriginList" + consBonusOriginList +
                ", createrId=" + createrId +
                ", creater=" + creater +
                ", createTime=" + createTime +
                ", updaterId=" + updaterId +
                ", updater=" + updater +
                ", updateTime=" + updateTime +
                ", bizStatus=" + bizStatus +
                ", isDelete=" + isDelete +
                ", bonusRiskSetting=" + bonusRiskSetting +
                "}";
    }
}

