package com.jd.mallcoo.mp.user.passport.core.domain;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

/**
 * @Author: JIANGTAIZHOU
 * @Date: 2020/9/2 10:36
 */
@Data
public class MpToken {

    @JsonProperty("Token")
    private String token;
}
