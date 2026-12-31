package com.jd.mallcoo.tuan.api.contract.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.tuan.api.contract.dto.GroupFoundDto;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

@Data
@Schema(description = "团购列表查询结果")
public class GroupFoundListModel {

    @Schema(description = "团购列表")
    @JsonProperty("GroupOrders")
    private List<GroupFoundDto> groupOrders;

    @Schema(description = "服务器时间")
    @JsonProperty("ServerTime")
    private Long serverTime;

    @Schema(description = "正在拼单人数")
    @JsonProperty("TotalOfferedNumber")
    private Integer totalOfferedNumber;

}
