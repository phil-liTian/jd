package com.jd.mallcoo.service.contract.dto.v1.operatingcoupon.param;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import java.util.List;

/**
 * 操作卡券系统配置
 */
@ApiModel("操作卡券系统配置")
public class OperatingCouponConfigParam {

    @ApiModelProperty(value = "是否需要校验使用者手机", required = true)
    private boolean IsVerifyPhone;

    @ApiModelProperty(value = "是否强制关注微信公众号", required = true)
    private boolean IsWXAPN;

    @ApiModelProperty(value = "是否启用微信券体系", required = true)
    private boolean IsWXCoupon;

    @ApiModelProperty(value = "商场ID", required = true)
    private long MallID;

    @ApiModelProperty(value = "是否允许撤销核销", required = true)
    private boolean IsAllowCancelRecord;

    @ApiModelProperty(value = "券核销之后多少小时之内能撤销核销（默认24小时）", required = true)
    private int AllowRevokeHours;

    @ApiModelProperty(value = "允许撤销核销次数（0代表无上限）", required = true)
    private int AllowRevokeCount;

    @ApiModelProperty(value = "启用的券类型集合", required = true)
    private List<Integer> TypeList;

    public boolean getIsVerifyPhone() {
        return IsVerifyPhone;
    }

    public void setIsVerifyPhone(boolean isVerifyPhone) {
        IsVerifyPhone = isVerifyPhone;
    }

    public boolean getIsWXAPN() {
        return IsWXAPN;
    }

    public void setIsWXAPN(boolean isWXAPN) {
        IsWXAPN = isWXAPN;
    }

    public boolean getIsWXCoupon() {
        return IsWXCoupon;
    }

    public void setIsWXCoupon(boolean isWXCoupon) {
        IsWXCoupon = isWXCoupon;
    }

    public long getMallID() {
        return MallID;
    }

    public void setMallID(long mallID) {
        MallID = mallID;
    }

    public boolean getIsAllowCancelRecord() {
        return IsAllowCancelRecord;
    }

    public void setIsAllowCancelRecord(boolean isAllowCancelRecord) {
        IsAllowCancelRecord = isAllowCancelRecord;
    }

    public int getAllowRevokeHours() {
        return AllowRevokeHours;
    }

    public void setAllowRevokeHours(int allowRevokeHours) {
        AllowRevokeHours = allowRevokeHours;
    }

    public int getAllowRevokeCount() {
        return AllowRevokeCount;
    }

    public void setAllowRevokeCount(int allowRevokeCount) {
        AllowRevokeCount = allowRevokeCount;
    }

    public List<Integer> getTypeList() {
        return TypeList;
    }

    public void setTypeList(List<Integer> typeList) {
        TypeList = typeList;
    }
}
