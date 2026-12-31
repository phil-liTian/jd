package com.jd.mallcoo.cardvoucher.contract.dto.mp.mpverification;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 商场核销请求实体
 */
@Data
@Schema(description = "商场核销请求实体")
public class MallVerificationRequest {

    /**
     * 操作商场ID
     */
    @Schema(description = "操作商场ID")
    private long operatorMallID;

    /**
     * 商户ID（商场核销时传0）
     */
    @Schema(description = "商户ID（商场核销时传0）")
    private long shopID;

    /**
     * 商场ID
     */
    @Schema(description = "商场ID")
    private long mallID;

    /**
     * 核销券码列表
     */
    @Schema(description = "核销券码列表")
    private List<String> vcodeList;
}
