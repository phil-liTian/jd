package com.jd.mallcoo.service.contract.dto.v1.querycoupon.model;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import java.util.List;

/**
 * CouponConfigModel
 */
@ApiModel("CouponConfigModel")
public class CouponConfigModel {

    @ApiModelProperty(value = "商场ID", required = false)
    private long MallID;

    @ApiModelProperty(value = "是否启用微信券体系", required = false)
    private boolean IsWXCoupon;

    @ApiModelProperty(value = "是否强制关注微信公众号(IsWXAttentionPublicNumber)", required = false)
    private boolean IsWXAPN;

    @ApiModelProperty(value = "是否需要校验使用者手机", required = false)
    private boolean IsVerifyPhone;

    @ApiModelProperty(value = "是否开启口令验证", required = false)
    private boolean IsPwdForVerify;

    @ApiModelProperty(value = "商场核销口令", required = false)
    private String Password;

    @ApiModelProperty(value = "是否允许撤销核销", required = false)
    private boolean IsAllowCancelRecord;

    @ApiModelProperty(value = "券核销之后多少小时之内能撤销核销（默认24小时）", required = false)
    private int AllowRevokeHours;

    @ApiModelProperty(value = "允许撤销核销次数（0代表无上限）", required = false)
    private int AllowRevokeCount;

    @ApiModelProperty(value = "券类型集合", required = false)
    private List<Integer> TypeList;

    @ApiModelProperty(value = "第三方卡券类型 1. 猫酷券系统  2：集团券系统", required = false)
    private int CouponSysType;

    // Default constructor
    public CouponConfigModel() {
        TypeList = new java.util.ArrayList<>();
    }

    // Getters and Setters
    public long getMallID() {
        return MallID;
    }

    public void setMallID(long mallID) {
        MallID = mallID;
    }

    public boolean getIsWXCoupon() {
        return IsWXCoupon;
    }

    public void setIsWXCoupon(boolean WXCoupon) {
        IsWXCoupon = WXCoupon;
    }

    public boolean getIsWXAPN() {
        return IsWXAPN;
    }

    public void setIsWXAPN(boolean WXAPN) {
        IsWXAPN = WXAPN;
    }

    public boolean getIsVerifyPhone() {
        return IsVerifyPhone;
    }

    public void setIsVerifyPhone(boolean verifyPhone) {
        IsVerifyPhone = verifyPhone;
    }

    public boolean getIsPwdForVerify() {
        return IsPwdForVerify;
    }

    public void setIsPwdForVerify(boolean pwdForVerify) {
        IsPwdForVerify = pwdForVerify;
    }

    public String getPassword() {
        return Password;
    }

    public void setPassword(String password) {
        Password = password;
    }

    public boolean getIsAllowCancelRecord() {
        return IsAllowCancelRecord;
    }

    public void setIsAllowCancelRecord(boolean allowCancelRecord) {
        IsAllowCancelRecord = allowCancelRecord;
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

    public int getCouponSysType() {
        return CouponSysType;
    }

    public void setCouponSysType(int couponSysType) {
        CouponSysType = couponSysType;
    }
}
