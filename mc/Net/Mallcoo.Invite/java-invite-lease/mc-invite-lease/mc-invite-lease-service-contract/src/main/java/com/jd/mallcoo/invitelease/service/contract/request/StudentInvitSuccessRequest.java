package com.jd.mallcoo.invitelease.service.contract.request;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;
import com.fasterxml.jackson.databind.annotation.JsonDeserialize;
import com.jd.mallcoo.invitelease.common.utils.MultiFormatLocalDateTimeDeserializer;
import lombok.Data;

import java.time.LocalDateTime;
import java.util.Date;

/**
 * 学生邀新认证成功请求模型
 */
@Data
public class StudentInvitSuccessRequest {
    
    /**
     * 商场id
     */
    @JsonProperty("mallId")
    private Long mallId;
    
    /**
     * 被邀请用户ID
     */
    @JsonProperty("beInvitedUserId")
    private Long beInvitedUserId;
    
    /**
     * UID (兼容.NET版本的属性名)
     */
    @JsonProperty("UID")
    private Long UID;
    
    /**
     * 认证时间（开卡时间）
     */
    @JsonProperty("authTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
    @JsonDeserialize(using = MultiFormatLocalDateTimeDeserializer.class)
    private LocalDateTime authTime;
    
    /**
     * 申请时间（与认证时间相同）
     */
    @JsonProperty("applyTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
    @JsonDeserialize(using = MultiFormatLocalDateTimeDeserializer.class)
    private LocalDateTime applyTime;
    
    /**
     * 邀请用户ID
     */
    @JsonProperty("inviteUserId")
    private Long inviteUserId;
    
    /**
     * 被邀请UID（与邀请用户ID相同）
     */
    @JsonProperty("invitedUID")
    private Long invitedUID;
    
    /**
     * 认证来源
     */
    @JsonProperty("authSource")
    private Long authSource;
    
    /**
     * 认证来源描述
     */
    @JsonProperty("authSourceDesc")
    private String authSourceDesc;
    
    /**
     * 自定义参数
     */
    @JsonProperty("customParam")
    private String customParam;
    
    // Getters and Setters
    public Long getMallId() { return mallId; }
    public void setMallId(Long mallId) { this.mallId = mallId; }
    
    public Long getBeInvitedUserId() { return beInvitedUserId; }
    public void setBeInvitedUserId(Long beInvitedUserId) { this.beInvitedUserId = beInvitedUserId; }

    public Long getUID() {
        return beInvitedUserId != null ? beInvitedUserId : UID;
    }

    public void setUID(Long UID) {
        this.UID = UID;
    }

    public LocalDateTime getAuthTime() {
        return authTime;
    }

    public void setAuthTime(LocalDateTime authTime) {
        this.authTime = authTime;
    }

    public LocalDateTime getApplyTime() {
        return applyTime;
    }

    public void setApplyTime(LocalDateTime applyTime) {
        this.applyTime = applyTime;
    }

    public Long getInviteUserId() { return inviteUserId; }
    public void setInviteUserId(Long inviteUserId) { this.inviteUserId = inviteUserId; }
    
    public Long getInvitedUID() {
        return inviteUserId != null ? inviteUserId : invitedUID;
    }
    public void setInvitedUID(Long invitedUID) { this.invitedUID = invitedUID; }
    
    public Long getAuthSource() { return authSource; }
    public void setAuthSource(Long authSource) { this.authSource = authSource; }
    
    public String getAuthSourceDesc() { return authSourceDesc; }
    public void setAuthSourceDesc(String authSourceDesc) { this.authSourceDesc = authSourceDesc; }
    
    public String getCustomParam() { return customParam; }
    public void setCustomParam(String customParam) { this.customParam = customParam; }

}