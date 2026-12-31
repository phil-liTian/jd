package com.jd.mallcoo.custom.mp.contract.dto.yubei;

import com.jd.mallcoo.custom.mp.contract.base.BaseDto;
import com.jd.mallcoo.custom.mp.contract.base.OperateLogDto;
import io.swagger.annotations.ApiModelProperty;

/**
 * @author liuxiaoqing45
 * @date 2022-06-08
 */
public class PunchInRecordDto extends BaseDto {
    /**
     * 活动ID
     */
    @ApiModelProperty("ActivityId")
    private long activityId;
    /**
     * 活动名称
     */
    @ApiModelProperty("ActivityName")
    private String activityName;
    //region  用户信息
    /**
     * 用户ID
     */
    @ApiModelProperty("UserId")
    private long userId;
    /**
     * 会员卡号
     */
    @ApiModelProperty("CardNo")
    private String cardNo;
    /**
     * 手机号
     */
    @ApiModelProperty("Mobile")
    private String mobile;
    /**
     * 用户名
     */
    @ApiModelProperty("UserName")
    private String userName;
    /**
     * 昵称
     */
    @ApiModelProperty("NickName")
    private String nickName;
    //endregion
    /**
     * 状态
     *-1：审核驳回
     * 0：待审核
     * 1：审核通过
     */
    @ApiModelProperty("Status")
    private int status;
    /**
     * 审核信息
     */
    @ApiModelProperty("AuditInfo")
    private OperateLogDto auditInfo;

    /**
     * 打卡宣言
     */
    @ApiModelProperty("Declaration")
    private String declaration;
    /**
     * 打卡图片
     */
    @ApiModelProperty("Picture")
    private String picture;
    /**
     * 发送积分状态
     * null:待处理
     * -1:失败
     * 1:成功
     * 0:没有设置该奖励
     */
    @ApiModelProperty(value = "RewardBonusStatus")
    private Integer rewardBonusStatus;
    /**
     * 发送券状态
     * null:待处理
     * -1:失败
     * 1:成功
     * 0:没有设置该奖励
     */
    @ApiModelProperty(value = "RewardCouponStatus")
    private Integer rewardCouponStatus;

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

    public OperateLogDto getAuditInfo() {
        return auditInfo;
    }

    public void setAuditInfo(OperateLogDto auditInfo) {
        this.auditInfo = auditInfo;
    }
}