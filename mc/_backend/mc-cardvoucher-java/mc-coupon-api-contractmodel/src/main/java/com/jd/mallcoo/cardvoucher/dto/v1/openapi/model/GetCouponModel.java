package com.jd.mallcoo.cardvoucher.dto.v1.openapi.model;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.io.Serializable;
import java.time.LocalDateTime;

/**
 * [多券领取接口]返回结果
 */
@Data
@Schema(description = "[多券领取接口]返回结果")
public class GetCouponModel implements Serializable {

    private static final long serialVersionUID = 1L;

    /**
     * 事务ID
     */
    @JsonProperty("BussinessID")
    @Schema(description = "事务ID")
    private String bussinessID;

    /**
     * 追踪ID
     */
    @JsonProperty("TraceID")
    @Schema(description = "追踪ID")
    private String traceID;

    /**
     * 用户ID
     */
    @JsonProperty("OpenUserID")
    @Schema(description = "用户ID")
    private String openUserID;

    /**
     * 手机号码
     */
    @JsonProperty("Mobile")
    @Schema(description = "手机号码")
    private String mobile;

    /**
     * 投放ID
     */
    @JsonProperty("PICMID")
    @Schema(description = "投放ID")
    private String picmid;

    /**
     * 领券返回状态
     */
    @JsonProperty("Code")
    @Schema(description = "领券返回状态")
    private Integer code;

    /**
     * 券是否领取成功
     */
    @JsonProperty("IsSuccess")
    @Schema(description = "券是否领取成功")
    private Boolean isSuccess;

    /**
     * 失败原因
     */
    @JsonProperty("FailReason")
    @Schema(description = "失败原因")
    private String failReason;

    /**
     * 验证码
     */
    @JsonProperty("VCode")
    @Schema(description = "验证码")
    private String vCode;

    /**
     * 启用时间
     */
    @JsonProperty("EnableTime")
    @Schema(description = "启用时间")
    private LocalDateTime enableTime;

    /**
     * 过期时间
     */
    @JsonProperty("OverdueTime")
    @Schema(description = "过期时间")
    private LocalDateTime overdueTime;
}
