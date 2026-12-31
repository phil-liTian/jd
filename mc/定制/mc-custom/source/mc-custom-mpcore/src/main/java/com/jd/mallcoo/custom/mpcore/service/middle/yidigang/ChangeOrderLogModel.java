package com.jd.mallcoo.custom.mpcore.service.middle.yidigang;

import com.jd.mallcoo.custom.mp.contract.request.yidigang.ChangeOrderTimeRequest;
import com.jd.mallcoo.custom.pojo.mongo.custom.yidigang.PayOrderInfo;

public class ChangeOrderLogModel {
    public ChangeOrderLogModel(ChangeOrderTimeRequest request, PayOrderInfo order) {
        this.request = request;
        this.order = order;
    }

    private ChangeOrderTimeRequest request;
    private PayOrderInfo order;

    public ChangeOrderTimeRequest getRequest() {
        return request;
    }

    public void setRequest(ChangeOrderTimeRequest request) {
        this.request = request;
    }

    public PayOrderInfo getOrder() {
        return order;
    }

    public void setOrder(PayOrderInfo order) {
        this.order = order;
    }
}
