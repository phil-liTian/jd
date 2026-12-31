package com.jd.mallcoo.custom.contract.dto.xgll;

import io.swagger.annotations.ApiModelProperty;

/**
 * @author : penghaiqing3
 * @date : 2023/6/12 17:46
 * @desc : 文件描述
 */
public class ExChangeRuleResponse {
    /**
     * 原始积分
     */
    @ApiModelProperty(value = "原积分")
    private Integer originPoints;

    /**
     * 兑换积分
     */
    @ApiModelProperty(value = "兑换积分")
    private Integer destPoints;

    /**
     * 兑换目标类型
     */
    @ApiModelProperty(value = "兑换名称(slc积分)")
    private String destType;

    /**
     * 最小兑换单位
     */
    @ApiModelProperty(value = "最小兑换单位(该单位的整数倍)")
    private Long  minExUnit;

    /**
     * 单次最多兑换数
     */
    @ApiModelProperty(value = "单次最多兑换积分数")
    private Integer maxPointsPre;

    /**
     * 单次最低兑换数
     */
    @ApiModelProperty(value = "单次最少兑换积分数")
    private Integer minPointsPre;
    /**
     * 兑换规则
     */
    private String exchangeRules;

    public String getExchangeRules() {
        return exchangeRules;
    }

    public void setExchangeRules(String exchangeRules) {
        this.exchangeRules = exchangeRules;
    }

    public Integer getMinPointsPre() {
        return minPointsPre;
    }

    public void setMinPointsPre(Integer minPointsPre) {
        this.minPointsPre = minPointsPre;
    }

    public Integer getOriginPoints() {
        return originPoints;
    }

    public void setOriginPoints(Integer originPoints) {
        this.originPoints = originPoints;
    }

    public Integer getDestPoints() {
        return destPoints;
    }

    public void setDestPoints(Integer destPoints) {
        this.destPoints = destPoints;
    }

    public String getDestType() {
        return destType;
    }

    public void setDestType(String destType) {
        this.destType = destType;
    }

    public Long getMinExUnit() {
        return minExUnit;
    }

    public void setMinExUnit(Long minExUnit) {
        this.minExUnit = minExUnit;
    }

    public Integer getMaxPointsPre() {
        return maxPointsPre;
    }

    public void setMaxPointsPre(Integer maxPointsPre) {
        this.maxPointsPre = maxPointsPre;
    }


}
