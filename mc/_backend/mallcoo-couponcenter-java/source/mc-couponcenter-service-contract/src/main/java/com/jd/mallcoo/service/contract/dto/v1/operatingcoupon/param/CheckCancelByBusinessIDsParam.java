package com.jd.mallcoo.service.contract.dto.v1.operatingcoupon.param;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import java.util.List;

@ApiModel("券领取撤销检查【多BusinessID】 入参")
public class CheckCancelByBusinessIDsParam {

    @ApiModelProperty(value = "商场ID【必填】", required = true)
    private long MallID;

    @ApiModelProperty(value = "用户ID【选填（填则查询此用户下的，不填则不分用户）】", required = false)
    private long UID;

    @ApiModelProperty(value = "事务ID【必填】", required = true)
    private List<String> BussinessIDs;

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

    public List<String> getBussinessIDs() {
        return BussinessIDs;
    }

    public void setBussinessIDs(List<String> bussinessIDs) {
        BussinessIDs = bussinessIDs;
    }
}
