package com.jd.mallcoo.custom.contract.dto.shopexcitation;

import com.jd.mallcoo.custom.contract.base.ICustomValidate;

public class GetWeCharCodeRequest implements ICustomValidate {
    private  String code;

    public String getCode() {
        return code;
    }

    public void setCode(String code) {
        this.code = code;
    }

    @Override
    public String validate() {
        return null;
    }
}
