package com.jd.mallcoo.invoicecenter.api.core.client.user.dto;

public class BonusGetRequest {
    public BonusGetRequest(long mallID, long userID) {
        MallID = mallID;
        UserID = userID;
    }

    /**
     * 商场ID
     */
    public long MallID;


    /**
     * 用户ID
     */
    public long UserID;

}
