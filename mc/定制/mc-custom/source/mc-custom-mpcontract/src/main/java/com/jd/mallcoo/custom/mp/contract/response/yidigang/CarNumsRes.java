package com.jd.mallcoo.custom.mp.contract.response.yidigang;

import java.io.Serializable;

public class CarNumsRes implements Serializable {

    private String value;

    private String label;

    public String getValue() {
        return value;
    }

    public void setValue(String value) {
        this.value = value;
    }

    public String getLabel() {
        return label;
    }

    public void setLabel(String label) {
        this.label = label;
    }
}
