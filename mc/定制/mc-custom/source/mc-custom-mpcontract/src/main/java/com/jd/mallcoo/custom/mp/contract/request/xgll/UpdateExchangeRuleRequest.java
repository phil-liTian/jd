package com.jd.mallcoo.custom.mp.contract.request.xgll;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.IdRequest;

import java.time.LocalDateTime;

/**
 * @author : penghaiqing3
 * @date : 2023/6/12 16:24
 * @desc : 文件描述
 */
public class UpdateExchangeRuleRequest extends IdRequest {

    /**
     * 生效时间
     */
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime effectiveTime;

    /**
     * 原始积分
     */
    private Integer originPoints;

    /**
     * 兑换源类型(默认积分)
     */
    private String originType;

    /**
     * 兑换积分
     */
    private Integer destPoints;

    /**
     * 兑换目标类型
     */
    private String destType;

    /**
     * 最小兑换单位
     */
    private Long  minExUnit;

    /**
     * 兑换限制
     * 0：不限
     * 1：每日
     */
    private Integer limitType;

    /**
     * 兑换限制次数
     */
    private Integer limitNum;

    /**
     * 单次最多兑换数
     */
    private Integer maxPointsPre;

    /**
     * 单次最低兑换数
     */
    private Integer minPointsPre;

    /**
     * 兑换规则
     */
    private String exchangeRules;

    public Integer getMinPointsPre() {
        return minPointsPre;
    }

    public String getExchangeRules() {
        return exchangeRules;
    }

    public void setExchangeRules(String exchangeRules) {
        this.exchangeRules = exchangeRules;
    }

    public void setMinPointsPre(Integer minPointsPre) {
        this.minPointsPre = minPointsPre;
    }

    public LocalDateTime getEffectiveTime() {
        return effectiveTime;
    }

    public void setEffectiveTime(LocalDateTime effectiveTime) {
        this.effectiveTime = effectiveTime;
    }

    public Integer getOriginPoints() {
        return originPoints;
    }

    public void setOriginPoints(Integer originPoints) {
        this.originPoints = originPoints;
    }

    public String getOriginType() {
        return originType;
    }

    public void setOriginType(String originType) {
        this.originType = originType;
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

    public Integer getLimitType() {
        return limitType;
    }

    public void setLimitType(Integer limitType) {
        this.limitType = limitType;
    }

    public Integer getLimitNum() {
        return limitNum;
    }

    public void setLimitNum(Integer limitNum) {
        this.limitNum = limitNum;
    }

    public Integer getMaxPointsPre() {
        return maxPointsPre;
    }

    public void setMaxPointsPre(Integer maxPointsPre) {
        this.maxPointsPre = maxPointsPre;
    }
}
