package com.jd.mallcoo.open.api.web.client.paycenter.request;

import lombok.Data;

import java.util.Date;

/**
 * 订单查询请求
 */
@Data
public class OrderQueryRequest {
    /** 订单号 */
    private String orderId;
    /** 开始时间 */
    private Date searchStartTime;
    /** 结束时间 */
    private Date searchEndTime;
    /** 支付开始时间 */
    private Date payStartTime;
    /** 支付结束时间 */
    private Date payEndTime;
    /** 交易流水号 */
    private String tradeSerialNo;
    /** 商户号 */
    private String developShopId;
    /** 终端号 */
    private String posId;
    /** 支付状态 */
    private Integer statues;
    /** 最小ID */
    private String minId;
    /** 支付渠道 */
    private Integer payMethod;
    /** 交易类型 */
    private Integer payType;
    /** 每页条数 */
    private Integer pageSize;
}