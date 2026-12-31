package com.jd.mallcoo.custom.mpcore.client.user.dto;

/**
 * @author liuxiaoqing45
 * @date 2022-04-23
 */
public class GetMemberTagListRequest {
    public GetMemberTagListRequest(){

    }

    public  GetMemberTagListRequest(long mallID){
        this.mallID=mallID;
    }
    public long mallID ;

    public long getMallID() {
        return mallID;
    }

    public void setMallID(long mallID) {
        this.mallID = mallID;
    }
}
