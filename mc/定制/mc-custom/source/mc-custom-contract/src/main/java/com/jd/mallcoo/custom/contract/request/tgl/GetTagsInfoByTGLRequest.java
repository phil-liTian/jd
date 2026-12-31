package com.jd.mallcoo.custom.contract.request.tgl;

import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;

public class GetTagsInfoByTGLRequest extends BaseMallIDRequest {
    private Integer busiType;
    private Integer sceneID;
    private String businessID;

    public Integer getBusiType() {
        return busiType;
    }

    public void setBusiType(Integer busiType) {
        this.busiType = busiType;
    }

    public Integer getSceneID() {
        return sceneID;
    }

    public void setSceneID(Integer sceneID) {
        this.sceneID = sceneID;
    }

    public String getBusinessID() {
        return businessID;
    }

    public void setBusinessID(String businessID) {
        this.businessID = businessID;
    }
}
