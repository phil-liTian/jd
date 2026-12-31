package com.jd.mallcoo.crm.mp.contract.request.BonusRule;

import com.jd.mallcoo.crm.mp.contract.response.dto.BonusRule.BarShopMallCategoryDTO;
import com.jd.mallcoo.crm.mp.contract.response.dto.BonusRule.ExternalSystemDTO;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.Min;
import javax.validation.constraints.NotNull;
import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.List;

/**
 * 编辑消费积分活动规则接口入参DTO
 * @author gelian
 * @date 2020/9/11 11:45
 */
@ApiModel(value = "编辑消费积分活动规则接口入参DTO")
public class UpdateBonusActivityRuleRequest {
    /**
     * 主键
     */
    @ApiModelProperty(value = "主键", required = false)
    private Long id;

    /**
     * 集团id
     */
    @NotNull
    @Min(1)
    @ApiModelProperty(value = "集团id", required = true)
    private Long groupId;

    /**
     * 项目id
     */
    @NotNull
    @Min(1)
    @ApiModelProperty(value = "项目id", required = true)
    private Long projectId;

    /**
     * 规则名称
     */
    @NotNull
    @ApiModelProperty(value = "规则名称", required = true)
    private String ruleName;

    /**
     * 开始日期
     */
    @ApiModelProperty(value = "开始日期", required = false)
    private LocalDateTime startTime;

    /**
     * 结束日期
     */
    @ApiModelProperty(value = "结束日期", required = false)
    private LocalDateTime endTime;

    /**
     * 参与时间类型 0:未配置|1:全部|2:每月|3:每周|
     */
    @ApiModelProperty(value = "参与时间类型 0:未配置|1:全部|2:每月|3:每周|", required = false)
    private Integer joinTime;

    /**
     * 参与时间详情
     */
    @ApiModelProperty(value = "参与时间详情", required = false)
    private List<Integer> joinTimeDetail;

    /**
     * 本人生日积分类型 0:未配置|1:生日当天|2:生日当月|3:生日当周|
     */
    @ApiModelProperty(value = "本人生日积分类型 0:未配置|1:生日当天|2:生日当月|3:生日当周|", required = false)
    private Integer birthdayType;

    /**
     * 子女生日积分类型 0:未配置|1:生日当天|2:生日当月|3:生日当周|
     */
    @ApiModelProperty(value = "子女生日积分类型 0:未配置|1:生日当天|2:生日当月|3:生日当周|", required = false)
    private Integer filialBirthdayType;

    /**
     * 会员卡类型
     */
    @NotNull
    @ApiModelProperty(value = "会员卡类型", required = true)
    private List<Long> mccIdList;

    /**
     * 外部系统条件限制
     */
    @ApiModelProperty(value = "外部系统条件限制")
    private List<ExternalSystemDTO> externalSystems;

    /**
     * 是否叠加 0:否|1:是
     */
    @ApiModelProperty(value = "是否叠加 0:否|1:是", required = false)
    private Boolean enjoyAlone;

    /**
     * 倍率
     */
    @ApiModelProperty(value = "倍率", required = false)
    private BigDecimal multiple;

    /**
     * 业态集合
     */
    @ApiModelProperty(value = "业态集合", required = false)
    private List<BarShopMallCategoryDTO> categories;

    /**
     * 商户集合
     */
    @ApiModelProperty(value = "商户集合", required = false)
    private List<BarShopMallCategoryDTO> shops;

    /**
     * 活动积分清零时间 0:未配置|1:无需单独清零|2:在固定时间点清零|3:一定时长清零|
     */
    @ApiModelProperty(value = "活动积分清零时间 0:未配置|1:无需单独清零|2:在固定时间点清零|3:一定时长清零|", required = false)
    private Integer activityClearTimeType;

    /**
     * 清零时间
     */
    @ApiModelProperty(value = "清零时间", required = false)
    private LocalDateTime activityClearTime;

    /**
     * 清零推后天数
     */
    @ApiModelProperty(value = "清零推后天数", required = false)
    private Integer clearDelayDays;

    /**
     * 是否次数限制 0:否|1:是
     */
    @ApiModelProperty(value = "是否次数限制 0:否|1:是", required = false)
    private Boolean isLimiteNum;

    /**
     * 次数限制类型 0:未配置|1:活动期间每人|2:活动期间每人每天|3:活动期间每人每周|4:活动期间每人每月|
     */
    @ApiModelProperty(value = "次数限制类型 0:未配置|1:活动期间每人|2:活动期间每人每天|3:活动期间每人每周|4:活动期间每人每月|", required = false)
    private Integer limiteType;

    /**
     * 次数限制次数
     */
    @ApiModelProperty(value = "次数限制次数", required = false)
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

    public Integer getJoinTime() {
        return this.joinTime;
    }

    public void setJoinTime(Integer joinTime) {
        this.joinTime = joinTime;
    }

    public List<Integer> getJoinTimeDetail() {
        return this.joinTimeDetail;
    }

    public void setJoinTimeDetail(List<Integer> joinTimeDetail) {
        this.joinTimeDetail = joinTimeDetail;
    }

    public Integer getBirthdayType() {
        return this.birthdayType;
    }

    public void setBirthdayType(Integer birthdayType) {
        this.birthdayType = birthdayType;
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

    public List<BarShopMallCategoryDTO> getCategories() {
        return this.categories;
    }

    public void setCategories(List<BarShopMallCategoryDTO> categories) {
        this.categories = categories;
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
