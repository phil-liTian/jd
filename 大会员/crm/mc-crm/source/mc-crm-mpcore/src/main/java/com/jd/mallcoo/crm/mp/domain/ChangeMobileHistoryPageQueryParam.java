package com.jd.mallcoo.crm.mp.domain;

import javax.validation.constraints.NotNull;

/**
 * @author YUANCHENGMAN
 * @date 2020-09-15
 */
public class ChangeMobileHistoryPageQueryParam extends PageParam {
    /**
     * 用户id
     */
    private Long userId;

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }
}
