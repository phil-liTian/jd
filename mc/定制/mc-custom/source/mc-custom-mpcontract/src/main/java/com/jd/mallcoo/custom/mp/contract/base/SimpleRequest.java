package com.jd.mallcoo.custom.mp.contract.base;

public class SimpleRequest<ValKey> extends BaseIdRequest {
    private ValKey value;

    public boolean isAdd() {
        return getId() == null || getId() == 0;
    }

    public ValKey getValue() {
        return value;
    }

    public void setValue(ValKey value) {
        this.value = value;
    }
}
