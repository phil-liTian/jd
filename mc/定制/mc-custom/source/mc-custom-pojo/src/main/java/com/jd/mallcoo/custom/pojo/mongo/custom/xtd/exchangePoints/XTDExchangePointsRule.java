package com.jd.mallcoo.custom.pojo.mongo.custom.xtd.exchangePoints;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 住宅积分转化规则
 */
@Document(collection = "XTDExchangePointsRule")
public class XTDExchangePointsRule extends BaseMallIdEntity {

    /**
     * 生效时间
     */
    @Field(value = "EffectiveTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime effectiveTime;

    /**
     * 原始积分
     */
    @Field(value = "OriginPoints")
    private Integer originPoints;

    /**
     * 兑换源类型(默认积分)
     */
    @Field(value = "OriginType")
    private String originType;

    /**
     * 兑换积分
     */
    @Field(value = "DestPoints")
    private Integer destPoints;

    /**
     * 兑换目标类型
     */
    @Field(value = "DestType")
    private String destType;

    /**
     * 最小兑换单位
     */
    @Field(value = "MinExUnit")
    private Long minExUnit;

    /**
     * 兑换限制
     * 0：不限
     * 1：每日
     */
    @Field(value = "LimitType")
    private Integer limitType;

    /**
     * 兑换限制次数
     */
    @Field(value = "LimitNum")
    private Integer limitNum;

    /**
     * 单次最多兑换数
     */
    @Field(value = "MaxPointsPre")
    private Integer maxPointsPre;

    /**
     * 单次最低兑换数
     */
    @Field(value = "MinPointsPre")
    private Integer minPointsPre;

    /**
     * 兑换规则
     */
    @Field(value = "ExchangeRules")
    private String exchangeRules;

    public String getExchangeRules() {
        return exchangeRules;
    }

    public void setExchangeRules(String exchangeRules) {
        this.exchangeRules = exchangeRules;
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

    public Integer getDestPoints() {
        return destPoints;
    }

    public void setDestPoints(Integer destPoints) {
        this.destPoints = destPoints;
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
}