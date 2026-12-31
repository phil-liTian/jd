package com.jd.mallcoo.custom.mpcore.client.cmx.dto;

/**
 * @author : penghaiqing3
 * @date : 2024/6/14 11:18
 * @desc : 文件描述
 */
public class CustomerDto {
    private Long UserID;
    private String CardNum;
    private String UserMobile;
    private String UserRealName;

    public Long getUserID() {
        return UserID;
    }

    public void setUserID(Long userID) {
        UserID = userID;
    }

    public String getCardNum() {
        return CardNum;
    }

    public void setCardNum(String cardNum) {
        CardNum = cardNum;
    }

    public String getUserMobile() {
        return UserMobile;
    }

    public void setUserMobile(String userMobile) {
        UserMobile = userMobile;
    }

    public String getUserRealName() {
        return UserRealName;
    }

    public void setUserRealName(String userRealName) {
        UserRealName = userRealName;
    }
}
