package com.jd.mallcoo.mp.mp.contract.response.pqrtcode;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.time.LocalDateTime;

/**
 * 生成PDF DTO
 */
@Data
@Schema(description = "生成PDF")
public class GeneratePDFDTO {

    @Schema(description = "ID", example = "1")
    @JsonProperty("ID")
    private Long id;

    @Schema(description = "后台用户ID")
    @JsonProperty("UID")
    private Long uid;

    @Schema(description = "商场ID")
    @JsonProperty("MallID")
    private Long mallID;

    @Schema(description = "下载类型")
    @JsonProperty("Type")
    private Integer type;

    @Schema(description = "小票二维码ID")
    @JsonProperty("STQCID")
    private Long smallTicketQrCodeID;

    @Schema(description = "投放点ID")
    @JsonProperty("DPID")
    private Long deliveryPointID;

    @Schema(description = "开始索引")
    @JsonProperty("StartIndex")
    private Integer startIndex;

    @Schema(description = "结束索引")
    @JsonProperty("EndIndex")
    private Integer endIndex;

    @Schema(description = "是否已下载")
    @JsonProperty("IsDownLoad")
    private Boolean isDownLoad;

    @Schema(description = "下载地址")
    @JsonProperty("DownLoadUrl")
    private String downLoadUrl;

    @Schema(description = "失败描述")
    @JsonProperty("DownLoadDesc")
    private String downLoadDesc;

    @Schema(description = "下载时间")
    @JsonProperty("DownLoadTime")
    private LocalDateTime downLoadTime;

    @Schema(description = "创建时间")
    @JsonProperty("CreateTime")
    private LocalDateTime createTime;

    @Schema(description = "导出状态")
    @JsonProperty("Status")
    private Integer status;

    @Schema(description = "导出状态描述")
    @JsonProperty("StatusDesc")
    private String statusDesc;

    @JsonProperty("CurrentUserName")
    private String currentUserName;
}