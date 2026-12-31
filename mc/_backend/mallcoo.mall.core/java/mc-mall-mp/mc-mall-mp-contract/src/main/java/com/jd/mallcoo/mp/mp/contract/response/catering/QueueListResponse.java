package com.jd.mallcoo.mp.mp.contract.response.catering;

import com.jd.mallcoo.mp.mp.contract.dto.ShopDataModel;
import com.jd.mallcoo.mp.mp.contract.response.shop.ShopSimpleDto;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 排号列表响应DTO
 * 对应 RestaurantController.QueueListView
 *
 * @author mallcoo
 */
@Data
@Schema(description = "排号列表响应")
public class QueueListResponse {

    @Schema(description = "排号列表")
    private List<ShopSimpleDto> list;

    private long mallId;
    private long shopId;

    @Schema(description = "分页导航HTML")
    private String pager;

    @Schema(description = "总记录数")
    private Long totalCount;

    @Schema(description = "视图名称")
    private String viewName;
}
