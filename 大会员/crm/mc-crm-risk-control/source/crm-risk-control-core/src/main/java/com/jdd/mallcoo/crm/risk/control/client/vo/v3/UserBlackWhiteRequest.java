package com.jdd.mallcoo.crm.risk.control.client.vo.v3;

/**
 * @author yuanchengman
 * @date 2020-12-11
 */
public class UserBlackWhiteRequest {
    /**
     * 用户id
     */
    private Long userId;
    /**
     * 标记类型，1：黑名单，2：白名单
     */
    private Integer blackWhite;

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public Integer getBlackWhite() {
        return blackWhite;
    }

    public void setBlackWhite(Integer blackWhite) {
        this.blackWhite = blackWhite;
    }
}
