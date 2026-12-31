package com.jd.mallcoo.custom.mpcore.client.enterprisewx.dto;

import com.jd.mallcoo.custom.mpcore.client.cmx.dto.GetAccountManagerRequest;

/**
 * @author : penghaiqing3
 * @date : 2024/6/14 11:33
 * @desc : 文件描述
 */
public class GetCorpUserListRequest {
    public GetCorpUserListRequest(){}
    public GetCorpUserListRequest(long mallID){
        this.mallId = mallID;
    }

    private Long mallId;

    public Long getMallId() {
        return mallId;
    }

    public void setMallId(Long mallId) {
        this.mallId = mallId;
    }
}
