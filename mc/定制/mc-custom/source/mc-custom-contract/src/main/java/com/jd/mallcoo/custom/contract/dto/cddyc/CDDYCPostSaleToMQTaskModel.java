package com.jd.mallcoo.custom.contract.dto.cddyc;

import com.jd.mallcoo.custom.contract.dto.shopexcitation.PostSaleToMQTaskModel;

public class CDDYCPostSaleToMQTaskModel extends PostSaleToMQTaskModel {
    private String mallCode;

    public String getMallCode() {
        return mallCode;
    }

    public void setMallCode(String mallCode) {
        this.mallCode = mallCode;
    }
}
