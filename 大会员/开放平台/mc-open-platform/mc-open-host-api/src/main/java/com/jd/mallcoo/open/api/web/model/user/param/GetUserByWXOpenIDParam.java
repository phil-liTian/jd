package com.jd.mallcoo.open.api.web.model.user.param;

import lombok.Data;
import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * [通过微信OpenID获取用户信息接口]参数
 *
 * @author converted from C#
 */
@Data
public class GetUserByWXOpenIDParam {
    /**
     * 用户在商场服务号下的微信openid
     */
    @JsonProperty("WXOpenID")
    private String WXOpenID;
}
