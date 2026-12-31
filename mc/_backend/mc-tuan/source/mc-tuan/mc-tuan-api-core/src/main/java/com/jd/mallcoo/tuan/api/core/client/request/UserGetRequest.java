package com.jd.mallcoo.tuan.api.core.client.request;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

@Data
public class UserGetRequest {
    @Schema(description = "商场ID")
    @JsonProperty("MallID")
    private long mallId;

    @Schema(description = "手机号(标准版通过手机号方式查询暂不支持)")
    @JsonProperty("Mobile")
    private String mobile;

    @Schema(description = "用户ID")
    @JsonProperty("UID")
    private long uid;

    @Schema(description = "OpenID")
    @JsonProperty("OpenID")
    private String openId;

    @Schema(description = "SNSType")
    @JsonProperty("SNSType")
    private Integer sNSType;

    @Schema(description = "是否只查询用户")
    @JsonProperty("IsQueryOnlyUser")
    private boolean isQueryOnlyUser;

    public String getSearchKey() {
        return String.format("mid:%s,mobile:%s", mallId, mobile);
    }
}
