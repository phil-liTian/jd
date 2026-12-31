package com.jd.mallcoo.mp.mp.contract.dto;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import java.time.LocalDateTime;

/**
 * 集团协议确认视图模型
 */
@Data
@Schema(description = "集团协议确认视图模型")
public class GroupAgreementConfirmViewModel {

    @Schema(description = "ID")
    private Long id;

    /**
     * 集团ID
     */
    @Schema(description = "集团ID")
    private Long groupId;

    /**
     * 用户ID
     */
    @Schema(description = "用户ID")
    private Long userId;

    /**
     * 用户协议ID
     */
    @Schema(description = "用户协议ID")
    private Long userAgreementId;

    /**
     * 用户协议名称
     */
    @Schema(description = "用户协议名称")
    private String agreementVersionName;

    /**
     * 协议类型模式（0:标准，1:自定义，2:自定义2.0）
     */
    @Schema(description = "协议类型模式")
    private int agreementType;

    /**
     * 记录创建时间
     */
    @Schema(description = "记录创建时间")
    private LocalDateTime createTime;

    /**
     * 最后一次修改时间
     */
    @Schema(description = "最后一次修改时间")
    private LocalDateTime updateTime;
}
