package com.jd.mallcoo.mp.host.mp.contract.response.pqrtcode;

import com.jd.mallcoo.mp.pojo.entity.pqrtcode.DeliveryPoint;
import com.jd.mallcoo.mp.pojo.entity.pqrtcode.SmallTicketQrCode;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;
import java.util.Map;

/**
 * 小票列表视图响应
 * 
 * @author mallcoo
 * @since 2026-03-22
 */
@Data
@Schema(description = "小票列表视图响应")
public class TicketListViewResponse {

    @Schema(description = "小票二维码列表")
    private List<SmallTicketQrCode> list;

    @Schema(description = "投放点列表")
    private List<DeliveryPoint> pointList;

    @Schema(description = "是否已下载信息 Map<小票ID, 是否已下载>")
    private Map<Long, Boolean> isDLInfo;

    @Schema(description = "分页信息")
    private PagerDto pager;

    @Data
    @Schema(description = "分页信息")
    public static class PagerDto {

        @Schema(description = "当前页码")
        private Integer pageIndex;

        @Schema(description = "每页记录数")
        private Integer pageSize;

        @Schema(description = "总记录数")
        private Long totalCount;

        @Schema(description = "总页数")
        private Integer totalPages;

        @Schema(description = "分页HTML")
        private String pagerHtml;
    }
}
