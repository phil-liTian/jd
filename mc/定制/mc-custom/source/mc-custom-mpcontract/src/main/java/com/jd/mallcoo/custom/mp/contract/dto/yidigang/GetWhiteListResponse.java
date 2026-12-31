package com.jd.mallcoo.custom.mp.contract.dto.yidigang;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.mallcoo.custom.common.annotations.ExcelAttribute;
import com.jd.mallcoo.custom.mp.contract.base.BaseDto;

import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;

public class GetWhiteListResponse extends BaseDto {

    /**
     * 手机号
     */
    @ExcelAttribute(order = 1, headerName = "会员手机号")
    private String mobile;
    /**
     * 单位
     * 0：天
     * 1：月
     * 2：固定日期
     */
    private Integer unit;
//    @ExcelAttribute(order = 2, headerName = "价格单位")
    private String txtunit;
    /**
     * 是否收费
     */
    private Boolean IsToll;
    //    @ExcelAttribute(order = 3, headerName = "是否收费")
    private String txtIsToll;
    /**
     * 单价
     */
    @ExcelAttribute(order = 4, headerName = "单价")
    private Double price;
    /**
     * 数值
     */
    private Integer integerVal;

    @ExcelAttribute(order = 5, headerName = "单次最大办理时长")
    private String txtval;
    /**
     * 生效开始时间
     */
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
    private LocalDateTime begin;
    /**
     * 生效结束时间
     */
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
    private LocalDateTime end;
    @ExcelAttribute(order = 6, headerName = "固定日期")
    private String txtbeginend;

    private Integer status;

    @ExcelAttribute(order = 7, headerName = "用户状态")
    private String txtstatus;

    @ExcelAttribute(order = 8, headerName = "月租类型id")
    private Long type;

    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
    private LocalDateTime effective;
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
    private LocalDateTime expiration;
    @ExcelAttribute(order = 9, headerName = "办理日期")
    private String txteffectiveexpiration;

    public LocalDateTime getEffective() {
        return effective;
    }

    public void setEffective(LocalDateTime effective) {
        this.effective = effective;
        if (this.effective != null && this.expiration != null) {
            txteffectiveexpiration = this.effective.format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss")) + "~" + this.expiration.format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss"));
        }
    }

    public LocalDateTime getExpiration() {
        return expiration;
    }

    public void setExpiration(LocalDateTime expiration) {
        this.expiration = expiration;
        if (this.effective != null && this.expiration != null) {
            txteffectiveexpiration = this.effective.format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss")) + "~" + this.expiration.format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss"));
        }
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
        if (status == 1) {
            txtstatus = "启用";
        } else {
            txtstatus = "禁用";
        }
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
        switch (unit) {
            case 0:
                txtunit = "天";
                break;
            case 1:
                txtunit = "月";
                break;
            case 2:
                txtunit = "固定日期";
        }
        if (unit <= 1) {
            txtval = integerVal.toString();
        }
    }

    public Boolean getToll() {
        return IsToll;
    }

    public void setToll(Boolean toll) {
        IsToll = toll;
        if (toll) {
            txtIsToll = "是";
        } else {
            txtIsToll = "否";
        }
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
        if (integerVal!=null) {
            txtval = integerVal.toString();
        }
        this.integerVal = integerVal;
    }


    public LocalDateTime getBegin() {
        return begin;
    }

    public void setBegin(LocalDateTime begin) {
        this.begin = begin;
        if (this.begin != null && this.end != null) {
            txtbeginend = begin.format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss")) + "~" + end.format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss"));
        }
    }

    public LocalDateTime getEnd() {
        return end;
    }

    public void setEnd(LocalDateTime end) {
        this.end = end;
        if (this.begin != null && this.end != null) {
            txtbeginend = begin.format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss")) + "~" + end.format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss"));
        }
    }
}
