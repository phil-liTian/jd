package com.jd.mallcoo.mp.contract.response.map;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 设施首页数据DTO
 * 对应 .NET MapController.GetFacilityIndexData 返回数据
 *
 * @author mallcoo
 */
@Data
@Schema(description = "设施首页数据")
public class FacilityIndexDto {

    @JsonProperty("ID")
    @Schema(description = "设施ID")
    private Long id;

    @JsonProperty("Name")
    @Schema(description = "设施名称")
    private String name;

    @JsonProperty("Type")
    @Schema(description = "设施类型")
    private Integer type;

    @JsonProperty("Status")
    @Schema(description = "设施状态")
    private Integer status;

    @JsonProperty("Sort")
    @Schema(description = "排序号")
    private Integer sort;
}