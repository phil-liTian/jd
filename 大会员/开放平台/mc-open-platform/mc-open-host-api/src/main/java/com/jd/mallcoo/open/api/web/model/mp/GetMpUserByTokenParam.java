package com.jd.mallcoo.open.api.web.model.mp;

import lombok.AllArgsConstructor;
import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;
import lombok.NoArgsConstructor;

/**
 * 通过Token获取用户信息参数
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class GetMpUserByTokenParam {

    /**
     * 用户Token
     */
    @JsonProperty("UserToken")
    private String userToken;
}
