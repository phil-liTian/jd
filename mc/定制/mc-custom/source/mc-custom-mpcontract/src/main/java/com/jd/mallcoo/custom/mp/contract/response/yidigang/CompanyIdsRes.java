package com.jd.mallcoo.custom.mp.contract.response.yidigang;

import java.io.Serializable;

public class CompanyIdsRes implements Serializable {

    private String label;

    private String value;

    public String getLabel() {
        return label;
    }

    public void setLabel(String label) {
        this.label = label;
    }

    public String getValue() {
        return value;
    }

    public void setValue(String value) {
        this.value = value;
    }
}
