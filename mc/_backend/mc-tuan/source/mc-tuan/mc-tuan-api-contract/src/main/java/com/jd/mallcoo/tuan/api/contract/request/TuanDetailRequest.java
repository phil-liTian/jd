package com.jd.mallcoo.tuan.api.contract.request;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

@Data
@Schema(description = "团购详情页请求")
public class TuanDetailRequest {
    @Schema(description = "商场编号")
    @JsonProperty("MallId")
    private long mallId;

    @Schema(description = "团购编号")
    @JsonProperty("TuanId")
    private long tuanId;

    @Schema(description = "用户编号")
    @JsonProperty("UserId")
    private Long userId;

    @Schema(description = "拼团Id")
    @JsonProperty("GroupId")
    private long groupId;

    @Schema(description = "是否拼单")
    @JsonProperty("IsGroupOrder")
    private boolean isGroupOrder;

    @Schema(description = "数据来源")
    @JsonProperty("DataSource")
    private Integer dataSource;
}
