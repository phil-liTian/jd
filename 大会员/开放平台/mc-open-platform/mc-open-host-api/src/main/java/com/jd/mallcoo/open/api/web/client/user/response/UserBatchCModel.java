package com.jd.mallcoo.open.api.web.client.user.response;

import lombok.Data;

@Data
public class UserBatchCModel {
    private Long userID;
    private String cardNo;
    private String mobile;
    private String nickName;

    /**
     * 获取UID (兼容方法)
     */
    public Long getUID() {
        return userID;
    }
}