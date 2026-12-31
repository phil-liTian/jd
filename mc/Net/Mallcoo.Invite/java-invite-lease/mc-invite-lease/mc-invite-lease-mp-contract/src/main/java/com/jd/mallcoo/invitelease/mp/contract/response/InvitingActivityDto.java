package com.jd.mallcoo.invitelease.mp.contract.response;

import com.alibaba.excel.annotation.ExcelIgnore;
import com.alibaba.excel.annotation.ExcelProperty;
import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.invitelease.common.enums.InviteStatus;
import com.jd.mallcoo.invitelease.mp.contract.base.BaseDTO;
import io.swagger.v3.oas.annotations.media.Schema;
import com.jd.mallcoo.invitelease.common.utils.DateTimeUtil;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;
import java.util.stream.Collectors;

/**
 * 邀新活动DTO
 * @author mallcoo
 */
@Schema(description = "邀新活动DTO")
public class InvitingActivityDto extends BaseDTO {

    @Schema(description = "ID")
    @ExcelIgnore
    @JsonProperty("ID")
    private long id;

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    @Schema(description = "商场ID")
    @ExcelIgnore
    @JsonProperty("MallID")
    private Long mallId;

    @Schema(description = "活动编码")
    @ExcelIgnore
    @JsonProperty("ActivityNo")
    private String activityNo;

    @Schema(description = "邀请活动名称")
    @ExcelProperty("邀请活动名称")
    @JsonProperty("Name")
    private String name;

    @Schema(description = "邀请活动头图")
    @ExcelIgnore
    @JsonProperty("Photo")
    private String photo;

    @Schema(description = "邀请活动类型")
    @ExcelIgnore
    @JsonProperty("ActivityType")
    private Integer activityType;

    @Schema(description = "二维码Id")
    @ExcelIgnore
    @JsonProperty("QrCodeId")
    private Long qrCodeId;

    @Schema(description = "企微二维码配置Id")
    @ExcelIgnore
    @JsonProperty("BusinessConfigId")
    private Long businessConfigId;

    @Schema(description = "业务编码")
    @ExcelIgnore
    @JsonProperty("BusinessCode")
    private Integer businessCode;

    @Schema(description = "企微邀新数量是否包含本身")
    @ExcelIgnore
    @JsonProperty("ItSelf")
    private boolean itSelf;

    @Schema(description = "详情、活动详情")
    @ExcelIgnore
    @JsonProperty("InviteDetail")
    private String inviteDetail;

    @Schema(description = "开始时间")
    @ExcelIgnore
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
    @JsonProperty("StartTime")
    private LocalDateTime startTime;
    
    @ExcelProperty("开始时间")
    @Schema(description = "开始时间")
    @JsonProperty("StartTimeStr")
    private String startTimeStr;

    @Schema(description = "结束时间")
    @ExcelIgnore
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
    @JsonProperty("EndTime")
    private LocalDateTime endTime;
    
    @ExcelProperty("结束时间")
    @Schema(description = "结束时间")
    @JsonProperty("EndTimeStr")
    private String endTimeStr;

    @Schema(description = "奖励规则")
    @ExcelIgnore
    @JsonProperty("RewardRule")
    private String rewardRule;

    @Schema(description = "奖励说明")
    @ExcelIgnore
    @JsonProperty("RewardNote")
    private String rewardNote;

    @Schema(description = "分享内容")
    @ExcelIgnore
    @JsonProperty("ShareContent")
    private ShareContentDto shareContent;

    @Schema(description = "邀请阶梯奖励规则")
    @ExcelIgnore
    @JsonProperty("InviteRewardRuleList")
    private List<InviteRewardRuleModelDto> inviteRewardRuleList;

    @Schema(description = "是否奖励积分")
    @ExcelIgnore
    @JsonProperty("IsRewardBonus")
    private boolean hasRewardBonus;

    @Schema(description = "奖励积分数")
    @ExcelIgnore
    @JsonProperty("RewardBonus")
    private Integer rewardBonus;

    @Schema(description = "是否奖励券")
    @ExcelIgnore
    @JsonProperty("IsRewardCoupon")
    private boolean isRewardCoupon;

    @Schema(description = "奖励券列表")
    @ExcelIgnore
    @JsonProperty("CouponRuleList")
    private List<PutInCouponDto> couponRuleList;

    @Schema(description = "奖励游戏机会")
    @ExcelIgnore
    @JsonProperty("IsRewardGame")
    private boolean isRewardGame;

    @Schema(description = "游戏")
    @ExcelIgnore
    @JsonProperty("RewardGameList")
    private List<RewardGameDto> rewardGameList;

    @Schema(description = "邀请次数")
    @ExcelIgnore
    @JsonProperty("InvitingCount")
    private Integer invitingCount;

    @Schema(description = "奖励上限")
    @ExcelIgnore
    @JsonProperty("RewardUpperLimit")
    private Integer rewardUpperLimit;

    @Schema(description = "状态")
    @ExcelIgnore
    @JsonProperty("Status")
    private Integer status;
    
    @ExcelProperty("状态")
    @Schema(description = "状态")
    @JsonProperty("StatusStr")
    private String statusStr;

    @Schema(description = "被邀请人奖励-是否奖励积分")
    @ExcelIgnore
    @JsonProperty("IsRewardBonusFriends")
    private boolean hasRewardBonusFriends;

    @Schema(description = "被邀请人奖励-奖励积分数")
    @ExcelIgnore
    @JsonProperty("RewardBonusFriends")
    private Integer rewardBonusFriends;

    @Schema(description = "被邀请人奖励-是否奖励券")
    @ExcelIgnore
    @JsonProperty("IsRewardCouponFriends")
    private boolean isRewardCouponFriends;

    @Schema(description = "被邀请人奖励-奖励券列表")
    @ExcelIgnore
    @JsonProperty("CouponRuleListFriends")
    private List<PutInCouponDto> couponRuleListFriends;

    @Schema(description = "被邀请人奖励-奖励游戏机会")
    @ExcelIgnore
    @JsonProperty("IsRewardGameFriends")
    private boolean isRewardGameFriends;

    @Schema(description = "被邀请人奖励-游戏")
    @ExcelIgnore
    @JsonProperty("RewardGameListFriends")
    private List<RewardGameDto> rewardGameListFriends;

    @Schema(description = "是否有团购机会")
    @ExcelIgnore
    @JsonProperty("IsRewardTuanFriends")
    private boolean isRewardTuanFriends;

    @Schema(description = "团购")
    @ExcelIgnore
    @JsonProperty("RewardTuanListFriends")
    private List<TuanDto> rewardTuanListFriends;

    @Schema(description = "是否有满赠机会")
    @ExcelIgnore
    @JsonProperty("IsRewardManZengFriends")
    private boolean isRewardManZengFriends;

    @Schema(description = "满赠")
    @ExcelIgnore
    @JsonProperty("RewardManZengListFriends")
    private List<ManZengDto> rewardManZengListFriends;

    @Schema(description = "转发内容")
    @ExcelIgnore
    @JsonProperty("UserShareContent")
    private ShareContentDto userShareContent;

    @Schema(description = "奖励内容文本（计算属性）")
    @ExcelProperty("设置奖励")
    @JsonProperty("TxtRewardContent")
    private String txtRewardContent;

    @Schema(description = "被邀请人奖励内容文本（计算属性）")
    @ExcelIgnore
    @JsonProperty("TxtRewardContentFriends")
    private String txtRewardContentFriends;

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
        if(startTime != null){
            this.startTimeStr = DateTimeUtil.getLocalDateTimeToStr(startTime, null);
        }
    }

    public String getStartTimeStr() {
        return startTimeStr;
    }

    public void setStartTimeStr(String startTimeStr) {
        this.startTimeStr = startTimeStr;
    }

    public LocalDateTime getEndTime() {
        return endTime;
    }

    public void setEndTime(LocalDateTime endTime) {
        this.endTime = endTime;
        if(endTime != null){
            this.endTimeStr = DateTimeUtil.getLocalDateTimeToStr(endTime, null);
        }
    }

    public String getEndTimeStr() {
        return endTimeStr;
    }

    public void setEndTimeStr(String endTimeStr) {
        this.endTimeStr = endTimeStr;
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

        List<String> rewards = new ArrayList<>();
        if (inviteRewardRuleList != null) {
            for (InviteRewardRuleModelDto x : inviteRewardRuleList) {
                if (Boolean.TRUE.equals(x.isHasRewardBonus())) {
                    rewards.add("积分");
                }
                if (Boolean.TRUE.equals(x.isRewardCoupon())) {
                    rewards.add("券");
                }
                if (Boolean.TRUE.equals(x.isRewardGame())) {
                    rewards.add("抽奖");
                }
                if (Boolean.TRUE.equals(x.isRewardTuan())) {
                    rewards.add("团购");
                }
                if (Boolean.TRUE.equals(x.isRewardManZeng())) {
                    rewards.add("满赠");
                }
            }
        } else {
            if (Boolean.TRUE.equals(hasRewardBonus)) {
                rewards.add("积分");
            }
            if (Boolean.TRUE.equals(isRewardCoupon)) {
                rewards.add("券");
            }
            if (Boolean.TRUE.equals(isRewardGame)) {
                rewards.add("抽奖");
            }
        }
        this.txtRewardContent = String.join("+", rewards.stream().distinct().collect(Collectors.toList()));
    }



    public Integer getRewardBonus() {
        return rewardBonus;
    }

    public void setRewardBonus(Integer rewardBonus) {
        this.rewardBonus = rewardBonus;
    }



    public List<PutInCouponDto> getCouponRuleList() {
        return couponRuleList;
    }

    public void setCouponRuleList(List<PutInCouponDto> couponRuleList) {
        this.couponRuleList = couponRuleList;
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
        if(status != null){
            for(InviteStatus inviteStatus : InviteStatus.values()){
                if(inviteStatus.getCode() == status){
                    this.statusStr = inviteStatus.getDescription();
                    break;
                }
            }
        }
    }

    public String getStatusStr() {
        return statusStr;
    }

    public void setStatusStr(String statusStr) {
        this.statusStr = statusStr;
    }



    public Integer getRewardBonusFriends() {
        return rewardBonusFriends;
    }

    public void setRewardBonusFriends(Integer rewardBonusFriends) {
        this.rewardBonusFriends = rewardBonusFriends;
    }



    public List<PutInCouponDto> getCouponRuleListFriends() {
        return couponRuleListFriends;
    }

    public void setCouponRuleListFriends(List<PutInCouponDto> couponRuleListFriends) {
        this.couponRuleListFriends = couponRuleListFriends;
    }



    public List<RewardGameDto> getRewardGameListFriends() {
        return rewardGameListFriends;
    }

    public void setRewardGameListFriends(List<RewardGameDto> rewardGameListFriends) {
        this.rewardGameListFriends = rewardGameListFriends;
    }



    public List<TuanDto> getRewardTuanListFriends() {
        return rewardTuanListFriends;
    }

    public void setRewardTuanListFriends(List<TuanDto> rewardTuanListFriends) {
        this.rewardTuanListFriends = rewardTuanListFriends;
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

    public String getTxtRewardContent() {
        return this.txtRewardContent;
    }

    public void setTxtRewardContent(String txtRewardContent) {
        this.txtRewardContent = txtRewardContent;
    }

    public String getTxtRewardContentFriends() {
        return txtRewardContentFriends;
    }

    public void setTxtRewardContentFriends(String txtRewardContentFriends) {
        this.txtRewardContentFriends = txtRewardContentFriends;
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