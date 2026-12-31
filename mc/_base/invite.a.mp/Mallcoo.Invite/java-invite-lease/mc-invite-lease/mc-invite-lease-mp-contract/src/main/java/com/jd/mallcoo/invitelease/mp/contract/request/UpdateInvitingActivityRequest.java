package com.jd.mallcoo.invitelease.mp.contract.request;

import com.alibaba.excel.annotation.ExcelIgnore;
import com.alibaba.excel.annotation.ExcelProperty;
import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.invitelease.common.enums.InviteStatus;
import com.jd.mallcoo.invitelease.common.utils.DateTimeUtil;
import com.jd.mallcoo.invitelease.mp.contract.base.BaseDTO;
import com.jd.mallcoo.invitelease.mp.contract.response.*;
import io.swagger.v3.oas.annotations.media.Schema;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;
import java.util.stream.Collectors;

/**
 * 邀新活动DTO
 * @author mallcoo
 */
@Schema(description = "编辑邀新活动")
public class UpdateInvitingActivityRequest {

    @Schema(description = "ID")
    @JsonProperty("ID")
    private long id;

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    @Schema(description = "商场ID")
    @JsonProperty("MallID")
    private Long mallId;

    @Schema(description = "活动编码")
    @JsonProperty("ActivityNo")
    private String activityNo;

    @Schema(description = "邀请活动名称")
    @JsonProperty("Name")
    private String name;

    @Schema(description = "邀请活动头图")
    @JsonProperty("Photo")
    private String photo;

    @Schema(description = "邀请活动类型")
    @JsonProperty("ActivityType")
    private Integer activityType;

    @Schema(description = "二维码Id")
    @JsonProperty("QrCodeId")
    private Long qrCodeId;

    @Schema(description = "企微二维码配置Id")
    @JsonProperty("BusinessConfigId")
    private Long businessConfigId;

    @Schema(description = "业务编码")
    @JsonProperty("BusinessCode")
    private Integer businessCode;

    @Schema(description = "企微邀新数量是否包含本身")
    @JsonProperty("ItSelf")
    private Boolean itSelf;

    @Schema(description = "详情、活动详情")
    @JsonProperty("InviteDetail")
    private String inviteDetail;

    @Schema(description = "开始时间")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
    @JsonProperty("StartTime")
    private LocalDateTime startTime;


    @Schema(description = "结束时间")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
    @JsonProperty("EndTime")
    private LocalDateTime endTime;

    @Schema(description = "奖励规则")
    @JsonProperty("RewardRule")
    private String rewardRule;

    @Schema(description = "奖励说明")
    @JsonProperty("RewardNote")
    private String rewardNote;

    @Schema(description = "分享内容")
    @JsonProperty("ShareContent")
    private ShareContentDto shareContent;

    @Schema(description = "邀请阶梯奖励规则")
    @JsonProperty("InviteRewardRuleList")
    private List<InviteRewardRuleModelDto> inviteRewardRuleList;

    @Schema(description = "是否奖励积分")
    @JsonProperty("IsRewardBonus")
    private boolean hasRewardBonus;

    @Schema(description = "奖励积分数")
    @JsonProperty("RewardBonus")
    private Integer rewardBonus;

    @Schema(description = "是否奖励券")
    @JsonProperty("IsRewardCoupon")
    private boolean isRewardCoupon;

    @Schema(description = "奖励券列表")
    @JsonProperty("CouponRuleList")
    private List<PutInCouponDto> couponRuleList;

    @Schema(description = "奖励游戏机会")
    @JsonProperty("IsRewardGame")
    private boolean isRewardGame;

    @Schema(description = "游戏")
    @JsonProperty("RewardGameList")
    private List<RewardGameDto> rewardGameList;

    @Schema(description = "邀请次数")
    @JsonProperty("InvitingCount")
    private Integer invitingCount;

    @Schema(description = "奖励上限")
    @JsonProperty("RewardUpperLimit")
    private Integer rewardUpperLimit;

    @Schema(description = "状态")
    @JsonProperty("Status")
    private Integer status;

    @Schema(description = "被邀请人奖励-是否奖励积分")
    @JsonProperty("IsRewardBonusFriends")
    private boolean hasRewardBonusFriends;

    @Schema(description = "被邀请人奖励-奖励积分数")
    @JsonProperty("RewardBonusFriends")
    private Integer rewardBonusFriends;

    @Schema(description = "被邀请人奖励-是否奖励券")
    @JsonProperty("IsRewardCouponFriends")
    private boolean isRewardCouponFriends;

    @Schema(description = "被邀请人奖励-奖励券列表")
    @JsonProperty("CouponRuleListFriends")
    private List<PutInCouponDto> couponRuleListFriends;

    @Schema(description = "被邀请人奖励-奖励游戏机会")
    @JsonProperty("IsRewardGameFriends")
    private boolean isRewardGameFriends;

    @Schema(description = "被邀请人奖励-游戏")
    @JsonProperty("RewardGameListFriends")
    private List<RewardGameDto> rewardGameListFriends;

    @Schema(description = "是否有团购机会")
    @JsonProperty("IsRewardTuanFriends")
    private boolean isRewardTuanFriends;

    @Schema(description = "团购")
    @JsonProperty("RewardTuanListFriends")
    private List<TuanDto> rewardTuanListFriends;

    @Schema(description = "是否有满赠机会")
    @JsonProperty("IsRewardManZengFriends")
    private boolean isRewardManZengFriends;

    @Schema(description = "满赠")
    @JsonProperty("RewardManZengListFriends")
    private List<ManZengDto> rewardManZengListFriends;

    @Schema(description = "转发内容")
    @JsonProperty("UserShareContent")
    private ShareContentDto userShareContent;

    // Getters and Setters

    public Long getMallId() {
        return mallId;
    }

    public void setMallId(Long mallId) {
        this.mallId = mallId;
    }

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

    public Boolean getItSelf() {
        return itSelf;
    }

    public void setItSelf(Boolean itSelf) {
        this.itSelf = itSelf;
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

    public ShareContentDto getShareContent() {
        return shareContent;
    }

    public void setShareContent(ShareContentDto shareContent) {
        this.shareContent = shareContent;
    }

    public List<InviteRewardRuleModelDto> getInviteRewardRuleList() {
        return inviteRewardRuleList;
    }

    public void setInviteRewardRuleList(List<InviteRewardRuleModelDto> inviteRewardRuleList) {
        this.inviteRewardRuleList = inviteRewardRuleList;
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

    public boolean isRewardCoupon() {
        return isRewardCoupon;
    }

    public void setRewardCoupon(boolean rewardCoupon) {
        isRewardCoupon = rewardCoupon;
    }

    public List<PutInCouponDto> getCouponRuleList() {
        return couponRuleList;
    }

    public void setCouponRuleList(List<PutInCouponDto> couponRuleList) {
        this.couponRuleList = couponRuleList;
    }

    public boolean isRewardGame() {
        return isRewardGame;
    }

    public void setRewardGame(boolean rewardGame) {
        isRewardGame = rewardGame;
    }

    public List<RewardGameDto> getRewardGameList() {
        return rewardGameList;
    }

    public void setRewardGameList(List<RewardGameDto> rewardGameList) {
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

    public boolean isRewardCouponFriends() {
        return isRewardCouponFriends;
    }

    public void setRewardCouponFriends(boolean rewardCouponFriends) {
        isRewardCouponFriends = rewardCouponFriends;
    }

    public List<PutInCouponDto> getCouponRuleListFriends() {
        return couponRuleListFriends;
    }

    public void setCouponRuleListFriends(List<PutInCouponDto> couponRuleListFriends) {
        this.couponRuleListFriends = couponRuleListFriends;
    }

    public boolean isRewardGameFriends() {
        return isRewardGameFriends;
    }

    public void setRewardGameFriends(boolean rewardGameFriends) {
        isRewardGameFriends = rewardGameFriends;
    }

    public List<RewardGameDto> getRewardGameListFriends() {
        return rewardGameListFriends;
    }

    public void setRewardGameListFriends(List<RewardGameDto> rewardGameListFriends) {
        this.rewardGameListFriends = rewardGameListFriends;
    }

    public boolean isRewardTuanFriends() {
        return isRewardTuanFriends;
    }

    public void setRewardTuanFriends(boolean rewardTuanFriends) {
        isRewardTuanFriends = rewardTuanFriends;
    }

    public List<TuanDto> getRewardTuanListFriends() {
        return rewardTuanListFriends;
    }

    public void setRewardTuanListFriends(List<TuanDto> rewardTuanListFriends) {
        this.rewardTuanListFriends = rewardTuanListFriends;
    }

    public boolean isRewardManZengFriends() {
        return isRewardManZengFriends;
    }

    public void setRewardManZengFriends(boolean rewardManZengFriends) {
        isRewardManZengFriends = rewardManZengFriends;
    }

    public List<ManZengDto> getRewardManZengListFriends() {
        return rewardManZengListFriends;
    }

    public void setRewardManZengListFriends(List<ManZengDto> rewardManZengListFriends) {
        this.rewardManZengListFriends = rewardManZengListFriends;
    }

    public ShareContentDto getUserShareContent() {
        return userShareContent;
    }

    public void setUserShareContent(ShareContentDto userShareContent) {
        this.userShareContent = userShareContent;
    }

}
