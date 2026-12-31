package com.jd.mallcoo.mp.mp.contract.response.shop;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 商家列表响应DTO
 * 对应 .NET ShopController.ListView 返回数据
 *
 * @author mallcoo
 */
@Data
@Schema(description = "商家列表响应")
public class ShopListResponse {

    @Schema(description = "商家列表")
    private List<ShopListItemDTO> list;

    @Schema(description = "分页信息")
    private String pager;

    @Schema(description = "排序字段")
    private String sortField;

    @Schema(description = "排序方向")
    private String sortDirection;

    @Schema(description = "是否支持BaseNavigate2.0")
    private Boolean isBaseNavigate2;
}
