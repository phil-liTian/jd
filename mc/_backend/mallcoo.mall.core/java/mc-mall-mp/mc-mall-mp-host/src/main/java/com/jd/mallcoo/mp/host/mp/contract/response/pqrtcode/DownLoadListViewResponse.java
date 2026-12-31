package com.jd.mallcoo.mp.host.mp.contract.response.pqrtcode;

import com.jd.mallcoo.mp.pojo.entity.pqrtcode.DeliveryPoint;
import com.jd.mallcoo.mp.pojo.entity.pqrtcode.SmallTicketQrCode;
import com.jd.mallcoo.mp.pojo.entity.pqrttask.GenerateQRCode;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;
import java.util.Map;

/**
 * 下载列表视图响应
 * 
 * @author mallcoo
 * @since 2026-03-22
 */
@Data
@Schema(description = "下载列表视图响应")
public class DownLoadListViewResponse {

    @Schema(description = "小票二维码实体")
    private SmallTicketQrCode ticketEntity;

    @Schema(description = "投放点列表")
    private List<DeliveryPoint> paperList;

    @Schema(description = "总数信息 Map<投放点ID, 总数>")
    private Map<Long, Long> allInfo;

    @Schema(description = "已下载信息 Map<投放点ID, 已下载数>")
    private Map<Long, Long> isDLInfo;

    @Schema(description = "生成二维码列表")
    private List<GenerateQRCode> createQrCodeList;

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
