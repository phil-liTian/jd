package com.jd.mallcoo.service.contract.dto.v1.openapi.param;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * 发券参数
 * @author gelian
 * @date 2025/2/11
 */
@ApiModel("发券参数")
public class SendCouponUserParam {

    /**
     * 用户名称
     */
    @ApiModelProperty(value = "用户名称", required = true)
    private long UserID;

    /**
     * Tracing
     */
    @ApiModelProperty(value = "Tracing", required = true)
    private String TracID;

    /**
     * 手机号
     */
    @ApiModelProperty(value = "手机号", required = true)
    private String Mobile;

    public long getUserID() {
        return UserID;
    }

    public void setUserID(long userID) {
        UserID = userID;
    }

    public String getTracID() {
        return TracID;
    }

    public void setTracID(String tracID) {
        TracID = tracID;
    }

    public String getMobile() {
        return Mobile;
    }

    public void setMobile(String mobile) {
        Mobile = mobile;
    }
}
