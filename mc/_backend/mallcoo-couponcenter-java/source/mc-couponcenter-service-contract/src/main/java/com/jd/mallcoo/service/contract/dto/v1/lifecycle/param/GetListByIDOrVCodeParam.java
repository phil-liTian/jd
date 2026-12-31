package com.jd.mallcoo.service.contract.dto.v1.lifecycle.param;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * 根据券ID或VCode获取其对应的所有生命周期的列表 入参
 */
@ApiModel("根据券ID或VCode获取其对应的所有生命周期的列表 入参")
public class GetListByIDOrVCodeParam {

    @ApiModelProperty(value = "商场ID【必填】", required = true)
    private long MallID;

    @ApiModelProperty(value = "券ID【与VCode二选一】（建议用此列）", required = false)
    private long CVIID;

    @ApiModelProperty(value = "券VCode【与CVIID二选一】", required = false)
    private String VCode;

    public long getMallID() {
        return MallID;
    }

    public void setMallID(long mallID) {
        MallID = mallID;
    }

    public long getCVIID() {
        return CVIID;
    }

    public void setCVIID(long CVIID) {
        this.CVIID = CVIID;
    }

    public String getVCode() {
        return VCode;
    }

    public void setVCode(String VCode) {
        this.VCode = VCode;
    }
}
