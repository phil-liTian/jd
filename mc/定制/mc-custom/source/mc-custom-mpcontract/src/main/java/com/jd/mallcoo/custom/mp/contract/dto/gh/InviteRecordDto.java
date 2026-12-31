package com.jd.mallcoo.custom.mp.contract.dto.gh;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;

/**
 * @author liuxiaoqing45
 * @date 2024-08-12
 */
public class InviteRecordDto {
    /**
     * 邀请人手机号
     */
    @JsonProperty("InviteMobile")
    @ApiModelProperty("邀请人手机号")
    private  String inviteMobile;
    /**
     * 被邀请人手机号
     */
    @JsonProperty("BeInviteMobile")
    @ApiModelProperty("被邀请人手机号")
    private  String beInviteMobile;

    /**
     * 状态
     * 0: 邀请失败
     * 1：邀请成功
     */
    @JsonProperty("Status")
    @ApiModelProperty("邀请状态")
    private  Integer status;
    /**
     * 邀请时间
     */
    @JsonProperty("CreateTime")
    @ApiModelProperty("邀请时间")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime createTime;

    public String getInviteMobile() {
        return inviteMobile;
    }

    public void setInviteMobile(String inviteMobile) {
        this.inviteMobile = inviteMobile;
    }

    public String getBeInviteMobile() {
        return beInviteMobile;
    }

    public void setBeInviteMobile(String beInviteMobile) {
        this.beInviteMobile = beInviteMobile;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    public LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
    }
}
