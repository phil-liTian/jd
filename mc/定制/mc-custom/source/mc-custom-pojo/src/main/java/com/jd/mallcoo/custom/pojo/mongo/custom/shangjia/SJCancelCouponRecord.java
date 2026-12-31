package com.jd.mallcoo.custom.pojo.mongo.custom.shangjia;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 尚嘉 券 作废
 */
@Document(collection = "SJCancelCouponRecord")
public class SJCancelCouponRecord extends BaseMallIdEntity {

    /**
     * 记录编号
     */
    @Field(value = "RecordNo")
    private String recordNo;

    /**
     * 用户id
     */
    @Field(value = "UserId")
    private long userId;
    /**
     * 手机号
     */
    @Field(value = "Mobile")
    private String mobile;

    /**
     * 姓名
     */
    @Field(value = "UserName")
    private String userName;

    @Field(value = "NickName")
    private String nickName;


    /**
     * 券码
     */
    @Field(value = "VCode")
    private String VCode;

    /**
     * 券名称
     */
    @Field(value = "CouponName")
    private String couponName;

    @Field(value = "Subtitle")
    private String subtitle;

    /**
     * 作废信息 备注说明
     */
    @Field(value = "Remark")
    private String remark;



    public String getRecordNo() {
        return recordNo;
    }

    public void setRecordNo(String recordNo) {
        this.recordNo = recordNo;
    }

    public long getUserId() {
        return userId;
    }

    public void setUserId(long userId) {
        this.userId = userId;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public String getUserName() {
        return userName;
    }

    public void setUserName(String userName) {
        this.userName = userName;
    }

    public String getVCode() {
        return VCode;
    }

    public void setVCode(String VCode) {
        this.VCode = VCode;
    }

    public String getCouponName() {
        return couponName;
    }

    public void setCouponName(String couponName) {
        this.couponName = couponName;
    }


    public String getNickName() {
        return nickName;
    }

    public void setNickName(String nickName) {
        this.nickName = nickName;
    }

    public String getRemark() {
        return remark;
    }

    public void setRemark(String remark) {
        this.remark = remark;
    }

    public String getSubtitle() {
        return subtitle;
    }

    public void setSubtitle(String subtitle) {
        this.subtitle = subtitle;
    }
}
