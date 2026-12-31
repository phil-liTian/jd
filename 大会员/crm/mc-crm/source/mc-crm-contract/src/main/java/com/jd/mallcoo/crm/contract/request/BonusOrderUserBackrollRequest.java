package com.jd.mallcoo.crm.contract.request;

import io.swagger.annotations.ApiModelProperty;

import java.util.List;

public class BonusOrderUserBackrollRequest {

    @ApiModelProperty(value = "项目ID")
    private long projectId;

    @ApiModelProperty(value = "手机号码集合")
    private List<String> mobiles;

    public long getProjectId() {
        return projectId;
    }

    public void setProjectId(long projectId) {
        this.projectId = projectId;
    }

    public List<String> getMobiles() {
        return mobiles;
    }

    public void setMobiles(List<String> mobiles) {
        this.mobiles = mobiles;
    }
}
