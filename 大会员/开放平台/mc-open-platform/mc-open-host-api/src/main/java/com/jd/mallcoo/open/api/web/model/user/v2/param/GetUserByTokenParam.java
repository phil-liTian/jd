package com.jd.mallcoo.open.api.web.model.user.v2.param;

import lombok.Data;
import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * [获取用户信息接口]参数
 *
 * @author converted from C#
 */
@Data
public class GetUserByTokenParam {
    /**
     * 用户Token
     */
    @JsonProperty("UserToken")
    private String userToken;
}
