package com.jdd.mallcoo.crm.risk.control.mp.client.vo.v3;

import io.swagger.annotations.ApiModelProperty;

/**
 * @author yuanchengman
 * @date 2020-12-17
 */
public class UserBlackWhiteRequest {
    /**
     * 用户id
     */
    private Long userId;
    /**
     * 标记类型，0：正常用户，1：黑名单，2：白名单
     */
    private Integer blackWhite;

    /**
     * 手机号码
     */
    private String mobile;

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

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
