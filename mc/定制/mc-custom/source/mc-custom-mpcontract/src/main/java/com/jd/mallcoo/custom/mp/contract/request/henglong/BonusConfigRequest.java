package com.jd.mallcoo.custom.mp.contract.request.henglong;

import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;

public class BonusConfigRequest extends BaseMallIDRequest {
    @Override
    public String validate() {
        if (getMallID() == null) {
            return "请携带商场ID";
        }
        return null;
    }
}
