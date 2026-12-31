package com.jd.mallcoo.custom.core.client.discount.dto;

public class GetTagsInfoByTGLRequest {

    private Long MallID;
    private Integer BusiType;
    private Integer SceneID;
    private String BusinessID;

    public Long getMallID() {
        return MallID;
    }

    public void setMallID(Long mallID) {
        MallID = mallID;
    }

    public Integer getBusiType() {
        return BusiType;
    }

    public void setBusiType(Integer busiType) {
        BusiType = busiType;
    }

    public Integer getSceneID() {
        return SceneID;
    }

    public void setSceneID(Integer sceneID) {
        SceneID = sceneID;
    }

    public String getBusinessID() {
        return BusinessID;
    }

    public void setBusinessID(String businessID) {
        BusinessID = businessID;
    }
}
