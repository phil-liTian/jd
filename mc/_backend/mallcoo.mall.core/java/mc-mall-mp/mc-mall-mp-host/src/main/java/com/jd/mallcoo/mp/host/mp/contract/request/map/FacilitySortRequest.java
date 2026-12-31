package com.jd.mallcoo.mp.host.mp.contract.request.map;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 设施排序请求 DTO
 * 对应 C#: FacilitySort
 */
@Data
@Schema(description = "设施排序请求")
public class FacilitySortRequest {

    @Schema(description = "设施排序列表")
    private List<FacilitySortDto> listSort;
}