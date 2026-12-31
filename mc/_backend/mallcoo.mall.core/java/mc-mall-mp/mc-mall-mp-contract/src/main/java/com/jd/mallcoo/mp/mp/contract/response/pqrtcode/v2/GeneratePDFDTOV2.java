package com.jd.mallcoo.mp.mp.contract.response.pqrtcode.v2;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.time.LocalDateTime;

/**
 * 生成PDF V2 DTO
 * 小驼峰命名，无 PascalCase @JsonProperty
 *
 * @author mallcoo
 * @since 2026-09-28
 */
@Data
@Schema(description = "生成PDF")
public class GeneratePDFDTOV2 {

    @Schema(description = "ID", example = "1")
    private Long id;

    @Schema(description = "后台用户ID")
    private Long uid;

    @Schema(description = "商场ID")
    private Long mallId;

    @Schema(description = "下载类型")
    private Integer type;

    @Schema(description = "小票二维码ID")
    private Long smallTicketQrCodeId;

    @Schema(description = "投放点ID")
    private Long deliveryPointId;

    @Schema(description = "开始索引")
    private Integer startIndex;

    @Schema(description = "结束索引")
    private Integer endIndex;

    @Schema(description = "是否已下载")
    private Boolean isDownLoad;

    @Schema(description = "下载地址")
    private String downLoadUrl;

    @Schema(description = "失败描述")
    private String downLoadDesc;

    @Schema(description = "下载时间")
    private LocalDateTime downLoadTime;

    @Schema(description = "创建时间")
    private LocalDateTime createTime;

    @Schema(description = "导出状态")
    private Integer status;

    @Schema(description = "导出状态描述")
    private String statusDesc;

    @Schema(description = "当前用户名")
    private String currentUserName;
}
