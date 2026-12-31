package com.jd.mallcoo.mp.mp.contract.request.agreement;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.time.LocalDateTime;

/**
 * 用户协议配置DTO（用于接收前端JSON）
 */
@Data
@Schema(description = "用户协议配置DTO")
public class UserAgreementConfigDTO {

    @Schema(description = "ID")
    private Long id;

    @Schema(description = "商场ID")
    private Long mallId;

    @Schema(description = "是否开启用户协议")
    private Boolean isOpenUserAgreement;

    @Schema(description = "是否使用集团用户协议")
    private Boolean isUseGroupUserAgreement;

    @Schema(description = "状态")
    private Integer status;

    @Schema(description = "创建人ID")
    private Long creatorId;

    @Schema(description = "创建人")
    private String creator;

    @Schema(description = "创建时间")
    private LocalDateTime createTime;

    @Schema(description = "修改人ID")
    private Long updatorId;

    @Schema(description = "修改人")
    private String updator;

    @Schema(description = "修改时间")
    private LocalDateTime updateTime;
}
