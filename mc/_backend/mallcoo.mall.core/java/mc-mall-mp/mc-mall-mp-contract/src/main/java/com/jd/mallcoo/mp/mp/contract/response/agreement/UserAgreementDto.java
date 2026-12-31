package com.jd.mallcoo.mp.mp.contract.response.agreement;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.time.LocalDateTime;

/**
 * 用户协议DTO
 *
 * @author mallcoo
 */
@Data
@Schema(description = "用户协议")
public class UserAgreementDto {

    @Schema(description = "ID")
    private Long id;

    @Schema(description = "商场ID")
    private Long mallId;

    @Schema(description = "协议名称")
    private String agreementName;

    @Schema(description = "协议版本名称")
    private String agreementVersionName;

    @Schema(description = "协议展示类型")
    private Integer agreementShowType;

    @Schema(description = "协议内容")
    private String agreementContent;

    @Schema(description = "是否启用")
    private Boolean isEnable;

    @Schema(description = "自定义协议内容")
    private String agreementDiyContent;

    @Schema(description = "是否强制确认")
    private Boolean isForcedConfirmation;

    @Schema(description = "是否默认勾选")
    private Boolean isDefultChecked;

    @Schema(description = "隐私协议名称")
    private String privacyAgreementName;

    @Schema(description = "是否需要隐私授权")
    private Boolean isPrivacy;

    @Schema(description = "隐私协议内容")
    private String privacyAgreementContent;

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
