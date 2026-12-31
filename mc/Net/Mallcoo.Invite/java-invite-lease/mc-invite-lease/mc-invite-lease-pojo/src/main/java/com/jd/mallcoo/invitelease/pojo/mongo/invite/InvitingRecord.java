package com.jd.mallcoo.invitelease.pojo.mongo.invite;

import com.jd.mallcoo.invitelease.pojo.mongo.base.AutoIncId;
import com.jd.mallcoo.invitelease.pojo.mongo.base.BaseEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 邀请记录
 * @author mallcoo
 */
@Document(collection = "InvitingRecord")
public class InvitingRecord extends BaseEntity {

    @Field("MallID")
    private Long mallId;

    public Long getMallId() {
        return mallId;
    }

    public void setMallId(Long mallId) {
        this.mallId = mallId;
    }

    /**
     * 邀请记录类型，邀新还是邀付费
     */
    @Field("InviteType")
    private Integer inviteType;

    /**
     * 邀请编号
     */
    @Field("InviteNo")
    private String inviteNo;

    /**
     * 邀请活动ID
     */
    @Field("ActivityID")
    private Long activityId;

    /**
     * 活动编码
     */
    @Field("ActivityNo")
    private String activityNo;

    /**
     * 邀请活动名称
     */
    @Field("ActivityName")
    private String activityName;

    /**
     * 二维码Id
     */
    @Field("QrCodeId")
    private Long qrCodeId;

    /**
     * 企微二维码配置Id
     */
    @Field("ActivityBusinessConfigId")
    private Long activityBusinessConfigId;

    /**
     * 业务编码
     */
    @Field("ActivityBusinessCode")
    private Integer activityBusinessCode;

    /**
     * 邀请成功时间
     */
    @Field("InviteTime")
    private LocalDateTime inviteTime;

    /**
     * 邀请人ID
     */
    @Field("InviteUID")
    private Long inviteUID;

    /**
     * 邀请人手机号
     */
    @Field("InviteMobile")
    private String inviteMobile;

    /**
     * 邀请人姓名
     */
    @Field("InviteName")
    private String inviteName;

    /**
     * 邀请人卡号
     */
    @Field("InviteCardNo")
    private String inviteCardNo;

    /**
     * 被邀请人ID
     */
    @Field("BeInviteUID")
    private Long beInviteUID;

    /**
     * 被邀请人手机号
     */
    @Field("BeInviteMobile")
    private String beInviteMobile;

    /**
     * 被邀请人姓名
     */
    @Field("BeInviteName")
    private String beInviteName;

    /**
     * 被邀请人卡号
     */
    @Field("BeInviteCardNo")
    private String beInviteCardNo;

    /**
     * 奖励状态
     *         [Description("未奖励")]
     *         NotReward = 1,
     *
     *
     *         [Description("发放成功")]
     *         Success = 2,
     *
     *         [Description("部分成功")]
     *         PartialSuccess = 3,
     *
     *         [Description("等待发放")]
     *         WaitReward = 4,
     *
     *
     *         [Description("发放失败")]
     *         Fail = -2,
     */
    @Field("RewardStatus")
    private Integer rewardStatus;

    /**
     * 被邀请人奖励状态
     */
    @Field("BeRewardStatus")
    private Integer beRewardStatus;

    /**
     * 是否奖励积分
     */
    @Field("IsRewardBonus")
    private boolean hasRewardBonus;

    /**
     * 奖励积分数
     */
    @Field("RewardBonus")
    private Integer rewardBonus;

    /**
     * 是否奖励券
     */
    @Field("IsRewardCoupon")
    private Boolean isRewardCoupon;

    /**
     * 奖励券列表
     */
    @Field("RewardCouponList")
    private List<RewardedCoupon> rewardCouponList;

    /**
     * 奖励游戏机会
     */
    @Field("IsRewardGame")
    private Boolean isRewardGame;

    /**
     * 奖励游戏
     */
    @Field("RewardGameList")
    private List<RewardedGame> rewardGameList;

    /**
     * 团购奖励
     */
    @Field("IsRewardTuan")
    private Boolean isRewardTuan;

    /**
     * 团购奖励列表
     */
    @Field("RewardTuanList")
    private List<RewardedTuan> rewardTuanList;

    /**
     * 是否有满赠奖励
     */
    @Field("IsRewardManZeng")
    private Boolean isRewardManZeng;

    /**
     * 满赠奖励列表
     */
    @Field("RewardManZengList")
    private List<RewardedManZeng> rewardManZengList;

    /**
     * 被邀请人奖励-是否奖励积分
     */
    @Field("IsRewardBonusFriends")
    private boolean hasRewardBonusFriends;

    /**
     * 被邀请人奖励-奖励积分数
     */
    @Field("RewardBonusFriends")
    private Integer rewardBonusFriends;

    /**
     * 被邀请人奖励-是否奖励券
     */
    @Field("IsRewardCouponFriends")
    private Boolean isRewardCouponFriends;

    /**
     * 被邀请人奖励-是否团购奖励
     */
    @Field("IsRewardTuanFriends")
    private Boolean isRewardTuanFriends;

    /**
     * 被邀请人奖励-是否团购奖励
     */
    @Field("IsRewardManZengFriends")
    private Boolean isRewardManZengFriends;

    /**
     * 被邀请人奖励-奖励券列表
     */
    @Field("RewardCouponListFriends")
    private List<RewardedCoupon> rewardCouponListFriends;

    /**
     * 被邀请人奖励-奖励游戏机会
     */
    @Field("IsRewardGameFriends")
    private Boolean isRewardGameFriends;

    /**
     * 被邀请人奖励-游戏
     */
    @Field("RewardGameListFriends")
    private List<RewardedGame> rewardGameListFriends;

    /**
     * 团购奖励
     */
    @Field("RewardTuanListFriends")
    private List<RewardedTuan> rewardTuanListFriends;

    /**
     * 满赠奖励
     */
    @Field("RewardManZengListFriends")
    private List<RewardedManZeng> rewardManZengListFriends;

    /**
     * 阶梯邀请奖励规则编号
     */
    @Field("InviteRewardRuleNo")
    private String inviteRewardRuleNo;

    /**
     * 奖励日志ID
     */
    @Field("InvitingRewardLogID")
    private String invitingRewardLogId;

    /**
     * 邀新记录状态
     */
    @Field("RecordStatus")
    private Integer recordStatus;

    // Getters and Setters
    public Integer getInviteType() {
        return inviteType;
    }

    public void setInviteType(Integer inviteType) {
        this.inviteType = inviteType;
    }

    public String getInviteNo() {
        return inviteNo;
    }

    public void setInviteNo(String inviteNo) {
        this.inviteNo = inviteNo;
    }

    public Long getActivityId() {
        return activityId;
    }

    public void setActivityId(Long activityId) {
        this.activityId = activityId;
    }

    public String getActivityNo() {
        return activityNo;
    }

    public void setActivityNo(String activityNo) {
        this.activityNo = activityNo;
    }

    public String getActivityName() {
        return activityName;
    }

    public void setActivityName(String activityName) {
        this.activityName = activityName;
    }

    public Long getQrCodeId() {
        return qrCodeId;
    }

    public void setQrCodeId(Long qrCodeId) {
        this.qrCodeId = qrCodeId;
    }

    public Long getActivityBusinessConfigId() {
        return activityBusinessConfigId;
    }

    public void setActivityBusinessConfigId(Long activityBusinessConfigId) {
        this.activityBusinessConfigId = activityBusinessConfigId;
    }

    public Integer getActivityBusinessCode() {
        return activityBusinessCode;
    }

    public void setActivityBusinessCode(Integer activityBusinessCode) {
        this.activityBusinessCode = activityBusinessCode;
    }

    public LocalDateTime getInviteTime() {
        return inviteTime;
    }

    public void setInviteTime(LocalDateTime inviteTime) {
        this.inviteTime = inviteTime;
    }


    public String getInviteMobile() {
        return inviteMobile;
    }

    public void setInviteMobile(String inviteMobile) {
        this.inviteMobile = inviteMobile;
    }

    public String getInviteName() {
        return inviteName;
    }

    public void setInviteName(String inviteName) {
        this.inviteName = inviteName;
    }

    public String getInviteCardNo() {
        return inviteCardNo;
    }

    public void setInviteCardNo(String inviteCardNo) {
        this.inviteCardNo = inviteCardNo;
    }

    public Long getInviteUID() {
        return inviteUID;
    }

    public void setInviteUID(Long inviteUID) {
        this.inviteUID = inviteUID;
    }

    public Long getBeInviteUID() {
        return beInviteUID;
    }

    public void setBeInviteUID(Long beInviteUID) {
        this.beInviteUID = beInviteUID;
    }

    public String getBeInviteMobile() {
        return beInviteMobile;
    }

    public void setBeInviteMobile(String beInviteMobile) {
        this.beInviteMobile = beInviteMobile;
    }

    public String getBeInviteName() {
        return beInviteName;
    }

    public void setBeInviteName(String beInviteName) {
        this.beInviteName = beInviteName;
    }

    public String getBeInviteCardNo() {
        return beInviteCardNo;
    }

    public void setBeInviteCardNo(String beInviteCardNo) {
        this.beInviteCardNo = beInviteCardNo;
    }

    public Integer getRewardStatus() {
        return rewardStatus;
    }

    public void setRewardStatus(Integer rewardStatus) {
        this.rewardStatus = rewardStatus;
    }

    public Integer getBeRewardStatus() {
        return beRewardStatus;
    }

    public void setBeRewardStatus(Integer beRewardStatus) {
        this.beRewardStatus = beRewardStatus;
    }

    public boolean isHasRewardBonus() {
        return hasRewardBonus;
    }

    public void setHasRewardBonus(boolean hasRewardBonus) {
        this.hasRewardBonus = hasRewardBonus;
    }

    public Integer getRewardBonus() {
        return rewardBonus;
    }

    public void setRewardBonus(Integer rewardBonus) {
        this.rewardBonus = rewardBonus;
    }

    public Boolean getIsRewardCoupon() {
        return isRewardCoupon;
    }

    public void setIsRewardCoupon(Boolean isRewardCoupon) {
        this.isRewardCoupon = isRewardCoupon;
    }

    public List<RewardedCoupon> getRewardCouponList() {
        return rewardCouponList;
    }

    public void setRewardCouponList(List<RewardedCoupon> rewardCouponList) {
        this.rewardCouponList = rewardCouponList;
    }

    public Boolean getIsRewardGame() {
        return isRewardGame;
    }

    public void setIsRewardGame(Boolean isRewardGame) {
        this.isRewardGame = isRewardGame;
    }

    public List<RewardedGame> getRewardGameList() {
        return rewardGameList;
    }

    public void setRewardGameList(List<RewardedGame> rewardGameList) {
        this.rewardGameList = rewardGameList;
    }

    public Boolean getIsRewardTuan() {
        return isRewardTuan;
    }

    public void setIsRewardTuan(Boolean isRewardTuan) {
        this.isRewardTuan = isRewardTuan;
    }

    public List<RewardedTuan> getRewardTuanList() {
        return rewardTuanList;
    }

    public void setRewardTuanList(List<RewardedTuan> rewardTuanList) {
        this.rewardTuanList = rewardTuanList;
    }

    public Boolean getIsRewardManZeng() {
        return isRewardManZeng;
    }

    public void setIsRewardManZeng(Boolean isRewardManZeng) {
        this.isRewardManZeng = isRewardManZeng;
    }

    public List<RewardedManZeng> getRewardManZengList() {
        return rewardManZengList;
    }

    public void setRewardManZengList(List<RewardedManZeng> rewardManZengList) {
        this.rewardManZengList = rewardManZengList;
    }

    public boolean isHasRewardBonusFriends() {
        return hasRewardBonusFriends;
    }

    public void setHasRewardBonusFriends(boolean hasRewardBonusFriends) {
        this.hasRewardBonusFriends = hasRewardBonusFriends;
    }

    public Integer getRewardBonusFriends() {
        return rewardBonusFriends;
    }

    public void setRewardBonusFriends(Integer rewardBonusFriends) {
        this.rewardBonusFriends = rewardBonusFriends;
    }

    public Boolean getIsRewardCouponFriends() {
        return isRewardCouponFriends;
    }

    public void setIsRewardCouponFriends(Boolean isRewardCouponFriends) {
        this.isRewardCouponFriends = isRewardCouponFriends;
    }

    public Boolean getIsRewardTuanFriends() {
        return isRewardTuanFriends;
    }

    public void setIsRewardTuanFriends(Boolean isRewardTuanFriends) {
        this.isRewardTuanFriends = isRewardTuanFriends;
    }

    public Boolean getIsRewardManZengFriends() {
        return isRewardManZengFriends;
    }

    public void setIsRewardManZengFriends(Boolean isRewardManZengFriends) {
        this.isRewardManZengFriends = isRewardManZengFriends;
    }

    public List<RewardedCoupon> getRewardCouponListFriends() {
        return rewardCouponListFriends;
    }

    public void setRewardCouponListFriends(List<RewardedCoupon> rewardCouponListFriends) {
        this.rewardCouponListFriends = rewardCouponListFriends;
    }

    public Boolean getIsRewardGameFriends() {
        return isRewardGameFriends;
    }

    public void setIsRewardGameFriends(Boolean isRewardGameFriends) {
        this.isRewardGameFriends = isRewardGameFriends;
    }

    public List<RewardedGame> getRewardGameListFriends() {
        return rewardGameListFriends;
    }

    public void setRewardGameListFriends(List<RewardedGame> rewardGameListFriends) {
        this.rewardGameListFriends = rewardGameListFriends;
    }

    public List<RewardedTuan> getRewardTuanListFriends() {
        return rewardTuanListFriends;
    }

    public void setRewardTuanListFriends(List<RewardedTuan> rewardTuanListFriends) {
        this.rewardTuanListFriends = rewardTuanListFriends;
    }

    public List<RewardedManZeng> getRewardManZengListFriends() {
        return rewardManZengListFriends;
    }

    public void setRewardManZengListFriends(List<RewardedManZeng> rewardManZengListFriends) {
        this.rewardManZengListFriends = rewardManZengListFriends;
    }

    public String getInviteRewardRuleNo() {
        return inviteRewardRuleNo;
    }

    public void setInviteRewardRuleNo(String inviteRewardRuleNo) {
        this.inviteRewardRuleNo = inviteRewardRuleNo;
    }

    public String getInvitingRewardLogId() {
        return invitingRewardLogId;
    }

    public void setInvitingRewardLogId(String invitingRewardLogId) {
        this.invitingRewardLogId = invitingRewardLogId;
    }

    public Integer getRecordStatus() {
        return recordStatus;
    }

    public void setRecordStatus(Integer recordStatus) {
        this.recordStatus = recordStatus;
    }
}