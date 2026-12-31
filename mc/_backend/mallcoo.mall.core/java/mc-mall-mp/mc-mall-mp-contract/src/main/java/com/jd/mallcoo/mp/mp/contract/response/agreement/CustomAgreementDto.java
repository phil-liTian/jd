package com.jd.mallcoo.mp.mp.contract.response.agreement;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.time.LocalDateTime;

/**
 * 自定义协议DTO
 *
 * @author mallcoo
 */
@Data
@Schema(description = "自定义协议")
public class CustomAgreementDto {

    @Schema(description = "ID")
    private Long id;

    @Schema(description = "商场ID")
    private Long mallId;

    @Schema(description = "协议版本ID")
    private Long agreementVersionId;

    @Schema(description = "协议名称")
    private String agreementName;

    @Schema(description = "协议内容")
    private String agreementContent;

    @Schema(description = "提示文案前缀")
    private String tipsCopywritingPrefix;

    @Schema(description = "是否包含协议内容")
    private Boolean isAgreementContent;

    @Schema(description = "是否强制确认")
    private Boolean isForcedConfirmation;

    @Schema(description = "是否默认勾选")
    private Boolean isDefultChecked;

    @Schema(description = "是否隐私协议")
    private Boolean isPrivacy;

    @Schema(description = "权重")
    private Integer weight;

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
