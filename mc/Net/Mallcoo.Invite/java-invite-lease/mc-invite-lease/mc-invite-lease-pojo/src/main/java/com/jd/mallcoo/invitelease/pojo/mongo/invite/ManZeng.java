package com.jd.mallcoo.invitelease.pojo.mongo.invite;

import org.springframework.data.mongodb.core.mapping.Field;
import java.util.List;

/**
 * 满赠
 * @author mallcoo
 */
public class ManZeng {
    
    /**
     * 启用时间
     */
    @Field("txtEnableTime")
    private String txtEnableTime;
    
    /**
     * 显示时间
     */
    @Field("txtShowTime")
    private String txtShowTime;
    
    /**
     * 满赠活动id
     */
    @Field("IBRID")
    private Integer ibrId;
    
    /**
     * 奖励数量
     */
    @Field("Count")
    private Integer count;
    
    /**
     * 满赠活动名称
     */
    @Field("IBRName")
    private String ibrName;
    
    /**
     * 是否支持额外参与机会
     */
    @Field("IsExtraChance")
    private String isExtraChance;
    
    /**
     * 计算规则描述
     */
    @Field("CalcuRuleDesc")
    private String calcuRuleDesc;
    
    /**
     * 计算方式描述
     */
    @Field("CalcuWayDesc")
    private String calcuWayDesc;
    
    /**
     * 启用时间【开始】
     */
    @Field("EnableBeginTime")
    private String enableBeginTime;
    
    /**
     * 启用时间【结束】
     */
    @Field("EnableEndTime")
    private String enableEndTime;
    
    /**
     * 展示时间【开始】
     */
    @Field("ShowBeginTime")
    private String showBeginTime;
    
    /**
     * 展示时间【结束】
     */
    @Field("ShowEndTime")
    private String showEndTime;
    
    /**
     * 状态
     */
    @Field("State")
    private Integer state;
    
    /**
     * 对应子规则集合
     */
    @Field("GetRuleAdvancedList")
    private List<GetRuleAdvancedListItem> getRuleAdvancedList;

    public String getTxtEnableTime() {
        return txtEnableTime;
    }

    public void setTxtEnableTime(String txtEnableTime) {
        this.txtEnableTime = txtEnableTime;
    }

    public String getTxtShowTime() {
        return txtShowTime;
    }

    public void setTxtShowTime(String txtShowTime) {
        this.txtShowTime = txtShowTime;
    }

    public Integer getIbrId() {
        return ibrId;
    }

    public void setIbrId(Integer ibrId) {
        this.ibrId = ibrId;
    }

    public Integer getCount() {
        return count;
    }

    public void setCount(Integer count) {
        this.count = count;
    }

    public String getIbrName() {
        return ibrName;
    }

    public void setIbrName(String ibrName) {
        this.ibrName = ibrName;
    }

    public String getIsExtraChance() {
        return isExtraChance;
    }

    public void setIsExtraChance(String isExtraChance) {
        this.isExtraChance = isExtraChance;
    }

    public String getCalcuRuleDesc() {
        return calcuRuleDesc;
    }

    public void setCalcuRuleDesc(String calcuRuleDesc) {
        this.calcuRuleDesc = calcuRuleDesc;
    }

    public String getCalcuWayDesc() {
        return calcuWayDesc;
    }

    public void setCalcuWayDesc(String calcuWayDesc) {
        this.calcuWayDesc = calcuWayDesc;
    }

    public String getEnableBeginTime() {
        return enableBeginTime;
    }

    public void setEnableBeginTime(String enableBeginTime) {
        this.enableBeginTime = enableBeginTime;
    }

    public String getEnableEndTime() {
        return enableEndTime;
    }

    public void setEnableEndTime(String enableEndTime) {
        this.enableEndTime = enableEndTime;
    }

    public String getShowBeginTime() {
        return showBeginTime;
    }

    public void setShowBeginTime(String showBeginTime) {
        this.showBeginTime = showBeginTime;
    }

    public String getShowEndTime() {
        return showEndTime;
    }

    public void setShowEndTime(String showEndTime) {
        this.showEndTime = showEndTime;
    }

    public Integer getState() {
        return state;
    }

    public void setState(Integer state) {
        this.state = state;
    }

    public List<GetRuleAdvancedListItem> getGetRuleAdvancedList() {
        return getRuleAdvancedList;
    }

    public void setGetRuleAdvancedList(List<GetRuleAdvancedListItem> getRuleAdvancedList) {
        this.getRuleAdvancedList = getRuleAdvancedList;
    }
}