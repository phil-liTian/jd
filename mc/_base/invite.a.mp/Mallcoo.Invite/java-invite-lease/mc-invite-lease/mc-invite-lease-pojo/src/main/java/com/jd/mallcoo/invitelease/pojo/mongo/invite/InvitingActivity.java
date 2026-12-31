package com.jd.mallcoo.invitelease.pojo.mongo.invite;

import com.jd.mallcoo.invitelease.pojo.mongo.base.BaseEntity;
import org.springframework.data.mongodb.core.mapping.Field;
import org.springframework.data.mongodb.core.mapping.Document;

import java.time.LocalDateTime;
import java.util.List;
import java.util.ArrayList;
import java.util.stream.Collectors;

/**
 * 邀请活动
 * @author mallcoo
 */
@Document(collection = "InvitingActivity")
public class InvitingActivity extends BaseEntity {

    @Field("MallID")
    private Long mallId;

    public Long getMallId() {
        return mallId;
    }

    public void setMallId(Long mallId) {
        this.mallId = mallId;
    }

    /**
     * 活动编码
     */
    @Field("ActivityNo")
    private String activityNo;

    /**
     * 邀请活动名称
     */
    @Field("Name")
    private String name;

    /**
     * 邀请活动头图
     */
    @Field("Photo")
    private String photo;

    /**
     * 邀请活动类型
     */
    @Field("ActivityType")
    private Integer activityType;

    /**
     * 二维码Id
     */
    @Field("QrCodeId")
    private Long qrCodeId;

    /**
     * 企微二维码配置Id
     */
    @Field("BusinessConfigId")
    private Long businessConfigId;

    /**
     * 业务编码
     */
    @Field("BusinessCode")
    private Integer businessCode;

    /**
     * 企微邀新数量是否包含本身
     */
    @Field("ItSelf")
    private boolean itSelf;

    /**
     * 详情、活动详情
     */
    @Field("InviteDetail")
    private String inviteDetail;

    /**
     * 开始时间
     */
    @Field("StartTime")
    private LocalDateTime startTime;

    /**
     * 结束时间
     */
    @Field("EndTime")
    private LocalDateTime endTime;

    /**
     * 奖励规则
     */
    @Field("RewardRule")
    private String rewardRule;

    /**
     * 奖励说明
     */
    @Field("RewardNote")
    private String rewardNote;

    /**
     * 分享内容
     */
    @Field("ShareContent")
    private ShareContent shareContent;

    /**
     * 邀请阶梯奖励规则
     */
    @Field("InviteRewardRuleList")
    private List<InviteRewardRule> inviteRewardRuleList;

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
    private boolean isRewardCoupon;

    /**
     * 奖励券列表
     */
    @Field("CouponRuleList")
    private List<PutInCoupon> couponRuleList;

    /**
     * 奖励游戏机会
     */
    @Field("IsRewardGame")
    private boolean isRewardGame;

    /**
     * 游戏
     */
    @Field("RewardGameList")
    private List<RewardGame> rewardGameList;

    /**
     * 邀请次数
     */
    @Field("InvitingCount")
    private Integer invitingCount;

    /**
     * 奖励上限
     */
    @Field("RewardUpperLimit")
    private Integer rewardUpperLimit;

    /**
     * 状态
     */
    @Field("Status")
    private Integer status;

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
    private boolean isRewardCouponFriends;

    /**
     * 被邀请人奖励-奖励券列表
     */
    @Field("CouponRuleListFriends")
    private List<PutInCoupon> couponRuleListFriends;

    /**
     * 被邀请人奖励-奖励游戏机会
     */
    @Field("IsRewardGameFriends")
    private boolean isRewardGameFriends;

    /**
     * 被邀请人奖励-游戏
     */
    @Field("RewardGameListFriends")
    private List<RewardGame> rewardGameListFriends;

    /**
     * 是否有团购机会
     */
    @Field("IsRewardTuanFriends")
    private boolean isRewardTuanFriends;

    /**
     * 团购
     */
    @Field("RewardTuanListFriends")
    private List<Tuan> rewardTuanListFriends;

    /**
     * 是否有满赠机会
     */
    @Field("IsRewardManZengFriends")
    private boolean isRewardManZengFriends;

    /**
     * 满赠
     */
    @Field("RewardManZengListFriends")
    private List<ManZeng> rewardManZengListFriends;

    /**
     * 转发内容
     */
    @Field("UserShareContent")
    private ShareContent userShareContent;

    /**
     * 奖励内容文本（计算属性）
     */
    public String getTxtRewardContent() {
        if (inviteRewardRuleList != null && !inviteRewardRuleList.isEmpty()) {
            List<String> rewards = new ArrayList<>();
            for (InviteRewardRule rule : inviteRewardRuleList) {
                if (Boolean.TRUE.equals(rule.isHasRewardBonus())) {
                    rewards.add("积分");
                }
                if (Boolean.TRUE.equals(rule.isRewardCoupon())) {
                    rewards.add("券");
                }
                if (Boolean.TRUE.equals(rule.isRewardGame())) {
                    rewards.add("抽奖");
                }
                if (Boolean.TRUE.equals(rule.isRewardTuan())) {
                    rewards.add("团购");
                }
                if (Boolean.TRUE.equals(rule.isRewardManZeng())) {
                    rewards.add("满赠");
                }
            }
            return String.join("+", rewards.stream().distinct().collect(Collectors.toList()));
        } else {
            List<String> rewards = new ArrayList<>();
            if (Boolean.TRUE.equals(hasRewardBonus)) {
                rewards.add("积分");
            }
            if (Boolean.TRUE.equals(isRewardCoupon)) {
                rewards.add("券");
            }
            if (Boolean.TRUE.equals(isRewardGame)) {
                rewards.add("抽奖");
            }
            return String.join("+", rewards.stream().distinct().collect(Collectors.toList()));
        }
    }

    /**
     * 被邀请人奖励内容文本（计算属性）
     */
    public String getTxtRewardContentFriends() {
        List<String> rewards = new ArrayList<>();
        if (Boolean.TRUE.equals(hasRewardBonusFriends)) {
            rewards.add("积分");
        }
        if (Boolean.TRUE.equals(isRewardCouponFriends)) {
            rewards.add("券");
        }
        if (Boolean.TRUE.equals(isRewardGameFriends)) {
            rewards.add("抽奖");
        }
        if (Boolean.TRUE.equals(isRewardTuanFriends)) {
            rewards.add("团购");
        }
        if (Boolean.TRUE.equals(isRewardManZengFriends)) {
            rewards.add("满赠");
        }
        return String.join("+", rewards.stream().distinct().collect(Collectors.toList()));
    }

    // Getters and Setters


    public String getActivityNo() {
        return activityNo;
    }

    public void setActivityNo(String activityNo) {
        this.activityNo = activityNo;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getPhoto() {
        return photo;
    }

    public void setPhoto(String photo) {
        this.photo = photo;
    }

    public Integer getActivityType() {
        return activityType;
    }

    public void setActivityType(Integer activityType) {
        this.activityType = activityType;
    }

    public Long getQrCodeId() {
        return qrCodeId;
    }

    public void setQrCodeId(Long qrCodeId) {
        this.qrCodeId = qrCodeId;
    }

    public Long getBusinessConfigId() {
        return businessConfigId;
    }

    public void setBusinessConfigId(Long businessConfigId) {
        this.businessConfigId = businessConfigId;
    }

    public Integer getBusinessCode() {
        return businessCode;
    }

    public void setBusinessCode(Integer businessCode) {
        this.businessCode = businessCode;
    }


    public String getInviteDetail() {
        return inviteDetail;
    }

    public void setInviteDetail(String inviteDetail) {
        this.inviteDetail = inviteDetail;
    }

    public LocalDateTime getStartTime() {
        return startTime;
    }

    public void setStartTime(LocalDateTime startTime) {
        this.startTime = startTime;
    }

    public LocalDateTime getEndTime() {
        return endTime;
    }

    public void setEndTime(LocalDateTime endTime) {
        this.endTime = endTime;
    }

    public String getRewardRule() {
        return rewardRule;
    }

    public void setRewardRule(String rewardRule) {
        this.rewardRule = rewardRule;
    }

    public String getRewardNote() {
        return rewardNote;
    }

    public void setRewardNote(String rewardNote) {
        this.rewardNote = rewardNote;
    }

    public ShareContent getShareContent() {
        return shareContent;
    }

    public void setShareContent(ShareContent shareContent) {
        this.shareContent = shareContent;
    }

    public List<InviteRewardRule> getInviteRewardRuleList() {
        return inviteRewardRuleList;
    }

    public void setInviteRewardRuleList(List<InviteRewardRule> inviteRewardRuleList) {
        this.inviteRewardRuleList = inviteRewardRuleList;
    }


    public Integer getRewardBonus() {
        return rewardBonus;
    }

    public void setRewardBonus(Integer rewardBonus) {
        this.rewardBonus = rewardBonus;
    }


    public List<PutInCoupon> getCouponRuleList() {
        return couponRuleList;
    }

    public void setCouponRuleList(List<PutInCoupon> couponRuleList) {
        this.couponRuleList = couponRuleList;
    }


    public List<RewardGame> getRewardGameList() {
        return rewardGameList;
    }

    public void setRewardGameList(List<RewardGame> rewardGameList) {
        this.rewardGameList = rewardGameList;
    }

    public Integer getInvitingCount() {
        return invitingCount;
    }

    public void setInvitingCount(Integer invitingCount) {
        this.invitingCount = invitingCount;
    }

    public Integer getRewardUpperLimit() {
        return rewardUpperLimit;
    }

    public void setRewardUpperLimit(Integer rewardUpperLimit) {
        this.rewardUpperLimit = rewardUpperLimit;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    public Integer getRewardBonusFriends() {
        return rewardBonusFriends;
    }

    public void setRewardBonusFriends(Integer rewardBonusFriends) {
        this.rewardBonusFriends = rewardBonusFriends;
    }

    public List<PutInCoupon> getCouponRuleListFriends() {
        return couponRuleListFriends;
    }

    public void setCouponRuleListFriends(List<PutInCoupon> couponRuleListFriends) {
        this.couponRuleListFriends = couponRuleListFriends;
    }


    public List<RewardGame> getRewardGameListFriends() {
        return rewardGameListFriends;
    }

    public void setRewardGameListFriends(List<RewardGame> rewardGameListFriends) {
        this.rewardGameListFriends = rewardGameListFriends;
    }


    public List<Tuan> getRewardTuanListFriends() {
        return rewardTuanListFriends;
    }

    public void setRewardTuanListFriends(List<Tuan> rewardTuanListFriends) {
        this.rewardTuanListFriends = rewardTuanListFriends;
    }


    public List<ManZeng> getRewardManZengListFriends() {
        return rewardManZengListFriends;
    }

    public void setRewardManZengListFriends(List<ManZeng> rewardManZengListFriends) {
        this.rewardManZengListFriends = rewardManZengListFriends;
    }

    public ShareContent getUserShareContent() {
        return userShareContent;
    }

    public void setUserShareContent(ShareContent userShareContent) {
        this.userShareContent = userShareContent;
    }

    public boolean isItSelf() {
        return itSelf;
    }

    public void setItSelf(boolean itSelf) {
        this.itSelf = itSelf;
    }

    public boolean isHasRewardBonus() {
        return hasRewardBonus;
    }

    public void setHasRewardBonus(boolean hasRewardBonus) {
        this.hasRewardBonus = hasRewardBonus;
    }

    public boolean isRewardCoupon() {
        return isRewardCoupon;
    }

    public void setRewardCoupon(boolean rewardCoupon) {
        isRewardCoupon = rewardCoupon;
    }

    public boolean isRewardGame() {
        return isRewardGame;
    }

    public void setRewardGame(boolean rewardGame) {
        isRewardGame = rewardGame;
    }

    public boolean isHasRewardBonusFriends() {
        return hasRewardBonusFriends;
    }

    public void setHasRewardBonusFriends(boolean hasRewardBonusFriends) {
        this.hasRewardBonusFriends = hasRewardBonusFriends;
    }

    public boolean isRewardCouponFriends() {
        return isRewardCouponFriends;
    }

    public void setRewardCouponFriends(boolean rewardCouponFriends) {
        isRewardCouponFriends = rewardCouponFriends;
    }

    public boolean isRewardGameFriends() {
        return isRewardGameFriends;
    }

    public void setRewardGameFriends(boolean rewardGameFriends) {
        isRewardGameFriends = rewardGameFriends;
    }

    public boolean isRewardTuanFriends() {
        return isRewardTuanFriends;
    }

    public void setRewardTuanFriends(boolean rewardTuanFriends) {
        isRewardTuanFriends = rewardTuanFriends;
    }

    public boolean isRewardManZengFriends() {
        return isRewardManZengFriends;
    }

    public void setRewardManZengFriends(boolean rewardManZengFriends) {
        isRewardManZengFriends = rewardManZengFriends;
    }
}