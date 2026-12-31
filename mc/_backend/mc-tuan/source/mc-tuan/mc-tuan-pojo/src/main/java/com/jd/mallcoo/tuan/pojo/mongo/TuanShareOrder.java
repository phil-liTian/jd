package com.jd.mallcoo.tuan.pojo.mongo;

import com.jd.mallcoo.tuan.pojo.mongo.base.NoIncBaseEntity;
import lombok.Data;
import lombok.EqualsAndHashCode;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 团购分账单
 */
@EqualsAndHashCode(callSuper = true)
@Data
@Document(collection = "TuanShareOrder")
public class TuanShareOrder extends NoIncBaseEntity {

    /**
     * 商场Id
     */
    @Field("MallId")
    private long mallId;

    /**
     * 团购Id
     */
    @Field("TuanId")
    private long tuanId;

    /**
     * 支付中心订单号
     */
    @Field("PayOrderId")
    private String payOrderId;

    /**
     * 团购订单编号
     */
    @Field("TuanOrderId")
    private String tuanOrderId;

    /**
     * 支付中心分账单号
     */
    @Field("PayShareOrderId")
    private String payShareOrderId;

    /**
     * 支付中心分账成功流水单号
     */
    @Field("PayShareFlowId")
    private String payShareFlowId;

    /**
     * 渠道分账单号
     */
    @Field("ChannelShareOrderId")
    private String channelShareOrderId;

    /**
     * 核销商户Id
     */
    @Field("ShopId")
    private long shopId;

    /**
     * 分账收款商户Id
     */
    @Field("MchId")
    private long mchId;

    /**
     * 分账收款商户号
     */
    @Field("MchNo")
    private String mchNo;

    /**
     * 商户分账金额(分)
     */
    @Field("ShareAmount")
    private long shareAmount;

    /**
     * 分账状态:0:无需分账  1：待分账 2：分账中  3部分分账  4：已分账
     */
    @Field("ShareStatus")
    private Integer shareStatus;

    /**
     * 团购分账类型
     */
    @Field("ShareType")
    private Integer shareType;

    /**
     * 分账错误描述，冗余，暂时不提供分账失败状态
     */
    @Field("ErrMsg")
    private String errMsg;

    /**
     * 分账完成时间
     */
    @Field("ShareSuccessTime")
    private LocalDateTime shareSuccessTime;

}
