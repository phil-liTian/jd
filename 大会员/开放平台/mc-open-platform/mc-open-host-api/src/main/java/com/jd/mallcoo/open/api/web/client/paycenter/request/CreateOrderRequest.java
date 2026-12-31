package com.jd.mallcoo.open.api.web.client.paycenter.request;

import lombok.Data;

/**
 * 创建订单请求
 */
@Data
public class CreateOrderRequest {
    /** 第三方商户号 */
    private String developShopId;
    /** 终端号（POS机号） */
    private String posId;
    /** 会员卡号 */
    private String mallCardNo;
    /** 外部订单号 */
    private String posOrderId;
    /** 收银员编号 */
    private String cashierId;
    /** 订单金额（单位：分） */
    private Integer amount;
    /** 商场ID */
    private Long mallId;
}