package com.jd.mallcoo.invitelease.mp.contract.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.invitelease.mp.contract.base.BaseDTO;
import io.swagger.v3.oas.annotations.media.Schema;

import java.util.List;

/**
 * 满赠DTO
 * @author mallcoo
 */
@Schema(description = "满赠DTO")
public class ManZengDto extends BaseDTO {

    @Schema(description = "启用时间")
    @JsonProperty("txtEnableTime")
    private String txtEnableTime;

    @Schema(description = "显示时间")
    @JsonProperty("txtShowTime")
    private String txtShowTime;

    @Schema(description = "满赠活动id")
    @JsonProperty("IBRID")
    private Integer ibrId;

    @Schema(description = "奖励数量")
    @JsonProperty("Count")
    private Integer count;

    @Schema(description = "满赠活动名称")
    @JsonProperty("IBRName")
    private String ibrName;

    @Schema(description = "是否支持额外参与机会")
    @JsonProperty("IsExtraChance")
    private String isExtraChance;

    @Schema(description = "计算规则描述")
    @JsonProperty("CalcuRuleDesc")
    private String calcuRuleDesc;

    @Schema(description = "计算方式描述")
    @JsonProperty("CalcuWayDesc")
    private String calcuWayDesc;

    @Schema(description = "启用时间【开始】")
    @JsonProperty("EnableBeginTime")
    private String enableBeginTime;

    @Schema(description = "启用时间【结束】")
    @JsonProperty("EnableEndTime")
    private String enableEndTime;

    @Schema(description = "展示时间【开始】")
    @JsonProperty("ShowBeginTime")
    private String showBeginTime;

    @Schema(description = "展示时间【结束】")
    @JsonProperty("ShowEndTime")
    private String showEndTime;

    @Schema(description = "状态")
    @JsonProperty("State")
    private Integer state;

    @Schema(description = "对应子规则集合")
    @JsonProperty("GetRuleAdvancedList")
    private List<GetRuleAdvancedListItemDto> getRuleAdvancedList;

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

    public List<GetRuleAdvancedListItemDto> getGetRuleAdvancedList() {
        return getRuleAdvancedList;
    }

    public void setGetRuleAdvancedList(List<GetRuleAdvancedListItemDto> getRuleAdvancedList) {
        this.getRuleAdvancedList = getRuleAdvancedList;
    }
}