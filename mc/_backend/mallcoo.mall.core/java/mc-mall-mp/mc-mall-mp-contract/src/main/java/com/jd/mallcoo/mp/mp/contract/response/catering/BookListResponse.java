package com.jd.mallcoo.mp.mp.contract.response.catering;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.Date;
import java.util.List;

/**
 * 订座列表响应DTO
 * 对应 RestaurantController.BookListView
 *
 * @author mallcoo
 */
@Data
@Schema(description = "订座列表响应")
public class BookListResponse {

    @Schema(description = "商场ID")
    private Long mallID;

    @Schema(description = "商户列表")
    private List<com.jd.mallcoo.mp.pojo.entity.Shop> shopList;

    @Schema(description = "订座列表")
    private List<BookItemDto> list;

    @Schema(description = "分页导航HTML")
    private String pager;

    @Schema(description = "总记录数")
    private Long totalCount;

    @Schema(description = "视图名称")
    private String viewName;
}
