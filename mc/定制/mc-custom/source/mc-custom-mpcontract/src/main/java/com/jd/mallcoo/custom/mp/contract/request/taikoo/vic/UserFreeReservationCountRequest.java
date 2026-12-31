package com.jd.mallcoo.custom.mp.contract.request.taikoo.vic;

import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * 查询用户剩余免费预约次数请求
 */
@ApiModel("查询用户剩余免费预约次数请求")
public class UserFreeReservationCountRequest extends BaseMallIDRequest {

    @ApiModelProperty(value = "用户手机号", required = false)
    private String mobile;

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }
}