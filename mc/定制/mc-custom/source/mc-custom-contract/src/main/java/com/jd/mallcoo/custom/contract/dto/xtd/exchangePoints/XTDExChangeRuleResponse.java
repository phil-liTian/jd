package com.jd.mallcoo.custom.contract.dto.xtd.exchangePoints;

import io.swagger.annotations.ApiModelProperty;

import java.math.BigDecimal;

/**
 * @author : liuxiaoqing45
 * @description 住宅积分转化-积分兑换规则查询
 */
public class XTDExChangeRuleResponse {

    /**
     * 原积分数
     */
    @ApiModelProperty(value = "原积分数")
    private Integer originPoints;

    /**
     * 兑换积分数
     */
    @ApiModelProperty(value = "兑换积分数")
    private Integer destPoints;

    /**
     * 兑换源类型
     */
    @ApiModelProperty(value = "兑换源类型")
    private String originType;

    /**
     * 兑换目标类型
     */
    @ApiModelProperty(value = "兑换目标类型")
    private String destType;

    /**
     * 最小兑换单位
     */
    @ApiModelProperty(value = "最小兑换单位(该单位的整数倍)")
    private Long minExUnit;

    /**
     * 单次最多兑换积分数
     */
    @ApiModelProperty(value = "单次最多兑换积分数")
    private Integer maxPointsPre;

    /**
     * 单次最少兑换积分数
     */
    @ApiModelProperty(value = "单次最少兑换积分数")
    private Integer minPointsPre;

    /**
     * 兑换规则说明
     */
    @ApiModelProperty(value = "兑换规则说明")
    private String exchangeRules;

    /**
     * 剩余积分（瑞安荟住宅积分）
     */
    @ApiModelProperty(value = "剩余积分")
    private BigDecimal remainPoint;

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

    public String getOriginType() {
        return originType;
    }

    public void setOriginType(String originType) {
        this.originType = originType;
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

    public Integer getMinPointsPre() {
        return minPointsPre;
    }

    public void setMinPointsPre(Integer minPointsPre) {
        this.minPointsPre = minPointsPre;
    }

    public String getExchangeRules() {
        return exchangeRules;
    }

    public void setExchangeRules(String exchangeRules) {
        this.exchangeRules = exchangeRules;
    }

    public BigDecimal getRemainPoint() {
        return remainPoint;
    }

    public void setRemainPoint(BigDecimal remainPoint) {
        this.remainPoint = remainPoint;
    }
}