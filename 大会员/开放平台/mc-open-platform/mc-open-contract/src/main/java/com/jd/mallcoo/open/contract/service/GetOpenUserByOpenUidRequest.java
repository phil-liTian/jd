package com.jd.mallcoo.open.contract.service;

import javax.validation.constraints.NotBlank;

/**
 * @author zhangzhiheng19
 */
public class GetOpenUserByOpenUidRequest {

    /**
     * 用户在当前【开发者账号+项目（集团）】下的唯一标识(相当于用户ID)
     */
    @NotBlank
    private String openUserId;

    public String getOpenUserId() {
        return openUserId;
    }

    public void setOpenUserId(String openUserId) {
        this.openUserId = openUserId;
    }
}
