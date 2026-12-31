package com.jd.mallcoo.open.api.web.model.user.param;

import lombok.Data;
import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * 通过手机号更新会员信息参数
 */
@Data
public class UpdateMemberInfoByMobileParam {
    /**
     * 手机号
     */
    @JsonProperty("Mobile")
    private String mobile;

    /**
     * 会员信息
     */
    @JsonProperty("UserInfo")
    private String userInfo;
}
