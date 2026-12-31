package com.jd.mallcoo.open.api.web.model.user.param;

import lombok.Data;
import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * 通过Token获取会员信息参数
 */
@Data
public class GetMemberByTokenParam {
    /**
     * 用户Token
     */
    @JsonProperty("UserToken")
    private String userToken;
}
