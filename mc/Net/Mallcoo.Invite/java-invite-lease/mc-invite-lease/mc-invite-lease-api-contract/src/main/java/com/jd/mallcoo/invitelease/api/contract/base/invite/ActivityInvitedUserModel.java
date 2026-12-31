package com.jd.mallcoo.invitelease.api.contract.base.invite;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 活动被邀请用户模型
 */
@Data
@Schema(description = "活动被邀请用户模型")
public class ActivityInvitedUserModel extends InvitedUserModel {
    /**
     * 企微公众号ID
     */
    @JsonProperty("BusinessConfigId")
    @Schema(description = "企微公众号ID")
    private Long businessConfigId;

    /**
     * 企微二维码
     */
    @JsonProperty("WeiXinQrCode")
    @Schema(description = "企微二维码")
    private String weiXinQrCode;

    /**
     * 企微公众号是否是本身
     */
    @JsonProperty("ItSelf")
    @Schema(description = "企微公众号是否是本身")
    private Boolean itSelf;

    /**
     * 券已发完
     */
    @JsonProperty("IsOver")
    @Schema(description = "券已发完")
    private Boolean isOver;
}