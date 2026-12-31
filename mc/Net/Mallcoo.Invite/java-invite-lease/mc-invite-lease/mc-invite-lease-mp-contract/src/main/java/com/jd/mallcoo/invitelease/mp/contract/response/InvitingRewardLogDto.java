package com.jd.mallcoo.invitelease.mp.contract.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.invitelease.mp.contract.base.BaseDTO;
import io.swagger.v3.oas.annotations.media.Schema;

import java.util.List;

/**
 * 邀请奖励记录DTO
 * @author mallcoo
 */
@Schema(description = "邀请奖励记录DTO")
public class InvitingRewardLogDto extends BaseDTO {
    @Schema(description = "ID")
    @JsonProperty("ID")
    private String id;

    public String getId() {
        return id;
    }

    public void setId(String id) {
        this.id = id;
    }

    @Schema(description = "商场ID")
    @JsonProperty("MallID")
    private Long mallId;

    @Schema(description = "邀请活动ID")
    @JsonProperty("ActivityID")
    private Long activityId;

    @Schema(description = "邀请活动名称")
    @JsonProperty("ActivityName")
    private String activityName;

    @Schema(description = "邀请活动 奖励规则唯一编码（阶梯奖励所用）")
    @JsonProperty("InviteRewardRuleNo")
    private String inviteRewardRuleNo;

    @Schema(description = "邀请人ID")
    @JsonProperty("InviteUID")
    private Long inviteUid;

    @Schema(description = "邀请人手机号")
    @JsonProperty("InviteMobile")
    private String inviteMobile;

    @Schema(description = "邀请记录ID集合")
    @JsonProperty("RecordIDList")
    private List<Long> recordIdList;

    @Schema(description = "当前邀请数量")
    @JsonProperty("InviteCount")
    private Integer inviteCount;

    @Schema(description = "是否已奖励")
    @JsonProperty("IsReward")
    private Boolean isReward;

    @Schema(description = "奖励记录日志")
    @JsonProperty("RewardLogList")
    private List<RewardLogDto> rewardLogList;

    public Long getMallId() {
        return mallId;
    }

    public void setMallId(Long mallId) {
        this.mallId = mallId;
    }

    public Long getActivityId() {
        return activityId;
    }

    public void setActivityId(Long activityId) {
        this.activityId = activityId;
    }

    public String getActivityName() {
        return activityName;
    }

    public void setActivityName(String activityName) {
        this.activityName = activityName;
    }

    public String getInviteRewardRuleNo() {
        return inviteRewardRuleNo;
    }

    public void setInviteRewardRuleNo(String inviteRewardRuleNo) {
        this.inviteRewardRuleNo = inviteRewardRuleNo;
    }

    public Long getInviteUid() {
        return inviteUid;
    }

    public void setInviteUid(Long inviteUid) {
        this.inviteUid = inviteUid;
    }

    public String getInviteMobile() {
        return inviteMobile;
    }

    public void setInviteMobile(String inviteMobile) {
        this.inviteMobile = inviteMobile;
    }

    public List<Long> getRecordIdList() {
        return recordIdList;
    }

    public void setRecordIdList(List<Long> recordIdList) {
        this.recordIdList = recordIdList;
    }

    public Integer getInviteCount() {
        return inviteCount;
    }

    public void setInviteCount(Integer inviteCount) {
        this.inviteCount = inviteCount;
    }

    public Boolean getIsReward() {
        return isReward;
    }

    public void setIsReward(Boolean isReward) {
        this.isReward = isReward;
    }

    public List<RewardLogDto> getRewardLogList() {
        return rewardLogList;
    }

    public void setRewardLogList(List<RewardLogDto> rewardLogList) {
        this.rewardLogList = rewardLogList;
    }
}