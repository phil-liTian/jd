package com.jd.mallcoo.custom.mp.contract.request.yidigang;

import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;

public class QryInvoicingConfigReq extends BaseMallIDRequest {

    @Override
    public String validate() {
        if (getMallID() == null) {
            return "请携带商场ID";
        }
        return null;
    }
}
