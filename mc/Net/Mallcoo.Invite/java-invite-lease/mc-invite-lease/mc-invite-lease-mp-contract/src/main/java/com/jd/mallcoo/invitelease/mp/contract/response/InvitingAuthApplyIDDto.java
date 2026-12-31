package com.jd.mallcoo.invitelease.mp.contract.response;

import com.alibaba.excel.annotation.ExcelIgnore;
import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.invitelease.mp.contract.base.BaseDTO;
import io.swagger.v3.oas.annotations.media.Schema;

/**
 * 邀请授权记录DTO
 * @author mallcoo
 */
@Schema(description = "邀请授权记录DTO")
public class InvitingAuthApplyIDDto extends BaseDTO {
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

    @Schema(description = "邀请人ID")
    @JsonProperty("InviteUID")
    private Long inviteUid;

    @Schema(description = "订阅授权的Id")
    @JsonProperty("AuthApplyId")
    private String authApplyId;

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

    public Long getInviteUid() {
        return inviteUid;
    }

    public void setInviteUid(Long inviteUid) {
        this.inviteUid = inviteUid;
    }

    public String getAuthApplyId() {
        return authApplyId;
    }

    public void setAuthApplyId(String authApplyId) {
        this.authApplyId = authApplyId;
    }
}