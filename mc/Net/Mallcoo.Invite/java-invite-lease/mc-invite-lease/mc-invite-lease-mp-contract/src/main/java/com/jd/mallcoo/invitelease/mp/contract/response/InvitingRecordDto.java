package com.jd.mallcoo.invitelease.mp.contract.response;

import com.alibaba.excel.annotation.ExcelIgnore;
import com.alibaba.excel.annotation.ExcelProperty;
import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.invitelease.common.enums.RewardStatus;
import com.jd.mallcoo.invitelease.mp.contract.base.BaseDTO;
import io.swagger.v3.oas.annotations.media.Schema;

import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.ArrayList;
import java.util.List;

/**
 * 邀请记录DTO
 * @author mallcoo
 */
@Schema(description = "邀请记录DTO")
public class InvitingRecordDto extends BaseDTO {

    @Schema(description = "ID")
    @ExcelIgnore
    @JsonProperty("ID")
    private Long id;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    @Schema(description = "商场ID")
    @ExcelIgnore
    @JsonProperty("MallID")
    private Long mallId;

    @Schema(description = "邀请记录类型，邀新还是邀付费")
    @ExcelIgnore
    @JsonProperty("InviteType")
    private Integer inviteType;

    @Schema(description = "邀请编号")
    @ExcelIgnore
    @JsonProperty("InviteNo")
    private String inviteNo;

    @Schema(description = "邀请活动ID")
    @ExcelIgnore
    @JsonProperty("ActivityID")
    private Long activityId;

    @Schema(description = "活动编码")
    @ExcelIgnore
    @JsonProperty("ActivityNo")
    private String activityNo;

    // Excel 导出字段：邀请活动名称
    @ExcelProperty("邀请活动名称")
    @Schema(description = "邀请活动名称")
    @JsonProperty("ActivityName")
    private String activityName;

    @Schema(description = "二维码Id")
    @ExcelIgnore
    @JsonProperty("QrCodeId")
    private Long qrCodeId;

    @Schema(description = "企微二维码配置Id")
    @ExcelIgnore
    @JsonProperty("ActivityBusinessConfigId")
    private Long activityBusinessConfigId;

    @Schema(description = "业务编码")
    @ExcelIgnore
    @JsonProperty("ActivityBusinessCode")
    private Integer activityBusinessCode;

    @Schema(description = "邀请成功时间")
    @ExcelIgnore
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
    @JsonProperty("InviteTime")
    private LocalDateTime inviteTime;

    // Excel 导出字段：邀请成功时间（格式化后）
    @ExcelProperty("邀请成功时间")
    @Schema(description = "邀请成功时间")
    @JsonProperty("InviteTimeStr")
    private String inviteTimeStr;

    @Schema(description = "邀请人ID")
    @ExcelIgnore
    @JsonProperty("InviteUID")
    private Long inviteUID;

    // Excel 导出字段：邀请人ID（转字符串）
    @ExcelProperty("邀请人ID")
    @Schema(description = "邀请人ID")
    @JsonProperty("InviteUidStr")
    private String inviteUidStr;

    // Excel 导出字段：邀请人手机号
    @ExcelProperty("邀请人手机号")
    @Schema(description = "邀请人手机号")
    @JsonProperty("InviteMobile")
    private String inviteMobile;

    @Schema(description = "邀请人姓名")
    @ExcelIgnore
    @JsonProperty("InviteName")
    private String inviteName;

    @Schema(description = "邀请人卡号")
    @ExcelIgnore
    @JsonProperty("InviteCardNo")
    private String inviteCardNo;

    @Schema(description = "被邀请人ID")
    @ExcelIgnore
    @JsonProperty("BeInviteUID")
    private Long beInviteUID;

    // Excel 导出字段：被邀请人ID（转字符串）
    @ExcelProperty("被邀请人ID")
    @Schema(description = "被邀请人ID")
    @JsonProperty("BeInviteUidStr")
    private String beInviteUidStr;

    // Excel 导出字段：被邀请人手机号
    @ExcelProperty("被邀请人手机号")
    @Schema(description = "被邀请人手机号")
    @JsonProperty("BeInviteMobile")
    private String beInviteMobile;

    @Schema(description = "被邀请人姓名")
    @ExcelIgnore
    @JsonProperty("BeInviteName")
    private String beInviteName;

    @Schema(description = "被邀请人卡号")
    @ExcelIgnore
    @JsonProperty("BeInviteCardNo")
    private String beInviteCardNo;

    @Schema(description = "奖励状态")
    @ExcelIgnore
    @JsonProperty("RewardStatus")
    private Integer rewardStatus;

    // Excel 导出字段：奖励发放状态（枚举转字符串）
    @ExcelProperty("奖励发放状态")
    @Schema(description = "奖励发放状态")
    @JsonProperty("RewardStatusStr")
    private String rewardStatusStr;

    // Excel 导出字段：已获奖励（计算属性）
    @ExcelProperty("已获奖励")
    @Schema(description = "已获奖励")
    @JsonProperty("RewardContent")
    private String rewardContent;

    @Schema(description = "被邀请人奖励状态")
    @ExcelIgnore
    @JsonProperty("BeRewardStatus")
    private Integer beRewardStatus;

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
    private Boolean isRewardCoupon;

    @Schema(description = "奖励券列表")
    @ExcelIgnore
    @JsonProperty("RewardCouponList")
    private List<RewardedCouponDto> rewardCouponList;

    @Schema(description = "奖励游戏机会")
    @ExcelIgnore
    @JsonProperty("IsRewardGame")
    private Boolean isRewardGame;

    @Schema(description = "奖励游戏")
    @ExcelIgnore
    @JsonProperty("RewardGameList")
    private List<RewardedGameDto> rewardGameList;

    @Schema(description = "团购奖励")
    @ExcelIgnore
    @JsonProperty("IsRewardTuan")
    private Boolean isRewardTuan;

    @Schema(description = "团购奖励列表")
    @ExcelIgnore
    @JsonProperty("RewardTuanList")
    private List<RewardedTuanDto> rewardTuanList;

    @Schema(description = "是否有满赠奖励")
    @ExcelIgnore
    @JsonProperty("IsRewardManZeng")
    private Boolean isRewardManZeng;

    @Schema(description = "满赠奖励列表")
    @ExcelIgnore
    @JsonProperty("RewardManZengList")
    private List<RewardedManZengDto> rewardManZengList;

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
    private Boolean isRewardCouponFriends;

    @Schema(description = "被邀请人奖励-是否团购奖励")
    @ExcelIgnore
    @JsonProperty("IsRewardTuanFriends")
    private Boolean isRewardTuanFriends;

    @Schema(description = "被邀请人奖励-是否满赠奖励")
    @ExcelIgnore
    @JsonProperty("IsRewardManZengFriends")
    private Boolean isRewardManZengFriends;

    @Schema(description = "被邀请人奖励-奖励券列表")
    @ExcelIgnore
    @JsonProperty("RewardCouponListFriends")
    private List<RewardedCouponDto> rewardCouponListFriends;

    @Schema(description = "被邀请人奖励-奖励游戏游戏机会")
    @ExcelIgnore
    @JsonProperty("IsRewardGameFriends")
    private Boolean isRewardGameFriends;

    @Schema(description = "被邀请人奖励-游戏")
    @ExcelIgnore
    @JsonProperty("RewardGameListFriends")
    private List<RewardedGameDto> rewardGameListFriends;

    @Schema(description = "团购奖励")
    @ExcelIgnore
    @JsonProperty("RewardTuanListFriends")
    private List<RewardedTuanDto> rewardTuanListFriends;

    @Schema(description = "满赠奖励")
    @ExcelIgnore
    @JsonProperty("RewardManZengListFriends")
    private List<RewardedManZengDto> rewardManZengListFriends;

    @Schema(description = "阶梯邀请奖励规则编号")
    @ExcelIgnore
    @JsonProperty("InviteRewardRuleNo")
    private String inviteRewardRuleNo;

    @Schema(description = "奖励日志ID")
    @ExcelIgnore
    @JsonProperty("InvitingRewardLogID")
    private String invitingRewardLogId;

    @Schema(description = "邀新记录状态")
    @ExcelIgnore
    @JsonProperty("RecordStatus")
    private Integer recordStatus;

    // Getters and Setters for Excel export fields
    public String getInviteTimeStr() {
        return inviteTimeStr;
    }

    public void setInviteTimeStr(String inviteTimeStr) {
        this.inviteTimeStr = inviteTimeStr;
    }

    public String getInviteUidStr() {
        return inviteUidStr;
    }

    public void setInviteUidStr(String inviteUidStr) {
        this.inviteUidStr = inviteUidStr;
    }

    public String getBeInviteUidStr() {
        return beInviteUidStr;
    }

    public void setBeInviteUidStr(String beInviteUidStr) {
        this.beInviteUidStr = beInviteUidStr;
    }

    public String getRewardStatusStr() {
        return rewardStatusStr;
    }

    public void setRewardStatusStr(String rewardStatusStr) {
        this.rewardStatusStr = rewardStatusStr;
    }

    public String getRewardContent() {
        return rewardContent;
    }

    public void setRewardContent(String rewardContent) {
        this.rewardContent = rewardContent;
    }

    // Original getters and setters with Excel conversion logic
    public Long getMallId() {
        return mallId;
    }

    public void setMallId(Long mallId) {
        this.mallId = mallId;
    }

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
        if (inviteTime != null) {
            DateTimeFormatter formatter = DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss");
            this.inviteTimeStr = inviteTime.format(formatter);
        }
    }

    public Long getInviteUID() {
        return inviteUID;
    }

    public void setInviteUID(Long inviteUID) {
        this.inviteUID = inviteUID;
        this.inviteUidStr = inviteUID != null ? String.valueOf(inviteUID) : null;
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

    public Long getBeInviteUID() {
        return beInviteUID;
    }

    public void setBeInviteUID(Long beInviteUID) {
        this.beInviteUID = beInviteUID;
        this.beInviteUidStr = beInviteUID != null ? String.valueOf(beInviteUID) : null;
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
        if (rewardStatus != null) {
            for (RewardStatus status : RewardStatus.values()) {
                if (status.getCode() == rewardStatus) {
                    this.rewardStatusStr = status.getDescription();
                    break;
                }
            }
        }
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
        updateRewardContent();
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
        updateRewardContent();
    }

    public List<RewardedCouponDto> getRewardCouponList() {
        return rewardCouponList;
    }

    public void setRewardCouponList(List<RewardedCouponDto> rewardCouponList) {
        this.rewardCouponList = rewardCouponList;
    }

    public Boolean getIsRewardGame() {
        return isRewardGame;
    }

    public void setIsRewardGame(Boolean isRewardGame) {
        this.isRewardGame = isRewardGame;
        updateRewardContent();
    }

    public List<RewardedGameDto> getRewardGameList() {
        return rewardGameList;
    }

    public void setRewardGameList(List<RewardedGameDto> rewardGameList) {
        this.rewardGameList = rewardGameList;
    }

    public Boolean getIsRewardTuan() {
        return isRewardTuan;
    }

    public void setIsRewardTuan(Boolean isRewardTuan) {
        this.isRewardTuan = isRewardTuan;
    }

    public List<RewardedTuanDto> getRewardTuanList() {
        return rewardTuanList;
    }

    public void setRewardTuanList(List<RewardedTuanDto> rewardTuanList) {
        this.rewardTuanList = rewardTuanList;
    }

    public Boolean getIsRewardManZeng() {
        return isRewardManZeng;
    }

    public void setIsRewardManZeng(Boolean isRewardManZeng) {
        this.isRewardManZeng = isRewardManZeng;
    }

    public List<RewardedManZengDto> getRewardManZengList() {
        return rewardManZengList;
    }

    public void setRewardManZengList(List<RewardedManZengDto> rewardManZengList) {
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

    public List<RewardedCouponDto> getRewardCouponListFriends() {
        return rewardCouponListFriends;
    }

    public void setRewardCouponListFriends(List<RewardedCouponDto> rewardCouponListFriends) {
        this.rewardCouponListFriends = rewardCouponListFriends;
    }

    public Boolean getIsRewardGameFriends() {
        return isRewardGameFriends;
    }

    public void setIsRewardGameFriends(Boolean isRewardGameFriends) {
        this.isRewardGameFriends = isRewardGameFriends;
    }

    public List<RewardedGameDto> getRewardGameListFriends() {
        return rewardGameListFriends;
    }

    public void setRewardGameListFriends(List<RewardedGameDto> rewardGameListFriends) {
        this.rewardGameListFriends = rewardGameListFriends;
    }

    public List<RewardedTuanDto> getRewardTuanListFriends() {
        return rewardTuanListFriends;
    }

    public void setRewardTuanListFriends(List<RewardedTuanDto> rewardTuanListFriends) {
        this.rewardTuanListFriends = rewardTuanListFriends;
    }

    public List<RewardedManZengDto> getRewardManZengListFriends() {
        return rewardManZengListFriends;
    }

    public void setRewardManZengListFriends(List<RewardedManZengDto> rewardManZengListFriends) {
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

    /**
     * 计算已获奖励内容
     * 对应 C# GetRecordListTable 方法中的 reward 计算逻辑
     */
    private void updateRewardContent() {
        List<String> rewards = new ArrayList<>();
        if (Boolean.TRUE.equals(hasRewardBonus)) {
            rewards.add("积分");
        }
        if (Boolean.TRUE.equals(isRewardGame)) {
            rewards.add("抽奖机会");
        }
        if (Boolean.TRUE.equals(isRewardCoupon)) {
            rewards.add("券");
        }
        this.rewardContent = rewards.isEmpty() ? "" : String.join("+", rewards);
    }
}