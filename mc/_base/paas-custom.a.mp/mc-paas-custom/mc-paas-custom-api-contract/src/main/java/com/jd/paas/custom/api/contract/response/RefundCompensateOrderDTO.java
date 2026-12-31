package com.jd.paas.custom.api.contract.response;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import lombok.Data;

import java.math.BigDecimal;
import java.time.LocalDateTime;

/**
 * pos补偿单
 *
 * @author mallcoo
 */
@ApiModel("pos补偿单")
@Data
public class RefundCompensateOrderDTO {
    /**
     * 项目ID
     */
    @ApiModelProperty(value = "项目ID")
    private Long mallId;

    /**
     * 订单编号(自动生成)
     */
    @ApiModelProperty(value = "补偿单号")
    private String orderNo;

    /**
     * 交易单ID
     */
    @ApiModelProperty(value = "交易单ID")
    private String tradeId;

    /**
     * 订单流水号
     */
    @ApiModelProperty(value = "订单流水号")
    private String tradeSerialNo;

    /**
     * 消费商户icon
     */
    @ApiModelProperty(value = "消费商户icon")
    private String shopIcon;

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
     * 手机号
     */
    @ApiModelProperty(value = "手机号")
    private String mobile;

    /**
     * 会员卡号
     */
    @ApiModelProperty(value = "会员卡号")
    private String cardNo;

    /**
     * 订单状态
     */
    @ApiModelProperty(value = "订单状态")
    private int compensateStatus;

    /**
     * 订单状态
     */
    @ApiModelProperty(value = "订单状态")
    private String compensateStatusDesc;

    /**
     * 券补偿金额
     */
    @ApiModelProperty(value = "券补偿金额")
    private BigDecimal couponAmount;

    /**
     * 积分补偿金额
     */
    @ApiModelProperty(value = "积分补偿金额")
    private BigDecimal bonusAmount;

    /**
     * 实付金额
     */
    @ApiModelProperty(value = "实付金额")
    private BigDecimal realAmount;

    /**
     * 补偿备注
     */
    @ApiModelProperty(value = "补偿备注")
    private String compensateRemark;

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
