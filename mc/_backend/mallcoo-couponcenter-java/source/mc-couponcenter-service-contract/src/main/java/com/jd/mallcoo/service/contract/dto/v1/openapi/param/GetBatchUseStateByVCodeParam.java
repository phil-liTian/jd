package com.jd.mallcoo.service.contract.dto.v1.openapi.param;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import java.util.List;

/**
 * 批量查询券状态【第三方平台专用】 入参
 */
@ApiModel("批量查询券状态【第三方平台专用】 入参")
public class GetBatchUseStateByVCodeParam {

    /**
     * 商场ID
     */
    @ApiModelProperty(value = "商场ID", required = true)
    private long MallID;

    /**
     * 券码集合
     */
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
