package com.jd.mallcoo.mp.mp.contract.response.agreement;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.time.LocalDateTime;

/**
 * 隐私协议授权历史DTO
 *
 * @author mallcoo
 */
@Data
@Schema(description = "隐私协议授权历史")
public class PrivacyAgreementAuthHistoryDto {

    @Schema(description = "ID")
    private Long id;

    @Schema(description = "商场ID")
    private Long mallId;

    @Schema(description = "用户ID")
    private Long userId;

    @Schema(description = "用户协议ID")
    private Long userAgreementId;

    @Schema(description = "轻量级用户ID")
    private String lightUserId;

    @Schema(description = "数据来源")
    private Integer dataSource;

    @Schema(description = "数据来源描述")
    private String dataSourceDesc;

    @Schema(description = "创建时间")
    private LocalDateTime createTime;
}
