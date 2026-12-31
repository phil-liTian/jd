package com.jd.paas.custom.common.utils;

public class ImportValidate implements ICustomValidate {
    private Integer rowIndex;

    public Integer getRowIndex() {
        return rowIndex;
    }

    public void setRowIndex(Integer rowIndex) {
        this.rowIndex = rowIndex;
    }

    @Override
    public String validate() {
        return null;
    }

}
