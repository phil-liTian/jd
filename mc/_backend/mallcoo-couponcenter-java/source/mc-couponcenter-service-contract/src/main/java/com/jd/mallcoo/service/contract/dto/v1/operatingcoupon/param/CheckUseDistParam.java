package com.jd.mallcoo.service.contract.dto.v1.operatingcoupon.param;

import com.jd.mallcoo.service.contract.dto.v1.operatingcoupon.entity.Location;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import java.util.List;

@ApiModel("用户指定券的使用距离校验 接口入参")
public class CheckUseDistParam {

    @ApiModelProperty(value = "商场ID【必填】", required = true)
    private long MallID;

    @ApiModelProperty(value = "用户ID【必填】", required = true)
    private long UserID;

    @ApiModelProperty(value = "券码集合【与CouponIDList二选一】（如果第三方券码且使用第三方设备或平台进行核销，则券码会查不到数据）", required = false)
    private List<String> VCodeList;

    @ApiModelProperty(value = "券ID集合【与VCodeList二选一】", required = false)
    private List<Long> CouponIDList;

    @ApiModelProperty(value = "用户位置", required = false)
    private Location Loc;

    public long getMallID() {
        return MallID;
    }

    public void setMallID(long mallID) {
        MallID = mallID;
    }

    public long getUserID() {
        return UserID;
    }

    public void setUserID(long userID) {
        UserID = userID;
    }

    public List<String> getVCodeList() {
        return VCodeList;
    }

    public void setVCodeList(List<String> VCodeList) {
        this.VCodeList = VCodeList;
    }

    public List<Long> getCouponIDList() {
        return CouponIDList;
    }

    public void setCouponIDList(List<Long> couponIDList) {
        CouponIDList = couponIDList;
    }

    public Location getLoc() {
        return Loc;
    }

    public void setLoc(Location loc) {
        Loc = loc;
    }
}
