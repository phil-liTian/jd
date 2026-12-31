package com.jd.mallcoo.custom.pojo.mongo.custom.shangjia;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 车牌绑定配置
 */
@Document(collection = "ParkPlateNoBindingConfig")
public class PlateNoBindingConfig extends BaseMallIdEntity {

    /**
     * 车牌绑定数;普通会员一个；至尊卡两个；
     */
    @Field(value = "PlateNum")
    private int plateNum;

    /**
     * 用户每月添加车牌次数：
     */
    @Field(value = "LimitCount")
    private int limitCount;

    /**
     * 车牌每日添加次数：
     */
    @Field(value = "DailyLimitCount")
    private int dailyLimitCount;

    /**
     * 全生命周期用户车牌号数量限制：
     */
    @Field(value = "LifetimeLimitCount")
    private int lifetimeLimitCount;

    /**
     * 高级条件限制
     */
    @Field(value = "AdvancedCondition")
    private boolean advancedCondition;

    /**
     * 二级 全生命周期用户车牌号数量限制：
     */
    @Field(value = "ChildLifetimeLimitCount")
    private int childLifetimeLimitCount;


    /**
     * 条件满足方式：1-需下列条件全部满足，2-需满足下列条件之一
     */
    @Field(value = "ConditionType")
    private int conditionType;

    /**
     * 会员卡等级限制
     */
    @Field(value = "MemberCardLevel")
    private boolean memberCardLevel;

    /**
     * 选择会员卡等级
     */
    @Field(value = "SelectedCardLevels")
    private List<Integer> selectedCardLevels;

    /**
     * 用户标签条件
     */
    @Field(value = "UserTagCondition")
    private boolean userTagCondition;

    /**
     * 选择标签
     */
    @Field(value = "SelectedTagNames")
    private List<String> selectedTagNames;

    /**
     * 判断逻辑：1-有以上任意标签时，2-需拥有以上全部时，3-需拥有指定数量时
     */
    @Field(value = "TagLogic")
    private int tagLogic;

    /**
     * 标签数量
     */
    @Field(value = "TagCount")
    private int tagCount;

    // Existing getters and setters


    public int getPlateNum() {
        return plateNum;
    }

    public void setPlateNum(int plateNum) {
        this.plateNum = plateNum;
    }

    public int getLimitCount() {
        return limitCount;
    }

    public void setLimitCount(int limitCount) {
        this.limitCount = limitCount;
    }

    public int getDailyLimitCount() {
        return dailyLimitCount;
    }

    public void setDailyLimitCount(int dailyLimitCount) {
        this.dailyLimitCount = dailyLimitCount;
    }

    public int getLifetimeLimitCount() {
        return lifetimeLimitCount;
    }

    public void setLifetimeLimitCount(int lifetimeLimitCount) {
        this.lifetimeLimitCount = lifetimeLimitCount;
    }

    public int getChildLifetimeLimitCount() {
        return childLifetimeLimitCount;
    }

    public void setChildLifetimeLimitCount(int childLifetimeLimitCount) {
        this.childLifetimeLimitCount = childLifetimeLimitCount;
    }

    public boolean isAdvancedCondition() {
        return advancedCondition;
    }

    public void setAdvancedCondition(boolean advancedCondition) {
        this.advancedCondition = advancedCondition;
    }

    public int getConditionType() {
        return conditionType;
    }

    public void setConditionType(int conditionType) {
        this.conditionType = conditionType;
    }

    public boolean isMemberCardLevel() {
        return memberCardLevel;
    }

    public void setMemberCardLevel(boolean memberCardLevel) {
        this.memberCardLevel = memberCardLevel;
    }

    public List<Integer> getSelectedCardLevels() {
        return selectedCardLevels;
    }

    public void setSelectedCardLevels(List<Integer> selectedCardLevels) {
        this.selectedCardLevels = selectedCardLevels;
    }

    public boolean isUserTagCondition() {
        return userTagCondition;
    }

    public void setUserTagCondition(boolean userTagCondition) {
        this.userTagCondition = userTagCondition;
    }

    public List<String> getSelectedTagNames() {
        return selectedTagNames;
    }

    public void setSelectedTagNames(List<String> selectedTagNames) {
        this.selectedTagNames = selectedTagNames;
    }

    public int getTagLogic() {
        return tagLogic;
    }

    public void setTagLogic(int tagLogic) {
        this.tagLogic = tagLogic;
    }

    public int getTagCount() {
        return tagCount;
    }

    public void setTagCount(int tagCount) {
        this.tagCount = tagCount;
    }

    // Existing getters and setters
}


