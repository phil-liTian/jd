package com.jd.mallcoo.mp.mp.contract.request.promotion;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 获取活动分类列表请求
 * 对应前端调用 Promotion/GetCategoryTypeList 的入参
 *
 * @author mallcoo
 */
@Data
@Schema(description = "活动分类列表请求")
public class GetCategoryTypeListRequest {

    @Schema(description = "商场ID", example = "10008")
    private Long MallID;

    @Schema(description = "分类类型，对应 hui-service 的 ParentID 与 UsedForType", example = "1")
    private Integer CategoryType;

    @Schema(description = "分类ID，对应 hui-service 的 ParentID，0 表示查根节点", example = "0")
    private Long CategoryID;
}
