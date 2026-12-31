package com.jd.mallcoo.open.api.web.client.paycenter.request;

import lombok.Data;

import java.util.Date;

/**
 * 退款查询请求
 */
@Data
public class RefundQueryRequest {
    /** 退款单号 */
    private String refundId;
    /** 开始创建时间 */
    private Date searchStartTime;
    /** 结束创建时间 */
    private Date searchEndTime;
    /** 退款流水号 */
    private String returnId;
    /** 终端号 */
    private String posId;
    /** 商户号 */
    private String devlopShopId;
    /** 退款状态 1.待退款 2.已退款 3.已取消 */
    private Integer statues;
    /** 每页条数 */
    private Integer pageSize;
    /** 最小ID */
    private String minId;
}