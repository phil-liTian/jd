package com.jd.mallcoo.service.contract.dto.v1.operatingcoupon.param;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import java.util.List;

/**
 * 根据券码领取指定券
 */
@ApiModel("根据券码领取指定券")
public class ReceiveByVCodeParam {

    @ApiModelProperty(value = "商场ID", required = true)
    private long MallID;

    @ApiModelProperty(value = "券码集合", required = true)
    private List<String> VCodeList;

    public long getMallID() {
        return MallID;
    }

    public void setMallID(long mallID) {
        MallID = mallID;
    }

    public List<String> getVCodeList() {
        return VCodeList;
    }

    public void setVCodeList(List<String> vCodeList) {
        VCodeList = vCodeList;
    }
}
