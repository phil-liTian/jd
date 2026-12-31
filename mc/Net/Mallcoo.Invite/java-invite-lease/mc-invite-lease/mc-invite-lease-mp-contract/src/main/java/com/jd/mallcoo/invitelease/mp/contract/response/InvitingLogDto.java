package com.jd.mallcoo.invitelease.mp.contract.response;

import com.alibaba.excel.annotation.ExcelIgnore;
import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.invitelease.mp.contract.base.BaseDTO;
import io.swagger.v3.oas.annotations.media.Schema;

import java.time.LocalDateTime;

/**
 * 邀请日志DTO
 * @author mallcoo
 */
@Schema(description = "邀请日志DTO")
public class InvitingLogDto extends BaseDTO {

    @Schema(description = "ID")
    @JsonProperty("ID")
    private Long id;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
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

    @Schema(description = "邀请时间")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
    @JsonProperty("InviteTime")
    private LocalDateTime inviteTime;

    @Schema(description = "邀请人ID")
    @JsonProperty("InviteUID")
    private Long inviteUID;

    @Schema(description = "邀请人手机号")
    @JsonProperty("InviteMobile")
    private String inviteMobile;

    @Schema(description = "被邀请人ID")
    @JsonProperty("BeInviteUID")
    private Long beInviteUID;

    @Schema(description = "被邀请人手机号")
    @JsonProperty("BeInviteMobile")
    private String beInviteMobile;

    @Schema(description = "日志")
    @JsonProperty("Msg")
    private String msg;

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

    public LocalDateTime getInviteTime() {
        return inviteTime;
    }

    public void setInviteTime(LocalDateTime inviteTime) {
        this.inviteTime = inviteTime;
    }

    public Long getInviteUID() {
        return inviteUID;
    }

    public void setInviteUID(Long inviteUID) {
        this.inviteUID = inviteUID;
    }

    public String getInviteMobile() {
        return inviteMobile;
    }

    public void setInviteMobile(String inviteMobile) {
        this.inviteMobile = inviteMobile;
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

    public String getMsg() {
        return msg;
    }

    public void setMsg(String msg) {
        this.msg = msg;
    }
}