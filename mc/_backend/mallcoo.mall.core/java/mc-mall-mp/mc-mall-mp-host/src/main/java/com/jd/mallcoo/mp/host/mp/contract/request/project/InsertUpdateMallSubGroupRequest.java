package com.jd.mallcoo.mp.host.mp.contract.request.project;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 插入更新商场子分组请求
 */
@Data
@Schema(description = "插入更新商场子分组请求")
public class InsertUpdateMallSubGroupRequest {

    @JsonProperty("ID")
    @Schema(description = "ID")
    private Long id;

    @JsonProperty("Name")
    @Schema(description = "名称")
    private String name;

    @JsonProperty("MallIDList")
    @Schema(description = "商场ID列表")
    private List<Long> mallIdList;

    @JsonProperty("ProjectConfigID")
    @Schema(description = "项目配置ID")
    private Long projectConfigId;
}
