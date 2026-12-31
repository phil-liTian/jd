package com.jd.mallcoo.pojo.basic;

import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

/**
 * 卡券系统配置
 */
@Document(collection = "CouponConfig")
public class CouponConfig {



    /**
     * 自动增长列
     */
    @Id
    private String id;

    /**
     * 商场ID
     */
    @Field("MallID")
    private long mallID;

    /**
     * 是否启用微信券体系
     */
    @Field("IsWXCoupon")
    private boolean isWxCoupon;

    /**
     * 是否强制关注微信公众号(IsWXAttentionPublicNumber)
     */
    @Field("IsWXAPN")
    private boolean isWxApn;

    /**
     * 是否需要校验使用者手机
     */
    @Field("IsVerifyPhone")
    private boolean isVerifyPhone;

    /**
     * 是否允许撤销核销
     */
    @Field("IsAllowCancelRecord")
    private boolean isAllowCancelRecord;

    /**
     * 券核销之后多少小时之内能撤销核销（默认24小时）
     */
    @Field("AllowRevokeHours")
    private int allowRevokeHours;

    /**
     * 允许撤销核销次数（0代表无上限）
     */
    @Field("AllowRevokeCount")
    private int allowRevokeCount;

    /**
     * 长效二维码
     */
    @Field("LongDayQRCode")
    private int longDayQrCode;

    /**
     * 口令核销开启的券类型集合
     */
    @Field("TypeList")
    private List<Integer> typeList;

    /**
     * 第三方卡券类型 1. 猫酷券系统  2：集团券系统
     */
    @Field("CouponSysType")
    private int couponSysType;

    /**
     * 默认构造函数
     */
    public CouponConfig() {
        this.typeList = new ArrayList<>();
    }

    public CouponConfig(boolean isWxCoupon, boolean isVerifyPhone) {
        this();
        this.isWxCoupon = isWxCoupon;
        this.isVerifyPhone = isVerifyPhone;
    }

    // Getters and Setters

    public String getId() {
        return id;
    }

    public void setId(String id) {
        this.id = id;
    }

    public long getMallID() {
        return this.mallID;
    }

    public void setMallID(long mallID) {
        this.mallID = mallID;
    }

    public boolean getIsWXCoupon() {
        return isWxCoupon;
    }

    public void setIsWXCoupon(boolean isWxCoupon) {
        this.isWxCoupon = isWxCoupon;
    }

    public boolean getIsWXAPN() {
        return isWxApn;
    }

    public void setIsWXAPN(boolean isWxApn) {
        this.isWxApn = isWxApn;
    }

    public boolean getIsVerifyPhone() {
        return isVerifyPhone;
    }

    public void setIsVerifyPhone(boolean isVerifyPhone) {
        this.isVerifyPhone = isVerifyPhone;
    }

    public boolean getIsAllowCancelRecord() {
        return isAllowCancelRecord;
    }

    public void setIsAllowCancelRecord(boolean isAllowCancelRecord) {
        this.isAllowCancelRecord = isAllowCancelRecord;
    }

    public int getAllowRevokeHours() {
        return allowRevokeHours;
    }

    public void setAllowRevokeHours(int allowRevokeHours) {
        this.allowRevokeHours = allowRevokeHours;
    }

    public int getAllowRevokeCount() {
        return allowRevokeCount;
    }

    public void setAllowRevokeCount(int allowRevokeCount) {
        this.allowRevokeCount = allowRevokeCount;
    }

    public int getLongDayQrCode() {
        return longDayQrCode;
    }

    public void setLongDayQrCode(int longDayQrCode) {
        this.longDayQrCode = longDayQrCode;
    }

    public List<Integer> getTypeList() {
        return typeList;
    }

    public void setTypeList(List<Integer> typeList) {
        this.typeList = typeList;
    }

    public int getCouponSysType() {
        return couponSysType;
    }

    public void setCouponSysType(int couponSysType) {
        this.couponSysType = couponSysType;
    }
}
