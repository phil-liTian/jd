package com.jd.mallcoo.custom.mp.contract.request.shangjia;

import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

import java.util.List;

public class UpdatePlateNoConfigReq extends BaseMallIDRequest {

    /*ID*/
    @ApiModelProperty(value = "ID")
    private Long id;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    @ApiModelProperty(value = "限制数量")
    private Integer limitCount;

    public Integer getLimitCount() {
        return limitCount;
    }

    public void setLimitCount(Integer limitCount) {
        this.limitCount = limitCount;
    }

    @ApiModelProperty(value = "每日限制数量")
    private Integer dailyLimitCount;

    public Integer getDailyLimitCount() {
        return dailyLimitCount;
    }

    public void setDailyLimitCount(Integer dailyLimitCount) {
        this.dailyLimitCount = dailyLimitCount;
    }

    @ApiModelProperty(value = "全生命周期用户车牌号数量限制")
    private Integer lifetimeLimitCount;

    @ApiModelProperty(value = "高级条件限制")
    private Boolean advancedCondition;

    @ApiModelProperty(value = "全生命周期用户车牌号数量限制")
    private Integer childLifetimeLimitCount;

    @ApiModelProperty(value = "条件满足方式：1-需下列条件全部满足，2-需满足下列条件之一")
    private Integer conditionType;

    @ApiModelProperty(value = "会员卡等级限制")
    private Boolean memberCardLevel;

    @ApiModelProperty(value = "选择会员卡等级")
    private List<Integer> selectedCardLevels;

    @ApiModelProperty(value = "用户标签条件")
    private Boolean userTagCondition;

    @ApiModelProperty(value = "选择标签")
    private List<String> selectedTagNames;

    @ApiModelProperty(value = "判断逻辑：1-有以上任意标签时，2-需拥有以上全部时，3-需拥有指定数量时")
    private Integer tagLogic;

    @ApiModelProperty(value = "标签数量")
    private Integer tagCount;

    public Integer getLifetimeLimitCount() {
        return lifetimeLimitCount;
    }

    public void setLifetimeLimitCount(Integer lifetimeLimitCount) {
        this.lifetimeLimitCount = lifetimeLimitCount;
    }

    public Boolean getAdvancedCondition() {
        return advancedCondition;
    }

    public void setAdvancedCondition(Boolean advancedCondition) {
        this.advancedCondition = advancedCondition;
    }

    public Integer getConditionType() {
        return conditionType;
    }

    public void setConditionType(Integer conditionType) {
        this.conditionType = conditionType;
    }

    public Boolean getMemberCardLevel() {
        return memberCardLevel;
    }

    public void setMemberCardLevel(Boolean memberCardLevel) {
        this.memberCardLevel = memberCardLevel;
    }

    public List<Integer> getSelectedCardLevels() {
        return selectedCardLevels;
    }

    public void setSelectedCardLevels(List<Integer> selectedCardLevels) {
        this.selectedCardLevels = selectedCardLevels;
    }

    public Boolean getUserTagCondition() {
        return userTagCondition;
    }

    public void setUserTagCondition(Boolean userTagCondition) {
        this.userTagCondition = userTagCondition;
    }

    public List<String> getSelectedTagNames() {
        return selectedTagNames;
    }

    public void setSelectedTagNames(List<String> selectedTagNames) {
        this.selectedTagNames = selectedTagNames;
    }

    public Integer getTagLogic() {
        return tagLogic;
    }

    public void setTagLogic(Integer tagLogic) {
        this.tagLogic = tagLogic;
    }

    public Integer getTagCount() {
        return tagCount;
    }

    public void setTagCount(Integer tagCount) {
        this.tagCount = tagCount;
    }

    public Integer getChildLifetimeLimitCount() {
        return childLifetimeLimitCount;
    }

    public void setChildLifetimeLimitCount(Integer childLifetimeLimitCount) {
        this.childLifetimeLimitCount = childLifetimeLimitCount;
    }

}


