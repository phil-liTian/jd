package com.jd.mallcoo.mp.host.mp.contract.request.map;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 设施排序 DTO
 * 对应 C#: FacilitySort
 */
@Data
@Schema(description = "设施排序")
public class FacilitySortDto {

    @Schema(description = "设施ID")
    private Long sid;

    @Schema(description = "排序号")
    private Integer sort;
}
