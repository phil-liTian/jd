package com.jd.mallcoo.mp.mp.contract.response.service;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.mp.common.client.mall.dto.response.RegionModel;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 区域列表响应DTO
 * 对应 .NET ServiceController.GetRegionListByParent
 *
 * @author mallcoo
 */
@Data
@Schema(description = "区域列表响应")
public class RegionListResponse {


    @Schema(description = "总数")
    private Integer count;


    @Schema(description = "消息")
    private String mess;


    @Schema(description = "区域数据列表")
    private List<RegionModel> data;

    public RegionListResponse() {
    }
}
