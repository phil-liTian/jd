package com.jd.mallcoo.custom.contract.request;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.Min;

/**
 * @author liuxiaoqing45
 * @date 2023-06-07
 */
public class LoginOffRequest{
    @Min(0)
    @ApiModelProperty(value = "商场ID")
    @JsonProperty("MallID")
    private long mallId ;
    /**
     * 大会员用户唯一id
     */
    @JsonProperty("CardNo")
    private  String cardNo;
    /**
     * 手机号
     */
    @JsonProperty("Mobile")
    private String mobile;

    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public long getMallId() {
        return mallId;
    }

    public void setMallId(long mallId) {
        this.mallId = mallId;
    }
}
