package com.jd.mallcoo.custom.pojo.mongo.custom.tianhuan.xingdong;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseIDEntity;
import com.jd.mallcoo.custom.pojo.mongo.base.ConciseOperateLog;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.util.List;

/**
 * 型动计划权益兑换记录实体类
 * @author liuxiaoqing45
 * @date 2026-01-07
 */
@Document(collection = "THXingdongExchangeRecord")
public class XingdongExchangeRecord extends BaseIDEntity {
    /**
     * 活动Id
     */
    @Field("RecordNo")
    private  String  recordNo;

    /**
     * 活动ID
     */
    @Field("ActivityId")
    private long activityId;

    /**
     * 活动名称
     */
    @Field("ActivityName")
    private String activityName;

    /**
     * 权益ID
     */
    @Field("RightsId")
    private long rightsId;

    /**
     * 权益名称
     */
    @Field("RightsName")
    private String rightsName;

    /**
     * 权益类型 1:优惠券 2:积分 3:礼品 4:折扣券
     */
    @Field("RightsType")
    private int rightsType;

    /**
     * 用户ID
     */
    @Field("UserId")
    private long userId;

    /**
     * 用户手机号
     */
    @Field("Mobile")
    private String mobile;

    /**
     * 权益分类ID
     */
    @Field("RightsCategoryId")
    private long rightsCategoryId;

    /**
     * 权益分类名称
     */
    @Field("RightsCategoryName")
    private String rightsCategoryName;

    /**
     * 会员卡号
     */
    @Field("CardNo")
    private String cardNo;

    /**
     * 状态
     * 0：未处理
     * 1：失败
     * 2：成功
     */
    @Field("Status")
    private int status;

    /**
     * 发券状态
     */
    @Field("SendCouponStatus")
    private int sendCouponStatus;

    /**
     * 说明
     */
    @Field("Remarks")
    private String remarks;

    /**
     * 日志
     */
    @Field("Logs")
    private List<ConciseOperateLog> logs;

    /**
     * 券码
     */
    @Field("CouponNo")
    private String couponNo;

    /**
     * 全民惠openid
     */
    @Field("OpenId")
    private String openId;

    /**
     * miniOpenId
     */
    @Field("MiniOpenId")
    private String miniOpenId;

    public String getRecordNo() {
        return recordNo;
    }

    public void setRecordNo(String recordNo) {
        this.recordNo = recordNo;
    }

    public String getOpenId() {
        return openId;
    }

    public void setOpenId(String openId) {
        this.openId = openId;
    }

    public String getMiniOpenId() {
        return miniOpenId;
    }

    public void setMiniOpenId(String miniOpenId) {
        this.miniOpenId = miniOpenId;
    }

    public long getActivityId() {
        return activityId;
    }

    public void setActivityId(long activityId) {
        this.activityId = activityId;
    }

    public String getActivityName() {
        return activityName;
    }

    public void setActivityName(String activityName) {
        this.activityName = activityName;
    }

    public long getRightsId() {
        return rightsId;
    }

    public void setRightsId(long rightsId) {
        this.rightsId = rightsId;
    }

    public String getRightsName() {
        return rightsName;
    }

    public void setRightsName(String rightsName) {
        this.rightsName = rightsName;
    }

    public int getRightsType() {
        return rightsType;
    }

    public void setRightsType(int rightsType) {
        this.rightsType = rightsType;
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

    public long getRightsCategoryId() {
        return rightsCategoryId;
    }

    public void setRightsCategoryId(long rightsCategoryId) {
        this.rightsCategoryId = rightsCategoryId;
    }

    public String getRightsCategoryName() {
        return rightsCategoryName;
    }

    public void setRightsCategoryName(String rightsCategoryName) {
        this.rightsCategoryName = rightsCategoryName;
    }

    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
    }

    public int getStatus() {
        return status;
    }

    public void setStatus(int status) {
        this.status = status;
    }

    public int getSendCouponStatus() {
        return sendCouponStatus;
    }

    public void setSendCouponStatus(int sendCouponStatus) {
        this.sendCouponStatus = sendCouponStatus;
    }

    public String getRemarks() {
        return remarks;
    }

    public void setRemarks(String remarks) {
        this.remarks = remarks;
    }

    public List<ConciseOperateLog> getLogs() {
        return logs;
    }

    public void setLogs(List<ConciseOperateLog> logs) {
        this.logs = logs;
    }

    public String getCouponNo() {
        return couponNo;
    }

    public void setCouponNo(String couponNo) {
        this.couponNo = couponNo;
    }
}