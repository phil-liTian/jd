package com.jd.mallcoo.mp.host.mp.contract.response.picks;

import com.jd.mallcoo.mp.pojo.entity.Shop;
import com.jd.mallcoo.mp.pojo.entity.promotion.Promotion;
import com.jd.mallcoo.mp.pojo.entity.restaurant.ShopQueueConfig;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 优惠活动列表响应
 */
@Data
@Schema(description = "优惠活动列表响应")
public class ActivityListResponse {

    @Schema(description = "活动列表")
    private List<ActivityDto> list;

    @Schema(description = "总记录数")
    private Long total;

    @Schema(description = "分页信息")
    private String pager;

    @Schema(description = "使用类型")
    private Integer usedForType;

    @Schema(description = "视图名称")
    private String viewName;

    @Schema(description = "促销活动列表")
    private List<Promotion> promotionList;

    @Schema(description = "商户列表")
    private List<Shop> shopList;

    @Schema(description = "排队配置列表")
    private List<ShopQueueConfig> shopQueueList;

    @Schema(description = "排序字段")
    private String sortFiled;

    @Schema(description = "排序方向")
    private String sortDirection;

    /**
     * 活动信息DTO
     */
    @Data
    @Schema(description = "活动信息")
    public static class ActivityDto {
        @Schema(description = "活动ID")
        private Long id;

        @Schema(description = "活动名称")
        private String name;

        @Schema(description = "活动类型")
        private Integer type;

        @Schema(description = "状态")
        private Integer status;

        @Schema(description = "开始时间")
        private String startTime;

        @Schema(description = "结束时间")
        private String endTime;

        @Schema(description = "创建时间")
        private String createTime;
    }
}
