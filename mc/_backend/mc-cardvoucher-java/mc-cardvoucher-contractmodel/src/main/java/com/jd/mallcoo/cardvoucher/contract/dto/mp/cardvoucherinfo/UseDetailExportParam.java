package com.jd.mallcoo.cardvoucher.contract.dto.mp.cardvoucherinfo;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.fasterxml.jackson.databind.annotation.JsonDeserialize;
import com.jd.mallcoo.cardvoucher.common.deserializer.MultiFormatLocalDateTimeDeserializer;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.time.LocalDateTime;

/**
 * 猫管家券核销列表导出参数
 */
@Data
public class UseDetailExportParam {

    /**
     * 商场ID
     */
    @JsonProperty("MallID")
    @Schema(description = "商场ID")
    private Long mallID;

    /**
     * 商户ID
     */
    @JsonProperty("ShopID")
    @Schema(description = "商户ID")
    private Long shopID;

    /**
     * 核销时间开始
     */
    @JsonProperty("OperatorTimeBegin")
    @Schema(description = "核销时间开始")
    @JsonDeserialize(using = MultiFormatLocalDateTimeDeserializer.class)
    private LocalDateTime operatorTimeBegin;

    /**
     * 核销时间结束
     */
    @JsonProperty("OperatorTimeEnd")
    @Schema(description = "核销时间结束")
    @JsonDeserialize(using = MultiFormatLocalDateTimeDeserializer.class)
    private LocalDateTime operatorTimeEnd;

    /**
     * 核销方（非外部传入）
     *
     * <p>枚举类型: VerificationType</p>
     */
    @JsonProperty("Verification")
    @Schema(description = "核销方（非外部传入）")
    private Integer verification;

    /**
     * 发送邮件
     */
    @JsonProperty("Email")
    @Schema(description = "发送邮件")
    private String email;
}
