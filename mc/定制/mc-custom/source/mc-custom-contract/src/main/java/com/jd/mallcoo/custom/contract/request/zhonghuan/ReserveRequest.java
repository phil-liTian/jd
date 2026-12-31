package com.jd.mallcoo.custom.contract.request.zhonghuan;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;

/**
 * @author liuxiaoqing45
 * @date 2025/11/13
 */
public class ReserveRequest extends BaseMallIDRequest {

    /**
     * 车牌号
     */
    @JsonProperty(value = "PlateNo")
    @ApiModelProperty(value = "车牌号",name = "PlateNo")
    private String  plateNo ;

    /**
     * 入场时间
     */
    @JsonProperty(value = "AppointmentTime")
    @ApiModelProperty(value = "预约时间",name = "AppointmentTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
    private LocalDateTime appointmentTime;
    /**
     * 手机号
     */
    @JsonProperty(value = "Mobile")
    @ApiModelProperty(value = "手机号",name = "Mobile")
    private  String mobile;
    /**
     * Code
     */
    @JsonProperty(value = "Code")
    @ApiModelProperty(value = "验证码",name = "Code")
    private String code;

    public String getPlateNo() {
        return plateNo;
    }

    public void setPlateNo(String plateNo) {
        this.plateNo = plateNo;
    }

    public LocalDateTime getAppointmentTime() {
        return appointmentTime;
    }

    public void setAppointmentTime(LocalDateTime appointmentTime) {
        this.appointmentTime = appointmentTime;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public String getCode() {
        return code;
    }

    public void setCode(String code) {
        this.code = code;
    }
}
