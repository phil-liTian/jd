package com.jd.mallcoo.invoicecenter.api.core.client.mall.dto;

import com.fasterxml.jackson.annotation.JsonFormat;

import java.time.LocalDateTime;
import java.util.List;

public class MallInfoSimModel {
    /**
     * 商场ID
     */
    public Long MallID;


    /**
     * 商场名称
     */
    public String MallName;



    /**
     * 集团ID
     */
    public Long GroupID;

    /**
     * 私有CRM MallID
     */
    public Long PrivateCRMMallID;

    public Long getMallID() {
        return MallID;
    }

    public void setMallID(Long mallID) {
        MallID = mallID;
    }

    public String getMallName() {
        return MallName;
    }

    public void setMallName(String mallName) {
        MallName = mallName;
    }

    public Long getGroupID() {
        return GroupID;
    }

    public void setGroupID(Long groupID) {
        GroupID = groupID;
    }

    public Long getPrivateCRMMallID() {
        return PrivateCRMMallID;
    }

    public void setPrivateCRMMallID(Long privateCRMMallID) {
        PrivateCRMMallID = privateCRMMallID;
    }
}
