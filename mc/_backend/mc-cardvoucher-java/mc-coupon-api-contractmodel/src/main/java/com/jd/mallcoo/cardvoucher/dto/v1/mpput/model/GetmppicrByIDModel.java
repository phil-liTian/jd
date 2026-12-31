package com.jd.mallcoo.cardvoucher.dto.v1.mpput.model;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 根据ID获取后台发券任务信息 出参
 */
@Data
@Schema(description = "根据ID获取后台发券任务信息 出参")
public class GetmppicrByIDModel {

    /**
     * 后台发券模板ID
     */
    @JsonProperty("ID")
    @Schema(description = "后台发券模板ID")
    private Long id;

    /**
     * 商场ID
     */
    @JsonProperty("MallID")
    @Schema(description = "商场ID")
    private Long mallID;

    /**
     * 异常数据数量
     */
    @JsonProperty("ExceptionCount")
    @Schema(description = "异常数据数量")
    private Integer exceptionCount;

    /**
     * 投放失败的数量
     */
    @JsonProperty("FailCount")
    @Schema(description = "投放失败的数量")
    private Integer failCount;

    /**
     * 投放成功的数量
     */
    @JsonProperty("SuccessCount")
    @Schema(description = "投放成功的数量")
    private Integer successCount;

    /**
     * 投放状态
     *
     * <p>枚举类型: MPPutInState</p>
     */
    @JsonProperty("PutInState")
    @Schema(description = "投放状态")
    private Integer putInState;
}
