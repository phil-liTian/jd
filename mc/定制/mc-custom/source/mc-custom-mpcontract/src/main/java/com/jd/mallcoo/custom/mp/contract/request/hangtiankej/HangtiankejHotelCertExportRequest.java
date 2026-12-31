package com.jd.mallcoo.custom.mp.contract.request.hangtiankej;

import java.time.LocalDateTime;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.mp.contract.base.ICustomValidate;

import io.swagger.annotations.ApiModelProperty;

/**
 * 酒店认证审核列表导出请求
 * @author JoyCode
 * @date 2025-03-10
 */
public class HangtiankejHotelCertExportRequest extends BaseMallIDRequest implements ICustomValidate {

    @ApiModelProperty(value = "认证状态：0-待审核，1-已通过，2-已拒绝")
    @JsonProperty("status")
    private Integer status;

    @ApiModelProperty(value = "姓名（模糊查询）")
    @JsonProperty("name")
    private String name;

    @ApiModelProperty(value = "手机号（模糊查询）")
    @JsonProperty("mobile")
    private String mobile;
    
    @ApiModelProperty(value = "用户昵称（模糊查询）")
    @JsonProperty("nickName")
    private String nickName;
    
    @ApiModelProperty(value = "开始时间（格式：yyyy-MM-dd HH:mm:ss）")
    @JsonProperty("startTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime startTime;
    
    @ApiModelProperty(value = "结束时间（格式：yyyy-MM-dd HH:mm:ss）")
    @JsonProperty("endTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime endTime;

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public String getNickName() {
        return nickName;
    }

    public void setNickName(String nickName) {
        this.nickName = nickName;
    }

    public LocalDateTime getStartTime() {
        return startTime;
    }

    public void setStartTime(LocalDateTime startTime) {
        this.startTime = startTime;
    }

    public LocalDateTime getEndTime() {
        return endTime;
    }

    public void setEndTime(LocalDateTime endTime) {
        this.endTime = endTime;
    }

    @Override
    public String validate() {
        return null;
    }
}