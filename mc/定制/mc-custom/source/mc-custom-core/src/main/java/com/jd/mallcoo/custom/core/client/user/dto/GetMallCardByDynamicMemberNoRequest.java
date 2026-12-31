package com.jd.mallcoo.custom.core.client.user.dto;

/**
 * @Author penghaiqing3
 * @Date 2025/10/15 13:44
 * @Desc TODO
 */
public class GetMallCardByDynamicMemberNoRequest {

    public GetMallCardByDynamicMemberNoRequest() {
    }

    public GetMallCardByDynamicMemberNoRequest(long mallID, String dynamicMemberNo) {
        this.mallID = mallID;
        this.dynamicMemberNo = dynamicMemberNo;
    }

    /**
     * 商场ID
     */
    private long mallID;

    /**
     * 动态会员码
     */
    private String dynamicMemberNo ;

    public long getMallID() {
        return mallID;
    }

    public void setMallID(long mallID) {
        this.mallID = mallID;
    }

    public String getDynamicMemberNo() {
        return dynamicMemberNo;
    }

    public void setDynamicMemberNo(String dynamicMemberNo) {
        this.dynamicMemberNo = dynamicMemberNo;
    }
}
