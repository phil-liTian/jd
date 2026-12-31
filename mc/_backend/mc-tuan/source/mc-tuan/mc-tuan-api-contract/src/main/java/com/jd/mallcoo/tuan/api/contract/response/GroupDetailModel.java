package com.jd.mallcoo.tuan.api.contract.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.tuan.api.contract.dto.GroupFoundDto;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

@Data
@Schema(description = "团购列表查询结果")
public class GroupDetailModel {

    @Schema(description = "拼团信息")
    @JsonProperty("GroupInfo")
    private GroupFoundDto groupInfo;

    @Schema(description = "服务器时间")
    @JsonProperty("ServerTime")
    private Long serverTime;

}
