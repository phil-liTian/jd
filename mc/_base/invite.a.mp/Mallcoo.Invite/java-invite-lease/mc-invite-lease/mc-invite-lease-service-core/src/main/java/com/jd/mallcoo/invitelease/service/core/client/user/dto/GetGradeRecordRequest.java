package com.jd.mallcoo.invitelease.service.core.client.user.dto;

/**
 * @author liuxiaoqing45
 * @date 2023-03-31
 */
public class GetGradeRecordRequest {
    //
    // 摘要:
    //     商场ID
    public long MallID;

    //
    // 摘要:
    //     用户ID
    public long UserID;

    public GetGradeRecordRequest(long mallId,long userId){
        this.MallID=mallId;
        this.UserID=userId;
    }
    public GetGradeRecordRequest(){

    }
}
