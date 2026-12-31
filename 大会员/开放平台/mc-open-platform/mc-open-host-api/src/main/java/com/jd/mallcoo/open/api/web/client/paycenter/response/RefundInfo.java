package com.jd.mallcoo.open.api.web.client.paycenter.response;

import lombok.Data;

import java.util.Date;

/**
 * 退款信息
 */
@Data
public class RefundInfo {
    /** 退款单号 */
    private String refundOrderId;
    /** 外部退款单号 */
    private String outRefundId;
    /** 退款金额（分） */
    private Integer refundAmount;
    /** 创建时间 */
    private Date createTime;
    /** 退款流水号 */
    private String returnId;
    /** 终端号 */
    private String posId;
    /** 收银员 */
    private String cashierId;
    /** 退款方式 1.原路 2.现金 */
    private Integer returnMethod;
    /** 退款状态 1.待退款 2.已退款 3.已取消 */
    private Integer statues;
    /** 商户号 */
    private String devlopShopId;
}