package com.jd.mallcoo.open.api.web.model.user.param;

import lombok.Data;
import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * 根据微信OpenID获取会员接口参数
 */
@Data
public class GetMemberByWXOpenIDParam {
    /**
     * 用户在商场服务号下的微信openid
     */
    @JsonProperty("WXOpenID")
    private String WXOpenID;
}
