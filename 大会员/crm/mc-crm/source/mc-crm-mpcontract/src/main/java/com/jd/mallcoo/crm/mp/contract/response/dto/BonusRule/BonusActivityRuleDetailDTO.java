package com.jd.mallcoo.crm.mp.contract.response.dto.BonusRule;

import com.baomidou.mybatisplus.annotation.TableField;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.List;

/**
 * 消费积分活动规则明细标准DTO
 * @author gelian
 * @date 2020/9/13 9:54
 */
@ApiModel(value = "消费积分活动规则明细标准DTO")
public class BonusActivityRuleDetailDTO {
    /**
     * 主键
     */
    @ApiModelProperty(value = "主键")
    private Long id;

    /**
     * 集团ID
     */
    @ApiModelProperty(value = "集团ID")
    private Long groupId;

    /**
     * 积分池ID
     */
    @ApiModelProperty(value = "积分池ID")
    private Long bonusPoolId;

    /**
     * 项目ID
     */
    @ApiModelProperty(value = "项目ID")
    private Long projectId;

    /**
     * 规则名称
     */
    @ApiModelProperty(value = "规则名称")
    private String ruleName;

    /**
     * 开始日期
     */
    @ApiModelProperty(value = "开始日期")
    private LocalDateTime startTime;

    /**
     * 结束日期
     */
    @ApiModelProperty(value = "结束日期")
    private LocalDateTime endTime;

    /**
     * 参与时间类型 0:未配置|1:全部|2:每月|3:每周|
     */
    @ApiModelProperty(value = "参与时间类型 0:未配置|1:全部|2:每月|3:每周|")
    private Integer joinTimeType;

    /**
     * 参与时间详情
     */
    @ApiModelProperty(value = "参与时间详情")
    private List<Integer> joinTimeDetail;

    /**
     * 是否本人生日 0:否|1:是
     */
    @ApiModelProperty(value = "是否本人生日 0:否|1:是")
    private Boolean isBirthday;

    /**
     * 本人生日积分类型 0:未配置|1:生日当天|2:生日当月|3:生日当周|
     */
    @ApiModelProperty(value = "本人生日积分类型 0:未配置|1:生日当天|2:生日当月|3:生日当周|")
    private Integer birthdayType;

    /**
     * 是否子女生日 0:否|1:是
     */
    @ApiModelProperty(value = "是否子女生日 0:否|1:是")
    private Boolean isFilialBirthday;

    /**
     * 子女生日积分类型 0:未配置|1:生日当天|2:生日当月|3:生日当周|
     */
    @ApiModelProperty(value = "子女生日积分类型 0:未配置|1:生日当天|2:生日当月|3:生日当周|")
    private Integer filialBirthdayType;

    /**
     * 会员卡类型
     */
    @ApiModelProperty(value = "会员卡类型")
    private List<Long> mccIdList;

    /**
     * 外部系统条件限制
     */
    @ApiModelProperty(value = "外部系统条件限制")
    private List<ExternalSystemDTO> externalSystems;

    /**
     * 是否叠加 0:否|1:是
     */
    @ApiModelProperty(value = "是否叠加 0:否|1:是")
    private Boolean enjoyAlone;

    /**
     * 倍率
     */
    @ApiModelProperty(value = "倍率")
    private BigDecimal multiple;

    /**
     * 业态集合
     */
    @ApiModelProperty(value = "业态集合")
    private List<BarShopMallCategoryDTO> categories;

    /**
     * 商户集合
     */
    @ApiModelProperty(value = "商户集合")
    private List<BarShopMallCategoryDTO> shops;

    /**
     * 活动积分清零时间 0:未配置|1:无需单独清零|2:在固定时间点清零|3:一定时长清零|
     */
    @ApiModelProperty(value = "活动积分清零时间 0:未配置|1:无需单独清零|2:在固定时间点清零|3:一定时长清零|")
    private Integer activityClearTimeType;

    /**
     * 清零时间
     */
    @ApiModelProperty(value = "清零时间")
    private LocalDateTime activityClearTime;

    /**
     * 清零推后天数
     */
    @ApiModelProperty(value = "清零推后天数")
    private Integer clearDelayDays;

    /**
     * 是否次数限制 0:否|1:是
     */
    @ApiModelProperty(value = "是否次数限制 0:否|1:是")
    private Boolean isLimiteNum;

    /**
     * 次数限制类型 0:未配置|1:活动期间每人|2:活动期间每人每天|3:活动期间每人每周|4:活动期间每人每月|
     */
    @ApiModelProperty(value = "次数限制类型 0:未配置|1:活动期间每人|2:活动期间每人每天|3:活动期间每人每周|4:活动期间每人每月|")
    private Integer limiteType;

    /**
     * 次数限制次数
     */
    @ApiModelProperty(value = "次数限制次数")
    private Integer limiteNum;

    /**
     * 每人额外赠送积分最大值
     */
    @ApiModelProperty(value = "每人额外赠送积分最大值")
    private BigDecimal additionalGiveBonusMax;

    /**
     * 是否支付方式全选 0:否 |1:是， 默认是1
     */
    @ApiModelProperty("是否支付方式全选 0:否 |1:是， 默认是1")
    private Integer allPayType;

    /**
     * 支持的支付方式
     */
    @ApiModelProperty("支持的支付方式")
    private List<Integer> payTypeList;

    public BigDecimal getAdditionalGiveBonusMax() {
        return additionalGiveBonusMax;
    }

    public void setAdditionalGiveBonusMax(BigDecimal additionalGiveBonusMax) {
        this.additionalGiveBonusMax = additionalGiveBonusMax;
    }

    public Long getId() {
        return this.id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public Long getGroupId() {
        return this.groupId;
    }

    public void setGroupId(Long groupId) {
        this.groupId = groupId;
    }

    public Long getBonusPoolId() {
        return this.bonusPoolId;
    }

    public void setBonusPoolId(Long bonusPoolId) {
        this.bonusPoolId = bonusPoolId;
    }

    public Long getProjectId() {
        return this.projectId;
    }

    public void setProjectId(Long projectId) {
        this.projectId = projectId;
    }

    public String getRuleName() {
        return this.ruleName;
    }

    public void setRuleName(String ruleName) {
        this.ruleName = ruleName;
    }

    public LocalDateTime getStartTime() {
        return this.startTime;
    }

    public void setStartTime(LocalDateTime startTime) {
        this.startTime = startTime;
    }

    public LocalDateTime getEndTime() {
        return this.endTime;
    }

    public void setEndTime(LocalDateTime endTime) {
        this.endTime = endTime;
    }

    public Integer getJoinTimeType() {
        return this.joinTimeType;
    }

    public void setJoinTimeType(Integer joinTimeType) {
        this.joinTimeType = joinTimeType;
    }

    public List<Integer> getJoinTimeDetail() {
        return this.joinTimeDetail;
    }

    public void setJoinTimeDetail(List<Integer> joinTimeDetail) {
        this.joinTimeDetail = joinTimeDetail;
    }

    public Boolean getIsBirthday() {
        return this.isBirthday;
    }

    public void setIsBirthday(Boolean birthday) {
        this.isBirthday = birthday;
    }

    public Integer getBirthdayType() {
        return this.birthdayType;
    }

    public void setBirthdayType(Integer birthdayType) {
        this.birthdayType = birthdayType;
    }

    public Boolean getIsFilialBirthday() {
        return this.isFilialBirthday;
    }

    public void setIsFilialBirthday(Boolean filialBirthday) {
        this.isFilialBirthday = filialBirthday;
    }

    public Integer getFilialBirthdayType() {
        return this.filialBirthdayType;
    }

    public void setFilialBirthdayType(Integer filialBirthdayType) {
        this.filialBirthdayType = filialBirthdayType;
    }

    public List<Long> getMccIdList() {
        return this.mccIdList;
    }

    public void setMccIdList(List<Long> mccIdList) {
        this.mccIdList = mccIdList;
    }

    public Boolean getEnjoyAlone() {
        return this.enjoyAlone;
    }

    public void setEnjoyAlone(Boolean enjoyAlone) {
        this.enjoyAlone = enjoyAlone;
    }

    public BigDecimal getMultiple() {
        return this.multiple;
    }

    public void setMultiple(BigDecimal multiple) {
        this.multiple = multiple;
    }

    public List<BarShopMallCategoryDTO> getShops() {
        return this.shops;
    }

    public void setShops(List<BarShopMallCategoryDTO> shops) {
        this.shops = shops;
    }

    public Integer getActivityClearTimeType() {
        return this.activityClearTimeType;
    }

    public void setActivityClearTimeType(Integer activityClearTimeType) {
        this.activityClearTimeType = activityClearTimeType;
    }

    public LocalDateTime getActivityClearTime() {
        return this.activityClearTime;
    }

    public void setActivityClearTime(LocalDateTime activityClearTime) {
        this.activityClearTime = activityClearTime;
    }

    public Integer getClearDelayDays() {
        return this.clearDelayDays;
    }

    public void setClearDelayDays(Integer clearDelayDays) {
        this.clearDelayDays = clearDelayDays;
    }

    public Boolean getIsLimiteNum() {
        return this.isLimiteNum;
    }

    public void setIsLimiteNum(Boolean limiteNum) {
        this.isLimiteNum = limiteNum;
    }

    public Integer getLimiteType() {
        return this.limiteType;
    }

    public void setLimiteType(Integer limiteType) {
        this.limiteType = limiteType;
    }

    public Integer getLimiteNum() {
        return this.limiteNum;
    }

    public void setLimiteNum(Integer limiteNum) {
        this.limiteNum = limiteNum;
    }

    public List<ExternalSystemDTO> getExternalSystems() {
        return this.externalSystems;
    }

    public void setExternalSystems(List<ExternalSystemDTO> externalSystems) {
        this.externalSystems = externalSystems;
    }

    public List<BarShopMallCategoryDTO> getCategories() {
        return this.categories;
    }

    public void setCategories(List<BarShopMallCategoryDTO> categories) {
        this.categories = categories;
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
}
