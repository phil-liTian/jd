package com.jd.mallcoo.custom.pojo.mongo.custom.yubei;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import com.jd.mallcoo.custom.pojo.mongo.base.OperateLog;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2022-06-01
 * @description 渝北吾悦打卡记录
 */
@Document(collection = "YuBeiPunchInRecord")
public class PunchInRecord extends BaseMallIdEntity {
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
    //region  用户信息
    /**
     * 用户ID
     */
    @Field("UserId")
    private long userId;
    /**
     * 会员卡号
     */
    @Field("CardNo")
    private String cardNo;
    /**
     * 手机号
     */
    @Field("Mobile")
    private String mobile;
    /**
     * 用户名
     */
    @Field("UserName")
    private String userName;
    /**
     * 昵称
     */
    @Field("NickName")
    private String nickName;
    /**
     * 用户头像
     */
    @Field("UserAvatar")
    private  String userAvatar;
    //endregion
    //region
    /**
     * 打卡宣言
     */
    @Field("Declaration")
    private String declaration;
    /**
     * 打卡图片
     */
    @Field("Picture")
    private String picture;
    //endregion
    /**
     * 状态
     *-1：审核驳回
     * 0：待审核
     * 1：审核通过
     */
    @Field("Status")
    private int status;
    /**
     * 审核信息
     */
    @Field("AuditInfo")
    private OperateLog auditInfo;
    /**
     * 日志
     */
    @Field(value = "Logs")
    private List<OperateLog> logs;

    /**
     * 发送积分状态
     * null:待处理
     * -1:失败
     * 1:成功
     * 0:没有设置该奖励
     */
    @Field(value = "RewardBonusStatus")
    private Integer rewardBonusStatus;
    /**
     * 发送券状态
     * null:待处理
     * -1:失败
     * 1:成功
     * 0:没有设置该奖励
     */
    @Field(value = "RewardCouponStatus")
    private Integer rewardCouponStatus;
    /**
     * 券
     */
    @Field(value = "Coupons")
    private List<CouponInfo>  coupons;

    public String getUserAvatar() {
        return userAvatar;
    }

    public void setUserAvatar(String userAvatar) {
        this.userAvatar = userAvatar;
    }

    public String getDeclaration() {
        return declaration;
    }

    public void setDeclaration(String declaration) {
        this.declaration = declaration;
    }

    public String getPicture() {
        return picture;
    }

    public void setPicture(String picture) {
        this.picture = picture;
    }

    public static  class  CouponInfo {
        /**
         * 券投放ID
         */
        @Field(value = "putID")
        private long putID;

        /**
         * 券编码
         */
        @Field(value = "ruleID")
        private long ruleID;
        /**
         * 券编码
         */
        @Field(value = "VCode")
        private String vCode;

        public long getPutID() {
            return putID;
        }

        public void setPutID(long putID) {
            this.putID = putID;
        }

        public long getRuleID() {
            return ruleID;
        }

        public void setRuleID(long ruleID) {
            this.ruleID = ruleID;
        }

        public String getvCode() {
            return vCode;
        }

        public void setvCode(String vCode) {
            this.vCode = vCode;
        }
    }

    public List<CouponInfo> getCoupons() {
        return coupons;
    }

    public void setCoupons(List<CouponInfo> coupons) {
        this.coupons = coupons;
    }

    public Integer getRewardBonusStatus() {
        return rewardBonusStatus;
    }

    public void setRewardBonusStatus(Integer rewardBonusStatus) {
        this.rewardBonusStatus = rewardBonusStatus;
    }

    public Integer getRewardCouponStatus() {
        return rewardCouponStatus;
    }

    public void setRewardCouponStatus(Integer rewardCouponStatus) {
        this.rewardCouponStatus = rewardCouponStatus;
    }

    public List<OperateLog> getLogs() {
        return logs;
    }

    public void setLogs(List<OperateLog> logs) {
        this.logs = logs;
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

    public long getUserId() {
        return userId;
    }

    public void setUserId(long userId) {
        this.userId = userId;
    }

    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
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

    public String getNickName() {
        return nickName;
    }

    public void setNickName(String nickName) {
        this.nickName = nickName;
    }

    public int getStatus() {
        return status;
    }

    public void setStatus(int status) {
        this.status = status;
    }

    public OperateLog getAuditInfo() {
        return auditInfo;
    }

    public void setAuditInfo(OperateLog auditInfo) {
        this.auditInfo = auditInfo;
    }
}
