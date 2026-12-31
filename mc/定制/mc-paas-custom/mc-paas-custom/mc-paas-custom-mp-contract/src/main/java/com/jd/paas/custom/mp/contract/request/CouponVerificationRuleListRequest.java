package com.jd.paas.custom.mp.contract.request;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.paas.custom.mp.contract.base.BasePageRequest;
import io.swagger.annotations.ApiModelProperty;
import lombok.Data;

import java.time.LocalDateTime;
import java.util.List;

/**
 * @Author penghaiqing3
 * @Date 2025/6/4 17:00
 * @Desc 券核销规则列表请求
 */
@Data
public class CouponVerificationRuleListRequest extends BasePageRequest {
    /**
     * 券模板编号
     */
    @ApiModelProperty(value = "券模板编号")
    private String couponTemplateCode;

    /**
     * 券标题
     */
    @ApiModelProperty(value = "券标题")
    private String couponTitle;

    /**
     * 券规则ID
     */
    private Long couponRuleId;

    /**
     * 规则类型
     * 1可叠加券，2不可叠加券
     */
    @ApiModelProperty(value = "规则类型：1可叠加券，2不可叠加券")
    private Integer ruleType;

    /**
     * 生效时间-开始
     */
    @ApiModelProperty(value = "生效时间-开始")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
    private LocalDateTime effectiveStartTime;

    /**
     * 生效时间-结束
     */
    @ApiModelProperty(value = "生效时间-结束")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
    private LocalDateTime effectiveEndTime;

    /**
     * 生效时间-开始
     */
    @ApiModelProperty(value = "创建时间-开始")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
    private LocalDateTime createStartTime;

    /**
     * 生效时间-结束
     */
    @ApiModelProperty(value = "创建时间-结束")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
    private LocalDateTime createEndTime;

    /**
     * 规则状态
     * 0待生效、1生效中、2已下架
     */
    @ApiModelProperty(value = "规则状态：0待生效、1生效中、2已下架")
    private Integer ruleStatus;
}
