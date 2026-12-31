package com.jd.mallcoo.custom.mp.contract.request.huiju;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * @author liuxiaoqing45
 * @date 2022-04-20
 */
@ApiModel("验证是否是会员")
public class CheckMemberRequest extends BaseMallIDRequest {
    /**
     * 手机号
     */
    @ApiModelProperty(value = "联系人手机号",name = "Mobile")
    @JsonProperty("Mobile")
    private String mobile;

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }
}
