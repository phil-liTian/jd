package com.jd.paas.custom.api.contract.response;

import io.swagger.annotations.ApiModelProperty;
import lombok.Data;

import java.math.BigDecimal;
import java.time.LocalDateTime;

/**
 * @Author penghaiqing3
 * @Date 2025/2/13 15:05
 * @Desc TODO
 */
@Data
public class RefundCompensateOrderListDTO {
    /**
     * 订单编号(自动生成)
     */
    @ApiModelProperty(value = "补偿单号")
    private String orderNo;

    /**
     * 消费商户名称
     */
    @ApiModelProperty(value = "消费商户名称")
    private String shopName;

    /**
     * 消费金额
     */
    @ApiModelProperty(value = "消费金额")
    private double amount;

    /**
     * 消费时间
     */
    @ApiModelProperty(value = "消费时间")
    private LocalDateTime consumeTime;

    /**
     * 实付金额
     */
    @ApiModelProperty(value = "实付金额")
    private BigDecimal realAmount;

    /**
     *  创建时间
     */
    @ApiModelProperty(value = "创建时间")
    private LocalDateTime createTime;

    /**
     * 0:None
     * 1:待支付
     * 2:支付中
     * 3:支付完成
     * 4:交易关闭
     */
    @ApiModelProperty(value = "支付状态")
    private int payStatus = 0;

    /**
     * 支付状态描述
     */
    @ApiModelProperty(value = "支付状态描述")
    private String payStatusDesc;
}
