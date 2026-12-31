package com.jd.mallcoo.open.api.web.model.user.param;

import lombok.Data;
import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * [通过支付宝ID获取用户信息接口]参数
 *
 * @author converted from C#
 */
@Data
public class GetUserByAliUserIDParam {
    /**
     * 用户在支付宝下的Userid
     */
    @JsonProperty("AliUserID")
    private String aliUserID;
}
