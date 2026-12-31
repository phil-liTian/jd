package com.jd.mallcoo.custom.contract.dto.yidigang;

import com.fasterxml.jackson.annotation.JsonFormat;

import java.time.LocalDateTime;

public class WhiteListResponse {
    /**
     * 手机号
     */
    private String mobile;
    /**
     * 单位
     * 0：天
     * 1：月
     * 2：固定日期
     */
    private Integer unit;
    /**
     * 是否收费
     */
    private Boolean isToll;
    /**
     * 单价
     */
    private Double price;
    /**
     * 数值
     */
    private Integer integerVal;
    /**
     * 生效开始时间
     */
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
    private LocalDateTime begin;
    /**
     * 生效结束时间
     */
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
    private LocalDateTime end;
    /**
     * 状态
     * 0:禁用
     * 1:启用
     */
    private Integer status;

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
        return price>0;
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

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }
}
