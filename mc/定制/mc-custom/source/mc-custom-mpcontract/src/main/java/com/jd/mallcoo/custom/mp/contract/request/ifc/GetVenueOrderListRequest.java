package com.jd.mallcoo.custom.mp.contract.request.ifc;

import com.jd.mallcoo.custom.mp.contract.base.BasePageRequest;
import io.swagger.annotations.ApiModelProperty;


public class GetVenueOrderListRequest extends BasePageRequest {

    @ApiModelProperty(value = "场馆编号")
    private String venueNo;

    @ApiModelProperty(value = "用户手机号")
    private String mobile;

    @ApiModelProperty(value = "订单状态：0待审核 1已审核 2已驳回 3已取消")
    private Integer status;

    public String getVenueNo() {
        return venueNo;
    }

    public void setVenueNo(String venueNo) {
        this.venueNo = venueNo;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }
}
