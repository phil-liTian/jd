package com.jd.mallcoo.invoicecenter.api.core.client.user.dto;

public class GetUserRequest {

    public GetUserRequest(long mallID, String mobile, long uID) {
        this.mallID = mallID;
        this.mobile = mobile;
        this.uID = uID;
    }

    public GetUserRequest(long mallID,  long uID) {
        this.mallID = mallID;
        this.uID = uID;
    }

    /**
     * 项目ID
     */
    public long mallID;
    /**
     * 手机号(标准版通过手机号方式查询暂不支持)
     */
    public String mobile;

    /**
     * 用户ID
     */
    public long uID;

    public long getMallID() {
        return mallID;
    }

    public void setMallID(long mallID) {
        this.mallID = mallID;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public long getuID() {
        return uID;
    }

    public void setuID(long uID) {
        this.uID = uID;
    }
}
