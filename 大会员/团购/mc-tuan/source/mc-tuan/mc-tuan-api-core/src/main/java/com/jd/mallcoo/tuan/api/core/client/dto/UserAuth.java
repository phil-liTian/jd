package com.jd.mallcoo.tuan.api.core.client.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

@Data
public class UserAuth {
    @Schema(description = "是否验证用户身份")
    @JsonProperty("CheckUserAuth")
    private boolean checkUserAuth;

    @Schema(description = "用户真实姓名")
    @JsonProperty("UserName")
    private String userName;

    @Schema(description = "身份证Id")
    @JsonProperty("IdCardNo")
    private String idCardNo;
}
