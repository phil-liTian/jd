package com.jd.mallcoo.mp.host.mp.contract.response.custompage;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 显示商场列表响应
 */
@Data
@Schema(description = "显示商场列表响应")
public class ShowMallListResponse {

    @Schema(description = "商场分组列表")
    private List<ShowGroupMallModel> mallGroupList;
}
