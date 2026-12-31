package com.jd.mallcoo.crm.pojo;

import com.baomidou.mybatisplus.annotation.*;
import com.jd.mallcoo.crm.pojo.json.BarShopMallCategory;
import com.jd.mallcoo.crm.pojo.json.ExternalSystem;
import com.jd.mallcoo.crm.pojo.typehandles.ListBarShopMallCategoryTypeHandle;
import com.jd.mallcoo.crm.pojo.typehandles.ListExternalSystemTypeHandle;
import com.jd.mallcoo.crm.pojo.typehandles.ListIntegerTypeHandle;
import com.jd.mallcoo.crm.pojo.typehandles.ListLongTypeHandle;

import java.io.Serializable;
import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.List;

/**
 * <p>
 * 消费积分活动规则
 * </p>
 *
 * @author zzc
 * @since 2020-09-10
 * 查询索引：group_id + project_id + rule_name + biz_status
 */
@TableName(value = "bonus_activity_rule", autoResultMap = true)
public class BonusActivityRule implements Serializable {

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
     * 开始日期
     */
    @TableField("start_time")
    private LocalDateTime startTime;

    /**
     * 结束日期
     */
    @TableField("end_time")
    private LocalDateTime endTime;

    /**
     * 参与时间类型 0:未配置|1:全部|2:每月|3:每周|
     */
    @TableField("join_time_type")
    private Integer joinTimeType;

    /**
     * 参与时间详情
     */
    @TableField(value = "join_time_detail", typeHandler = ListIntegerTypeHandle.class)
    private List<Integer> joinTimeDetail;

    /**
     * 是否本人生日 0:否|1:是
     */
    @TableField("is_birthday")
    private Integer isBirthday;

    /**
     * 本人生日积分类型 0:未配置|1:生日当天|2:生日当月|3:生日当周|
     */
    @TableField("birthday_type")
    private Integer birthdayType;

    /**
     * 是否子女生日 0:否|1:是
     */
    @TableField("is_filial_birthday")
    private Integer isFilialBirthday;

    /**
     * 子女生日积分类型 0:未配置|1:生日当天|2:生日当月|3:生日当周|
     */
    @TableField("filial_birthday_type")
    private Integer filialBirthdayType;

    /**
     * 会员卡类型
     */
    @TableField(value = "mcc_id_list", typeHandler = ListLongTypeHandle.class)
    private List<Long> mccIdList;

    /**
     * 外部系统条件限制
     */
    @TableField(value ="external_system_list",typeHandler = ListExternalSystemTypeHandle.class)
    private List<ExternalSystem> externalSystemList;

    /**
     * 是否叠加 0:否|1:是
     */
    @TableField("enjoy_alone")
    private Integer enjoyAlone;

    /**
     * 倍率
     */
    @TableField("multiple")
    private BigDecimal multiple;

    /**
     * 业态集合
     */
    @TableField(value = "category_list", typeHandler = ListBarShopMallCategoryTypeHandle.class)
    private List<BarShopMallCategory> categoryList;

    /**
     * 商户集合
     */
    @TableField(value = "shop_list", typeHandler = ListBarShopMallCategoryTypeHandle.class)
    private List<BarShopMallCategory> shopList;

    /**
     * 活动积分清零时间 0:未配置|1:无需单独清零|2:在固定时间点清零|3:一定时长清零|
     */
    @TableField("activity_clear_time_type")
    private Integer activityClearTimeType;

    /**
     * 清零时间
     */
    @TableField("activity_clear_time")
    private LocalDateTime activityClearTime;

    /**
     * 清零推后天数
     */
    @TableField("clear_delay_days")
    private Integer clearDelayDays;

    /**
     * 是否次数限制 0:否|1:是
     */
    @TableField("is_limite_num")
    private Integer isLimiteNum;

    /**
     * 次数限制类型 0:未配置|1:活动期间每人|2:活动期间每人每天|3:活动期间每人每周|4:活动期间每人每月|
     */
    @TableField("limite_type")
    private Integer limiteType;

    /**
     * 次数限制次数
     */
    @TableField("limite_num")
    private Integer limiteNum;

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
     * 每人额外赠送积分最大值
     */
    @TableField("additional_give_bonus_max")
    private BigDecimal additionalGiveBonusMax;

    /**
     * 是否支付方式全选 0:否 |1:是， 默认是1
     */
    @TableField("all_pay_type")
    private Integer allPayType;

    /**
     * 支持的支付方式
     */
    @TableField(value = "pay_type_list", typeHandler = ListIntegerTypeHandle.class)
    private List<Integer> payTypeList;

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

    public Integer getJoinTimeType() {
        return joinTimeType;
    }

    public void setJoinTimeType(Integer joinTimeType) {
        this.joinTimeType = joinTimeType;
    }

    public Integer getIsBirthday() {
        return isBirthday;
    }

    public void setIsBirthday(Integer isBirthday) {
        this.isBirthday = isBirthday;
    }

    public Integer getBirthdayType() {
        return birthdayType;
    }

    public void setBirthdayType(Integer birthdayType) {
        this.birthdayType = birthdayType;
    }

    public Integer getIsFilialBirthday() {
        return isFilialBirthday;
    }

    public void setIsFilialBirthday(Integer isFilialBirthday) {
        this.isFilialBirthday = isFilialBirthday;
    }

    public Integer getFilialBirthdayType() {
        return filialBirthdayType;
    }

    public void setFilialBirthdayType(Integer filialBirthdayType) {
        this.filialBirthdayType = filialBirthdayType;
    }

    public Integer getEnjoyAlone() {
        return enjoyAlone;
    }

    public void setEnjoyAlone(Integer enjoyAlone) {
        this.enjoyAlone = enjoyAlone;
    }

    public BigDecimal getMultiple() {
        return multiple;
    }

    public void setMultiple(BigDecimal multiple) {
        this.multiple = multiple;
    }

    public List<BarShopMallCategory> getCategoryList() {
        return categoryList;
    }

    public void setCategoryList(List<BarShopMallCategory> categoryList) {
        this.categoryList = categoryList;
    }

    public List<BarShopMallCategory> getShopList() {
        return shopList;
    }

    public void setShopList(List<BarShopMallCategory> shopList) {
        this.shopList = shopList;
    }

    public Integer getActivityClearTimeType() {
        return activityClearTimeType;
    }

    public void setActivityClearTimeType(Integer activityClearTimeType) {
        this.activityClearTimeType = activityClearTimeType;
    }

    public LocalDateTime getActivityClearTime() {
        return activityClearTime;
    }

    public void setActivityClearTime(LocalDateTime activityClearTime) {
        this.activityClearTime = activityClearTime;
    }

    public Integer getClearDelayDays() {
        return clearDelayDays;
    }

    public void setClearDelayDays(Integer clearDelayDays) {
        this.clearDelayDays = clearDelayDays;
    }

    public Integer getIsLimiteNum() {
        return isLimiteNum;
    }

    public void setIsLimiteNum(Integer isLimiteNum) {
        this.isLimiteNum = isLimiteNum;
    }

    public Integer getLimiteType() {
        return limiteType;
    }

    public void setLimiteType(Integer limiteType) {
        this.limiteType = limiteType;
    }

    public Integer getLimiteNum() {
        return limiteNum;
    }

    public void setLimiteNum(Integer limiteNum) {
        this.limiteNum = limiteNum;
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

    public List<Integer> getJoinTimeDetail() {
        return this.joinTimeDetail;
    }

    public void setJoinTimeDetail(List<Integer> joinTimeDetail) {
        this.joinTimeDetail = joinTimeDetail;
    }

    public List<Long> getMccIdList() {
        return this.mccIdList;
    }

    public void setMccIdList(List<Long> mccIdList) {
        this.mccIdList = mccIdList;
    }

    public Integer getAllPayType() {
        return this.allPayType;
    }

    public void setAllPayType(Integer allPayType) {
        this.allPayType = allPayType;
    }

    public List<Integer> getPayTypeList() {
        return this.payTypeList;
    }

    public void setPayTypeList(List<Integer> payTypeList) {
        this.payTypeList = payTypeList;
    }

    @Override
    public String toString() {
        return "BonusActivityRule{" +
                "id=" + id +
                ", groupId=" + groupId +
                ", bonusPoolId=" + bonusPoolId +
                ", projectId=" + projectId +
                ", ruleName=" + ruleName +
                ", startTime=" + startTime +
                ", endTime=" + endTime +
                ", joinTimeType=" + joinTimeType +
                ", joinTimeDetail=" + joinTimeDetail +
                ", isBirthday=" + isBirthday +
                ", birthdayType=" + birthdayType +
                ", isFilialBirthday=" + isFilialBirthday +
                ", filialBirthdayType=" + filialBirthdayType +
                ", mccIdList=" + mccIdList +
                ", externalSystemList=" + externalSystemList +
                ", enjoyAlone=" + enjoyAlone +
                ", multiple=" + multiple +
                ", categoryList=" + categoryList +
                ", shopList=" + shopList +
                ", activityClearTimeType=" + activityClearTimeType +
                ", activityClearTime=" + activityClearTime +
                ", clearDelayDays=" + clearDelayDays +
                ", isLimiteNum=" + isLimiteNum +
                ", limiteType=" + limiteType +
                ", limiteNum=" + limiteNum +
                ", createrId=" + createrId +
                ", creater=" + creater +
                ", createTime=" + createTime +
                ", updaterId=" + updaterId +
                ", updater=" + updater +
                ", updateTime=" + updateTime +
                ", bizStatus=" + bizStatus +
                ", isDelete=" + isDelete +
                ", additionalGiveBonusMax=" + additionalGiveBonusMax +
                ", allPayType=" + allPayType +
                ", payTypeList=" + payTypeList +
                "}";
    }


    public List<ExternalSystem> getExternalSystemList() {
        return this.externalSystemList;
    }

    public void setExternalSystemList(List<ExternalSystem> externalSystemList) {
        this.externalSystemList = externalSystemList;
    }

    public BigDecimal getAdditionalGiveBonusMax() {
        return additionalGiveBonusMax;
    }

    public void setAdditionalGiveBonusMax(BigDecimal additionalGiveBonusMax) {
        this.additionalGiveBonusMax = additionalGiveBonusMax;
    }
}
