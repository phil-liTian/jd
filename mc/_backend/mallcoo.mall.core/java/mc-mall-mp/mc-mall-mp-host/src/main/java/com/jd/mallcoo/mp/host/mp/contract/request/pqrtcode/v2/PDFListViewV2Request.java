package com.jd.mallcoo.mp.host.mp.contract.request.pqrtcode.v2;

import com.fasterxml.jackson.annotation.JsonFormat;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.time.LocalDate;
import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;

/**
 * PDF下载列表视图V2请求
 * 分页POST接口，JSON请求体，小驼峰命名
 *
 * @author mallcoo
 * @since 2026-09-28
 */
@Data
@Schema(description = "PDF下载列表视图V2请求")
public class PDFListViewV2Request {

    @Schema(description = "商场ID")
    private Long mallId;

    @Schema(description = "开始时间", example = "2026-05-18")
    private String startTime;

    @Schema(description = "结束时间", example = "2026-05-20")
    private String endTime;

    @Schema(description = "状态")
    private Integer status;

    @Schema(description = "是否成功")
    private Boolean isSuccess;

    @Schema(description = "页码")
    private Integer pageIndex = 1;

    @Schema(description = "每页记录数")
    private Integer pageSize = 10;

    private static final DateTimeFormatter DATE_TIME_FORMATTER = DateTimeFormatter.ofPattern("yyyy-MM-dd");

    /**
     * 获取开始时间
     */
    @JsonFormat(pattern = "yyyy-MM-dd")
    public LocalDateTime getStartTime() {
        if (startTime == null || startTime.isEmpty()) {
            return null;
        }
        return LocalDate.parse(startTime, DATE_TIME_FORMATTER).atStartOfDay();
    }

    /**
     * 获取结束时间
     */
    @JsonFormat(pattern = "yyyy-MM-dd")
    public LocalDateTime getEndTime() {
        if (endTime == null || endTime.isEmpty()) {
            return null;
        }
        return LocalDate.parse(endTime, DATE_TIME_FORMATTER).atStartOfDay();
    }
}
