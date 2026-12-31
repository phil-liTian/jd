package com.jd.mallcoo.custom.contract.dto.cddyc;

import com.jd.mallcoo.custom.contract.dto.shopexcitation.PostReturnSaleToMQTaskModel;

public class CDDYCPostReturnSaleToMQTaskModel extends PostReturnSaleToMQTaskModel {
    private String mallCode;

    public String getMallCode() {
        return mallCode;
    }

    public void setMallCode(String mallCode) {
        this.mallCode = mallCode;
    }
}
