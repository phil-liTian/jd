package com.jd.paas.custom.mp.core.client.lite.dto;

import java.util.List;

public class AcquireWxMiniAppListRequest {

    private Long MallID;
    private List<Long> MallIdList;
    private Boolean IsPublish;
    private Integer LiteAppType;

    public List<Long> getMallIdList() {
        return MallIdList;
    }

    public void setMallIdList(List<Long> mallIdList) {
        MallIdList = mallIdList;
    }

    public Long getMallID() {
        return MallID;
    }

    public void setMallID(Long mallID) {
        MallID = mallID;
    }

    public Boolean getIsPublish() {
        return IsPublish;
    }

    public void setIsPublish(Boolean publish) {
        IsPublish = publish;
    }

    public Integer getLiteAppType() {
        return LiteAppType;
    }

    public void setLiteAppType(Integer liteAppType) {
        LiteAppType = liteAppType;
    }
}
