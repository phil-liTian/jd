package com.jd.mallcoo.tuan.task.core.client.response;

import lombok.Data;

/**
 * 回滚订单返回参数
 */
@Data
public class RollBackOrderResponse {

    /**
     * 回滚结果
     */
    private boolean rollbackRes;
}
