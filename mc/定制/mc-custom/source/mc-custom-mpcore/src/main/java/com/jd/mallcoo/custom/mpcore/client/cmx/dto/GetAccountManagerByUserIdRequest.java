package com.jd.mallcoo.custom.mpcore.client.cmx.dto;

/**
 * @author liuxiaoqing45
 * @date 2025-01-17
 */
public class GetAccountManagerByUserIdRequest {
    public GetAccountManagerByUserIdRequest(){}
    public GetAccountManagerByUserIdRequest(long mallId,Long userId){
        this.MallID = mallId;
        this.UserID = userId;
    }
    private Long MallID;

    private Long UserID;

    public Long getMallID() {
        return MallID;
    }

    public void setMallID(Long mallID) {
        MallID = mallID;
    }

    public Long getUserID() {
        return UserID;
    }

    public void setUserID(Long userID) {
        UserID = userID;
    }
}
