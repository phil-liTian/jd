package com.jd.mallcoo.mp.host.mp.contract.response.pqrtcode;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.mp.mp.contract.response.pqrtcode.DeliveryPointDTO;
import com.jd.mallcoo.mp.mp.contract.response.pqrtcode.SmallTicketQrCodeDTO;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;
import java.util.Map;

/**
 * 小票列表视图响应
 */
@Data
@Schema(description = "小票列表视图响应")
public class TicketListViewDTO {

    @Schema(description = "小票二维码列表")
    @JsonProperty("List")
    private List<SmallTicketQrCodeDTO> list;

    @Schema(description = "投放点列表")
    @JsonProperty("PointList")
    private List<DeliveryPointDTO> pointList;

    @Schema(description = "是否已下载信息 Map<小票ID, 是否已下载>")
    @JsonProperty("IsDLInfo")
    private Map<Long, Boolean> isDLInfo;

    @Schema(description = "分页信息")
    @JsonProperty("Pager")
    private PagerDto pager;

    @Data
    @Schema(description = "分页信息")
    public static class PagerDto {

        @Schema(description = "当前页码")
        @JsonProperty("PageIndex")
        private Integer pageIndex;

        @Schema(description = "每页记录数")
        @JsonProperty("PageSize")
        private Integer pageSize;

        @Schema(description = "总记录数")
        @JsonProperty("TotalCount")
        private Long totalCount;

        @Schema(description = "总页数")
        @JsonProperty("TotalPages")
        private Integer totalPages;

        @Schema(description = "分页HTML")
        @JsonProperty("PagerHtml")
        private String pagerHtml;
    }
}