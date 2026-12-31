package com.jd.mallcoo.crm.pojo;

import com.baomidou.mybatisplus.annotation.*;
import com.jd.mallcoo.crm.pojo.json.CategoryDouble;
import com.jd.mallcoo.crm.pojo.json.MccRule;
import com.jd.mallcoo.crm.pojo.json.RuleItem;
import com.jd.mallcoo.crm.pojo.typehandles.ListDoubleCategoryHandle;
import com.jd.mallcoo.crm.pojo.typehandles.ListLongTypeHandle;
import com.jd.mallcoo.crm.pojo.typehandles.ListMccRuleTypeHandle;
import com.jd.mallcoo.crm.pojo.typehandles.ListRuleItemTypeHandle;

import java.io.Serializable;
import java.time.LocalDateTime;
import java.util.List;

/**
 * <p>
 * 消费积分规则
 * </p>
 *
 * @author zzc
 * @since 2020-09-08
 * 查询索引：group_id + project_id + biz_status + rule_level
 */
@TableName(value = "bonus_rule",autoResultMap = true)
public class BonusRule implements Serializable {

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
     * 项目ID
     */
    @TableField("project_id")
    private Long projectId;

    /**
     * 规则名称
     */
    @TableField("rule_name")
    private String ruleName;

    /**
     * 规则层级
     */
    @TableField("rule_level")
    private Integer ruleLevel;

    /**
     * 生效日期
     */
    @TableField("effective_time")
    private LocalDateTime effectiveTime;

    /**
     * 换算规则是否为简易模式 0:否|1:是
     */
    @TableField("is_simple_rule_mode")
    private Integer isSimpleRuleMode;

    /**
     * 积分计算方式 0:未配置
     */
    @TableField("computing_mode")
    private Integer computingMode;

    /**
     * 会员卡类型
     */
    @TableField(value = "mcc_rule_list",typeHandler = ListMccRuleTypeHandle.class)
    private List<MccRule> mccRuleList;

    /**
     * 业态ID集合
     */
    @TableField(value = "category_list",typeHandler = ListLongTypeHandle.class)
    private List<Long> categoryList;

    /**
     * 业态明细，包含父业态和子业态
     */
    @TableField(value = "category_double_list", typeHandler = ListDoubleCategoryHandle.class)
    private List<CategoryDouble> categoryDoubleList;

    /**
     * 商户ID集合
     */
    @TableField(value = "shop_list",typeHandler = ListLongTypeHandle.class)
    private List<Long> shopList;

    /**
     * 积分规则明细
     */
    @TableField(value = "rule_item_list",typeHandler = ListRuleItemTypeHandle.class)
    private List<RuleItem> ruleItemList;

    /**
     * 描述
     */
    @TableField("mbr_desc")
    private String mbrDesc;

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

    public Long getProjectId() {
        return projectId;
    }

    public void setProjectId(Long projectId) {
        this.projectId = projectId;
    }
    public String getRuleName() {
        return ruleName;
    }

    public void setRuleName(String ruleName) {
        this.ruleName = ruleName;
    }
    public Integer getRuleLevel() {
        return ruleLevel;
    }

    public void setRuleLevel(Integer ruleLevel) {
        this.ruleLevel = ruleLevel;
    }
    public LocalDateTime getEffectiveTime() {
        return effectiveTime;
    }

    public void setEffectiveTime(LocalDateTime effectiveTime) {
        this.effectiveTime = effectiveTime;
    }
    public Integer getIsSimpleRuleMode() {
        return isSimpleRuleMode;
    }

    public void setIsSimpleRuleMode(Integer isSimpleRuleMode) {
        this.isSimpleRuleMode = isSimpleRuleMode;
    }
    public Integer getComputingMode() {
        return computingMode;
    }

    public void setComputingMode(Integer computingMode) {
        this.computingMode = computingMode;
    }
    public List<MccRule> getMccRuleList() {
        return mccRuleList;
    }

    public void setMccRuleList(List<MccRule> mccRuleList) {
        this.mccRuleList = mccRuleList;
    }

    public List<RuleItem> getRuleItemList() {
        return ruleItemList;
    }

    public void setRuleItemList(List<RuleItem> ruleItemList) {
        this.ruleItemList = ruleItemList;
    }
    public String getMbrDesc() {
        return mbrDesc;
    }

    public void setMbrDesc(String mbrDesc) {
        this.mbrDesc = mbrDesc;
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


    public Long getBonusPoolId() {
        return bonusPoolId;
    }

    public void setBonusPoolId(Long bonusPoolId) {
        this.bonusPoolId = bonusPoolId;
    }

    public List<Long> getShopList() {
        return this.shopList;
    }

    public void setShopList(List<Long> shopList) {
        this.shopList = shopList;
    }

    public List<Long> getCategoryList() {
        return this.categoryList;
    }

    public void setCategoryList(List<Long> categoryList) {
        this.categoryList = categoryList;
    }

    public List<CategoryDouble> getCategoryDoubleList() {
        return categoryDoubleList;
    }

    public void setCategoryDoubleList(List<CategoryDouble> categoryDoubleList) {
        this.categoryDoubleList = categoryDoubleList;
    }

    @Override
    public String toString() {
        return "BonusRule{" +
            "id=" + id +
            ", groupId=" + groupId +
            ", bonusPoolId=" + bonusPoolId +
            ", projectId=" + projectId +
            ", ruleName=" + ruleName +
            ", ruleLevel=" + ruleLevel +
            ", effectiveTime=" + effectiveTime +
            ", isSimpleRuleMode=" + isSimpleRuleMode +
            ", computingMode=" + computingMode +
            ", mccRuleList=" + mccRuleList +
            ", categoryList=" + categoryList +
            ", categoryDoubleList=" + categoryDoubleList +
            ", shopList=" + shopList +
            ", ruleItemList=" + ruleItemList +
            ", mbrDesc=" + mbrDesc +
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
