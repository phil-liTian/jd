package com.jd.mallcoo.service.contract.dto.v1.querycoupon.param;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import java.util.List;

/**
 * 根据第三方券码，批量获取其对应的券ID信息 入参
 */
@ApiModel("根据第三方券码，批量获取其对应的券ID信息 入参")
public class GetTPVCodeInfoListParam {
    @ApiModelProperty(value = "商场ID", required = true)
    private long MallID;

    @ApiModelProperty(value = "第三方券码集合", required = true)
    private List<String> VCodeList;

    public long getMallID() {
        return MallID;
    }

    public void setMallID(long MallID) {
        this.MallID = MallID;
    }

    public List<String> getVCodeList() {
        return VCodeList;
    }

    public void setVCodeList(List<String> VCodeList) {
        this.VCodeList = VCodeList;
    }
}
