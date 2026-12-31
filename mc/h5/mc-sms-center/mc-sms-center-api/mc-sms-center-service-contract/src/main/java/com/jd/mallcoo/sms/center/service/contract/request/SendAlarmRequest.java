package com.jd.mallcoo.sms.center.service.contract.request;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModelProperty;

/**
 * @author liuxiaoqing45
 * @date 2025-07-03
 */
public class SendAlarmRequest {
    /**
     * 商场ID
     */
    @JsonProperty("MallID")
    @ApiModelProperty(value = "商场ID",name = "MallID")
    private long mallId;

    /**
     * 商场名称
     */
    @JsonProperty("MallName")
    @ApiModelProperty(value = "商场名称",name = "MallName")
    private String mallName;
    /**
     * 发送商场的mallId
     */
    @JsonProperty("SendMallId")
    @ApiModelProperty(value = "发送商场的mallId",name = "SendMallId")
    private Long sendMallId;
    /**
     * 警报类型
     * 0:会员
     * 1：车场
     * 2：其他
     */
    @JsonProperty("AlarmType")
    @ApiModelProperty(value = "警报类型",name = "AlarmType")
    private  int alarmType;
    /**
     * 手机号
     */
    @JsonProperty("Mobile")
    @ApiModelProperty(value = "手机号",name = "Mobile")
    private String mobile;

    /**
     * 接口名称
     */
    @JsonProperty("MethodName")
    @ApiModelProperty(value = "接口名称",name = "MethodName")
    private String methodName;

    public long getMallId() {
        return mallId;
    }

    public void setMallId(long mallId) {
        this.mallId = mallId;
    }

    public String getMallName() {
        return mallName;
    }

    public void setMallName(String mallName) {
        this.mallName = mallName;
    }

    public Long getSendMallId() {
        if(this.sendMallId==null)
            return 10000l;
        return sendMallId;
    }

    public void setSendMallId(Long sendMallId) {
        this.sendMallId = sendMallId;
    }

    public int getAlarmType() {
        return alarmType;
    }

    public void setAlarmType(int alarmType) {
        this.alarmType = alarmType;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public String getMethodName() {
        return methodName;
    }

    public void setMethodName(String methodName) {
        this.methodName = methodName;
    }
}
