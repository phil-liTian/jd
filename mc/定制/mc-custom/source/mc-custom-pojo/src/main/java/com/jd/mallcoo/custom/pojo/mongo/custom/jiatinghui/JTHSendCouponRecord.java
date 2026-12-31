package com.jd.mallcoo.custom.pojo.mongo.custom.jiatinghui;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseIDEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 嘉亭荟 发券记录
 */
@Document(collection = "JTHSendCouponRecord")
public class JTHSendCouponRecord extends BaseIDEntity {
    /**
     * 发券记录编号
     */
    @Field(value = "RecordNo")
    private String recordNo;

    /**
     * UserID
     */
    @Field(value = "UserID")
    private long userID;

    /**
     * 会员手机号
     */
    @Field(value = "Mobile")
    private String mobile;

    /**
     * 猫酷券ID
     */
    @Field(value = "RuleID")
    private long ruleID;

    /**
     * 猫酷券规则编码
     */
    @Field(value = "RuleNo")
    private String ruleNo;

    /**
     * 猫酷券名称
     */
    @Field(value = "Name")
    private String name;

    /**
     * 券码
     */
    @Field("VCode")
    private String vCode;

    /**
     * 核销时间
     */
    @Field("UseTime")
    private LocalDateTime useTime;

    /**
     * 畅泊券 ID
     */
    @Field(value = "RefRuleID")
    private String refRuleID;

    /**
     * 畅泊券 名称
     */
    @Field(value = "RefName")
    private String refName;

    /**
     * 畅泊券 券码
     */
    @Field("RefVCode")
    private String refVCode;

    /**
     * 卡券有效期类型 0长期 1固定时间 2领用后固定天数
     */
    @Field("CouponTimeType")
    private Integer couponTimeType;

    /**
     * 卡券有效期起始时间 (时间戳)
     */
    @Field("CouponTimeStart")
    private Long couponTimeStart;

    /**
     * 卡券有效期截止时间 (时间戳)
     */
    @Field("CouponTimeEnd")
    private Long couponTimeEnd;

    /**
     * 畅泊券 核销时间
     */
    @Field("RefUseTime")
    private String refUseTime;

    /**
     * 畅泊券 核销车牌
     */
    @Field("PlateNo")
    private String plateNo;

    /**
     * 状态
     * 0：猫酷券发放成功，畅泊券待发放
     * 1：畅泊券发放中
     * 2: 畅泊券已发放
     * 3：畅泊券已核销，猫酷券待核销
     * 4：猫酷券核销中
     * 5：核销完成
     * 6: 核销失败
     */
    @Field(value = "Status")
    private int status;

    public String getRecordNo() {
        return recordNo;
    }

    public void setRecordNo(String recordNo) {
        this.recordNo = recordNo;
    }

    public long getUserID() {
        return userID;
    }

    public void setUserID(long userID) {
        this.userID = userID;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public long getRuleID() {
        return ruleID;
    }

    public void setRuleID(long ruleID) {
        this.ruleID = ruleID;
    }

    public String getRuleNo() {
        return ruleNo;
    }

    public void setRuleNo(String ruleNo) {
        this.ruleNo = ruleNo;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getvCode() {
        return vCode;
    }

    public void setvCode(String vCode) {
        this.vCode = vCode;
    }

    public LocalDateTime getUseTime() {
        return useTime;
    }

    public void setUseTime(LocalDateTime useTime) {
        this.useTime = useTime;
    }

    public String getRefRuleID() {
        return refRuleID;
    }

    public void setRefRuleID(String refRuleID) {
        this.refRuleID = refRuleID;
    }

    public String getRefName() {
        return refName;
    }

    public void setRefName(String refName) {
        this.refName = refName;
    }

    public String getRefVCode() {
        return refVCode;
    }

    public void setRefVCode(String refVCode) {
        this.refVCode = refVCode;
    }

    public Integer getCouponTimeType() {
        return couponTimeType;
    }

    public void setCouponTimeType(Integer couponTimeType) {
        this.couponTimeType = couponTimeType;
    }

    public Long getCouponTimeStart() {
        return couponTimeStart;
    }

    public void setCouponTimeStart(Long couponTimeStart) {
        this.couponTimeStart = couponTimeStart;
    }

    public Long getCouponTimeEnd() {
        return couponTimeEnd;
    }

    public void setCouponTimeEnd(Long couponTimeEnd) {
        this.couponTimeEnd = couponTimeEnd;
    }

    public String getRefUseTime() {
        return refUseTime;
    }

    public void setRefUseTime(String refUseTime) {
        this.refUseTime = refUseTime;
    }

    public int getStatus() {
        return status;
    }

    public void setStatus(int status) {
        this.status = status;
    }

    public String getPlateNo() {
        return plateNo;
    }

    public void setPlateNo(String plateNo) {
        this.plateNo = plateNo;
    }
}
