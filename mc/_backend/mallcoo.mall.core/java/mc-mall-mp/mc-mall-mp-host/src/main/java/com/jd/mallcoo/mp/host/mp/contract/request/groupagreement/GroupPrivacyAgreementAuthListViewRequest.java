package com.jd.mallcoo.mp.host.mp.contract.request.groupagreement;

import com.fasterxml.jackson.annotation.JsonFormat;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.time.LocalDateTime;

/**
 * 集团隐私协议授权列表视图请求
 */
@Data
@Schema(description = "集团隐私协议授权列表视图请求")
public class GroupPrivacyAgreementAuthListViewRequest {

    @Schema(description = "集团ID", required = true)
    private Long mgroupId;

    @Schema(description = "用户ID")
    private Long userId;

    @Schema(description = "用户协议ID")
    private Long userAgreementId;

    @Schema(description = "轻用户ID")
    private String lightUserId;

    @Schema(description = "授权时间开始")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime authTimeStart;

    @Schema(description = "授权时间结束")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime authTimeEnd;

    @Schema(description = "授权数据源")
    private Integer authDataSource;

    @Schema(description = "JS回调函数")
    private String jsFunc;

    @Schema(description = "页码", example = "1")
    private Integer pageIndex = 1;

    @Schema(description = "页大小", example = "10")
    private Integer pageSize = 10;
}
