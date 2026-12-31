package com.jd.paas.custom.mp.contract.request;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.paas.custom.mp.contract.base.BaseMallIdRequest;
import io.swagger.annotations.ApiModelProperty;
import lombok.Data;

import java.time.LocalDateTime;

/**
 * @Author penghaiqing3
 * @Date 2025/6/9 10:08
 * @Desc TODO
 */
@Data
public class AddCouponVerificationRuleRequest extends BaseMallIdRequest {

    /**
     * 券核销规则ID
     */
    private Long id;

    /**
     * 券模板ID
     */
    private Long couponTemplateId;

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
     * 规则类型
     * 1可叠加券，2不可叠加券
     */
    @ApiModelProperty(value = "规则类型：1可叠加券，2不可叠加券")
    private Integer ruleType;

    /**
     * 抵扣条件
     * 例如：满多少元可用
     */
    private Double deductionCondition;

    /**
     * 抵扣金额
     */
    private double deductionAmount;

    /**
     * 单笔最多可用张数
     */
    private Integer maxUsagePerOrder;

    /**
     * 生效时间-开始R
     */
    @ApiModelProperty(value = "生效时间-开始")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime effectiveStartTime;

    /**
     * 生效时间-结束
     */
    @ApiModelProperty(value = "生效时间-结束")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime effectiveEndTime;

    /**
     * 规则状态
     * 0待生效、1生效中、2已下架
     */
    @ApiModelProperty(value = "规则状态：0待生效、1生效中、2已下架")
    private Integer ruleStatus;
}
