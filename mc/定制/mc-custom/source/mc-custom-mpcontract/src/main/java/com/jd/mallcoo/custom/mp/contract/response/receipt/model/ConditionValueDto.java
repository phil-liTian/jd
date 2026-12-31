package com.jd.mallcoo.custom.mp.contract.response.receipt.model;


import io.swagger.annotations.ApiModelProperty;

import java.util.List;

public class ConditionValueDto {

    /**
     * 条件code
     *
     * 店铺名： shopname
     * 店铺所在楼层：shopFloorName
     * 商户一级业态：commercialtypename
     * 商户二级业态：subcommercialtypename
     * 消费日期(相对)：consumptionDate
     * 消费日期(固定)：consumptionDateFixed
     */
    @ApiModelProperty(value = "条件code")
    private String code;

    /**
     * 操作符
     *
     * 等于：equals
     * 不等于：notequals
     * 包含：contains
     * 不包含：notcontains
     * 在...之间：in
     * 不在...之间：notin
     * 区间：derange  【消费日期(固定)】
     */
    @ApiModelProperty(value = "操作符")
    private String operator;

    /**
     * 值 数字X (结合relativeState和cycle 表示X天后) 或 今日-today 本周-currentweek 本月-currentmonth 本年-currentyear
     */
    @ApiModelProperty(value = "值 数字X (结合relativeState和cycle 表示X天后) 或 今日-today 本周-currentweek 本月-currentmonth 本年-currentyear")
    private List<String> values;

    /**
     * 周期 天-day 周-week 月-month 年-year （日期条件需要）
     */
    @ApiModelProperty(value = "周期 天-day 周-week 月-month 年-year （日期条件需要）")
    private String cycle;

    /**
     * 时间相对状态 前-before 后-after （日期条件需要）
     */
    @ApiModelProperty(value = "时间相对状态 前-before 后-after （日期条件需要）")
    private String relativeState;

    public String getCode() {
        return code;
    }

    public void setCode(String code) {
        this.code = code;
    }

    public String getOperator() {
        return operator;
    }

    public void setOperator(String operator) {
        this.operator = operator;
    }

    public List<String> getValues() {
        return values;
    }

    public void setValues(List<String> values) {
        this.values = values;
    }

    public String getCycle() {
        return cycle;
    }

    public void setCycle(String cycle) {
        this.cycle = cycle;
    }

    public String getRelativeState() {
        return relativeState;
    }

    public void setRelativeState(String relativeState) {
        this.relativeState = relativeState;
    }
}
