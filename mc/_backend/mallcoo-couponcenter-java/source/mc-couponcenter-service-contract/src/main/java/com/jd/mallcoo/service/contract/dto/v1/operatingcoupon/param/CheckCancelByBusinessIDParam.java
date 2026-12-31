package com.jd.mallcoo.service.contract.dto.v1.operatingcoupon.param;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

@ApiModel("券领取撤销检查 入参")
public class CheckCancelByBusinessIDParam {

    @ApiModelProperty(value = "商场ID【必填】", required = true)
    private long MallID;

    @ApiModelProperty(value = "用户ID【选填（填则查询此用户下的，不填则不分用户）】", required = false)
    private long UID;

    @ApiModelProperty(value = "事务ID【必填】", required = true)
    private String BussinessID;

    public long getMallID() {
        return MallID;
    }

    public void setMallID(long mallID) {
        MallID = mallID;
    }

    public long getUID() {
        return UID;
    }

    public void setUID(long UID) {
        this.UID = UID;
    }

    public String getBussinessID() {
        return BussinessID;
    }

    public void setBussinessID(String bussinessID) {
        BussinessID = bussinessID;
    }
}
