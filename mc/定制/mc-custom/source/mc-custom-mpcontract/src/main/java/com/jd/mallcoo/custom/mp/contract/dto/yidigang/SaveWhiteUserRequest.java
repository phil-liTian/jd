package com.jd.mallcoo.custom.mp.contract.dto.yidigang;

import cn.hutool.core.util.StrUtil;
import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.mallcoo.custom.mp.contract.base.IdRequest;

import java.time.LocalDateTime;

public class SaveWhiteUserRequest extends IdRequest {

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
    private Boolean IsToll;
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
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
    private LocalDateTime begin;
    /**
     * 生效结束时间
     */
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
    private LocalDateTime end;
    private Integer status;
    private Long type;

    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
    private LocalDateTime effective;

    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
    private LocalDateTime expiration;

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
        return IsToll;
    }

    public void setToll(Boolean toll) {
        IsToll = toll;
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

    @Override
    public String validate() {
        if (StrUtil.isEmpty(mobile)) {
            return "用户手机号不能为空";
        }
        if (unit == null) {
            return "价格单位不能为空";
        }
//        if(IsToll==null){
//            return "是否收费不能为空";
//        }
        if (price != null && price <= 0) {
            return "单价必须大于0";
        }
        if (unit != 2 && integerVal == null) {
            return "单次最大办理时长不能为空";
        }
        if(expiration==null||effective==null){
            return "办理日期不能为空";
        }
        if (unit == 2 && (begin == null || end == null)) {
            return "固定不能为空";
        }
        if (type == null) {
            return "请选择月租车类型";
        }
        return super.validate();
    }
}
