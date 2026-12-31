package com.jd.mallcoo.mp.host.mp.contract.response.pqrtcode;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.mp.mp.contract.response.pqrtcode.DeliveryPointDTO;
import com.jd.mallcoo.mp.mp.contract.response.pqrtcode.GenerateQRCodeDTO;
import com.jd.mallcoo.mp.mp.contract.response.pqrtcode.SmallTicketQrCodeDTO;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;
import java.util.Map;

/**
 * 下载列表视图DTO
 */
@Data
@Schema(description = "下载列表视图")
public class DownLoadListViewDTO {

    @Schema(description = "小票二维码")
    @JsonProperty("TicketEntity")
    private SmallTicketQrCodeDTO ticketEntity;

    @Schema(description = "分页信息")
    @JsonProperty("Pager")
    private Pager pager;

    @Schema(description = "投放点列表")
    @JsonProperty("PaperList")
    private List<DeliveryPointDTO> paperList;

    @Schema(description = "总数信息 Map<投放点ID, 总数>")
    @JsonProperty("AllInfo")
    private Map<Long, Long> allInfo;

    @Schema(description = "已下载信息 Map<投放点ID, 已下载数>")
    @JsonProperty("IsDLInfo")
    private Map<Long, Long> isDLInfo;

    @Schema(description = "生成二维码列表")
    @JsonProperty("CreateQrCodeList")
    private List<GenerateQRCodeDTO> createQrCodeList;

    @Data
    @Schema(description = "分页信息")
    public static class Pager {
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
    }
}