package com.jd.mallcoo.custom.core.client.cmx.dto;

/**
 * @author : penghaiqing3
 * @date : 2024/6/14 15:48
 * @desc : 文件描述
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
