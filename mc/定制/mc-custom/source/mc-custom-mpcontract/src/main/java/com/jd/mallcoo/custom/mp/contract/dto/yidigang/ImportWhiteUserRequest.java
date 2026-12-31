package com.jd.mallcoo.custom.mp.contract.dto.yidigang;

import cn.hutool.core.util.StrUtil;
import com.alibaba.excel.annotation.ExcelProperty;
import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.mallcoo.custom.common.annotations.ExcelAttribute;
import com.jd.mallcoo.custom.mp.contract.base.UploadDataBase;

import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;

public class ImportWhiteUserRequest extends UploadDataBase {
    /**
     * 手机号
     */
    @ExcelProperty(index = 0)
    private String mobile;
    /**
     * 单位
     * 0：天
     * 1：月
     * 2：固定日期
     * 3:包干价
     */
    private Integer unit;
//    @ExcelProperty(index = 2)
    private String txtunit;

    public void setTxtunit(String txtunit) {
        this.txtunit = txtunit;
        switch (txtunit) {
            case "天":
                unit = 0;
                break;
            case "月":
                unit = 1;
                break;
            case "固定日期":
                unit = 2;
        }
    }

    /**
     * 是否收费
     */
    private Boolean IsToll;
    //    @ExcelProperty(index = 3)
    private String txtIsToll;

    public void setTxtIsToll(String txtIsToll) {
        this.txtIsToll = txtIsToll;
        switch (txtIsToll) {
            case "是":
                IsToll = true;
                break;
            case "否":
                IsToll = false;
                break;
            default:
                IsToll = false;
                break;
        }
    }

    /**
     * 单价
     */
    @ExcelProperty(index = 1)
    private Double price;
    /**
     * 数值
     */
    private Integer integerVal;
    @ExcelProperty(index = 2)
    private String txtval;

    public void setTxtval(String txtval) {
        this.txtval = txtval;
        if (!StrUtil.isEmpty(txtval)) {
            integerVal = Integer.parseInt(txtval);
        }
    }

    /**
     * 生效开始时间
     */
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
    private LocalDateTime begin;
    @ExcelProperty(index = 3)
    private String txtbeginend;

    public void setTxtbeginend(String txtbeginend) {
        DateTimeFormatter inFormat = DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss");
        var arryDate = txtbeginend.split("~");
        if (arryDate.length == 2) {
            begin = LocalDateTime.parse(arryDate[0], inFormat);
            end = LocalDateTime.parse(arryDate[1], inFormat);
        }
        this.txtbeginend = txtbeginend;
    }

    /**
     * 生效结束时间
     */
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
    private LocalDateTime end;

    private Integer status;
    @ExcelProperty(index = 4)
    private String txtStatus;

    @ExcelProperty(index =5)
    private Long type;

    @ExcelProperty(index = 6)
    private String txteffectiveexpiration;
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

    public void setTxteffectiveexpiration(String txtbeginend) {
        DateTimeFormatter inFormat = DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss");
        var arryDate = txtbeginend.split("~");
        if (arryDate.length == 2) {
            effective = LocalDateTime.parse(arryDate[0], inFormat);
            expiration = LocalDateTime.parse(arryDate[1], inFormat);
        }
        this.txtbeginend = txtbeginend;
    }

    public void setTxtStatus(String txtStatus) {
        switch (txtStatus) {
            case "禁用":
                status = 0;
                break;
            case "启用":
            default:
                status = 1;
                break;
        }
        this.txtStatus = txtStatus;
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

    public String getTxtunit() {
        return txtunit;
    }

    public Boolean getToll() {
        return IsToll;
    }

    public void setToll(Boolean toll) {
        IsToll = toll;
    }

    public String getTxtIsToll() {
        return txtIsToll;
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

    public String getTxtval() {
        return txtval;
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

    public Long getType() {
        return type;
    }

    public void setType(Long type) {
        this.type = type;
    }

    @Override
    public String validate() {
        String msg = "";
        if (StrUtil.isEmpty(mobile)) {
            msg += "手机号为空";
        }
//        if (unit == null) {
//            msg += ",价格单位为空";
//        }
//        if (IsToll == null) {
//            msg += ",是否收费为空";
//        }
//        if (Boolean.TRUE.equals(IsToll)) {
//            if (price == null || price <= 0) {
//                msg += ",单价必须大于0";
//            }
//        }
//        if (unit != null && unit <= 1) {
//            if (integerVal == null) {
//                msg += ",单次最大办理时长为空";
//            }
//        }
//        if (begin == null || end == null) {
//            msg += ",生效时间段错误";
//        }
        if (status == null) {
            msg += ",用户状态为空";
        }
        if (type == null || type <= 0) {
            msg += ",月租类型错误";
        }
        return msg;
    }

    public Boolean loadType() {
        return unit == null || price == null || ((unit <= 1 || unit == 3) && integerVal == null) || (unit == 2 && (begin == null || end == null));
    }
}
