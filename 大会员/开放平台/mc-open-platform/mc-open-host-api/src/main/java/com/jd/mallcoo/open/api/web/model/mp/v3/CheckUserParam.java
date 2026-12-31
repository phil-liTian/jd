package com.jd.mallcoo.open.api.web.model.mp.v3;

import lombok.AllArgsConstructor;
import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;
import lombok.NoArgsConstructor;

/**
 * 校验用户Token参数
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class CheckUserParam {

    /**
     * 用户Token
     */
    @JsonProperty("UserToken")
    private String userToken;

    /**
     * OpenUserID
     */
    @JsonProperty("OpenUserID")
    private String openUserID;
}
