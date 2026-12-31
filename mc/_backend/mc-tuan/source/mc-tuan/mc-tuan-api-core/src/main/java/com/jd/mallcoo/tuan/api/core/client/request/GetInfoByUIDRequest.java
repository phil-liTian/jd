package com.jd.mallcoo.tuan.api.core.client.request;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.user.login.BaseRequest;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import lombok.EqualsAndHashCode;

@EqualsAndHashCode(callSuper = true)
@Data
@Schema(description = "获取某个用户的付费会员信息 入参DTO")
public class GetInfoByUIDRequest extends BaseRequest {
    @Schema(description = "商场ID【必填】")
    @JsonProperty("MallID")
    private long mallId;

    @Schema(description = "用户ID【必填】")
    @JsonProperty("UserID")
    private long userId;
}
