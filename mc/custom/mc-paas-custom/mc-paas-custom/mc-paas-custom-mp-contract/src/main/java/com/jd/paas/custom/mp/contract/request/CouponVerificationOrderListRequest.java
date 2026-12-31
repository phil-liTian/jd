package com.jd.paas.custom.mp.contract.request;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.paas.custom.mp.contract.base.BasePageRequest;
import io.swagger.annotations.ApiModelProperty;
import lombok.Data;

import java.time.LocalDateTime;
import java.util.List;

/**
 * @Author penghaiqing3
 * @Date 2025/6/4 17:25
 * @Desc 券核销管理列表请求
 */
@Data
public class CouponVerificationOrderListRequest extends BasePageRequest {
    /**
     * 会员卡号或手机号
     */
    @ApiModelProperty(value = "会员卡号或手机号")
    private String member;

    /**
     * 订单编号
     */
    @ApiModelProperty(value = "订单编号")
    private String orderNo;

    /**
     * 核销单号
     */
    @ApiModelProperty(value = "核销单号")
    private String verificationNo;

    /**
     * 商户ID
     */
    @ApiModelProperty(value = "商户ID")
    private Long shopId;

    /**
     * 创建时间-开始
     */
    @ApiModelProperty(value = "创建时间-开始")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
    private LocalDateTime createStartTime;

    /**
     * 创建时间-结束
     */
    @ApiModelProperty(value = "创建时间-结束")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
    private LocalDateTime createEndTime;

    /**
     * 订单状态
     * 0待处理、1已完成、2已取消
     */
    @ApiModelProperty(value = "订单状态：0待处理、1已完成、2已取消")
    private Integer orderStatus;
}
