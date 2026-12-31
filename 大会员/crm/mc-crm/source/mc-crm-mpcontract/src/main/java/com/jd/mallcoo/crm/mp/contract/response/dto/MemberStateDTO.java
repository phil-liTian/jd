package com.jd.mallcoo.crm.mp.contract.response.dto;

import io.swagger.annotations.ApiModelProperty;

/**
 * @author YUANCHENGMAN
 * @date 2020-10-21
 */
public class MemberStateDTO {
    /**
     * 状态，1：不存在，2：在本项目中已激活，3：在本项目中未激活
     */
    @ApiModelProperty("状态，1：不存在，2：在本项目中已激活，3：在本项目中未激活")
    private int state;
    /**
     * 用户id
     */
    @ApiModelProperty("用户id")
    private Long userId;

    public int getState() {
        return state;
    }

    public void setState(int state) {
        this.state = state;
    }

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }
}
