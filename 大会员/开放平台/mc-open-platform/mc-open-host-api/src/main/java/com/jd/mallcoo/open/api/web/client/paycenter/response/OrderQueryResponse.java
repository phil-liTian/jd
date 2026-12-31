package com.jd.mallcoo.open.api.web.client.paycenter.response;

import lombok.Data;

import java.util.List;

/**
 * 订单查询响应
 */
@Data
public class OrderQueryResponse {
    /** 总条数 */
    private Integer count;
    /** 订单数据 */
    private List<OrderInfo> data;
}