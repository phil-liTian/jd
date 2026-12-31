package com.jd.mallcoo.tuan.api.contract.request;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

@Data
@Schema(description = "拼团详情请求")
public class GroupDetailRequest {

    @Schema(description = "商场Id")
    @JsonProperty("MallId")
    private Long mallId;

    @Schema(description = "团购编号")
    @JsonProperty("TuanId")
    private Long tuanId;

    @Schema(description = "拼团Id")
    @JsonProperty("GroupId")
    private Long groupId;

    @Schema(description = "用户Id")
    @JsonProperty("UserId")
    private Long userId;

}
