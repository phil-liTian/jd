package com.jd.mallcoo.service.contract.dto.v1.querycoupon.param;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import java.util.List;

/**
 * 根据事务ID集合获取对应的卡券集合 入参
 */
@ApiModel("根据事务ID集合获取对应的卡券集合 入参")
public class GetCouponListByBusinessIDsParam {
    @ApiModelProperty(value = "商场ID【必填】", required = true)
    private long MallID;

    @ApiModelProperty(value = "用户ID【有则必填（填则查询此用户下的，不填则不分用户）】", required = false)
    private long UID;

    @ApiModelProperty(value = "需要查询的事务ID集合【必填】", required = true)
    private List<String> BusinessIDList;

    public long getMallID() {
        return MallID;
    }

    public void setMallID(long MallID) {
        this.MallID = MallID;
    }

    public long getUID() {
        return UID;
    }

    public void setUID(long UID) {
        this.UID = UID;
    }

    public List<String> getBusinessIDList() {
        return BusinessIDList;
    }

    public void setBusinessIDList(List<String> BusinessIDList) {
        this.BusinessIDList = BusinessIDList;
    }
}
