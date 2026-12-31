package com.jd.mallcoo.mp.host.mp.contract.request.map;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 设施模型 DTO
 * 对应 C#: FacilityModelDTO
 */
@Data
@Schema(description = "设施模型")
public class FacilityModelDto {

    @Schema(description = "设施ID")
    private Long id;

    @Schema(description = "分类ID")
    private String classId;

    @Schema(description = "名称")
    private String name;

    @Schema(description = "排序")
    private Integer sort;

    @Schema(description = "搜索页图标")
    private String img1;

    @Schema(description = "地图页图标")
    private String img2;
}
