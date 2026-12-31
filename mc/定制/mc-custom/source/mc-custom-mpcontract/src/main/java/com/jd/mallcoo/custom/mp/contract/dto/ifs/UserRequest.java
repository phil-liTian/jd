package com.jd.mallcoo.custom.mp.contract.dto.ifs;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;

/**
 * @author liuxiaoqing45
 * @date 2025-01-14
 */
public class UserRequest extends BaseMallIDRequest {

    /**
     * 用户信息
     */
    @JsonProperty("UserId")
    private  long userId;

    public long getUserId() {
        return userId;
    }

    public void setUserId(long userId) {
        this.userId = userId;
    }
}
