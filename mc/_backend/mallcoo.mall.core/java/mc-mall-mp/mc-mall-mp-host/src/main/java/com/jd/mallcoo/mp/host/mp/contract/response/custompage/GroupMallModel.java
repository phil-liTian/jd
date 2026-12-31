package com.jd.mallcoo.mp.host.mp.contract.response.custompage;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 商场分组模型
 * 对应 C#: GroupMallModel
 */
@Data
@Schema(description = "商场分组模型")
public class GroupMallModel {
    
    @JsonProperty("MallID")
    @Schema(description = "商场ID")
    private Long mallID;
    
    @Schema(description = "商场名称")
    private String mallName;
}
