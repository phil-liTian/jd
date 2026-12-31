package com.jd.mallcoo.mp.mp.contract.response.agreement;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.time.LocalDateTime;

/**
 * 用户协议配置DTO
 *
 * @author mallcoo
 */
@Data
@Schema(description = "用户协议配置")
public class UserAgreementConfigDto {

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

    @Schema(description = "状态描述")
    private String statusDesc;

    @Schema(description = "创建人ID")
    private Long creatorId;

    @Schema(description = "创建人")
    private String creator;

    @Schema(description = "创建时间")
    private LocalDateTime createTime;

    @Schema(description = "更新人ID")
    private Long updatorId;

    @Schema(description = "更新人")
    private String updator;

    @Schema(description = "更新时间")
    private LocalDateTime updateTime;
}
