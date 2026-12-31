package com.jd.mallcoo.invitelease.api.contract.base.invite;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.invitelease.api.contract.base.ResponseModel;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 活动被邀请用户响应
 */
@Data
@Schema(description = "活动被邀请用户响应")
public class ActivityInvitedUserResponse extends ResponseModel<ActivityInvitedUserModel> {
}