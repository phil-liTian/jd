package com.jd.mallcoo.mp.user.contract.passport;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

/**
 * @Author: JIANGTAIZHOU
 * @Date: 2020/9/4 15:01
 */
@Data
public class ModifyUserRequest {

    /**
     * realName
     */
    @JsonProperty("realName")
    private String realName;

    /**
     * avatar
     */
    @JsonProperty("avatar")
    private String avatar;
}
