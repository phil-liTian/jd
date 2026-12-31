package com.jd.mallcoo.crm.mp.domain;

/**
 * @author YUANCHENGMAN
 * @date 2020-09-14
 */
public class UserBizStatusHistoryPageQueryParam extends PageParam {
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
