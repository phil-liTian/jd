package com.jd.mallcoo.custom.contract.request.user;

import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;

import java.time.LocalDateTime;

/**
 * @author liuxiaoqing45
 * @date 2022-03-10
 */
public class UsableBonusRequest extends BaseMallIDRequest {
    /**ID*/
    private LocalDateTime clearTime;

    public LocalDateTime getClearTime() {
        return clearTime;
    }

    public void setClearTime(LocalDateTime clearTime) {
        this.clearTime = clearTime;
    }
}
