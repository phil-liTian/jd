package com.jd.mallcoo.custom.core.client.shopping.dto;

import java.util.List;

public class GetReturnOrderBatchRequest {        //
    // 摘要:
    //     商场ID
    private long mallID ;

    //
    // 摘要:
    //     退款订单ID
    private List<Long> returnOrderIds ;

    public long getMallID() {
        return mallID;
    }

    public void setMallID(long mallID) {
        this.mallID = mallID;
    }

    public List<Long> getReturnOrderIds() {
        return returnOrderIds;
    }

    public void setReturnOrderIds(List<Long> returnOrderIds) {
        this.returnOrderIds = returnOrderIds;
    }
}
