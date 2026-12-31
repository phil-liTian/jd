package com.jd.mallcoo.service.contract.dto.v1.querycoupon.param;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import java.util.List;

/**
 * 获取可以显示在前台的卡券模板集合【C端接口】 入参
 */
@ApiModel("获取可以显示在前台的卡券模板集合【C端接口】 入参")
public class GetCouponRuleList_LappParam {
    @ApiModelProperty(value = "商场ID【必填】", required = true)
    private long MallID;

    @ApiModelProperty(value = "用户ID【选填】", required = false)
    private long UserID;

    @ApiModelProperty(value = "券投放ID集合【必填】", required = true)
    private List<Long> PICMIDList;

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

    public List<Long> getPICMIDList() {
        return PICMIDList;
    }

    public void setPICMIDList(List<Long> PICMIDList) {
        this.PICMIDList = PICMIDList;
    }
}
