package com.jd.mallcoo.custom.pojo.mongo.custom.yidigang;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDate;
import java.time.LocalDateTime;

@Document(collection = "YDGMCWhiteList")
public class YDGMCWhiteList extends BaseMallIdEntity {
    /**
     * 手机号
     */
    @Field("Mobile")
    private String mobile;
    /**
     * 单位
     * 0：天
     * 1：月
     * 2：固定日期
     */
    @Field("Unit")
    private Integer unit;
    /**
     * 是否收费
     */
    @Field("IsToll")
    private Boolean isToll;
    /**
     * 单价
     */
    @Field("Price")
    private Double price;
    /**
     * 数值
     */
    @Field("IntegerVal")
    private Integer integerVal;
    /**
     * 生效开始时间
     */
    @Field("Begin")
    private LocalDateTime begin;
    /**
     * 生效结束时间
     */
    @Field("End")
    private LocalDateTime end;

    /**
     * 状态
     * 0:禁用
     * 1:启用
     */
    @Field("Status")
    private Integer status;
    @Field("Type")
    private Long type;

    /**
     * 该配置生效时间
     */
    @Field(value = "Effective")
    private LocalDateTime effective;
    /**
     * 该配置失效时间
     */
    @Field(value = "Expiration")
    private LocalDateTime expiration;


    public Boolean validity() {
        if(effective==null||expiration==null){
            return false;
        }
        var now = LocalDateTime.now();
        //            if (unit == 2) {
        //                if(begin==null||end==null){
        //                    return false;
        //                }
        //                return now.isAfter(begin) && now.isBefore(end);
        //            }
        return now.isAfter(effective) && now.isBefore(expiration);
    }

    public LocalDateTime getEffective() {
        return effective;
    }

    public void setEffective(LocalDateTime effective) {
        this.effective = effective;
    }

    public LocalDateTime getExpiration() {
        return expiration;
    }

    public void setExpiration(LocalDateTime expiration) {
        this.expiration = expiration;
    }

    public Long getType() {
        return type;
    }

    public void setType(Long type) {
        this.type = type;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public Integer getUnit() {
        return unit;
    }

    public void setUnit(Integer unit) {
        this.unit = unit;
    }

    public Boolean getToll() {
        return price != null && price > 0;
    }

    public void setToll(Boolean toll) {
        isToll = toll;
    }

    public Double getPrice() {
        return price;
    }

    public void setPrice(Double price) {
        this.price = price;
    }

    public Integer getIntegerVal() {
        return integerVal;
    }

    public void setIntegerVal(Integer integerVal) {
        this.integerVal = integerVal;
    }

    public LocalDateTime getBegin() {
        return begin;
    }

    public void setBegin(LocalDateTime begin) {
        this.begin = begin;
    }

    public LocalDateTime getEnd() {
        return end;
    }

    public void setEnd(LocalDateTime end) {
        this.end = end;
    }
}
