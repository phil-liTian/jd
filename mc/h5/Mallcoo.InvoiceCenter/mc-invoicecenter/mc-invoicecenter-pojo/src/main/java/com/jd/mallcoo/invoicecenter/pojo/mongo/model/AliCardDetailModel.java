package com.jd.mallcoo.invoicecenter.pojo.mongo.model;

import org.springframework.data.mongodb.core.mapping.Field;

/**
 * @author : penghaiqing3
 * @date : 2023/7/27 15:57
 * @desc : 文件描述
 */
public class AliCardDetailModel {
    /**
     * 支付宝账户ID
     */
    @Field("UserID")
    private  String UserID;

    public String getUserID() {
        return UserID;
    }

    public void setUserID(String userID) {
        UserID = userID;
    }
}
