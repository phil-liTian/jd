package com.jd.mallcoo.invoicecenter.service.core.client.mall.dto;

/**
 * @author : penghaiqing3
 * @date : 2023/1/10 16:09
 * @desc : 文件描述
 */
public class GetMallInfoListRequest {
    private Long GroupID;
    private String MainID;
    private Long PrivateCRMMallID;

    public Long getGroupID() {
        return GroupID;
    }

    public void setGroupID(Long groupID) {
        GroupID = groupID;
    }

    public String getMainID() {
        return MainID;
    }

    public void setMainID(String mainID) {
        MainID = mainID;
    }

    public Long getPrivateCRMMallID() {
        return PrivateCRMMallID;
    }

    public void setPrivateCRMMallID(Long privateCRMMallID) {
        PrivateCRMMallID = privateCRMMallID;
    }
}
