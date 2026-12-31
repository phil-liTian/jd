package com.jd.mallcoo.invitelease.api.contract.base.invite;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 被邀请用户模型
 */
@Data
@Schema(description = "被邀请用户模型")
public class InvitedUserModel {
    /**
     * 头像
     */
    @JsonProperty("Avatar")
    @Schema(description = "头像")
    private String avatar;

    /**
     * 用户名
     */
    @JsonProperty("UserName")
    @Schema(description = "用户名")
    private String userName;

    /**
     * 用户ID
     */
    @JsonProperty("ID")
    @Schema(description = "用户ID")
    private Long iD;

    /**
     * 昵称
     */
    @JsonProperty("NickName")
    @Schema(description = "昵称")
    private String nickName;
}