package com.jd.mallcoo.custom.contract.response.henglong;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModelProperty;

/**
 * 恒隆券核销返回，镜像 C# RedeemCoupon 返回结构。
 * C# 返回 PascalCase JSON，Java 侧 Jackson 默认小驼峰且大小写敏感，故需 @JsonProperty 映射。
 *
 * @author liupeng
 */
public class CouponResponse {

    @ApiModelProperty(value = "返回代码，0=成功，否则为错误代码")
    @JsonProperty("ReturnCode")
    private Integer returnCode;

    @ApiModelProperty(value = "返回信息，操作失败时返回错误信息")
    @JsonProperty("ReturnMessage")
    private String returnMessage;

    @ApiModelProperty(value = "返回时间，格式：yyyy-MM-dd HH:mm:ss")
    @JsonProperty("ReturnTime")
    private String returnTime;

    public Integer getReturnCode() {
        return returnCode;
    }

    public void setReturnCode(Integer returnCode) {
        this.returnCode = returnCode;
    }

    public String getReturnMessage() {
        return returnMessage;
    }

    public void setReturnMessage(String returnMessage) {
        this.returnMessage = returnMessage;
    }

    public String getReturnTime() {
        return returnTime;
    }

    public void setReturnTime(String returnTime) {
        this.returnTime = returnTime;
    }
}
