package com.jd.mallcoo.mp.host.mp.contract.response.map;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.mp.contract.response.map.FacilityIndexDto;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 获取设施首页数据响应
 * 对应 .NET MapController.GetFacilityIndexData 返回数据
 *
 * @author mallcoo
 */
@Data
@Schema(description = "获取设施首页数据响应")
public class FacilityIndexDataResponse {

    @JsonProperty("ViewName")
    @Schema(description = "视图名称")
    private String viewName;

    @JsonProperty("MallID")
    @Schema(description = "商场ID")
    private Long mallId;

    @JsonProperty("FacilityList")
    @Schema(description = "设施列表")
    private List<FacilityIndexDto> facilityList;

    @JsonProperty("Message")
    @Schema(description = "结果消息，空字符串表示成功，非空表示错误信息")
    private String message;

    @JsonProperty("Success")
    @Schema(description = "是否成功")
    private Boolean success;
}