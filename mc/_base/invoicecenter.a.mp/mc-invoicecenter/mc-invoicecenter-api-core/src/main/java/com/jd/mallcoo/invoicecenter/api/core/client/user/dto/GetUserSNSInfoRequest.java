package com.jd.mallcoo.invoicecenter.api.core.client.user.dto;

/**
 * @author : penghaiqing3
 * @date : 2023/5/30 19:05
 * @desc : 文件描述
 */
public class GetUserSNSInfoRequest{

    public GetUserSNSInfoRequest(long mallID,  long uID,int snsType) {
        this.MallID = mallID;
        this.UserID = uID;
        this.SNSType=snsType;
    }

    /**
     * 项目ID
     */
    public long MallID;

    /**
     * 用户ID
     */
    public long UserID;

    /**
     * 3:小程序
     */
    public int SNSType;
}
