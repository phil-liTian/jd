package com.jd.mallcoo.open.api.web.client.paycenter.response;

import lombok.Data;

import java.util.List;

/**
 * 退款查询响应
 */
@Data
public class RefundQueryResponse {
    /** 总条数 */
    private Integer count;
    /** 数据列表 */
    private List<RefundInfo> data;
}