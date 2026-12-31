package com.jd.mallcoo.custom.contract.request.hjEnergy;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

/**
 * 对外第三方查询用户实时待清零绿能值请求
 * mobile 与 userId 至少提供一个
 */
public class GetPreClearEnergyRequest extends BaseMallIDRequest {

    @ApiModelProperty("用户手机号（与userId二选一）")
    @JsonProperty("Mobile")
    private String mobile;

    @ApiModelProperty("用户ID（与mobile二选一）")
    @JsonProperty("UserId")
    private Long userId;

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }
}
