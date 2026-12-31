package com.jd.mallcoo.custom.contract.response.yishidan;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModelProperty;

/**
 * 券核销响应
 */
public class UseCouponResponse {

    @ApiModelProperty(value = "权益ID")
    private Long couponID;

    /**
     * 没有 JsonProperty 注解的情况下实际返回值也是 vcode;
     * getter 方法是 getVCode()
     * 序列化框架会去掉 "get" 前缀，得到 "VCode"
     * 然后按照驼峰命名规则转换为小写，得到 "vcode"
     */
    @ApiModelProperty(value = "券码")
    @JsonProperty("vcode") // 注意这里的注解，确保与JSON字段名匹配 //
    private String vCode;

    @ApiModelProperty(value = "核销时间")
    private String operatorTime;

    @ApiModelProperty(value = "核销结果代码")
    private Long code;

    @ApiModelProperty(value = "核销结果描述")
    private String codeMsg;

    public Long getCouponID() {
        return couponID;
    }

    public void setCouponID(Long couponID) {
        this.couponID = couponID;
    }

    public String getVCode() {
        return vCode;
    }

    public void setVCode(String vCode) {
        this.vCode = vCode;
    }

    public String getOperatorTime() {
        return operatorTime;
    }

    public void setOperatorTime(String operatorTime) {
        this.operatorTime = operatorTime;
    }

    public Long getCode() {
        return code;
    }

    public void setCode(Long code) {
        this.code = code;
    }

    public String getCodeMsg() {
        return codeMsg;
    }

    public void setCodeMsg(String codeMsg) {
        this.codeMsg = codeMsg;
    }
}