package com.jd.mallcoo.service.contract.dto.v1.operatingcoupon.param;

import com.jd.mallcoo.service.contract.dto.v1.operatingcoupon.entity.GetSendResultDetail;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import java.util.List;

/**
 * 查询异步发券结果接口入参
 */
@ApiModel("查询异步发券结果接口入参")
public class GetSendLineResultParam {

    @ApiModelProperty(value = "商场ID", required = true)
    private long MallID;

    @ApiModelProperty(value = "具体券明细（一条数据是一张券）", required = true)
    private List<GetSendResultDetail> SendDetails;

    public long getMallID() {
        return MallID;
    }

    public void setMallID(long mallID) {
        MallID = mallID;
    }

    public List<GetSendResultDetail> getSendDetails() {
        return SendDetails;
    }

    public void setSendDetails(List<GetSendResultDetail> sendDetails) {
        SendDetails = sendDetails;
    }
}
