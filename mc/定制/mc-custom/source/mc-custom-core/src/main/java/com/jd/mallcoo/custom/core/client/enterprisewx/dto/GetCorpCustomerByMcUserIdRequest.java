package com.jd.mallcoo.custom.core.client.enterprisewx.dto;

/**
 * @author : penghaiqing3
 * @date : 2024/6/14 11:37
 * @desc : 文件描述
 */
public class GetCorpCustomerByMcUserIdRequest {

    public GetCorpCustomerByMcUserIdRequest(){}
    public GetCorpCustomerByMcUserIdRequest(long mallId,long mcUserId)
    {
        this.mallId = mallId;
        this.mcUserId = mcUserId;
    }


    private Long mallId;
    /**
     * 猫酷用户id
     */
    private Long mcUserId;

    public Long getMallId() {
        return mallId;
    }

    public void setMallId(Long mallId) {
        this.mallId = mallId;
    }

    public Long getMcUserId() {
        return mcUserId;
    }

    public void setMcUserId(Long mcUserId) {
        this.mcUserId = mcUserId;
    }
}
