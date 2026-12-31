package com.jd.mallcoo.invitelease.mp.contract.response;

import io.swagger.v3.oas.annotations.media.Schema;

import java.util.List;

/**
 * 子获取规则信息模型
 * 对应 C# SubGetRuleInfoModel
 * @author mallcoo
 */
@Schema(description = "子获取规则信息模型")
public class SubGetRuleInfoModelDto {

    @Schema(description = "满赠基础规则ID")
    private Long IBRID;

    @Schema(description = "满赠基础规则名称")
    private String IBRName;

    @Schema(description = "是否支持额外参与机会（默认false：不支持）")
    private Boolean IsExtraChance;

    @Schema(description = "计算规则描述")
    private String CalcuRuleDesc;

    @Schema(description = "计算方式描述")
    private String CalcuWayDesc;

    @Schema(description = "启用时间【开始】")
    private String EnableBeginTime;

    @Schema(description = "启用时间【结束】")
    private String EnableEndTime;

    @Schema(description = "展示时间【开始】")
    private String ShowBeginTime;

    @Schema(description = "展示时间【结束】")
    private String ShowEndTime;

    @Schema(description = "状态")
    private Integer State;

    @Schema(description = "对应子规则集合")
    private List<GetRuleAdvancedModelDto> GetRuleAdvancedList;

    // 计算属性：启用时间范围
    @Schema(description = "启用时间范围")
    private String txtEnableTime;

    // 计算属性：展示时间范围
    @Schema(description = "展示时间范围")
    private String txtShowTime;

    // Getters and Setters
    public Long getIBRID() {
        return IBRID;
    }

    public void setIBRID(Long IBRID) {
        this.IBRID = IBRID;
        // 计算时间范围
        if (EnableBeginTime != null && EnableEndTime != null) {
            this.txtEnableTime = EnableBeginTime + "~" + EnableEndTime;
        }
    }

    public String getIBRName() {
        return IBRName;
    }

    public void setIBRName(String IBRName) {
        this.IBRName = IBRName;
    }

    public Boolean getIsExtraChance() {
        return IsExtraChance;
    }

    public void setIsExtraChance(Boolean IsExtraChance) {
        this.IsExtraChance = IsExtraChance;
    }

    public String getCalcuRuleDesc() {
        return CalcuRuleDesc;
    }

    public void setCalcuRuleDesc(String CalcuRuleDesc) {
        this.CalcuRuleDesc = CalcuRuleDesc;
    }

    public String getCalcuWayDesc() {
        return CalcuWayDesc;
    }

    public void setCalcuWayDesc(String CalcuWayDesc) {
        this.CalcuWayDesc = CalcuWayDesc;
    }

    public String getEnableBeginTime() {
        return EnableBeginTime;
    }

    public void setEnableBeginTime(String EnableBeginTime) {
        this.EnableBeginTime = EnableBeginTime;
        updateTxtEnableTime();
    }

    public String getEnableEndTime() {
        return EnableEndTime;
    }

    public void setEnableEndTime(String EnableEndTime) {
        this.EnableEndTime = EnableEndTime;
        updateTxtEnableTime();
    }

    public String getShowBeginTime() {
        return ShowBeginTime;
    }

    public void setShowBeginTime(String ShowBeginTime) {
        this.ShowBeginTime = ShowBeginTime;
        updateTxtShowTime();
    }

    public String getShowEndTime() {
        return ShowEndTime;
    }

    public void setShowEndTime(String ShowEndTime) {
        this.ShowEndTime = ShowEndTime;
        updateTxtShowTime();
    }

    public Integer getState() {
        return State;
    }

    public void setState(Integer state) {
        State = state;
    }

    public List<GetRuleAdvancedModelDto> getGetRuleAdvancedList() {
        return GetRuleAdvancedList;
    }

    public void setGetRuleAdvancedList(List<GetRuleAdvancedModelDto> getRuleAdvancedList) {
        GetRuleAdvancedList = getRuleAdvancedList;
    }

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

    /**
     * 更新启用时间范围
     */
    private void updateTxtEnableTime() {
        if (EnableBeginTime != null && EnableEndTime != null) {
            this.txtEnableTime = EnableBeginTime + "~" + EnableEndTime;
        }
    }

    /**
     * 更新展示时间范围
     */
    private void updateTxtShowTime() {
        if (ShowBeginTime != null && ShowEndTime != null) {
            this.txtShowTime = ShowBeginTime + "~" + ShowEndTime;
        }
    }
}