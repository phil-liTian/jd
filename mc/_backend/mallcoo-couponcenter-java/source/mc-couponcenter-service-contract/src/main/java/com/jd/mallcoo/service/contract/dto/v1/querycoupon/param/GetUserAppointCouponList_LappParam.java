package com.jd.mallcoo.service.contract.dto.v1.querycoupon.param;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import java.util.List;

/**
 * 获取某商场下用户指定的券 入参
 */
@ApiModel("获取某商场下用户指定的券 入参")
public class GetUserAppointCouponList_LappParam {
    @ApiModelProperty(value = "商场ID", required = true)
    private long MallID;

    @ApiModelProperty(value = "用户ID", required = true)
    private long UserID;

    @ApiModelProperty(value = "券ID集合", required = true)
    private List<Long> CVIIDList;

    public long getMallID() {
        return MallID;
    }

    public void setMallID(long MallID) {
        this.MallID = MallID;
    }

    public long getUserID() {
        return UserID;
    }

    public void setUserID(long UserID) {
        this.UserID = UserID;
    }

    public List<Long> getCVIIDList() {
        return CVIIDList;
    }

    public void setCVIIDList(List<Long> CVIIDList) {
        this.CVIIDList = CVIIDList;
    }
}
