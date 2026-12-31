package com.jd.mallcoo.invitelease.api.contract.base.invite;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 学生邀新 认证成功
 */
@Data
@Schema(description = "学生邀新 认证成功")
public class StudentInvitSuccessRequest {
    /**
     * 商场id
     */
    @JsonProperty("mallId")
    @Schema(description = "商场id")
    private Long mallID;

    /**
     * 用户UID
     */
    @JsonProperty("beInvitedUserId")
    @Schema(description = "用户UID")
    private Long beInvitedUserId;

    @JsonProperty("uId")
    private Long uID;

    /**
     * 开卡时间
     */
    @JsonProperty("authTime")
    @Schema(description = "开卡时间")
    private String authTime;

    @JsonProperty("applyTime")
    private String applyTime;

    /**
     * 邀请人UID
     */
    @JsonProperty("inviteUserId")
    @Schema(description = "邀请人UID")
    private Long inviteUserId;

    @JsonProperty("invitedUID")
    private Long invitedUID;

    /**
     * 认证来源
     */
    @JsonProperty("authSource")
    @Schema(description = "认证来源")
    private Long authSource;

    /**
     * 认证来源描述
     */
    @JsonProperty("authSourceDesc")
    @Schema(description = "认证来源描述")
    private String authSourceDesc;

    /**
     * 自定义参数
     * 可用于存储额外的、非标准的信息
     * 格式和内容根据具体需求而定
     */
    @JsonProperty("customParam")
    @Schema(description = "自定义参数")
    private String customParam;

    public Long getUID() {
        return beInvitedUserId;
    }

    public void setUID(Long uID) {
        this.beInvitedUserId = uID;
    }

    public String getApplyTime() {
        return authTime;
    }

    public void setApplyTime(String applyTime) {
        this.authTime = applyTime;
    }

    public Long getInvitedUID() {
        return inviteUserId;
    }

    public void setInvitedUID(Long invitedUID) {
        this.inviteUserId = invitedUID;
    }

    public String getSearchKey() {
        return "mid:" + mallID + ",uid:" + uID + ",inviteid:" + invitedUID;
    }
}